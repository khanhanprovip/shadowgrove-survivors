using System;
using System.IO;
using UnityEditor;
using UnityEngine;

// Reproducible presentation assets; does not author gameplay or save data.
public static class OathThemeAuthoring
{
    const string Folder="Assets/Resources/SGOath";
    public static string Run()
    {
        Directory.CreateDirectory(Folder);
        File.Copy("Tools/Art/UIConcepts/2026-12-26/assets/eclipse-sanctuary.png",Folder+"/Sanctuary.png",true);
        Import("Sanctuary",false);
        Surface("Panel",new Color32(25,31,24,255),new Color32(93,83,55,255));
        Surface("Button",new Color32(25,35,25,255),new Color32(93,83,55,255));
        Surface("Card",new Color32(24,31,22,255),new Color32(117,99,65,255));
        Surface("Primary",new Color32(195,166,102,255),new Color32(225,204,151,255));
        AssetDatabase.SaveAssets();
        return "PASS: Oath sanctuary and four nine-sliced UI surfaces imported. Original SGJade assets retained.";
    }
    static void Surface(string name,Color32 fill,Color32 edge)
    {
        const int size=48,cut=6;
        var tex=new Texture2D(size,size,TextureFormat.RGBA32,false);
        var pixels=new Color32[size*size];
        for(int y=0;y<size;y++)for(int x=0;x<size;x++)
        {
            int dx=Math.Min(x,size-1-x),dy=Math.Min(y,size-1-y);
            if(dx+dy<cut){pixels[y*size+x]=new Color32(0,0,0,0);continue;}
            bool border=dx==0||dy==0||dx+dy==cut;
            pixels[y*size+x]=border?edge:fill;
        }
        tex.SetPixels32(pixels);tex.Apply();
        File.WriteAllBytes(Folder+"/"+name+".png",tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);Import(name,true);
    }
    static void Import(string name,bool sliced)
    {
        string path=Folder+"/"+name+".png";
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
        importer.spritePixelsPerUnit=100;importer.filterMode=FilterMode.Point;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled=false;importer.alphaIsTransparency=true;
        importer.npotScale=TextureImporterNPOTScale.None;importer.maxTextureSize=2048;
        var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);
        settings.spriteMeshType=SpriteMeshType.FullRect;settings.spriteBorder=sliced?new Vector4(8,8,8,8):Vector4.zero;
        importer.SetTextureSettings(settings);importer.SaveAndReimport();
        if(AssetDatabase.LoadAssetAtPath<Sprite>(path)==null)throw new InvalidOperationException("Failed import "+path);
    }
}
