using System.Collections.Generic;
using RGame.Framework;
using UnityEngine;

namespace RGame.RoguelikeKit
{
    public sealed class ThemedEnemyHazard : MonoBehaviour,IPoolR
    {
        public enum AttackShape { Bolt, Homing, Line, Mud, Landing, Cleave }
        public string Key {get;set;}
        BaseEnemy owner;
        PlayerHit target;
        PoolRuntimeSO pool;
        ThemedEnemyKind kind;
        AttackShape shape;
        Vector2 from,to,velocity;
        float radius,warning,duration,age;
        int damage;
        bool hit;
        LineRenderer line;
        SpriteRenderer motif;
        static readonly List<ThemedEnemyHazard> Instances=new();
        readonly Vector3[] points=new Vector3[32];
        public bool IsWarning=>age<warning;
        public float Age=>age;
        public AttackShape Shape=>shape;
        public BaseEnemy Owner=>owner;
        public static int ActiveCount {get{int n=0;foreach(var h in Instances)if(h!=null&&h.gameObject.activeInHierarchy)n++;return n;}}
        public static bool HasHoming(BaseEnemy actor){foreach(var h in Instances)if(h!=null&&h.gameObject.activeInHierarchy&&h.owner==actor&&h.shape==AttackShape.Homing)return true;return false;}
        public static void ClearOwner(BaseEnemy actor){foreach(var h in Instances)if(h!=null&&h.gameObject.activeInHierarchy&&h.owner==actor)h.Release();}
        void Awake(){line=GetComponent<LineRenderer>();motif=GetComponentInChildren<SpriteRenderer>();Instances.Add(this);}
        void OnDestroy(){Instances.Remove(this);}
        public void Request(){}
        public void Return(){if(line!=null)line.enabled=false;if(motif!=null)motif.enabled=false;owner=null;target=null;}
        void Release(){if(pool!=null)pool.Return(gameObject);else gameObject.SetActive(false);}
        public static ThemedEnemyHazard Spawn(BaseEnemy caster,ThemedEnemyKind style,AttackShape attack,Vector2 a,Vector2 b,float r,float warn,float lifetime,Vector2 speed)
        {
            if(caster==null||caster.ContextPool==null||caster.ContextGlobal.GlobalPlayer==null||ActiveCount>=64)return null;
            ThemedEnemyCatalog.Register(caster.ContextPool);
            var go=caster.ContextPool.Request(ThemedEnemyCatalog.HazardKey);if(go==null)return null;
            var h=go.GetComponent<ThemedEnemyHazard>();h.owner=caster;h.pool=caster.ContextPool;
            h.target=caster.ContextGlobal.GlobalPlayer.GetComponentInChildren<PlayerHit>();h.kind=style;h.shape=attack;
            h.from=a;h.to=b;h.velocity=speed;h.radius=r;h.warning=warn;h.duration=lifetime;h.age=0;h.hit=false;
            h.damage=caster.StatRuntime!=null?caster.StatRuntime.GetValue("Attack"):1;
            h.transform.position=a;h.transform.rotation=Quaternion.identity;h.transform.localScale=Vector3.one;h.RebuildVisual();return h;
        }
        internal void RebuildVisual()
        {
            if(line==null)line=GetComponent<LineRenderer>();if(motif==null)motif=GetComponentInChildren<SpriteRenderer>();
            if(owner!=null)pool=owner.ContextPool;
            if(motif!=null)motif.sprite=Resources.Load<Sprite>("SGCreatures/Effects/"+ThemedEnemyCatalog.Ids[(int)kind]);
            Draw();
        }
        static Vector2 Closest(Vector2 p,Vector2 a,Vector2 b){Vector2 delta=b-a;return a+delta*Mathf.Clamp01(Vector2.Dot(p-a,delta)/Mathf.Max(.0001f,delta.sqrMagnitude));}
        void Update()
        {
            if(Time.deltaTime<=0||RunCheckpointSession.Restoring)return;
            if(owner==null||!owner.gameObject.activeInHierarchy||owner.StatRuntime==null||owner.StatRuntime.GetValue("HP")<=0){Release();return;}
            if(IsWarning&&owner.StatRuntime.GetValue("Speed")<=0)return;
            float previousAge=age;age+=Time.deltaTime;
            if(age>warning+duration){Release();return;}
            float activeDelta=Mathf.Max(0,age-warning)-Mathf.Max(0,previousAge-warning);
            if(activeDelta>0&&target!=null)
            {
                Vector2 old=from;
                var hurt=target.GetComponent<Collider2D>();
                if(shape==AttackShape.Homing&&hurt!=null)
                    velocity=Vector2.Lerp(velocity,((Vector2)hurt.bounds.center-from).normalized*2.2f,Mathf.Clamp01(activeDelta*2));
                if(shape==AttackShape.Bolt||shape==AttackShape.Homing)from+=velocity*activeDelta;
                Vector2 feet=target.transform.position;
                if(shape==AttackShape.Mud)
                {
                    if(Vector2.Distance(feet,from)<=radius)target.GetComponentInParent<CreatureSlowReceiver>()?.Apply(.18f);
                }
                else if(!hit)
                {
                    bool inside=false;
                    if(shape==AttackShape.Line)inside=Vector2.Distance(feet,Closest(feet,from,to))<=radius;
                    else if(shape==AttackShape.Cleave)inside=Vector2.Distance(feet,from)<=radius&&Vector2.Angle(feet-from,to-from)<=70;
                    else if(shape==AttackShape.Landing)inside=Vector2.Distance(feet,from)<=radius;
                    else if(hurt!=null)
                    {
                        int samples=Mathf.Clamp(Mathf.CeilToInt(Vector2.Distance(old,from)/Mathf.Max(.05f,radius*.5f)),1,24);
                        for(int i=0;i<=samples&&!inside;i++)
                        {Vector2 point=Vector2.Lerp(old,from,(float)i/samples);inside=Vector2.Distance(hurt.ClosestPoint(point),point)<=radius;}
                    }
                    if(inside){hit=true;target.OnHit(damage);if(shape!=AttackShape.Line&&shape!=AttackShape.Cleave){Release();return;}}
                }
            }
            transform.position=from;Draw();
        }
        void Draw()
        {
            if(line==null||motif==null)return;
            Color color=ThemedEnemyCatalog.ColorFor(kind);bool active=age>=warning;
            float fade=Mathf.Clamp01((warning+duration-age)/.25f);
            line.enabled=true;line.useWorldSpace=true;line.sortingOrder=shape==AttackShape.Bolt||shape==AttackShape.Homing?90:3;
            color.a=active?.62f*fade:.25f;line.startColor=line.endColor=color;
            if(shape==AttackShape.Cleave)
            {
                line.loop=true;line.positionCount=32;line.widthMultiplier=active?.15f:.08f;
                float facing=Mathf.Atan2((to-from).y,(to-from).x);
                points[0]=points[31]=from;
                for(int i=1;i<31;i++){float a=facing+Mathf.Lerp(-70,70,(i-1)/29f)*Mathf.Deg2Rad;points[i]=(Vector3)from+new Vector3(Mathf.Cos(a),Mathf.Sin(a))*radius;}
                line.SetPositions(points);
            }
            else if(shape==AttackShape.Line)
            {
                line.loop=false;line.positionCount=2;line.SetPosition(0,from);line.SetPosition(1,to);
                line.widthMultiplier=radius*2;
            }
            else
            {
                line.loop=true;line.positionCount=32;line.widthMultiplier=shape==AttackShape.Mud?.12f:.055f;
                for(int i=0;i<32;i++){float a=i*Mathf.PI*2/32;points[i]=(Vector3)from+new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*radius;}
                line.SetPositions(points);
            }
            motif.enabled=active&&motif.sprite!=null;motif.sortingOrder=line.sortingOrder+1;
            color.a=active?.72f*fade:0;motif.color=color;
            bool directed=shape==AttackShape.Line||shape==AttackShape.Cleave;
            float angle=Mathf.Atan2(directed?(to-from).y:velocity.y,directed?(to-from).x:velocity.x)*Mathf.Rad2Deg;
            // Texture artwork stays whole; only the native transform stretches the motif.
            if(motif.sprite!=null)
            {
                var size=motif.sprite.bounds.size;
                motif.transform.localPosition=shape==AttackShape.Line?(Vector3)(to-from):shape==AttackShape.Cleave?(Vector3)((to-from).normalized*radius*.55f):Vector3.zero;
                motif.transform.localRotation=Quaternion.Euler(0,0,shape==AttackShape.Mud?age*15:angle);
                float width=shape==AttackShape.Cleave?radius*1.2f:shape==AttackShape.Line?.85f:shape==AttackShape.Mud?radius*1.8f:.7f;
                float height=shape==AttackShape.Cleave?radius*1.2f:shape==AttackShape.Line?.85f:shape==AttackShape.Mud?radius*1.4f:.7f;
                // Renderer size uses Sliced only for UI; combat motifs preserve their source aspect.
                float scale=shape==AttackShape.Line?Mathf.Min(width/Mathf.Max(.1f,size.x),height/Mathf.Max(.1f,size.y)):Mathf.Min(width,height)/Mathf.Max(size.x,size.y);
                motif.transform.localScale=Vector3.one*Mathf.Max(.02f,scale);
            }
        }
    }
}
