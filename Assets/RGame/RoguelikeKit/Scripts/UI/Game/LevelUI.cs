using System;
using RGame.CommonStat;
using RGame.Framework;
using RoguelikeKit;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace RGame.RoguelikeKit
{
    public class LevelUI : MonoBehaviour
    {
        [SerializeField] private Image mLevelBar;
        [SerializeField] private TextMeshProUGUI _levelText;
        [SerializeField] private VoidEventChannelSO _updateLevelUI;
        [SerializeField] private CommonStatRuntimeSO _stat;
        [SerializeField] private ExpConfig expConfig;
        
        private void Start()
        {
            _updateLevelUI.RegisterListener(UpdateUI);
            UpdateUI();
        }

        private int shownExp=-1,shownLevel=-1;
        private void LateUpdate()
        {
            if(_stat!=null && (_stat.GetValue("Exp")!=shownExp || _stat.GetValue("Level")!=shownLevel))UpdateUI();
        }

        private void OnDestroy()
        {
            _updateLevelUI.UnregisterListener(UpdateUI);
        }

        private void UpdateUI()
        {
            int currentLevel = _stat.GetValue("Level");

            float currentExp = _stat.GetValue("Exp");
            float requiredExp = Mathf.Max(1,expConfig.GetExperienceForLevel(currentLevel));
            float line = Mathf.Clamp01(currentExp / requiredExp);
            
            mLevelBar.fillAmount = line;

            _levelText.text = $"EXP  {Mathf.Max(0,currentExp):0} / {requiredExp:0}  ·  {line*100:0}%";
            shownExp=(int)currentExp;shownLevel=currentLevel;
        }
    }
}
