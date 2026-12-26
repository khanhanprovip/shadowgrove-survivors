using UnityEngine;
using RGame.Framework;

namespace RGame.RoguelikeKit
{
    public enum ThemedEnemyKind { Seedling, MirrorBearer, MireToad, AshMiner, FrostWolf, LanternWraith, ShieldBeetle, BloodAcolyte, StarDevourer, ThornServant, CrimsonServant, OracleServant }
    public static class ThemedEnemyCatalog
    {
        public static readonly string[] Ids={"seed","mirror","toad","miner","wolf","lantern","beetle","priest","star","thornkin","harvestkin","voidkin"};
        public static readonly string[] NamesVI={"Mầm Gai Bò","Kẻ Mang Gương","Cóc Bùn Độc","Phu Mỏ Tro","Sói Sương Băng","Hồn Đèn Lạc","Bọ Khiên Đồng","Tu Sĩ Huyết Chỉ","Kẻ Nuốt Sao","Vệ Rễ Cổ","Tiểu Đao Phủ","Ấu Nhãn Vực Thẳm"};
        public static readonly string[] NamesEN={"Thorn Crawler","Mirror Bearer","Mire Toad","Ash Miner","Frost Wolf","Lantern Wraith","Brass Shield Beetle","Blood-Script Acolyte","Star Devourer","Thornkin","Crimson Reapling","Oracle Spawn"};
        public const string HazardKey="SGCreatureAttack";
        public static string Key(int kind)=>"SGCreature_"+Ids[kind];
        public static void Register(PoolRuntimeSO pool)
        {
            for(int i=0;i<9;i++)
            {
                string key=Key(i);if(pool.GetPrefab(key)!=null)continue;
                var prefab=Resources.Load<GameObject>("SGCreatures/Prefabs/"+Ids[i]);
                if(prefab!=null)pool.Register(new PoolDefinition(key,new SolePool(prefab,3)));
            }
            if(pool.GetPrefab(HazardKey)==null)
            {
                Resources.LoadAll<Sprite>("SGCreatures/Effects");
                var prefab=Resources.Load<GameObject>("SGCreatures/EnemyAttack");
                if(prefab!=null)pool.Register(new PoolDefinition(HazardKey,new SolePool(prefab,12)));
            }
        }
        public static string SelectKey(int stage,float seconds,string fallback,float roll)
        {
            if(stage<0||stage>=9||seconds<15)return fallback;
            if(stage<8)return roll<.24f?Key(stage):fallback;
            if(seconds>=60&&roll<.08f)return Key(8);
            return roll>=.08f&&roll<.26f?Key(Mathf.Clamp((int)(seconds/25)%8,0,7)):fallback;
        }
        public static Color ColorFor(ThemedEnemyKind kind)=>kind switch
        {
            ThemedEnemyKind.Seedling or ThemedEnemyKind.ThornServant=>new Color(.45f,.80f,.36f),
            ThemedEnemyKind.MirrorBearer=>new Color(.70f,.67f,1f),
            ThemedEnemyKind.MireToad=>new Color(.65f,.76f,.22f),
            ThemedEnemyKind.AshMiner=>new Color(1f,.48f,.15f),
            ThemedEnemyKind.FrostWolf=>new Color(.45f,.87f,1f),
            ThemedEnemyKind.ShieldBeetle=>new Color(.35f,.95f,.82f),
            ThemedEnemyKind.BloodAcolyte or ThemedEnemyKind.CrimsonServant=>new Color(.95f,.20f,.30f),
            _=>new Color(.74f,.39f,1f)
        };
    }
}
