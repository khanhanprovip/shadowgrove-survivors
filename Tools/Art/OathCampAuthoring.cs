using System.IO;
using UnityEditor;
using UnityEngine;

public static class OathCampAuthoring
{
    public static string Run()
    {
        const string path="Assets/Resources/SGOath/Camp.png";
        File.Copy("Tools/Art/Sources/CampBackground_2026-12-30.png",path,true);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType=TextureImporterType.Sprite;
        importer.spriteImportMode=SpriteImportMode.Single;
        importer.spritePixelsPerUnit=100;
        importer.filterMode=FilterMode.Point;
        importer.wrapMode=TextureWrapMode.Clamp;
        importer.mipmapEnabled=false;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.alphaIsTransparency=false;
        importer.maxTextureSize=2048;
        importer.SaveAndReimport();
        AssetDatabase.SaveAssets();
        if(AssetDatabase.LoadAssetAtPath<Sprite>(path)==null)throw new System.InvalidOperationException("Camp background did not import as a sprite");
        return "PASS: new Camp background imported; original Sanctuary retained";
    }
}
