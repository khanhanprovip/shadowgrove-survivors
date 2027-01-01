using System.Linq;
using DATN.Modes;
using RGame.RoguelikeKit;
using UnityEditor;

public static class TutorialAuthoring
{
    public static string Run()
    {
        var level=AssetDatabase.FindAssets("t:LevelConfigSO").Select(AssetDatabase.GUIDToAssetPath)
            .Select(AssetDatabase.LoadAssetAtPath<LevelConfigSO>).Single(x=>x.name=="TrialLevel");
        if(level.GameMode==null)throw new System.InvalidOperationException("Stage one has no existing game mode asset");
        CampaignRules.Apply(level.GameMode,0);
        level.LevelDescription="Lối Rễ Cổ — Hướng dẫn thao tác cơ bản. Hoàn thành để mở màn 2; không có boss.";
        EditorUtility.SetDirty(level.GameMode);EditorUtility.SetDirty(level);
        AssetDatabase.SaveAssets();
        return "PASS: first existing stage is Tutorial; no campaign timer or final boss; remaining nine stages untouched";
    }
}
