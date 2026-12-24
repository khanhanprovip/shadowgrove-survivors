using System;
using System.Globalization;
using System.Collections.Generic;
using UnityEngine;
namespace RGame.RoguelikeKit
{
    internal static class RunCampaignMigration
    {
        public static bool Upgrade(RunCheckpoint state)
        {
            if(state.rulesRevision>=DATN.Modes.CampaignRules.Revision)return false;
            int index=Array.IndexOf(DATN.UI.ForestUI.LevelKeys,state.stage);
            if(index>=0&&index<8)
            {
                if(state.rulesRevision<1)
                {
                    bool survival=state.mode!=null&&state.mode.Exists(x=>x.declaring==typeof(DATN.Modes.SurvivalMode).FullName);
                    state.survivalSeconds=Mathf.Min(state.clock,survival?(index==0?90:120):299.999f);
                }
                state.survivalSeconds=Mathf.Clamp(state.survivalSeconds,0,DATN.Modes.CampaignRules.Duration);
                state.mode=new List<RunField>{new RunField{name="_remaining",declaring=typeof(DATN.Modes.SurvivalMode).FullName,value=(DATN.Modes.CampaignRules.Duration-(double)state.survivalSeconds).ToString("R",CultureInfo.InvariantCulture)},new RunField{name="_finished",declaring=typeof(DATN.Modes.SurvivalMode).FullName,value="False"}};
            }
            else if(state.rulesRevision<1)state.survivalSeconds=0; // Only pre-campaign saves lack this clock.
            state.rulesRevision=DATN.Modes.CampaignRules.Revision;return true;
        }
    }
}
