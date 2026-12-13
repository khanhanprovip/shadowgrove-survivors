using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class LyraRunRepair
{
    const string Source="Tools/Art/Sources/";
    const string AssetsRoot="Assets/Resources/SGJade/Heroes/Lyra/";
    static Texture2D Read(string path){var t=new Texture2D(2,2,TextureFormat.RGBA32,false);t.LoadImage(File.ReadAllBytes(path));return t;}
    public static string Run()
    {
        var sheet=Read(Source+"LyraRunRepair.png");var generated=sheet.GetPixels32();
        if(sheet.width%3!=0||sheet.height%2!=0)throw new Exception("Repair sheet is not a 3x2 grid");
        int cw=sheet.width/3,ch=sheet.height/2;var report=new List<string>();
        var preview=new Texture2D(480,320,TextureFormat.RGBA32,false);var montage=new Color32[480*320];
        for(int frame=0;frame<6;frame++)
        {
            string name="Lyra_"+(frame+4).ToString("00")+".png";var original=Read(Source+"LyraRunOriginal/"+name);var before=original.GetPixels32();
            if(original.width!=160||original.height!=160)throw new Exception("Unexpected original canvas");
            int ox=(frame%3)*cw,oy=(1-frame/3)*ch;
            Color32 Sample(int x,int y)=>generated[(oy+Mathf.Clamp(y*ch/160,0,ch-1))*sheet.width+ox+Mathf.Clamp(x*cw/160,0,cw-1)];
            int originalSole=160,newSole=160;
            for(int y=0;y<160;y++)for(int x=0;x<160;x++)
            {if(before[y*160+x].a>=128)originalSole=Math.Min(originalSole,y);if(Sample(x,y).a>=220)newSole=Math.Min(newSole,y);}
            int shift=originalSole-newSole,added=0;var after=(Color32[])before.Clone();
            // Existing art is immutable: add only the AI-drawn rear leg behind it.
            // This preserves every original face, robe, front-leg and outline pixel.
            for(int y=originalSole;y<=52;y++)for(int x=46;x<=83;x++)
            {
                if(before[y*160+x].a!=0||y-shift<0||y-shift>=160)continue;
                var pixel=Sample(x,y-shift);if(pixel.a<220)continue;
                pixel.a=255;after[y*160+x]=pixel;added++;
            }
            if(added<25)throw new Exception("Rear leg repair is too small: "+name+" "+added);
            for(int i=0;i<before.Length;i++)if(before[i].a!=0&&!before[i].Equals(after[i]))throw new Exception("Existing painted pixel was changed");
            original.SetPixels32(after);original.Apply();string path=AssetsRoot+name;File.WriteAllBytes(path,original.EncodeToPNG());
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=false;
            importer.spritePixelsPerUnit=60;importer.spritePivot=new Vector2(.5f,.34f);importer.isReadable=true;importer.SaveAndReimport();
            for(int y=0;y<160;y++)for(int x=0;x<160;x++)montage[((1-frame/3)*160+y)*480+(frame%3)*160+x]=after[y*160+x];
            report.Add(name+": rear-leg pixels added="+added+", original opaque pixels preserved, sole="+originalSole+", PPU=60 pivot=(0.5,0.34)");
            UnityEngine.Object.DestroyImmediate(original);
        }
        preview.SetPixels32(montage);preview.Apply();const string work="F:/Do_An_KT/_assistant_work/LyraRunFix_20261213/";
        File.WriteAllBytes(work+"repaired-run.png",preview.EncodeToPNG());File.WriteAllLines(work+"authoring.txt",report);
        UnityEngine.Object.DestroyImmediate(preview);UnityEngine.Object.DestroyImmediate(sheet);AssetDatabase.SaveAssets();
        return string.Join("\n",report);
    }
}
