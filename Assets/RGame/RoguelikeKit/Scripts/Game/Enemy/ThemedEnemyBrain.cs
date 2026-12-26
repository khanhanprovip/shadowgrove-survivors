using System.Collections.Generic;
using UnityEngine;

namespace RGame.RoguelikeKit
{
    // Keeps the original BaseEnemy component identity: old summoned-actor checkpoints
    // still bind their component references, stats, callbacks and pool keys correctly.
    [DefaultExecutionOrder(500)]
    public sealed class ThemedEnemyBrain : MonoBehaviour
    {
        public ThemedEnemyKind Kind;
        BaseEnemy actor;
        Animator animator;
        float cooldown,phaseAge,moveAge;
        int phase; // 0 approach, 1 windup, 2 attack, 3 recovery
        Vector2 lockedTarget,lockedDirection=Vector2.right,leapVelocity;
        int castCount;
        bool initialized;
        bool mudEmitted;
        bool attackHit;
        static readonly List<ThemedEnemyBrain> Living=new();
        static int countedFrame=-1,castingCount;
        public int Phase=>phase;
        public int CastCount=>castCount;
        public Vector2 LockedTarget=>lockedTarget;
        public Vector2 FacingDirection=>lockedDirection;
        public bool ShieldOpen=>Kind!=ThemedEnemyKind.ShieldBeetle||phase==1||phase==2;
        public Vector2 PlayerPosition=>actor!=null&&actor.ContextGlobal!=null&&actor.ContextGlobal.GlobalPlayer!=null?(Vector2)actor.ContextGlobal.GlobalPlayer.transform.position:transform.position;
        void Awake(){actor=GetComponent<BaseEnemy>();animator=GetComponent<Animator>();if(animator!=null)animator.speed=0;}
        void OnEnable(){if(!Living.Contains(this))Living.Add(this);phase=0;phaseAge=moveAge=0;cooldown=1.5f+(Mathf.Abs(GetInstanceID())%17)*.09f;castCount=0;initialized=false;}
        void OnDisable(){Living.Remove(this);ThemedEnemyHazard.ClearOwner(actor);ClearCohort();}
        static bool SlotAvailable()
        {
            if(countedFrame!=Time.frameCount){countedFrame=Time.frameCount;castingCount=0;foreach(var e in Living)if(e!=null&&e.gameObject.activeInHierarchy&&(e.phase==1||e.phase==2))castingCount++;}
            return castingCount<8&&ThemedEnemyHazard.ActiveCount<56;
        }
        public float DamageReceived(int damage,Vector2 from)
        {
            if(ShieldOpen||actor==null||damage<=0)return damage;
            Vector2 front=lockedDirection.sqrMagnitude>.1f?lockedDirection:Vector2.right;
            return Vector2.Dot((from-(Vector2)actor.AimPoint).normalized,front)>.35f?Mathf.Max(1,damage*.3f):damage;
        }
        void Update()
        {
            if(actor==null||actor.StatRuntime==null)return;
            // Disable only the old movement loop after BaseEnemy.Start initialized stats.
            actor.enabled=false;initialized=true;
            if(actor.MyWeapon!=null&&(Kind==ThemedEnemyKind.MireToad||Kind==ThemedEnemyKind.FrostWolf||(int)Kind>=9))actor.MyWeapon.enabled=false;
            if(actor.StatRuntime.GetValue("HP")<=0){ThemedEnemyHazard.ClearOwner(actor);ClearCohort();return;}
            if(actor.StatRuntime.GetValue("Speed")<=0){actor.MyRigidbody2D.linearVelocity=Vector2.zero;return;}
            if(Time.deltaTime<=0||RunCheckpointSession.Restoring||actor.ContextGlobal.GlobalPlayer==null)return;
            moveAge+=Time.deltaTime;cooldown-=Time.deltaTime;phaseAge+=Time.deltaTime;
            if(phase==0)
            {
                var delta=PlayerPosition-(Vector2)transform.position;
                if(delta.sqrMagnitude>.01f)lockedDirection=delta.normalized;
                if(cooldown<=0&&delta.magnitude<=Range()&&SlotAvailable()&&!(Kind==ThemedEnemyKind.LanternWraith&&ThemedEnemyHazard.HasHoming(actor)))
                {
                    lockedTarget=PlayerPosition;phase=1;phaseAge=0;castingCount++;
                    if(Kind==ThemedEnemyKind.MireToad)
                    {
                        Vector2 start=transform.position,jumpDelta=Vector2.ClampMagnitude(lockedTarget-start,5),safe=start;
                        int steps=Mathf.Max(1,Mathf.CeilToInt(jumpDelta.magnitude/.15f));
                        for(int i=1;i<=steps;i++){Vector2 point=start+jumpDelta*(i/(float)steps);if(!DATN.World.StageLayout.IsOpen(point,.55f))break;safe=point;}
                        lockedTarget=safe;Emit(ThemedEnemyHazard.AttackShape.Landing,safe,safe,1.1f,Windup()+AttackSeconds()+.08f,.2f);
                    }
                    else if(IsLineCaster())Emit(Kind==ThemedEnemyKind.CrimsonServant?ThemedEnemyHazard.AttackShape.Cleave:ThemedEnemyHazard.AttackShape.Line,transform.position,(Vector2)transform.position+lockedDirection*LineLength(),Kind==ThemedEnemyKind.CrimsonServant?2.8f:.35f,Windup()+.14f,.45f);
                }
            }
            else if(phase==1&&phaseAge>=Windup())
            {phase=2;phaseAge=0;castCount++;Attack();}
            else if(phase==2&&phaseAge>=AttackSeconds())
            {
                if(Kind==ThemedEnemyKind.MireToad&&!mudEmitted)
                {
                    mudEmitted=true;actor.MyRigidbody2D.position=lockedTarget;transform.position=new Vector3(lockedTarget.x,lockedTarget.y,transform.position.z);
                    Emit(ThemedEnemyHazard.AttackShape.Mud,lockedTarget,lockedTarget,1.25f,0,3.5f);
                }
                phase=3;phaseAge=0;leapVelocity=Vector2.zero;
            }
            else if(phase==3&&phaseAge>=Recovery())
            {phase=0;phaseAge=0;cooldown=Cooldown();}
            UpdatePose();
        }
        float Range()=>Kind switch {ThemedEnemyKind.MireToad or ThemedEnemyKind.AshMiner or ThemedEnemyKind.FrostWolf=>5.5f,ThemedEnemyKind.StarDevourer=>10f,ThemedEnemyKind.ThornServant=>3.5f,ThemedEnemyKind.CrimsonServant=>2.8f,ThemedEnemyKind.ShieldBeetle=>4.5f,ThemedEnemyKind.BloodAcolyte=>6.5f,_=>7.5f};
        float Windup()=>Kind==ThemedEnemyKind.BloodAcolyte?1f:.8f;
        float AttackSeconds()=>Kind==ThemedEnemyKind.MireToad?.48f:Kind==ThemedEnemyKind.FrostWolf?.5f:.28f;
        float Recovery()=>Kind==ThemedEnemyKind.FrostWolf?1.1f:Kind==ThemedEnemyKind.AshMiner?.9f:.65f;
        float Cooldown()=>Kind switch{ThemedEnemyKind.StarDevourer=>8f,ThemedEnemyKind.MireToad=>5f,ThemedEnemyKind.MirrorBearer=>5.5f,ThemedEnemyKind.OracleServant=>6f,_=>4.5f};
        void FixedUpdate()
        {
            if(!initialized||actor==null||actor.StatRuntime==null||actor.StatRuntime.GetValue("HP")<=0||actor.ContextGlobal.GlobalPlayer==null||Time.deltaTime<=0)return;
            if(actor.StatRuntime.GetValue("Speed")<=0){actor.MyRigidbody2D.linearVelocity=Vector2.zero;return;}
            Vector2 velocity=Vector2.zero;
            if(phase==0)
            {
                Vector2 direction=DATN.World.StageLayout.Chase(transform.position,PlayerPosition);
                float speed=actor.StatRuntime.GetValue("Speed")*actor.ContextGlobal.MoveSpeedBalanceFactor;
                if(Kind==ThemedEnemyKind.FrostWolf&&Vector2.Distance(transform.position,PlayerPosition)<8&&cooldown>0)
                    direction=(direction*(Vector2.Distance(transform.position,PlayerPosition)<3.5f?-.4f:.45f)+new Vector2(-direction.y,direction.x)*.75f).normalized;
                if(Kind==ThemedEnemyKind.FrostWolf||Vector2.Distance(transform.position,PlayerPosition)>PreferredDistance())velocity=direction*speed;
            }
            else if(phase==2)velocity=leapVelocity;
            actor.MyRigidbody2D.linearVelocity=DATN.World.StageLayout.Constrain(actor.MyRigidbody2D.position,velocity,.55f);
            if(velocity.sqrMagnitude>.01f&&phase==0)lockedDirection=velocity.normalized;
            if(Mathf.Abs(lockedDirection.x)>.05f)actor.MySpriteRenderer.flipX=lockedDirection.x*Mathf.Sign(transform.lossyScale.x)<0;
            if(Kind==ThemedEnemyKind.FrostWolf&&phase==2&&!attackHit)
            {
                var target=actor.ContextGlobal.GlobalPlayer.GetComponentInChildren<PlayerHit>();
                var a=actor.MyHit.GetComponent<Collider2D>();var b=target.GetComponent<Collider2D>();
                if(a.bounds.Intersects(b.bounds)){attackHit=true;target.OnHit(actor.StatRuntime.GetValue("Attack"));}
            }
        }
        void UpdatePose()
        {
            if(animator==null)return;
            string state=phase==1?"Windup":phase==2?"Attack":phase==3?"Recovery":actor.MyRigidbody2D.linearVelocity.sqrMagnitude>.01f?"Run":"Idle";
            float normalized=phase==1?phaseAge/Windup():phase==2?phaseAge/AttackSeconds():phase==3?phaseAge/Recovery():moveAge;
            animator.Play(state,0,phase==0?normalized:Mathf.Clamp01(normalized));animator.Update(0);
        }
        internal void RestoreVisual(){if(actor!=null&&actor.StatRuntime!=null)UpdatePose();}
        void Attack()
        {
            attackHit=false;
            Vector2 origin=transform.position;float distance=Vector2.Distance(origin,lockedTarget);
            if(Kind==ThemedEnemyKind.StarDevourer){GatherCohort();return;}
            if(Kind==ThemedEnemyKind.MireToad){mudEmitted=false;leapVelocity=(Vector2)DATN.World.StageLayout.ResolvePosition(lockedTarget,.55f)-origin;leapVelocity=Vector2.ClampMagnitude(leapVelocity,5)/AttackSeconds();return;}
            if(Kind==ThemedEnemyKind.FrostWolf){leapVelocity=lockedDirection*8;return;}
            if(Kind==ThemedEnemyKind.MirrorBearer)
            {
                for(int n=-1;n<=1;n++){Vector2 direction=Quaternion.Euler(0,0,n*22)*lockedDirection;Emit(ThemedEnemyHazard.AttackShape.Bolt,origin,origin+direction*9,.18f,0,2.6f,direction*4.5f);}return;
            }
            if(Kind==ThemedEnemyKind.LanternWraith){Emit(ThemedEnemyHazard.AttackShape.Homing,origin,lockedTarget,.22f,0,6,lockedDirection*2.2f);return;}
            if(IsLineCaster())return;
            Emit(ThemedEnemyHazard.AttackShape.Bolt,origin,origin+lockedDirection*9,.18f,0,2.3f,lockedDirection*(Kind==ThemedEnemyKind.OracleServant?4f:5f));
        }
        bool IsLineCaster()=>Kind==ThemedEnemyKind.AshMiner||Kind==ThemedEnemyKind.ShieldBeetle||Kind==ThemedEnemyKind.BloodAcolyte||Kind==ThemedEnemyKind.ThornServant||Kind==ThemedEnemyKind.CrimsonServant;
        float PreferredDistance()=>Kind switch {ThemedEnemyKind.Seedling or ThemedEnemyKind.MirrorBearer=>4.5f,ThemedEnemyKind.MireToad=>3.2f,ThemedEnemyKind.LanternWraith=>5.2f,ThemedEnemyKind.BloodAcolyte=>5.5f,ThemedEnemyKind.StarDevourer=>1.8f,ThemedEnemyKind.OracleServant=>5f,_=>2.8f};
        float LineLength()=>Kind==ThemedEnemyKind.ThornServant?3.5f:Kind==ThemedEnemyKind.CrimsonServant?4f:Kind==ThemedEnemyKind.ShieldBeetle?4.5f:6.5f;
        void Emit(ThemedEnemyHazard.AttackShape shape,Vector2 a,Vector2 b,float radius,float warning,float duration,Vector2 velocity=default)
        {if(shape==ThemedEnemyHazard.AttackShape.Bolt||shape==ThemedEnemyHazard.AttackShape.Homing)a=actor.AimPoint;ThemedEnemyHazard.Spawn(actor,Kind,shape,a,b,radius,warning,duration,velocity);}
        void GatherCohort()
        {
            // A recast replaces the cohort; actors left outside recruitment range
            // must not retain old links and silently grow the formation past four.
            ClearCohort();
            int joined=0;
            foreach(var enemy in FindObjectsByType<BaseEnemy>(FindObjectsSortMode.InstanceID))
            {
                if(enemy==actor||enemy is EndlessBossEnemy||enemy.GetComponent<BossMinion>()!=null||enemy.GetComponent<ThemedEnemyBrain>()?.Kind==ThemedEnemyKind.StarDevourer||!enemy.gameObject.activeInHierarchy||enemy.StatRuntime==null||enemy.StatRuntime.GetValue("HP")<=0||Vector2.Distance(enemy.transform.position,transform.position)>6)continue;
                var follower=enemy.GetComponent<EnemyFormationFollower>();
                if(follower==null)continue;
                if(follower.Leader!=null&&follower.Leader!=actor)continue;
                float angle=joined*Mathf.PI*.5f;follower.Join(actor,new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*1.7f);
                if(++joined>=4)break;
            }
        }
        void ClearCohort(){if(Kind!=ThemedEnemyKind.StarDevourer)return;foreach(var f in FindObjectsByType<EnemyFormationFollower>(FindObjectsSortMode.None))f.Release(actor);}
    }
}
