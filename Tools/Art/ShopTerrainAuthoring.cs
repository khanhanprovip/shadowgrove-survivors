using System.IO;
using UnityEditor;
using UnityEngine;
public static class ShopTerrainAuthoring
{
    public static string Run()
    {
        const string output="Assets/Resources/SGJade/CurrencyCoin.png";
        // Read the original PNG, not the GPU-compressed imported texture: this preserves transparent edge pixels.
        var source=new Texture2D(2,2,TextureFormat.RGBA32,false);
        ImageConversion.LoadImage(source,File.ReadAllBytes("Assets/RGame/RoguelikeKit/Art/Sprites/UI/GoldCoin.png"));
        var crop=new Texture2D(214,220,TextureFormat.RGBA32,false);
        crop.SetPixels(source.GetPixels(149,141,214,220));crop.Apply();File.WriteAllBytes(output,crop.EncodeToPNG());
        Object.DestroyImmediate(crop);Object.DestroyImmediate(source);
        AssetDatabase.ImportAsset(output,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(output);
        importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
        importer.spritePixelsPerUnit=100;importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;
        importer.alphaIsTransparency=true;importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(output)!=null?"PASS: shared cropped gold coin imported":"FAIL: missing coin";
    }
}
