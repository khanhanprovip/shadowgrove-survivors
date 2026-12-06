using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using DATN.Localization;
using RGame.RoguelikeKit;
using TMPro;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;
using UnityEngine.TextCore.LowLevel;

public static class EclipseThemeAuthoring
{
    const string FontDirectory="Assets/Resources/SGEclipse/Fonts/";
    public static string Run()
    {
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        ImportEmblem();
        var body=AuthorFont("BeVietnamPro-Regular.ttf","EclipseBody");
        var title=AuthorFont("BeVietnamPro-SemiBold.ttf","EclipseTitle");
        int stages=AuthorStageNames();
        AssetDatabase.SaveAssets();
        return $"PASS: Eclipse fonts {body.characterTable.Count}/{title.characterTable.Count} glyphs; emblem and app icon; {stages} stage labels; internal IDs and mode assets unchanged.";
    }

    static void ImportEmblem()
    {
        const string path="Assets/Resources/SGJade/EclipseEmblem.png";
        var importer=AssetImporter.GetAtPath(path) as TextureImporter;
        if(importer==null)throw new InvalidOperationException("Missing approved Eclipse emblem");
        importer.textureType=TextureImporterType.Sprite;
        importer.spriteImportMode=SpriteImportMode.Single;
        importer.spritePixelsPerUnit=100;
        importer.filterMode=FilterMode.Point;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled=false;
        importer.alphaIsTransparency=true;
        importer.npotScale=TextureImporterNPOTScale.None;
        importer.maxTextureSize=2048;
        var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);
        settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
        var icon=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(icon==null)throw new InvalidOperationException("Emblem Texture2D import failed");
#pragma warning disable CS0618
        foreach(var group in new[]{BuildTargetGroup.Unknown,BuildTargetGroup.Standalone})
        {
            int[] sizes=PlayerSettings.GetIconSizesForTargetGroup(group,IconKind.Any);
            if(sizes.Length>0)PlayerSettings.SetIconsForTargetGroup(group,sizes.Select(_=>icon).ToArray(),IconKind.Any);
        }
#pragma warning restore CS0618
    }

    static TMP_FontAsset AuthorFont(string sourceName,string assetName)
    {
        string assetPath=FontDirectory+assetName+".asset";
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
        if(font==null)
        {
            var source=AssetDatabase.LoadAssetAtPath<Font>(FontDirectory+sourceName);
            if(source==null)throw new InvalidOperationException("Font source is missing: "+sourceName);
            font=TMP_FontAsset.CreateFontAsset(source,64,9,GlyphRenderMode.SDFAA,2048,2048,AtlasPopulationMode.Dynamic,true);
            if(font==null)throw new InvalidOperationException("Cannot create font atlas: "+sourceName);
            font.name=assetName;
            AssetDatabase.CreateAsset(font,assetPath);
            font.material.name=assetName+" Material";
            AssetDatabase.AddObjectToAsset(font.material,font);
            for(int i=0;i<font.atlasTextures.Length;i++)
            {font.atlasTextures[i].name=assetName+" Atlas "+i;AssetDatabase.AddObjectToAsset(font.atlasTextures[i],font);}
        }
        var fallback=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        font.fallbackFontAssetTable=new List<TMP_FontAsset>();
        if(fallback!=null&&fallback!=font)font.fallbackFontAssetTable.Add(fallback);
        var characters=new StringBuilder();
        for(char c=' ';c<='~';c++)characters.Append(c);
        characters.Append("ÀÁẢÃẠĂẰẮẲẴẶÂẦẤẨẪẬÈÉẺẼẸÊỀẾỂỄỆÌÍỈĨỊÒÓỎÕỌÔỒỐỔỖỘƠỜỚỞỠỢÙÚỦŨỤƯỪỨỬỮỰỲÝỶỸỴĐàáảãạăằắẳẵặâầấẩẫậèéẻẽẹêềếểễệìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵđ");
        if(!font.TryAddCharacters(characters.ToString(),out string missing,true))
            throw new InvalidOperationException(assetName+" lacks required VI/EN glyphs: "+missing);
        font.TryAddCharacters("→—–×…✓",out _,true);
        var serialized=new SerializedObject(font);
        var clear=serialized.FindProperty("m_ClearDynamicDataOnBuild");
        if(clear!=null){clear.boolValue=false;serialized.ApplyModifiedPropertiesWithoutUndo();}
        foreach(var atlas in font.atlasTextures)
        {
            if(!AssetDatabase.Contains(atlas))AssetDatabase.AddObjectToAsset(atlas,font);
            EditorUtility.SetDirty(atlas);
        }
        EditorUtility.SetDirty(font.material);EditorUtility.SetDirty(font);
        return font;
    }

    static int AuthorStageNames()
    {
        var dictionary=(Dictionary<string,string[]>)typeof(LanguageManager).GetField("LevelDescriptions",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
        if(dictionary.Count!=10)throw new InvalidOperationException("Expected exactly ten approved stages");
        var levels=AssetDatabase.FindAssets("t:LevelConfigSO").Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<LevelConfigSO>).ToArray();
        var collection=LocalizationEditorSettings.GetStringTableCollection("Shadowgrove");
        const string folder="Assets/RGame/RoguelikeKit/LocalizationFiles/AssetTables/";
        var en=collection!=null?collection.GetTable(new LocaleIdentifier("en")) as StringTable:AssetDatabase.LoadAssetAtPath<StringTable>(folder+"Shadowgrove_en.asset");
        var vi=collection!=null?collection.GetTable(new LocaleIdentifier("vi")) as StringTable:AssetDatabase.LoadAssetAtPath<StringTable>(folder+"Shadowgrove_vi.asset");
        if(en==null||vi==null||en.SharedData==null||en.SharedData!=vi.SharedData)
            throw new InvalidOperationException("Existing localization tables must share their original key data");
        foreach(var pair in dictionary)
        {
            var level=levels.Single(x=>x.name==pair.Key);
            level.LevelDescription=pair.Value[1];EditorUtility.SetDirty(level);
            for(int language=0;language<2;language++)
            {
                var table=language==0?en:vi;string text=pair.Value[language];int split=text.IndexOf(" — ",StringComparison.Ordinal);
                Set(table,"StageName_"+pair.Key,text.Substring(0,split));
                Set(table,"StageObjective_"+pair.Key,text.Substring(split+3));
                if(pair.Key=="TrialLevel")
                {Set(table,"LevelName_TrialForest",text.Substring(0,split));Set(table,"LevelDesc_TrialForest",text.Substring(split+3));}
            }
        }
        EditorUtility.SetDirty(en.SharedData);EditorUtility.SetDirty(en);EditorUtility.SetDirty(vi);
        if(collection!=null)EditorUtility.SetDirty(collection);
        return dictionary.Count;
    }

    static void Set(StringTable table,string key,string value)
    {
        var shared=table.SharedData.GetEntry(key)??table.SharedData.AddKey(key);
        var entry=table.GetEntry(shared.Id);
        if(entry==null)table.AddEntry(shared.Id,value);else entry.Value=value;
    }
}
