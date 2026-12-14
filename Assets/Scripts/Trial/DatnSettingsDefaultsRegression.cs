using System;
using System.Collections;
using System.Linq;
using DATN.Localization;
using DATN.UI;
using RGame.RoguelikeKit;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DATN.Trial
{
    public sealed partial class DatnRegression
    {
        IEnumerator CheckSettingsDefaults(bool read)
        {
            var model=Resources.FindObjectsOfTypeAll<SettingsSO>().Single(x=>x.name=="Settings");
            var owned=Resources.FindObjectsOfTypeAll<AttributeSO>().Single(x=>x.name=="AttributeSO");
            int gold=owned.GoldCount;
            var ranks=Enum.GetNames(typeof(AttributeType)).Select(owned.GetAttribute).ToArray();
            string defaultLanguage=Application.systemLanguage==SystemLanguage.Vietnamese?"vi":"en";
            if(read)
            {
                Require(Mathf.Approximately(model.MasterVolume,.7f)&&Mathf.Approximately(model.MusicVolume,.6f)&&Mathf.Approximately(model.SfxVolume,.8f),"Restart reloads default audio levels");
                Require(model.ResolutionsIndex==0&&!model.IsFullscreen&&!model.IsShowDamage,"Restart reloads default display preferences");
                Require(LanguageManager.GetCurrentCode()==defaultLanguage,"Restart reloads default system language");
                yield break;
            }
            Click(ButtonIn(FindFirstObjectByType<UIMainMenu>(),"ButtonSetting"));
            yield return Wait(()=>FindFirstObjectByType<SettingPanel>()!=null,"Settings opens");
            yield return new WaitForSecondsRealtime(.4f);
            var panel=FindFirstObjectByType<SettingPanel>();
            panel.GetComponentsInChildren<SettingItem>().Single(x=>x.name=="Setting_Item").UpdateValue(2);
            foreach(string language in new[]{"vi","en"})
            {
                yield return SelectLanguage(language);
                var reset=ButtonIn(panel,"Forest_RestoreDefaults");
                yield return Wait(()=>HasText(reset,language=="vi"?"KHÔI PHỤC MẶC ĐỊNH":"RESTORE DEFAULTS"),"Localized reset label refreshes after locale change");
                Require(CanClick(reset),language+" restore button receives actual raycast");
                Require(HasText(reset,language=="vi"?"KHÔI PHỤC MẶC ĐỊNH":"RESTORE DEFAULTS"),language+" reset label localized");
                yield return CaptureFrame("settings-reset-button-"+language);
                Click(reset);yield return null;
                Require(ConfirmationDialog.IsOpen,"Reset requires explicit confirmation");
                Click(ButtonIn(GameObject.Find("ConfirmationDialog").transform,"CancelButton"));yield return null;
                Require(Mathf.Approximately(model.MasterVolume,.2f),"Cancel keeps customized audio");
            }
            Click(ButtonIn(panel,"Forest_RestoreDefaults"));yield return null;
            Click(ButtonIn(GameObject.Find("ConfirmationDialog").transform,"ConfirmButton"));
            yield return new WaitForSecondsRealtime(.6f);
            Require(Mathf.Approximately(model.MasterVolume,.7f)&&Mathf.Approximately(model.MusicVolume,.6f)&&Mathf.Approximately(model.SfxVolume,.8f),"Confirmed reset restores shipped audio levels");
            Require(model.ResolutionsIndex==0&&!model.IsFullscreen&&!model.IsShowDamage,"Confirmed reset restores shipped display preferences");
            Require(LanguageManager.GetCurrentCode()==defaultLanguage,"Confirmed reset uses fresh-install system language");
            Require(owned.GoldCount==gold&&ranks.SequenceEqual(Enum.GetNames(typeof(AttributeType)).Select(owned.GetAttribute)),"Reset preserves all gold and purchased ranks");
            Require(panel.GetComponentsInChildren<Slider>().Any(s=>Mathf.Approximately(s.value,7)),"Master slider immediately refreshes to 70 percent");
            Click(ButtonIn(panel,"Button Close"));yield return null;
            yield return EnterRound(0,"Lyra");_round.Pause();yield return null;
            yield return Wait(()=>FindFirstObjectByType<InGameSettingsOverlay>()!=null&&GameObject.Find("Forest_PauseSettingsButton")!=null,"Pause presentation creates the in-match settings entry");
            Click(ButtonIn(FindFirstObjectByType<InGameSettingsOverlay>(),"Forest_PauseSettingsButton"));yield return new WaitForSecondsRealtime(.3f);
            panel=FindFirstObjectByType<SettingPanel>();
            Require(panel!=null&&panel.IsRuntimeSettingsPanel,"In-match settings uses shared settings panel");
            Require(CanClick(ButtonIn(panel,"Forest_RestoreDefaults")),"Reset is reachable in paused-match settings too");
            Click(ButtonIn(panel,"Forest_RestoreDefaults"));yield return null;
            Click(ButtonIn(GameObject.Find("ConfirmationDialog").transform,"ConfirmButton"));yield return null;
            Require(_round.IsPaused&&Time.timeScale==0,"Reset does not resume paused gameplay");
            yield return CaptureFrame("settings-defaults-in-match");
        }
    }
}
