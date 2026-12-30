using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DATN.UI;
using RGame.RoguelikeKit;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace DATN.Trial
{
    public sealed partial class DatnRegression
    {
        private IEnumerator CheckRosterExpansion()
        {
            _resultNavigationMouse=InputSystem.AddDevice<Mouse>("DATN Roster QA Mouse");
            var native=InputSystem.devices.Where(d=>d.native&&d.enabled&&(d is Mouse||d is Keyboard)).ToArray();
            foreach(var device in native)InputSystem.DisableDevice(device);
            var fixtures=new List<CharacterSelectConfigSO>();
            try
            {
                yield return MouseClick(ButtonIn(FindFirstObjectByType<UIMainMenu>(),"ButtonNewGame"),"Mouse opens expandable roster");
                yield return Wait(()=>FindFirstObjectByType<CharacterSelectPanel>()?.GetComponentsInChildren<CharacterItem>().Length==3,"Product roster still has exactly three real heroes");
                var panel=FindFirstObjectByType<CharacterSelectPanel>();
                yield return new WaitForSecondsRealtime(.3f);
                var originals=panel.GetComponentsInChildren<CharacterItem>().OrderBy(c=>c.CharacterID).ToArray();
                var owner=panel.GetComponentInChildren<OathHeroGrid>();
                float originalWidth=owner.GetComponent<GridLayoutGroup>().cellSize.x;
                for(int n=4;n<=12;n++)
                {
                    var config=Instantiate(originals[0].Config);config.CharacterName="QA Companion "+n.ToString("00");
                    config.RoleVietnamese="Vai trò thử nghiệm";config.RoleEnglish="QA roster role";
                    config.PassiveVietnamese="Mô tả nội tại từ cấu hình.";config.PassiveEnglish="Passive description from configuration.";
                    config.SignatureVietnamese="Mô tả vũ khí từ cấu hình.";config.SignatureEnglish="Weapon description from configuration.";
                    fixtures.Add(config);var item=panel.AddCharacter(config);
                    Require(item.Config==config,"Future hero is wired from its own config: "+n);
                    Require(panel.AddCharacter(config)==item,"Adding the same config does not duplicate a card: "+n);
                }
                yield return new WaitForSecondsRealtime(.5f);Canvas.ForceUpdateCanvases();
                Require(panel.GetComponentsInChildren<CharacterItem>().Length==12,"Expandable roster displays twelve entries without changing product data");
                var grid=owner.GetComponent<GridLayoutGroup>();
                Require(Mathf.Abs(grid.cellSize.x-originalWidth)<1&&Mathf.Abs(grid.cellSize.y-owner.RowHeight)<1,"Adding heroes preserves readable card dimensions");
                Require(owner.Scroll.content.rect.height>owner.Scroll.viewport.rect.height+1,"Additional rows create genuine vertical overflow");
                yield return CaptureFrame("roster-12-top");
                yield return ProbeNativeScroll(owner.Scroll);
                var last=panel.GetComponentsInChildren<CharacterItem>().OrderBy(c=>c.CharacterID).Last();
                yield return MouseClick(last.GetComponent<Button>(),"Mouse selects the twelfth entry after scrolling");
                yield return new WaitForSecondsRealtime(.2f);
                Require(_selection.SelectCharacterSo==last.Config&&last.IsSelected,"Last roster entry selects the correct config");
                var detail=panel.transform.Find("Forest_HeroDetail");
                foreach(string locale in new[]{"vi","en"})
                {
                    yield return SelectLanguage(locale);yield return new WaitForSecondsRealtime(.2f);
                    Require(detail.Find("Forest_HeroPreviewName").GetComponent<TMP_Text>().text==last.Config.CharacterName,"Detail panel follows selected config / "+locale);
                    Require(detail.Find("Forest_HeroPreviewRole").GetComponent<TMP_Text>().text==(locale=="vi"?last.Config.RoleVietnamese:last.Config.RoleEnglish),"Additional hero role uses VI/EN config fields / "+locale);
                    Require(detail.Find("Forest_HeroPreviewPassive").GetComponent<TMP_Text>().text==(locale=="vi"?last.Config.PassiveVietnamese:last.Config.PassiveEnglish),"Additional hero passive does not leak a missing localization key / "+locale);
                    Require(detail.Find("Forest_HeroPreviewPortrait").GetComponent<Image>().sprite==HeroRosterPresentation.Portrait(last.Config),"Additional hero portrait falls back to configured art / "+locale);
                    yield return CaptureFrame("roster-12-selected-"+locale);
                }
                owner.Scroll.verticalNormalizedPosition=1;yield return new WaitForSecondsRealtime(.2f);
                yield return MouseClick(originals[0].GetComponent<Button>(),"Mouse restores a real product hero");
                // Remove only the test-owned runtime cards from the cached panel.
                var backing=(List<CharacterItem>)typeof(CharacterSelectPanel).GetField("_characterItems",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(panel);
                foreach(var item in panel.GetComponentsInChildren<CharacterItem>().Where(item=>fixtures.Contains(item.Config)).ToArray())
                {backing.Remove(item);Destroy(item.gameObject);}
                yield return null;
                yield return MouseClick(ButtonIn(panel,"ButtonBack"),"Mouse closes the expanded QA roster");
                yield return MouseClick(ButtonIn(FindFirstObjectByType<UIMainMenu>(),"ButtonNewGame"),"Mouse reopens the unmodified product roster");
                yield return Wait(()=>FindFirstObjectByType<CharacterSelectPanel>()?.GetComponentsInChildren<CharacterItem>().Length==3,"Reopened product roster has only Rowan Lyra and Kael");
            }
            finally
            {
                if(_resultNavigationMouse!=null)InputSystem.RemoveDevice(_resultNavigationMouse);_resultNavigationMouse=null;
                foreach(var device in native)InputSystem.EnableDevice(device);
                foreach(var fixture in fixtures)Destroy(fixture);
            }
        }
    }
}
