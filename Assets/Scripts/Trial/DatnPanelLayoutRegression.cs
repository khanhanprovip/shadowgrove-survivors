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
                var walletCoin=powers.transform.Find("Gold/GoldIcon").GetComponent<Image>();
                var costCoin=powers.transform.Find("Description/GlodIcon").GetComponent<Image>();
                Require(walletCoin.sprite==ForestUI.Art("CurrencyCoin")&&costCoin.sprite==walletCoin.sprite&&walletCoin.sprite!=null,"Shop wallet and price share the canonical gold coin");
                Require(walletCoin.preserveAspect&&costCoin.preserveAspect,"Currency coins preserve their original aspect");
                Require(powers.transform.Find("Forest_Camp").GetComponent<Image>().sprite==ForestUI.Art("EclipseEmblem"),"Shop decoration is the game's tree/eclipse emblem");
                foreach(var card in cards)
                {
                    var pointer=PointerAt(card.transform);var hits=Raycast(pointer);
                    ExecuteEvents.ExecuteHierarchy(hits[0].gameObject,pointer,ExecuteEvents.pointerDownHandler);yield return null;
                    var detail=powers.transform.Find("Description");
                    Require(detail.Find("Eclipse_Comparison")!=null&&!string.IsNullOrWhiteSpace(detail.Find("Eclipse_Comparison").GetComponent<TMP_Text>().text),"Selected upgrade exposes the real purchased/next bonus: "+card.name);
                    var buy=detail.GetComponentInChildren<Button>();
                    Require(buy.interactable==(card.CurrentLevel<card.MaximumLevel),"Upgrade action follows maximum-rank state: "+card.name);
                    Require(buy.GetComponentInChildren<TMP_Text>(true).text==(card.CurrentLevel<card.MaximumLevel?(language=="vi"?"NÂNG CẤP":"UPGRADE"):(language=="vi"?"ĐÃ TỐI ĐA":"FULLY UPGRADED")),"Purchase button clearly labels its available/maxed state: "+card.name);
                    Require(costCoin.gameObject.activeSelf==(card.CurrentLevel<card.MaximumLevel),"Maxed upgrades hide their price coin: "+card.name);
                }
                var candidate=cards.FirstOrDefault(c=>c.CurrentLevel<c.MaximumLevel);
                if(candidate!=null)
                {
                    Require(!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DATN_TEST_PROFILE_DIR")),"Purchase probe uses an isolated QA profile");
                    var attr=(AttributeSO)typeof(PowerUpAttributeUpgrade).GetField("mAttributeSo",Private).GetValue(candidate);
                    var updateGold=(RGame.Framework.VoidEventChannelSO)typeof(PowerUpAttributeUpgrade).GetField("mUpdateGoldUI",Private).GetValue(candidate);
                    var pointer=PointerAt(candidate.transform);var hits=Raycast(pointer);
                    Require(hits.Count>0,"Permanent tile receives pointer selection");
                    ExecuteEvents.ExecuteHierarchy(hits[0].gameObject,pointer,ExecuteEvents.pointerDownHandler);
                    int before=candidate.CurrentLevel;
                    var description=powers.GetComponentInChildren<PowerUpDescription>();
                    var purchase=description.GetComponentInChildren<Button>();
                    int cost=(int)typeof(PowerUpDescription).GetField("currentCost",Private).GetValue(description);
                    attr.SetAttribute("GoldCount",cost-1);updateGold.RaiseEvent();
                    yield return Wait(()=>CanClick(purchase),"Insufficient-gold upgrade button still receives input");Click(purchase);
                    yield return null;yield return null;
                    var notice=powers.transform.Find("Eclipse_InsufficientGold");
                    Require(notice!=null&&notice.gameObject.activeInHierarchy,"Insufficient gold produces a visible notice");
                    var message=notice.GetComponentInChildren<TMP_Text>();
                    Require(message.text==(language=="vi"?"Không đủ vàng để nâng cấp.\nCần thêm 1 vàng.":"Not enough gold to upgrade.\nYou need 1 more gold."),"Notice localizes the exact missing gold amount");
                    Require(candidate.CurrentLevel==before&&attr.GoldCount==cost-1,"Rejected purchase preserves both gold and upgrade rank");
                    Require(notice.GetComponentsInChildren<Graphic>().All(g=>!g.raycastTarget),"Gold notice does not intercept menu input");
                    PanelContains((RectTransform)notice,(RectTransform)powers.transform,"Gold notice stays within the screen");
                    yield return CaptureFrame("insufficient-gold-"+language);
                    Click(purchase);yield return null;
                    Require(powers.transform.GetComponentsInChildren<Transform>(true).Count(t=>t.name=="Eclipse_InsufficientGold")==1,"Repeated rejected purchases reuse one notice");
                    yield return new WaitForSecondsRealtime(4.2f);
                    Require(!notice.gameObject.activeSelf,"Gold notice dismisses automatically");
                    attr.SetAttribute("GoldCount",0);updateGold.RaiseEvent();Click(purchase);yield return null;
                    Require(notice.gameObject.activeSelf&&message.text.Contains(cost.ToString()),"Zero gold refreshes the missing amount and reopens the notice");
                    attr.SetAttribute("GoldCount",cost);updateGold.RaiseEvent();
                    yield return Wait(()=>CanClick(purchase),"Upgrade purchase button receives input");Click(purchase);
                    yield return null;yield return null;
                    Require(candidate.CurrentLevel==before+1,"Real purchase advances exactly one displayed rank");CheckRankDisplay(candidate);
                    Require(attr.GoldCount==0,"Exact-cost purchase deducts gold once");
                    Require(!notice.gameObject.activeSelf,"Successful purchase clears the insufficient-gold notice");
                }
                yield return CaptureFrame("panels-powers-"+language);
                Click(ButtonIn(powers,"Button Close"));yield return null;

                Click(ButtonIn(FindFirstObjectByType<UIMainMenu>(),"ButtonNewGame"));
                yield return Wait(()=>FindFirstObjectByType<CharacterSelectPanel>()?.GetComponentsInChildren<CharacterItem>().Length==3,"Character roster opens");
                yield return new WaitForSecondsRealtime(.4f);Canvas.ForceUpdateCanvases();
                var heroes=FindFirstObjectByType<CharacterSelectPanel>();
                foreach(var hero in heroes.GetComponentsInChildren<CharacterItem>())
                {
                    PanelContains((RectTransform)hero.transform,(RectTransform)heroes.GetComponentInChildren<OathHeroGrid>().transform,"Hero row fits its container");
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
                Require(bar!=null&&((RectTransform)bar.transform).rect.width<=24,"Oath scrollbar stays within its 24-reference-pixel interaction gutter");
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
