using System.Collections.Generic;
using UnityEngine;
namespace RGame.RoguelikeKit
{
    // Windup geometry previews the same footprint used by the live attack.
    public sealed class BossHazard : MonoBehaviour
    {
        public const float DamageMultiplier = 1.3f;
        public const float OrbitRadius = 4.2f;
        public enum Shape { Disc, Line, Ring, Bolt, Orbit }
        static readonly List<BossHazard> Pool = new();
        LineRenderer line;
        BossSkillVfx skillVfx;
        Shape shape;
        int skillIndex = -1;
        Vector2 from, to, velocity;
        float radius, age, warning, duration, orbitAngle;
        Color tint;
        PlayerHit target;
        Transform owner;
        bool hit;
        Mesh warningMesh;
        MeshRenderer warningRenderer;
        MaterialPropertyBlock warningProperties;
        public bool WarningVisible=>warningRenderer!=null&&warningRenderer.enabled&&gameObject.activeInHierarchy;
        public bool IsTelegraph => age < warning;
        public static int ActiveCount { get { Pool.RemoveAll(x => x == null); return Pool.FindAll(x => x.gameObject.activeSelf).Count; } }
        public static void ClearAll() { foreach (var item in Pool) if (item != null) item.gameObject.SetActive(false); }
        internal void RestoreVisual()
        {
            var brain=owner!=null?owner.GetComponent<BossBrain>():null;
            int kind=brain!=null?brain.Kind:0;var boss=owner!=null?owner.GetComponent<EndlessBossEnemy>():null;
            skillVfx.Init(kind,shape,from,to,radius,tint,boss!=null?BossCastingVfx.CanonicalBounds(boss).size.y:0,skillIndex);BuildWarning();Draw();
        }
        public static BossHazard Create(Transform owner, PlayerHit target, Shape shape, Vector2 from, Vector2 to,
            float radius, float warning, float duration, Color tint, Vector2 velocity = default)
        {
            Pool.RemoveAll(x => x == null);
            var h = Pool.Find(x => !x.gameObject.activeSelf);
            if (h == null)
            {
                if (Pool.Count >= 96) return null;
                var go = new GameObject("Boss skill effect");
                h = go.AddComponent<BossHazard>(); h.line = go.AddComponent<LineRenderer>();
                h.line.sharedMaterial = BossVfxShared.LineMaterial; h.line.useWorldSpace = true; h.line.sortingOrder = 20000;
                Pool.Add(h);
            }
            h.owner = owner; h.target = target; h.shape = shape; h.from = from; h.to = to;
            h.radius = radius; h.warning = Mathf.Max(.8f, warning); h.duration = duration;
            h.velocity = velocity; h.age = 0; h.hit = false; h.tint = tint; h.orbitAngle = Mathf.Atan2(to.y,to.x);
            if(h.skillVfx==null)h.skillVfx=h.gameObject.AddComponent<BossSkillVfx>();
            var brain=owner!=null?owner.GetComponent<BossBrain>():null;
            int kind=brain!=null?brain.Kind:0;
            h.skillIndex=brain!=null?brain.CurrentSkill:-1;
            var boss=owner!=null?owner.GetComponent<EndlessBossEnemy>():null;
            float bodyHeight=boss!=null?BossCastingVfx.CanonicalBounds(boss).size.y:0;
            h.skillVfx.Init(kind,shape,from,to,radius,tint,bodyHeight,h.skillIndex);
            h.BuildWarning();h.gameObject.SetActive(true); h.Draw(); return h;
        }
        static float SegmentDistance(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 d = b-a; return Vector2.Distance(p, a+d*Mathf.Clamp01(Vector2.Dot(p-a,d)/Mathf.Max(.0001f,d.sqrMagnitude)));
        }
        void Update()
        {
            if (owner == null || !owner.gameObject.activeInHierarchy || target == null) { gameObject.SetActive(false); return; }
            if(owner.TryGetComponent<EndlessBossEnemy>(out var boss)&&boss.StatRuntime!=null&&boss.StatRuntime.GetValue("HP")<=0){gameObject.SetActive(false);return;}
            if (Time.deltaTime <= 0) return;
            float previous=age;
            age += Time.deltaTime;
            float activeDelta=Mathf.Max(0,Mathf.Min(age,warning+duration)-Mathf.Max(previous,warning));
            if (activeDelta>0)
            {
                Vector2 oldCenter=Center();float oldAngle=orbitAngle;
                if (shape == Shape.Bolt) from += velocity * activeDelta;
                if (shape == Shape.Orbit) orbitAngle += activeDelta * 1.4f;
                Vector2 p = target.transform.position;
                bool inside = shape == Shape.Line ? SegmentDistance(p,from,to) <= radius :
                    shape == Shape.Ring ? Mathf.Abs(Vector2.Distance(p,from)-radius) <= .525f :
                    shape == Shape.Bolt ? SegmentDistance(p,oldCenter,Center())<=radius :
                    Vector2.Distance(p, Center()) <= radius;
                if(shape==Shape.Orbit)
                {
                    int steps=Mathf.Clamp(Mathf.CeilToInt(activeDelta*1.4f*OrbitRadius/Mathf.Max(.05f,radius*.4f)),1,64);
                    for(int i=0;i<=steps&&!inside;i++)
                    {float a=Mathf.Lerp(oldAngle,orbitAngle,(float)i/steps);inside=Vector2.Distance(p,from+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*OrbitRadius)<=radius;}
                }
                if (inside && !hit) { hit = true; target.OnHit(owner!=null&&owner.TryGetComponent<BossBrain>(out var brain)?brain.EffectiveAttack:Mathf.RoundToInt(8*DamageMultiplier)); }
            }
            if (age > warning + duration) { gameObject.SetActive(false); return; }
            Draw();
        }
        Vector2 Center() => shape == Shape.Orbit ? from + new Vector2(Mathf.Cos(orbitAngle),Mathf.Sin(orbitAngle))*OrbitRadius : from;
        void Draw()
        {
            bool active = age >= warning;
            if(warningRenderer!=null)
            {
                warningRenderer.enabled=!active;
                if(!active)
                {
                    var preview=Color.Lerp(new Color(1f,.30f,.18f),tint,.30f);
                    preview.a=.14f+.05f*Mathf.Sin(Mathf.Clamp01(age/warning)*Mathf.PI);
                    warningProperties.SetColor("_Color",preview);warningRenderer.SetPropertyBlock(warningProperties);
                }
            }
            line.enabled=active;
            if(!active){if(skillVfx!=null)skillVfx.Hide();return;}
            if(skillVfx!=null)skillVfx.Tick(age-warning,duration,Center(),from,to);
            var c = tint;
            c.a *= .72f*Mathf.Clamp01((warning+duration-age)/.25f);
            line.startColor = line.endColor = c;
            line.widthMultiplier = shape==Shape.Ring?1.05f:.16f;
            if (shape == Shape.Line)
            {
                // Outline capsule, preserving a safe corridor outside its visible border.
                line.loop = true; line.positionCount = 34; float a = Mathf.Atan2((to-from).y,(to-from).x);
                for (int i=0;i<34;i++) { bool end=i<17; float angle=a+(end?-Mathf.PI/2:Mathf.PI/2)+(i%17)*Mathf.PI/16;
                    Vector2 p=(end?to:from)+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*radius; line.SetPosition(i,new Vector3(p.x,p.y,0)); }
            }
            else
            {
                line.loop = true; line.positionCount = 48; Vector2 center=Center();
                for(int i=0;i<48;i++) { float a=i*Mathf.PI*2/48; var p=center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius; line.SetPosition(i,new Vector3(p.x,p.y,0)); }
            }
        }
        void BuildWarning()
        {
            if(warningRenderer==null)
            {
                warningRenderer=gameObject.GetComponent<MeshRenderer>()??gameObject.AddComponent<MeshRenderer>();
                warningRenderer.sharedMaterial=BossVfxShared.LineMaterial;warningRenderer.sortingOrder=19960;
                var filter=gameObject.GetComponent<MeshFilter>()??gameObject.AddComponent<MeshFilter>();
                warningMesh=new Mesh{name="Boss windup footprint"};filter.sharedMesh=warningMesh;
                warningProperties=new MaterialPropertyBlock();
            }
            var vertices=new List<Vector3>();var triangles=new List<int>();
            void Polygon(List<Vector2> outline)
            {
                int first=vertices.Count;Vector2 center=Vector2.zero;foreach(var p in outline)center+=p;center/=outline.Count;
                vertices.Add(transform.InverseTransformPoint(center));foreach(var p in outline)vertices.Add(transform.InverseTransformPoint(p));
                for(int i=0;i<outline.Count;i++){triangles.Add(first);triangles.Add(first+1+i);triangles.Add(first+1+(i+1)%outline.Count);}
            }
            void Disc(Vector2 center,float r)
            {
                var points=new List<Vector2>();for(int i=0;i<48;i++){float a=i*Mathf.PI*2/48;points.Add(center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*r);}Polygon(points);
            }
            void Capsule(Vector2 a,Vector2 b,float r)
            {
                var points=new List<Vector2>();float direction=Mathf.Atan2((b-a).y,(b-a).x);
                for(int i=0;i<34;i++){bool end=i<17;float angle=direction+(end?-Mathf.PI/2:Mathf.PI/2)+(i%17)*Mathf.PI/16;points.Add((end?b:a)+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*r);}Polygon(points);
            }
            void Arc(Vector2 center,float ringRadius,float thickness,float start,float sweep)
            {
                int first=vertices.Count;const int steps=64;
                for(int i=0;i<=steps;i++)
                {
                    float a=start+sweep*i/steps;var direction=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                    vertices.Add(transform.InverseTransformPoint(center+direction*Mathf.Max(0,ringRadius-thickness)));
                    vertices.Add(transform.InverseTransformPoint(center+direction*(ringRadius+thickness)));
                    if(i==0)continue;int p=first+(i-1)*2;
                    triangles.Add(p);triangles.Add(p+1);triangles.Add(p+3);triangles.Add(p);triangles.Add(p+3);triangles.Add(p+2);
                }
            }
            if(shape==Shape.Line)Capsule(from,to,radius);
            else if(shape==Shape.Bolt)Capsule(from,from+velocity*duration,radius);
            else if(shape==Shape.Ring)Arc(from,radius,.525f,0,Mathf.PI*2);
            else if(shape==Shape.Orbit)
            {
                float sweep=Mathf.Min(Mathf.PI*2,duration*1.4f);Arc(from,OrbitRadius,radius,orbitAngle,sweep);
                Disc(Center(),radius);Disc(from+new Vector2(Mathf.Cos(orbitAngle+sweep),Mathf.Sin(orbitAngle+sweep))*OrbitRadius,radius);
            }
            else Disc(from,radius);
            warningMesh.Clear();warningMesh.SetVertices(vertices);warningMesh.SetTriangles(triangles,0);
            var colors=new Color[vertices.Count];System.Array.Fill(colors,Color.white);warningMesh.colors=colors;warningMesh.RecalculateBounds();
        }
        void OnDisable(){if(line!=null)line.enabled=false;if(warningRenderer!=null)warningRenderer.enabled=false;if(skillVfx!=null)skillVfx.Hide();}
        void OnDestroy(){Pool.Remove(this);if(warningMesh!=null)Destroy(warningMesh);}
    }
}
