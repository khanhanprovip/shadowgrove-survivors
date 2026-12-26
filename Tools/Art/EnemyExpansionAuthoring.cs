using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RGame.RoguelikeKit;
using RGame.CommonStat;
using RGame.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.U2D.Sprites;
using UnityEngine;

public static class EnemyExpansionAuthoring
{
    const string Root="Assets/Resources/SGCreatures";
    const string Template="Assets/RGame/RoguelikeKit/Prefabs/Enemy/NewMonster/Slime/Slime.prefab";
    static void Folder(string path){if(AssetDatabase.IsValidFolder(path))return;int n=path.LastIndexOf('/');Folder(path.Substring(0,n));AssetDatabase.CreateFolder(path.Substring(0,n),path.Substring(n+1));}
    static T Ensure<T>(GameObject go) where T:Component {var c=go.GetComponent<T>();if(c==null)c=go.AddComponent<T>();return c;}
    public static string Audit()
    {
        var go=AssetDatabase.LoadAssetAtPath<GameObject>(Template);
        return string.Join("\n",go.GetComponentsInChildren<Component>(true).Where(c=>c!=null).Select(c=>c.gameObject.name+" "+c.GetType().FullName));
    }
    public static string Validate()
    {
        int checkedFrames=0;
        foreach(string id in ThemedEnemyCatalog.Ids)
        {
            var sprites=AssetDatabase.LoadAllAssetsAtPath(Root+"/Sheets/"+id+".png").OfType<Sprite>().ToArray();
            if(sprites.Length!=12)throw new Exception("Wrong frame count: "+id);
            foreach(var s in sprites)
            {
                var r=s.rect;var b=Opaque(s.texture.GetPixels32(),s.texture.width,new RectInt((int)r.x,(int)r.y,(int)r.width,(int)r.height));
                if(b.xMin<=r.xMin||b.xMax>=r.xMax||b.yMin<=r.yMin||b.yMax>=r.yMax)throw new Exception("Sprite touches/crosses a slicing edge: "+s.name);
                checkedFrames++;
            }
        }
        for(int i=0;i<12;i++)
        {
            string path=i<9?Root+"/Prefabs/"+ThemedEnemyCatalog.Ids[i]+".prefab":"Assets/Resources/SGBossMinions/BossMinion_"+(i==9?1:i==10?3:4)+".prefab";
            foreach(var component in AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentsInChildren<MonoBehaviour>(true))
            {
                if(component==null)continue;var serialized=new SerializedObject(component);var property=serialized.GetIterator();
                while(property.NextVisible(true))
                    if(property.propertyType==SerializedPropertyType.ObjectReference&&(property.objectReferenceValue is GlobalConfigSO||property.objectReferenceValue is PoolRuntimeSO))throw new Exception("Embedded mutable context: "+path+" "+property.propertyPath);
            }
        }
        return "PASS: "+checkedFrames+" nonempty frames have transparent margins; 12 prefabs have no embedded global/pool singleton references";
    }
    static RectInt Opaque(Color32[] p,int width,RectInt cell)
    {
        int x0=cell.xMax,y0=cell.yMax,x1=-1,y1=-1;
        for(int y=cell.y;y<cell.yMax;y++)for(int x=cell.x;x<cell.xMax;x++)if(p[y*width+x].a>=64){x0=Math.Min(x0,x);x1=Math.Max(x1,x);y0=Math.Min(y0,y);y1=Math.Max(y1,y);}
        if(x1<0)throw new Exception("Empty generated animation cell "+cell);
        return new RectInt(x0,y0,x1-x0+1,y1-y0+1);
    }
    static RectInt[] Silhouettes(Color32[] pixels,int width,int height)
    {
        // Assign complete connected silhouettes to their intended grid cell. A cape
        // may extend into the neighbouring transparent gutter without being cut off.
        var seen=new bool[pixels.Length];var queue=new int[pixels.Length];
        var boxes=Enumerable.Repeat(new RectInt(width,height,0,0),12).ToArray();var populated=new bool[12];
        for(int start=0;start<pixels.Length;start++)
        {
            if(seen[start]||pixels[start].a<12)continue;
            int head=0,tail=0,x0=width,y0=height,x1=-1,y1=-1;long sumX=0,sumY=0;
            seen[start]=true;queue[tail++]=start;
            while(head<tail)
            {
                int index=queue[head++],x=index%width,y=index/width;sumX+=x;sumY+=y;
                x0=Math.Min(x0,x);x1=Math.Max(x1,x);y0=Math.Min(y0,y);y1=Math.Max(y1,y);
                for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++)
                {
                    int xx=x+dx,yy=y+dy;if(xx<0||xx>=width||yy<0||yy>=height)continue;
                    int next=yy*width+xx;if(seen[next]||pixels[next].a<12)continue;seen[next]=true;queue[tail++]=next;
                }
            }
            if(tail<16)continue;
            int col=Mathf.Clamp((int)((sumX/(double)tail)*4/width),0,3),row=2-Mathf.Clamp((int)((sumY/(double)tail)*3/height),0,2),slot=row*4+col;
            if(populated[slot]){var old=boxes[slot];x0=Math.Min(x0,old.xMin);y0=Math.Min(y0,old.yMin);x1=Math.Max(x1,old.xMax-1);y1=Math.Max(y1,old.yMax-1);}
            boxes[slot]=new RectInt(x0,y0,x1-x0+1,y1-y0+1);populated[slot]=true;
        }
        for(int i=0;i<12;i++)if(!populated[i])throw new Exception("No complete silhouette in cell "+i);
        return boxes;
    }
    static Sprite[] Import(string id,float height)
    {
        string path=Root+"/Sheets/"+id+".png";
        File.Copy("Tools/Art/Sources/EnemyExpansion/"+id+".png",path,true);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var raw=new Texture2D(2,2,TextureFormat.RGBA32,false);ImageConversion.LoadImage(raw,File.ReadAllBytes(path));
        var pixels=raw.GetPixels32();int w=raw.width,h=raw.height;
        var shapes=Silhouettes(pixels,w,h);var bounds=new List<RectInt>();var cells=new List<RectInt>();
        for(int i=0;i<12;i++)
        {
            int col=i%4,row=i/4,x0=col*w/4,x1=(col+1)*w/4,y0=(2-row)*h/3,y1=(3-row)*h/3;
            var shape=shapes[i];var cell=new RectInt(Math.Max(0,shape.xMin-8),Math.Max(0,shape.yMin-8),0,0);
            cell.width=Math.Min(w,shape.xMax+8)-cell.x;cell.height=Math.Min(h,shape.yMax+8)-cell.y;
            cells.Add(cell);bounds.Add(Opaque(pixels,w,cell));
        }
        var ti=(TextureImporter)AssetImporter.GetAtPath(path);ti.textureType=TextureImporterType.Sprite;ti.spriteImportMode=SpriteImportMode.Multiple;
        ti.spritePixelsPerUnit=bounds[0].height/height;ti.filterMode=FilterMode.Point;ti.textureCompression=TextureImporterCompression.Uncompressed;
        var settings=new TextureImporterSettings();ti.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;ti.SetTextureSettings(settings);
        ti.alphaIsTransparency=true;ti.isReadable=true;ti.mipmapEnabled=false;ti.maxTextureSize=2048;
        var factories=new SpriteDataProviderFactories();factories.Init();var provider=factories.GetSpriteEditorDataProviderFromObject(ti);provider.InitSpriteEditorDataProvider();
        var old=provider.GetSpriteRects().ToDictionary(r=>r.name,r=>r.spriteID);var rects=new List<SpriteRect>();
        for(int i=0;i<12;i++)
        {
            string name=id+"_"+i.ToString("00");var cell=cells[i];
            rects.Add(new SpriteRect{name=name,rect=new Rect(cell.x,cell.y,cell.width,cell.height),alignment=SpriteAlignment.Custom,
                pivot=new Vector2((((i%4)+.5f)*w/4-cell.x)/cell.width,(bounds[i].yMin-cell.y)/(float)cell.height),spriteID=old.TryGetValue(name,out var guid)?guid:GUID.Generate()});
        }
        provider.SetSpriteRects(rects.ToArray());
        provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(rects.Select(r=>new SpriteNameFileIdPair(r.name,r.spriteID)));
        provider.Apply();ti.SaveAndReimport();UnityEngine.Object.DestroyImmediate(raw);
        var sprites=AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().OrderBy(s=>s.name).ToArray();
        if(sprites.Length!=12)throw new Exception("Expected twelve frames for "+id);return sprites;
    }
    static AnimatorController Controller(string id,Sprite[] frames)
    {
        string path=Root+"/Animations/"+id+".controller";
        var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(path)??AnimatorController.CreateAnimatorControllerAtPath(path);
        var machine=controller.layers[0].stateMachine;
        var definitions=new[]{("Idle",new[]{0,1},4f,true),("Run",new[]{2,3,4,5},10f,true),("Windup",new[]{6,7},2.5f,false),("Attack",new[]{8,9},6f,false),("Recovery",new[]{10,11},4f,false)};
        foreach(var d in definitions)
        {
            string clipPath=Root+"/Animations/"+id+"_"+d.Item1+".anim";
            var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);if(clip==null){clip=new AnimationClip();AssetDatabase.CreateAsset(clip,clipPath);}
            clip.frameRate=d.Item3;
            var keys=d.Item2.Select((index,n)=>new ObjectReferenceKeyframe{time=n/d.Item3,value=frames[index]}).ToArray();
            AnimationUtility.SetObjectReferenceCurve(clip,EditorCurveBinding.PPtrCurve("",typeof(SpriteRenderer),"m_Sprite"),keys);
            var settings=AnimationUtility.GetAnimationClipSettings(clip);settings.loopTime=d.Item4;AnimationUtility.SetAnimationClipSettings(clip,settings);EditorUtility.SetDirty(clip);
            var state=machine.states.Select(x=>x.state).FirstOrDefault(s=>s.name==d.Item1)??machine.AddState(d.Item1);state.motion=clip;
            if(d.Item1=="Idle")machine.defaultState=state;
        }
        EditorUtility.SetDirty(controller);return controller;
    }
    static void Fit(GameObject go,Sprite idle)
    {
        var p=idle.texture.GetPixels32();var rect=idle.rect;var b=Opaque(p,idle.texture.width,new RectInt((int)rect.x,(int)rect.y,(int)rect.width,(int)rect.height));
        float width=b.width/idle.pixelsPerUnit,height=b.height/idle.pixelsPerUnit;
        foreach(var c in go.GetComponentsInChildren<Collider2D>(true))
        {
            var desired=go.transform.TransformPoint(new Vector3(0,c.isTrigger?height*.5f:.16f,0));c.offset=c.transform.InverseTransformPoint(desired);
            if(c is BoxCollider2D box)box.size=c.isTrigger?new Vector2(width*.62f,height*.76f):new Vector2(Mathf.Min(.95f,width*.60f),.32f);
        }
    }
    static void Effect(string id,int index)
    {
        string[] textures={"RootLash","EclipseBolt","SpiritBloom","Impact","ThornFan","EclipseBolt","CrossBolt","WildMagic","WardenHalo","RootLash","ThornOrbit","EclipseBolt"};
        var texture=Resources.Load<Texture2D>("SGJade/VFX/"+textures[index]);if(texture==null)throw new Exception("Missing VFX artwork "+textures[index]);
        string path=Root+"/Effects/"+id+".asset";
        if(AssetDatabase.LoadAssetAtPath<Sprite>(path)==null)
        {
            var s=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect);s.name="CreatureFX_"+id;AssetDatabase.CreateAsset(s,path);
        }
    }
    public static string Run()
    {
        foreach(string folder in new[]{Root,Root+"/Sheets",Root+"/Animations",Root+"/Prefabs",Root+"/Stats",Root+"/Effects"})Folder(folder);
        float[] heights={1.1f,1.7f,1.25f,1.6f,1.2f,1.5f,1.1f,1.65f,2.2f,1.8f,1.8f,1.7f};
        for(int i=0;i<12;i++)
        {
            string id=ThemedEnemyCatalog.Ids[i];var frames=Import(id,heights[i]);var controller=Controller(id,frames);Effect(id,i);
            string path=i<9?Root+"/Prefabs/"+id+".prefab":"Assets/Resources/SGBossMinions/BossMinion_"+(i==9?1:i==10?3:4)+".prefab";
            var go=PrefabUtility.LoadPrefabContents(AssetDatabase.LoadAssetAtPath<GameObject>(path)!=null?path:Template);
            try
            {
                go.name=i<9?ThemedEnemyCatalog.Key(i):"BossMinion_"+(i==9?1:i==10?3:4);
                go.transform.localPosition=Vector3.zero;go.transform.localScale=Vector3.one;
                var actor=go.GetComponent<BaseEnemy>();actor.enabled=true;
                var body=go.GetComponentsInChildren<SpriteRenderer>(true).First(r=>!r.name.ToLowerInvariant().Contains("shadow"));
                body.sprite=frames[0];body.color=Color.white;body.transform.localPosition=Vector3.zero;body.transform.localScale=Vector3.one;
                var anim=Ensure<Animator>(go);anim.runtimeAnimatorController=controller;anim.enabled=true;
                var brain=Ensure<ThemedEnemyBrain>(go);brain.Kind=(ThemedEnemyKind)i;
                var rank=Ensure<EnemyRank>(go);rank.Tier=i==8?EnemyTier.Elite:EnemyTier.Normal;
                var so=new SerializedObject(actor);
                if(i<9)
                {
                    string statsPath=Root+"/Stats/"+id+".asset";var config=AssetDatabase.LoadAssetAtPath<ValueConfigSO>(statsPath);
                    if(config==null){config=UnityEngine.Object.Instantiate(so.FindProperty("_valueConfig").objectReferenceValue as ValueConfigSO);AssetDatabase.CreateAsset(config,statsPath);}
                    foreach(var value in config.ValueDefinitions)
                    {
                        if(value.ValueName=="HP"){value.DefaultValue=i==8?90:30;if(value.HasMaxValue)value.MaxValue=value.DefaultValue;}
                        if(value.ValueName=="Speed")value.DefaultValue=i==4?Mathf.Max(3,value.DefaultValue):Mathf.Max(1,value.DefaultValue);
                    }
                    EditorUtility.SetDirty(config);so.FindProperty("_valueConfig").objectReferenceValue=config;
                }
                else so.FindProperty("_dropKeys").ClearArray();
                so.ApplyModifiedPropertiesWithoutUndo();
                // Resources prefabs must not pull a second copy of mutable Addressable
                // singletons into the Player. The live stage/summoner supplies context.
                foreach(var component in go.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if(component==null)continue;
                    var serialized=new SerializedObject(component);var property=serialized.GetIterator();
                    while(property.NextVisible(true))
                        if(property.propertyType==SerializedPropertyType.ObjectReference&&
                           (property.objectReferenceValue is GlobalConfigSO||property.objectReferenceValue is PoolRuntimeSO))property.objectReferenceValue=null;
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                }
                Fit(go,frames[0]);PrefabUtility.SaveAsPrefabAsset(go,path);
            }
            finally{PrefabUtility.UnloadPrefabContents(go);}
        }
        string fxPath=Root+"/EnemyAttack.prefab";
        bool loaded=AssetDatabase.LoadAssetAtPath<GameObject>(fxPath)!=null;
        var fx=loaded?PrefabUtility.LoadPrefabContents(fxPath):new GameObject("Creature attack");
        try
        {
            if(fx.GetComponent<ThemedEnemyHazard>()==null)fx.AddComponent<ThemedEnemyHazard>();
            var line=Ensure<LineRenderer>(fx);line.sharedMaterial=AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");line.numCapVertices=8;line.numCornerVertices=6;line.enabled=false;
            var child=fx.transform.Find("Artwork");if(child==null){child=new GameObject("Artwork").transform;child.SetParent(fx.transform,false);}
            var sprite=Ensure<SpriteRenderer>(child.gameObject);sprite.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"/Effects/seed.asset");sprite.enabled=false;
            PrefabUtility.SaveAsPrefabAsset(fx,fxPath);
        }
        finally{if(loaded)PrefabUtility.UnloadPrefabContents(fx);else UnityEngine.Object.DestroyImmediate(fx);}
        AssetDatabase.SaveAssets();AssetDatabase.Refresh();return "PASS: 9 ordinary/elite creatures, 3 themed servants, 144 nonempty sprite frames, 60 clips, pooled attack prefab";
    }
}
