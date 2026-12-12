using System;
using System.Linq;
using DATN.Modes;
using RGame.RoguelikeKit;
using UnityEditor;
using UnityEngine;

public static class StageDesignAuthoring
{
    // All authored data is created with Unity APIs. No scene or prefab text edits.
    public static string Run()
    {
        const string directory="Assets/Resources/SGStageModes";
        if(!AssetDatabase.IsValidFolder(directory))AssetDatabase.CreateFolder("Assets/Resources","SGStageModes");
        var keys=DATN.UI.ForestUI.LevelKeys;
        int count=0;
        for(int i=0;i<keys.Length;i++)
        {
            var level=AssetDatabase.FindAssets("t:LevelConfigSO").Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<LevelConfigSO>).Single(x=>x.name==keys[i]);
            string path=directory+"/"+keys[i]+".asset";
            var mode=AssetDatabase.LoadAssetAtPath<GameModeSO>(path);
            if(mode==null){mode=ScriptableObject.CreateInstance<GameModeSO>();AssetDatabase.CreateAsset(mode,path);}
            CampaignRules.Apply(mode,i);
            level.GameMode=mode;
            EditorUtility.SetDirty(mode);EditorUtility.SetDirty(level);count++;
        }
        AssetDatabase.SaveAssets();AssetDatabase.Refresh();
        return "Configured "+count+" stages; #9 Endless; #10 infinite Boss Rush, level 11 + 10 choices, 5s intermissions.";
    }
}
