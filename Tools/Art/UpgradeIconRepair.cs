using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using RGame.RoguelikeKit;

public static class UpgradeIconRepair
{
    public static string Run()
    {
        var source = new Texture2D(2,2,TextureFormat.RGBA32,false);
        source.LoadImage(File.ReadAllBytes("Tools/Art/Sources/UpgradeIconsAtlas.png"));
        if(source.width!=1254 || source.height!=1254) throw new Exception("Unexpected source atlas dimensions");
        // Hand-inspected complete frames: the generated atlas is not an equal 5x5 grid.
        int[] left={6,256,505,755,1005}, right={250,499,749,999,1249};
        int[] top={5,255,503,745,985}, bottom={250,497,738,977,1236};
        var montage=new Texture2D(5*96,3*96,TextureFormat.RGBA32,false);
        montage.SetPixels32(new Color32[480*288]);
        var pixels=source.GetPixels32();
        for(int a=0;a<14;a++)
        {
            int i=a+10,col=i%5,row=i/5,w=right[col]-left[col],h=bottom[row]-top[row];
            var output=new Texture2D(96,96,TextureFormat.RGBA32,false);
            var dest=new Color32[96*96];
            float scale=90f/Mathf.Max(w,h); int dw=Mathf.RoundToInt(w*scale),dh=Mathf.RoundToInt(h*scale);
            for(int y=0;y<dh;y++)for(int x=0;x<dw;x++)
                dest[((96-dh)/2+y)*96+(96-dw)/2+x]=pixels[(source.height-bottom[row]+Mathf.Min(h-1,y*h/dh))*source.width+left[col]+Mathf.Min(w-1,x*w/dw)];
            output.SetPixels32(dest);output.Apply();
            string path="Assets/Resources/SGJade/Icons/"+((AttributeType)a)+".png";
            File.WriteAllBytes(path,output.EncodeToPNG());
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
            importer.spriteBorder=Vector4.zero;importer.filterMode=FilterMode.Point;
            importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency=true;importer.isReadable=true;importer.SaveAndReimport();
            montage.SetPixels((a%5)*96,(2-a/5)*96,96,96,output.GetPixels());
            UnityEngine.Object.DestroyImmediate(output);
        }
        montage.Apply();Directory.CreateDirectory("Temp/UpgradeIcons");
        File.WriteAllBytes("Temp/UpgradeIcons/repaired.png",montage.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(source);UnityEngine.Object.DestroyImmediate(montage);
        AssetDatabase.SaveAssets();return "Repaired 14 complete attribute frames with transparent safety padding; existing GUIDs retained.";
    }
}
