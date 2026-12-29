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
        private IEnumerator CheckEclipseUi()
        {
            string[] vi={"Lối Rễ Cổ","Phế Tích Nguyệt Ảnh","Đầm Rễ Chìm","Mỏ Tàn Hỏa","Khe Băng Vĩnh Dạ","Làng Giếng Đen","Thành Lõi Đồng","Thánh Đường Huyết Nguyệt","Vực Sao Tắt","Điện Nhật Thực"};
            string[] en={"Elderroot Path","Moonshade Ruins","Drownedroot Marsh","Cinderfall Quarry","Nightfrost Hollow","Blackwell Hamlet","Brassheart Citadel","Bloodmoon Cathedral","Starless Abyss","Eclipse Sanctum"};
            foreach(var font in new[]{EclipseTypography.BodyFont,EclipseTypography.TitleFont})
            {
                Require(font!=null,"Eclipse font resource is present");
                Require(font.HasCharacters(string.Join(" ",vi)+" Ắ Ằ Ẳ Ẵ Ặ Ế Ề Ể Ễ Ệ Ớ Ờ Ở Ỡ Ợ Ứ Ừ Ử Ữ Ự",out System.Collections.Generic.List<char> missing),"Eclipse font contains Vietnamese glyphs: "+missing);
            }
            foreach(string language in new[]{"vi","en"})
            {
                yield return SelectLanguage(language);
                for(int i=0;i<Levels.Length;i++)
                    Require(LanguageManager.GetLevelName(Levels[i])==(language=="vi"?vi[i]:en[i]),"Approved "+language+" stage name "+Levels[i]);
                yield return CaptureFrame("eclipse-menu-"+language);
            }
            var menu=FindFirstObjectByType<UIMainMenu>();
            Require(menu.GetComponentsInChildren<Image>().Any(i=>i.sprite!=null&&i.sprite.name=="EclipseEmblem"),"Approved Eclipse emblem is rendered by main menu");
            Click(ButtonIn(menu,"ButtonNewGame"));
            yield return Wait(()=>FindFirstObjectByType<CharacterSelectPanel>()!=null,"Eclipse character selection opens");
            yield return new WaitForSecondsRealtime(.5f);
            yield return CaptureFrame("eclipse-characters-en");
            var characters=FindFirstObjectByType<CharacterSelectPanel>();
            Require(characters.GetComponentsInChildren<CharacterItem>().Length==3 && characters.GetComponentsInChildren<CharacterItem>().All(item=>item.transform.Find("CharacterImage")?.GetComponent<Image>()?.sprite!=null),"Approved Oath roster renders all three real hero portraits");
            Click(ButtonIn(characters,"ButtonBack"));
            yield return WaitForMenu();
            yield return EnterRound(0,"Rowan",true);
            _round.PlayerStat.ModifyValue("HP",100000,true);_round.PlayerStat.ModifyValue("HP",100000);
            var banner=FindFirstObjectByType<BossArrivalBanner>();
            Require(banner!=null,"Boss arrival banner exists in game");
            foreach(string language in new[]{"vi","en"})
            {
                yield return SelectLanguage(language);
                for(int kind=0;kind<5;kind++)
                {
                    banner.Show(kind);
                    yield return new WaitForSecondsRealtime(.6f);
                    Require(banner.IsVisible&&banner.DisplayedKind==kind,"Eclipse banner visible "+language+" boss "+kind);
                    yield return CheckBossArrivalBanner(FindFirstObjectByType<EndlessBossDirector>(),kind,false);
                    foreach(var label in banner.GetComponentsInChildren<TMP_Text>())
                        Require(label.fontSharedMaterial.mainTexture==label.font.atlasTexture,"Banner text material uses the actual font atlas: "+label.name);
                    var group=banner.GetComponentInChildren<CanvasGroup>(true);
                    Require(group!=null&&!group.blocksRaycasts&&!group.interactable,"Banner does not intercept player input");
                    Require(banner.GetComponentsInChildren<Image>().Any(i=>i.name.Contains("Portrait")&&i.sprite!=null),"Boss portrait sprite is loaded "+kind);
                    yield return CaptureFrame("eclipse-boss-"+kind+"-"+language);
                    _round.Pause();float before=banner.ShownSeconds;
                    yield return new WaitForSecondsRealtime(.2f);
                    Require(Mathf.Abs(banner.ShownSeconds-before)<.001f,"Pause freezes boss banner timer");
                    _round.Resume();banner.Hide();
                }
            }
            yield return CaptureFrame("eclipse-gameplay");
        }
    }
}
