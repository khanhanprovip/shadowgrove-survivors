using System;
using System.Collections;
using System.Linq;
using DATN.UI;
using RGame.RoguelikeKit;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DATN.Trial
{
    public sealed partial class DatnRegression
    {
        IEnumerator CheckPanelLayout()
        {
            foreach(string language in new[]{"vi","en"})
            {
                yield return SelectLanguage(language);
                Click(ButtonIn(FindFirstObjectByType<UIMainMenu>(),"ButtonPowerUp"));
                yield return Wait(()=>FindFirstObjectByType<PowerUpPanel>()!=null,"Power panel opens for layout review");
                yield return new WaitForSecondsRealtime(.4f);Canvas.ForceUpdateCanvases();
                var powers=FindFirstObjectByType<PowerUpPanel>();
                var cards=powers.GetComponentsInChildren<PowerUpAttributeUpgrade>();
                var container=(RectTransform)powers.transform.Find("CharacterList");
                Require(cards.Length==14,"All fourteen permanent upgrades are present");
                foreach(var card in cards)
                {
                    PanelContains((RectTransform)card.transform,container,"Permanent tile fits its grid: "+card.name);
                    CheckRankDisplay(card);
                }
                var candidate=cards.FirstOrDefault(c=>c.CurrentLevel<c.MaximumLevel);
                if(candidate!=null)
                {
                    Require(!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DATN_TEST_PROFILE_DIR")),"Purchase probe uses an isolated QA profile");
                    var attr=(AttributeSO)typeof(PowerUpAttributeUpgrade).GetField("mAttributeSo",Private).GetValue(candidate);
                    attr.SetAttribute("GoldCount",10000);
                    var pointer=PointerAt(candidate.transform);var hits=Raycast(pointer);
                    Require(hits.Count>0,"Permanent tile receives pointer selection");
                    ExecuteEvents.ExecuteHierarchy(hits[0].gameObject,pointer,ExecuteEvents.pointerDownHandler);
                    int before=candidate.CurrentLevel;
                    var purchase=powers.GetComponentInChildren<PowerUpDescription>().GetComponentInChildren<Button>();
                    yield return Wait(()=>CanClick(purchase),"Upgrade purchase button receives input");Click(purchase);
                    yield return null;yield return null;
                    Require(candidate.CurrentLevel==before+1,"Real purchase advances exactly one displayed rank");CheckRankDisplay(candidate);
                }
                yield return CaptureFrame("panels-powers-"+language);
                Click(ButtonIn(powers,"Button Close"));yield return null;

                Click(ButtonIn(FindFirstObjectByType<UIMainMenu>(),"ButtonNewGame"));
                yield return Wait(()=>FindFirstObjectByType<CharacterSelectPanel>()?.GetComponentsInChildren<CharacterItem>().Length==3,"Character roster opens");
                yield return new WaitForSecondsRealtime(.4f);Canvas.ForceUpdateCanvases();
                var heroes=FindFirstObjectByType<CharacterSelectPanel>();
                foreach(var hero in heroes.GetComponentsInChildren<CharacterItem>())
                {
                    PanelContains((RectTransform)hero.transform,(RectTransform)heroes.transform.Find("CharacterList"),"Hero row fits its container");
                    Click(hero.GetComponent<Button>());yield return null;yield return null;
                    var mark=hero.transform.Find("Eclipse_SelectedCheck") as RectTransform;
                    Require(mark!=null&&mark.gameObject.activeInHierarchy,"Selected hero has a visible selection seal");
                    Require(Mathf.Abs(mark.rect.width-mark.rect.height)<.1f&&mark.rect.width<=20,"Selection seal keeps compact square proportions");
                    PanelContains(mark,(RectTransform)hero.transform,"Selection seal stays inside hero row");
                }
                yield return CaptureFrame("panels-heroes-"+language);
                Click(ButtonIn(heroes,"ButtonConfirm"));
                yield return Wait(()=>FindFirstObjectByType<LevelSelectPanel>()?.GetComponentsInChildren<LevelItem>().Length==10,"Stage atlas opens");
                yield return new WaitForSecondsRealtime(.4f);Canvas.ForceUpdateCanvases();
                var levels=FindFirstObjectByType<LevelSelectPanel>();var scroll=levels.GetComponentInChildren<ScrollRect>();
                Require(!scroll.horizontal&&scroll.vertical,"Stage atlas only scrolls vertically");
                var items=levels.GetComponentsInChildren<LevelItem>();
                var first=new Vector3[4];var second=new Vector3[4];var third=new Vector3[4];
                ((RectTransform)items[0].transform).GetWorldCorners(first);((RectTransform)items[1].transform).GetWorldCorners(second);((RectTransform)items[2].transform).GetWorldCorners(third);
                Require(Mathf.Abs(first[1].y-second[1].y)<2&&Mathf.Abs(first[1].y-third[1].y)<2&&first[2].x<second[0].x&&second[2].x<third[0].x,"Stage atlas renders three separate columns on the first row");
                foreach(var item in items)PanelContains((RectTransform)item.transform,scroll.viewport,"Stage card has no horizontal clipping",horizontalOnly:true);
                var bar=scroll.verticalScrollbar;
                Require(bar!=null&&((RectTransform)bar.transform).rect.width<=12,"Scrollbar is slim");
                var v=new Vector3[4];var b=new Vector3[4];scroll.viewport.GetWorldCorners(v);((RectTransform)bar.transform).GetWorldCorners(b);
                Require(v[2].x<b[0].x,"Scrollbar has its own gutter outside the cards");
                scroll.verticalNormalizedPosition=1;yield return null;
                var drag=PointerAt(items[0].transform);var dragHits=Raycast(drag);
                ExecuteEvents.ExecuteHierarchy(dragHits[0].gameObject,drag,ExecuteEvents.beginDragHandler);
                drag.position+=new Vector2(150,0);drag.delta=new Vector2(150,0);
                ExecuteEvents.ExecuteHierarchy(dragHits[0].gameObject,drag,ExecuteEvents.dragHandler);
                ExecuteEvents.ExecuteHierarchy(dragHits[0].gameObject,drag,ExecuteEvents.endDragHandler);
                yield return null;
                Require(Mathf.Abs(scroll.content.anchoredPosition.x)<.1f,"Horizontal drag cannot cut the left side of stage names");
                yield return CaptureFrame("panels-stages-top-"+language);
                for(int i=0;i<items.Length;i++)
                {
                    scroll.StopMovement();scroll.verticalNormalizedPosition=1f-i/(items.Length-1f);Canvas.ForceUpdateCanvases();yield return null;
                    Require(CanClick(items[i].GetComponent<Button>()),"Stage card receives clicks: "+items[i].Config.name);
                    Click(items[i].GetComponent<Button>());
                }
                yield return CaptureFrame("panels-stages-bottom-"+language);
                Click(ButtonIn(levels,"ButtonBack"));yield return null;
                Click(ButtonIn(FindFirstObjectByType<CharacterSelectPanel>(),"ButtonBack"));yield return null;
            }
        }
        void CheckRankDisplay(PowerUpAttributeUpgrade card)
        {
            var root=card.transform.Find("Item");var pips=root.Find("Eclipse_Ranks").GetComponentsInChildren<Image>();
            var label=root.Find("Eclipse_RankCount").GetComponent<TMP_Text>();
            Require(pips.Length==card.MaximumLevel,"Rank display shows every purchasable rank");
            Require(pips.Count(p=>p.color==ForestUI.Gold)==card.CurrentLevel,"Bright rank segments match the actual purchased level");
            Require(label.text==card.CurrentLevel+" / "+card.MaximumLevel,"Rank counter shows purchased / maximum");
            Require(!root.Find("Level").gameObject.activeSelf,"Legacy red ticks and yellow squares are hidden");
        }
        void PanelContains(RectTransform inner,RectTransform outer,string detail,bool horizontalOnly=false)
        {
            var a=new Vector3[4];var b=new Vector3[4];inner.GetWorldCorners(a);outer.GetWorldCorners(b);
            Require(a.All(p=>p.x>=b[0].x-1&&p.x<=b[2].x+1&&(horizontalOnly||p.y>=b[0].y-1&&p.y<=b[2].y+1)),detail);
        }
    }
}
