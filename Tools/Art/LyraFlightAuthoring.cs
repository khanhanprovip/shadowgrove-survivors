using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Run after SurvivorMotionAuthoring; leaves Idle/Attack/Dash and physics unchanged.
public static class LyraFlightAuthoring
{
    const string Root = "Assets/Resources/SGMotion/LyraFlight";
    static RectInt Bounds(Color32[] pixels, int width)
    {
        int left=width, bottom=pixels.Length/width, right=-1, top=-1;
        for(int i=0;i<pixels.Length;i++) if(pixels[i].a>=64)
        {
            int x=i%width, y=i/width;
            left=Math.Min(left,x); right=Math.Max(right,x);
            bottom=Math.Min(bottom,y); top=Math.Max(top,y);
        }
        if(right<0) throw new Exception("Empty flight frame");
        return new RectInt(left,bottom,right-left+1,top-bottom+1);
    }
    public static string Run()
    {
        var source=new Texture2D(2,2,TextureFormat.RGBA32,false);
        source.LoadImage(File.ReadAllBytes("Tools/Art/Sources/LyraFlight.png"));
        var reference=Resources.Load<Sprite>("SGMotion/LyraHover/LyraHover_00");
        int targetHeight=Bounds(reference.texture.GetPixels32(),reference.texture.width).height;
        var frames=new Sprite[4]; var cells=new Color32[4][]; var bounds=new RectInt[4];
        int cellWidth=source.width/4, height=source.height;
        for(int i=0;i<4;i++)
        {
            cells[i]=source.GetPixels(i*cellWidth,0,cellWidth,height).Select(c=>(Color32)c).ToArray();
            bounds[i]=Bounds(cells[i],cellWidth);
        }
        float scale=Mathf.Min(targetHeight/(float)bounds.Max(b=>b.height),148f/bounds.Max(b=>b.width));
        Directory.CreateDirectory(Root);
        for(int i=0;i<4;i++)
        {
            const int size=192; var pixels=new Color32[size*size];
            // The face/orb form a stable leading edge. Align it, rather than the variable trailing cape.
            for(int y=0;y<size;y++) for(int x=0;x<size;x++)
            {
                int sx=Mathf.FloorToInt((x-135)/scale+bounds[i].xMax-1);
                int sy=Mathf.FloorToInt((y-36)/scale+bounds[i].yMin);
                if(sx>=0&&sx<cellWidth&&sy>=0&&sy<height)
                    pixels[y*size+x]=cells[i][sy*cellWidth+sx];
            }
            var b=Bounds(pixels,size);
            if(b.xMin<3||b.yMin<30||b.xMax>189||b.yMax>189) throw new Exception("Flight crop/hover margin invalid: "+b);
            var texture=new Texture2D(size,size,TextureFormat.RGBA32,false);
            texture.SetPixels32(pixels); texture.Apply();
            string path=Root+"/LyraFlight_"+i.ToString("00")+".png";
            File.WriteAllBytes(path,texture.EncodeToPNG());
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType=TextureImporterType.Sprite; importer.spriteImportMode=SpriteImportMode.Single;
            importer.filterMode=FilterMode.Point; importer.mipmapEnabled=false;
            importer.alphaIsTransparency=true; importer.isReadable=true;
            importer.textureCompression=TextureImporterCompression.Uncompressed; importer.spritePixelsPerUnit=60;
            var settings=new TextureImporterSettings(); importer.ReadTextureSettings(settings);
            settings.spriteAlignment=(int)SpriteAlignment.Custom;
            settings.spritePivot=new Vector2(.5f,54.4f/192); settings.spriteMeshType=SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings); importer.SaveAndReimport();
            frames[i]=AssetDatabase.LoadAssetAtPath<Sprite>(path);
            UnityEngine.Object.DestroyImmediate(texture);
        }
        var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/RGame/RoguelikeKit/Art/Animations/Shadowgrove/Lyra_Run.anim");
        if(clip==null) throw new Exception("Existing Lyra Run clip missing");
        var curve=new ObjectReferenceKeyframe[5];
        for(int i=0;i<5;i++) curve[i]=new ObjectReferenceKeyframe{time=i*.16f,value=frames[i%4]};
        AnimationUtility.SetObjectReferenceCurve(clip,new EditorCurveBinding{path="",type=typeof(SpriteRenderer),propertyName="m_Sprite"},curve);
        var options=AnimationUtility.GetAnimationClipSettings(clip); options.loopTime=true;
        AnimationUtility.SetAnimationClipSettings(clip,options); clip.frameRate=60;
        EditorUtility.SetDirty(clip); AssetDatabase.SaveAssets();
        UnityEngine.Object.DestroyImmediate(source);
        return "Lyra Run now uses four dedicated side-flight poses; existing signed player facing handles left/right. Height="+targetHeight;
    }
}
