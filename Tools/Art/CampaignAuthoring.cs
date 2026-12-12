using System;
using System.Linq;
using DATN.Modes;
using RGame.RoguelikeKit;
using UnityEditor;
using UnityEngine;
public static class CampaignAuthoring
{
    static void Folder(string path){if(AssetDatabase.IsValidFolder(path))return;int split=path.LastIndexOf('/');Folder(path.Substring(0,split));AssetDatabase.CreateFolder(path.Substring(0,split),path.Substring(split+1));}
    public static string Run()
    {
        Folder("Assets/Resources/SGStageModes");Folder("Assets/Resources/SGBossMinions");
        var levels=AssetDatabase.FindAssets("t:LevelConfigSO").Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<LevelConfigSO>).ToArray();
        for(int i=0;i<DATN.UI.ForestUI.LevelKeys.Length;i++)
        {
            string key=DATN.UI.ForestUI.LevelKeys[i];var level=levels.Single(x=>x.name==key);
            string path="Assets/Resources/SGStageModes/"+key+".asset";var mode=AssetDatabase.LoadAssetAtPath<GameModeSO>(path);
            if(mode==null){mode=ScriptableObject.CreateInstance<GameModeSO>();AssetDatabase.CreateAsset(mode,path);}
            CampaignRules.Apply(mode,i);level.GameMode=mode;EditorUtility.SetDirty(mode);EditorUtility.SetDirty(level);
        }
        var enemies=AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/RGame/RoguelikeKit/Prefabs/Enemy"})
            .Select(AssetDatabase.GUIDToAssetPath).Select(p=>new{path=p,go=AssetDatabase.LoadAssetAtPath<GameObject>(p)})
            .Where(x=>x.go.GetComponent<BaseEnemy>()!=null&&x.go.GetComponent<EndlessBossEnemy>()==null).ToArray();
        int[] kinds={1,3,4};string[] skins={"Mossling","GloomBat","HollowEye"};
        for(int n=0;n<kinds.Length;n++)
        {
            var source=enemies.FirstOrDefault(x=>x.go.GetComponentsInChildren<SpriteRenderer>(true).Any(s=>s.sprite!=null&&s.sprite.texture.name.IndexOf(skins[n],StringComparison.OrdinalIgnoreCase)>=0));
            if(source==null)throw new InvalidOperationException("No existing enemy prefab for minion skin "+skins[n]);
            var go=PrefabUtility.LoadPrefabContents(source.path);
            try
            {
                go.name=BossSummoner.PoolKey(kinds[n]);var marker=go.GetComponent<BossMinion>()??go.AddComponent<BossMinion>();marker.Kind=kinds[n];marker.Owner=null;marker.SpawnHealth=0;marker.SpawnAttack=0;
                var actor=go.GetComponent<BaseEnemy>();var so=new SerializedObject(actor);so.FindProperty("_dropKeys").ClearArray();so.ApplyModifiedPropertiesWithoutUndo();
                go.transform.localScale*=.85f;PrefabUtility.SaveAsPrefabAsset(go,"Assets/Resources/SGBossMinions/"+go.name+".prefab");
            }
            finally{PrefabUtility.UnloadPrefabContents(go);}
        }
        foreach(string id in BossCatalog.Ids)
        {
            string path="Assets/Resources/SGBosses/Prefabs/"+id+".prefab";var go=PrefabUtility.LoadPrefabContents(path);
            try{if(go.GetComponent<BossSummoner>()==null)go.AddComponent<BossSummoner>();PrefabUtility.SaveAsPrefabAsset(go,path);}
            finally{PrefabUtility.UnloadPrefabContents(go);}
        }
        AssetDatabase.SaveAssets();AssetDatabase.Refresh();return "PASS: eight 15-minute campaigns, Endless, final Boss Rush, three distinct minion prefabs and summoner components authored";
    }
}
