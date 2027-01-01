using UnityEngine;
namespace DATN.Modes
{
    public static class CampaignRules
    {
        public const int Revision=2, BossCount=1;
        public const float Duration=300, BossInterval=300, EndlessUnlock=1200;
        // One themed final boss after five ordinary-survival minutes.
        public static readonly int[] BossKinds={1,0,1,3,2,4,0,3};
        public static void Apply(GameModeSO config,int index)
        {
            if(index<0||index>9)return;
            config.CampaignProgression=index<8;
            config.ModeId=index<8?GameModeId.Survival:index==8?GameModeId.Endless:GameModeId.BossRush;
            config.Duration=index<8?Duration:config.Duration;config.FinalBossKind=index<8?BossKinds[index]:-1;
            if(index==0){config.ModeId=GameModeId.Tutorial;config.CampaignProgression=false;config.FinalBossKind=-1;}
            if(index==9){config.BossRushCount=0;config.BossBreakSeconds=5;config.BossRushStartingChoices=10;config.BossRushStartingChoicesGrantLevels=true;}
        }
        public static int BossHealth(int defeated)=>Mathf.RoundToInt(600*Mathf.Pow(1.3f,Mathf.Max(0,defeated)));
        public static int BossAttack(int defeated)=>Mathf.RoundToInt(30*Mathf.Pow(1.3f,Mathf.Max(0,defeated)));
    }
}
