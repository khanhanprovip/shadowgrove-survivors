using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RGame.RoguelikeKit;
using UnityEditor;
using UnityEngine;

public static class ActorHitboxAuthoring
{
    static IEnumerable<string> Paths()=>AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/RGame/RoguelikeKit/Prefabs","Assets/Resources"})
        .Select(AssetDatabase.GUIDToAssetPath).Where(p=>{var g=AssetDatabase.LoadAssetAtPath<GameObject>(p);return g.GetComponent<BaseEnemy>()!=null||g.GetComponentInChildren<PlayerHit>(true)!=null;});
    public static string Run()
    {
        int count=0;
        foreach(var path in Paths().Where(p=>!p.Contains("/Player/")||p.Contains("/Player/Shadowgrove/")))
        {
            var go=PrefabUtility.LoadPrefabContents(path);
            try
            {
                var hero=go.GetComponentInChildren<PlayerHit>(true)!=null;
                var boss=go.GetComponent<EndlessBossEnemy>()!=null;
                var body=go.GetComponentsInChildren<SpriteRenderer>(true).FirstOrDefault(r=>r.enabled&&r.sprite!=null&&!r.name.ToLowerInvariant().Contains("shadow"));
                if(body==null)continue;
                var bounds=OpaqueWorld(body);
                var center=go.transform.InverseTransformPoint(bounds.center);
                var size=go.transform.InverseTransformVector(bounds.size);
                // Symmetric fixed shapes follow the torso across mirrored animation poses;
                // capes, wings, blades and wisps do not enlarge the hurtbox to the full canvas.
                center.x=0;
                var hurtSize=new Vector2(size.x*(boss?.52f:hero?.60f:.76f),size.y*(boss?.78f:hero?.72f:.80f));
                var groundSize=new Vector2(Mathf.Min(size.x*.55f,boss?3.6f:1.1f),Mathf.Min(size.y*.25f,boss?1.4f:.65f));
                var groundCenter=new Vector3(0,center.y-size.y*.5f+groundSize.y*.5f,0);
                foreach(var c in go.GetComponentsInChildren<Collider2D>(true))
                {
                    bool hurt=c.isTrigger;
                    var point=go.transform.TransformPoint(hurt?center:groundCenter);
                    c.offset=c.transform.InverseTransformPoint(point);
                    var extent=c.transform.InverseTransformVector(go.transform.TransformVector(hurt?new Vector3(hurtSize.x,hurtSize.y):new Vector3(groundSize.x,groundSize.y)));
                    var shape=new Vector2(Mathf.Max(.15f,Mathf.Abs(extent.x)),Mathf.Max(.15f,Mathf.Abs(extent.y)));
                    if(c is BoxCollider2D box)box.size=shape;
                    else if(c is CapsuleCollider2D cap)cap.size=shape;
                    else if(c is CircleCollider2D circle)circle.radius=Mathf.Min(shape.x,shape.y)*.5f;
                }
                PrefabUtility.SaveAsPrefabAsset(go,path);count++;
            }
            finally{PrefabUtility.UnloadPrefabContents(go);}
        }
        AssetDatabase.SaveAssets();return "PASS: fitted "+count+" actor prefabs to opaque body bounds";
    }
    public static string Audit()
    {
        var lines=new List<string>();
        foreach(var path in Paths())
        {
            var go=PrefabUtility.LoadPrefabContents(path);
            try
            {
                lines.Add("ACTOR "+path+" scale="+go.transform.lossyScale);
                foreach(var r in go.GetComponentsInChildren<SpriteRenderer>(true).Where(r=>r.sprite!=null&&!r.name.ToLowerInvariant().Contains("shadow")))
                    lines.Add(" SPRITE "+r.name+" "+r.sprite.name+" bounds="+r.bounds+" opaque="+OpaqueWorld(r));
                foreach(var c in go.GetComponentsInChildren<Collider2D>(true))
                    lines.Add(" COLLIDER "+c.name+" "+c.GetType().Name+" trigger="+c.isTrigger+" local="+c.transform.localPosition+" offset="+c.offset+" shape="+(c is CapsuleCollider2D cap?cap.size.ToString():c is CircleCollider2D circle?circle.radius.ToString():c is BoxCollider2D box?box.size.ToString():"other")+" scale="+c.transform.lossyScale);
            }
            finally{PrefabUtility.UnloadPrefabContents(go);}
        }
        string file="F:/Do_An_KT/_assistant_work/Hitbox_Campaign_2026-12-23/hitbox-before.txt";
        File.WriteAllLines(file,lines);return string.Join("\n",lines);
    }
    static Bounds OpaqueWorld(SpriteRenderer r)
    {
        var s=r.sprite;var source=s.texture;var rt=RenderTexture.GetTemporary(source.width,source.height,0,RenderTextureFormat.ARGB32);
        var previous=RenderTexture.active;Graphics.Blit(source,rt);RenderTexture.active=rt;
        var t=new Texture2D(source.width,source.height,TextureFormat.RGBA32,false);t.ReadPixels(new Rect(0,0,source.width,source.height),0,0);t.Apply();
        RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);
        var pixels=t.GetPixels32();var rect=s.rect;int x0=(int)rect.xMax,y0=(int)rect.yMax,x1=-1,y1=-1;
        for(int y=(int)rect.y;y<rect.yMax;y++)for(int x=(int)rect.x;x<rect.xMax;x++)if(pixels[y*source.width+x].a>=64){x0=Math.Min(x0,x);x1=Math.Max(x1,x);y0=Math.Min(y0,y);y1=Math.Max(y1,y);}
        UnityEngine.Object.DestroyImmediate(t);
        var min=new Vector3((x0-rect.x-s.pivot.x)/s.pixelsPerUnit,(y0-rect.y-s.pivot.y)/s.pixelsPerUnit);
        var max=new Vector3((x1+1-rect.x-s.pivot.x)/s.pixelsPerUnit,(y1+1-rect.y-s.pivot.y)/s.pixelsPerUnit);
        var result=new Bounds();result.SetMinMax(r.transform.TransformPoint(min),r.transform.TransformPoint(max));return result;
    }
}
