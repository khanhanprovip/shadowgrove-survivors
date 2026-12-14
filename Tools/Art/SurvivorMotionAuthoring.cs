using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using RGame.RoguelikeKit;

public static class SurvivorMotionAuthoring
{
    const string Root="Assets/Resources/SGMotion";
    const string Clips="Assets/RGame/RoguelikeKit/Art/Animations/Shadowgrove/";
    static Texture2D Read(string path){var t=new Texture2D(2,2,TextureFormat.RGBA32,false);t.LoadImage(File.ReadAllBytes(path));return t;}
    // Remove isolated generated specks; retain opaque body, weapon and connected spell clusters.
    static Color32[] Cell(Texture2D sheet,int col,int row,int size)
    {
        int x0=col*sheet.width/4,x1=(col+1)*sheet.width/4,y0=sheet.height-(row+1)*sheet.height/4,y1=sheet.height-row*sheet.height/4;
        var raw=sheet.GetPixels(x0,y0,x1-x0,y1-y0);var p=new Color32[size*size];
        for(int y=0;y<y1-y0;y++)for(int x=0;x<x1-x0;x++)p[y*size+x]=(Color32)raw[y*(x1-x0)+x];
        var seen=new bool[p.Length];var queue=new Queue<int>();var cluster=new List<int>();
        for(int i=0;i<p.Length;i++)
        {
            if(seen[i]||p[i].a<24)continue;seen[i]=true;queue.Enqueue(i);cluster.Clear();
            while(queue.Count>0)
            {
                int k=queue.Dequeue();cluster.Add(k);int x=k%size,y=k/size;
                for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++)
                {
                    int xx=x+dx,yy=y+dy;if(xx<0||xx>=size||yy<0||yy>=size)continue;
                    int n=yy*size+xx;if(!seen[n]&&p[n].a>=24){seen[n]=true;queue.Enqueue(n);}
                }
            }
            if(cluster.Count<48)foreach(int k in cluster)p[k]=new Color32();
        }
        for(int i=0;i<p.Length;i++)if(p[i].a<24)p[i]=new Color32();return p;
    }
    static RectInt Bounds(Color32[] p,int width)
    {
        int x0=width,y0=p.Length/width,x1=-1,y1=-1;
        for(int i=0;i<p.Length;i++)if(p[i].a>=64){int x=i%width,y=i/width;x0=Math.Min(x0,x);x1=Math.Max(x1,x);y0=Math.Min(y0,y);y1=Math.Max(y1,y);}
        if(x1<0)throw new Exception("Empty motion frame");return new RectInt(x0,y0,x1-x0+1,y1-y0+1);
    }
    static Sprite Save(Color32[] src,int size,float scale,int shiftY,string group,int frame)
    {
        const int canvas=192;var result=new Color32[canvas*canvas];
        for(int y=0;y<canvas;y++)for(int x=0;x<canvas;x++)
        {
            int sx=Mathf.FloorToInt((x-canvas*.5f)/scale+size*.5f),sy=Mathf.FloorToInt((y-shiftY)/scale);
            if(sx>=0&&sx<size&&sy>=0&&sy<size)result[y*canvas+x]=src[sy*size+sx];
        }
        var b=Bounds(result,canvas);if(b.xMin<2||b.yMin<2||b.xMax>canvas-2||b.yMax>canvas-2)throw new Exception("Motion frame touches crop edge: "+group+frame+" "+b);
        var texture=new Texture2D(canvas,canvas,TextureFormat.RGBA32,false);texture.SetPixels32(result);texture.Apply();
        string path=Root+"/"+group+"/"+group+"_"+frame.ToString("00")+".png";Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllBytes(path,texture.EncodeToPNG());
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
        importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.isReadable=true;
        importer.textureCompression=TextureImporterCompression.Uncompressed;importer.spritePixelsPerUnit=60;
        var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteAlignment=(int)SpriteAlignment.Custom;
        settings.spritePivot=new Vector2(.5f,54.4f/192);settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);importer.SaveAndReimport();
        UnityEngine.Object.DestroyImmediate(texture);return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    static AnimationClip Clip(string name,Sprite[] sprites,float duration,bool loop)
    {
        string path=Clips+name+".anim";var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if(clip==null){clip=new AnimationClip();AssetDatabase.CreateAsset(clip,path);}
        else if(name.StartsWith("Lyra_")&&!name.EndsWith("Dash"))
        {
            Directory.CreateDirectory("Tools/Art/Sources/MotionOriginal");string backup="Tools/Art/Sources/MotionOriginal/"+name+".anim";
            if(!File.Exists(backup))File.Copy(path,backup);
        }
        var curve=new ObjectReferenceKeyframe[5];for(int i=0;i<5;i++)curve[i]=new ObjectReferenceKeyframe{time=i*duration/4,value=sprites[i==4?(loop?0:3):i]};
        AnimationUtility.SetObjectReferenceCurve(clip,new EditorCurveBinding{path="",type=typeof(SpriteRenderer),propertyName="m_Sprite"},curve);
        clip.frameRate=60;var options=AnimationUtility.GetAnimationClipSettings(clip);options.loopTime=loop;AnimationUtility.SetAnimationClipSettings(clip,options);EditorUtility.SetDirty(clip);return clip;
    }
    public static string Run()
    {
        var sheet=Read("Tools/Art/Sources/SurvivorMotion.png");if(sheet.width!=sheet.height||sheet.width<256)throw new Exception("Expected 4x4 atlas");
        int size=(sheet.width+3)/4;string[] groups={"KaelDash","RowanDash","LyraHover","LyraDash"},heroes={"Kael","Rowan","Lyra","Lyra"};
        var frames=new Dictionary<string,Sprite[]>();var report=new List<string>();
        for(int row=0;row<4;row++)
        {
            var pixels=Enumerable.Range(0,4).Select(col=>Cell(sheet,col,row,size)).ToArray();var bounds=pixels.Select(p=>Bounds(p,size)).ToArray();
            var reference=Read("Assets/Resources/SGJade/Heroes/"+heroes[row]+"/"+heroes[row]+"_00.png");
            int referenceHeight=Bounds(reference.GetPixels32(),reference.width).height;
            float scale=Mathf.Min(referenceHeight/(float)bounds.Max(b=>b.height),176f/bounds.Max(b=>b.width));
            var sprites=new Sprite[4];
            for(int col=0;col<4;col++)
            {
                int foot=row==0?16+Mathf.RoundToInt((bounds[col].yMin-bounds[0].yMin)*scale):row>=2?36:16;
                int shift=foot-Mathf.RoundToInt(bounds[col].yMin*scale);
                sprites[col]=Save(pixels[col],size,scale,shift,groups[row],col);
                report.Add(groups[row]+col+" foot="+foot+" scale="+scale+" source="+bounds[col]);
            }
            frames[groups[row]]=sprites;UnityEngine.Object.DestroyImmediate(reference);
        }
        foreach(string hero in new[]{"Rowan","Lyra","Kael"})
        {
            var kind=hero=="Rowan"?StarterWeaponKind.ThornSlash:hero=="Lyra"?StarterWeaponKind.DarkOrb:StarterWeaponKind.Arrow;
            var clip=Clip(hero+"_Dash",frames[hero+"Dash"],SurvivorDash.DurationFor(kind),false);
            var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(Clips+hero+"_Controller.controller");
            var machine=controller.layers[0].stateMachine;var state=machine.states.Select(s=>s.state).FirstOrDefault(s=>s.name=="Dash")??machine.AddState("Dash");
            state.motion=clip;state.writeDefaultValues=false;EditorUtility.SetDirty(controller);
            string overridePath="Assets/RGame/RoguelikeKit/Art/Animations/Jade/"+hero+"_Jade.overrideController";
            var overrides=AssetDatabase.LoadAssetAtPath<AnimatorOverrideController>(overridePath);
            if(overrides!=null)
            {
                var previous=new List<KeyValuePair<AnimationClip,AnimationClip>>();overrides.GetOverrides(previous);
                var rebuilt=new AnimatorOverrideController(controller){name=overrides.name};
                var mappings=new List<KeyValuePair<AnimationClip,AnimationClip>>();rebuilt.GetOverrides(mappings);
                for(int i=0;i<mappings.Count;i++)
                {
                    var key=mappings[i].Key;var old=previous.FirstOrDefault(pair=>pair.Key==key);
                    mappings[i]=new KeyValuePair<AnimationClip,AnimationClip>(key,hero=="Lyra"||key.name.EndsWith("_Dash")?null:old.Value);
                }
                rebuilt.ApplyOverrides(mappings);EditorUtility.CopySerialized(rebuilt,overrides);
                UnityEngine.Object.DestroyImmediate(rebuilt);EditorUtility.SetDirty(overrides);
            }
        }
        Clip("Lyra_Idle",frames["LyraHover"],.8f,true);Clip("Lyra_Run",frames["LyraHover"],.65f,true);Clip("Lyra_Attack",frames["LyraDash"],.35f,false);
        string prefab="Assets/RGame/RoguelikeKit/Prefabs/Player/Shadowgrove/Lyra.prefab";var go=PrefabUtility.LoadPrefabContents(prefab);
        try{go.GetComponent<SpriteRenderer>().sprite=frames["LyraHover"][0];PrefabUtility.SaveAsPrefabAsset(go,prefab);}finally{PrefabUtility.UnloadPrefabContents(go);}
        AssetDatabase.SaveAssets();Directory.CreateDirectory("F:/Do_An_KT/_assistant_work/Recommended_Motion_2026-12-14");File.WriteAllLines("F:/Do_An_KT/_assistant_work/Recommended_Motion_2026-12-14/motion-authoring.txt",report);
        UnityEngine.Object.DestroyImmediate(sheet);return "16 motion sprites, three dash clips/controllers, Lyra hover/glide clips and initial prefab authored.";
    }
}
