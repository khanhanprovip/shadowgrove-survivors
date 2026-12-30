using RGame.RoguelikeKit;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DATN.UI
{
    public static class HeroRosterLayout
    {
        public static void Apply(CharacterSelectPanel panel)
        {
            var list=panel.transform.Find("CharacterList") as RectTransform;if(list==null)return;
            ForestUI.StopLayout(list);
            var root=new GameObject("Oath_HeroRoster",typeof(RectTransform),typeof(Image),typeof(ScrollRect));
            root.transform.SetParent(panel.transform,false);ForestUI.Place(root.transform,.055f,.17f,.585f,.73f);
            var plate=root.GetComponent<Image>();plate.sprite=ForestUI.Art("Panel");plate.type=Image.Type.Sliced;plate.color=Color.white;
            var viewport=new GameObject("Viewport",typeof(RectTransform),typeof(Image),typeof(RectMask2D));viewport.transform.SetParent(root.transform,false);
            var view=(RectTransform)viewport.transform;ForestUI.Place(view,0,0,1,1);view.offsetMin=new Vector2(12,12);view.offsetMax=new Vector2(-28,-12);viewport.GetComponent<Image>().color=Color.clear;
            list.SetParent(view,false);list.anchorMin=new Vector2(0,1);list.anchorMax=Vector2.one;list.pivot=new Vector2(.5f,1);list.offsetMin=list.offsetMax=Vector2.zero;
            var grid=list.GetComponent<GridLayoutGroup>()??list.gameObject.AddComponent<GridLayoutGroup>();grid.enabled=true;grid.constraint=GridLayoutGroup.Constraint.FixedColumnCount;grid.constraintCount=2;grid.spacing=new Vector2(18,18);grid.padding=new RectOffset(4,4,4,4);grid.childAlignment=TextAnchor.UpperLeft;
            var fitter=list.GetComponent<ContentSizeFitter>()??list.gameObject.AddComponent<ContentSizeFitter>();fitter.enabled=true;fitter.horizontalFit=ContentSizeFitter.FitMode.Unconstrained;fitter.verticalFit=ContentSizeFitter.FitMode.PreferredSize;
            var scroll=root.GetComponent<ScrollRect>();scroll.content=list;scroll.viewport=view;scroll.horizontal=false;scroll.vertical=true;scroll.scrollSensitivity=45;scroll.movementType=ScrollRect.MovementType.Clamped;
            var bar=new GameObject("Scrollbar Vertical",typeof(RectTransform),typeof(Image),typeof(Scrollbar));bar.transform.SetParent(root.transform,false);
            var area=new GameObject("Sliding Area",typeof(RectTransform));area.transform.SetParent(bar.transform,false);ForestUI.Place(area.transform,0,0,1,1);
            var handle=ForestUI.Picture(area.transform,"Handle",null,0,0,1,1);handle.raycastTarget=true;
            var scrollbar=bar.GetComponent<Scrollbar>();scrollbar.handleRect=handle.rectTransform;scrollbar.targetGraphic=handle;scroll.verticalScrollbar=scrollbar;scroll.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.AutoHide;
            ForestUI.StyleScrollRect(scroll);
            var owner=list.GetComponent<OathHeroGrid>()??list.gameObject.AddComponent<OathHeroGrid>();owner.Scroll=scroll;
            var old=list.GetComponent<EclipseAdaptiveGrid>();if(old!=null)old.enabled=false;
            var detail=ForestUI.Picture(panel.transform,"Forest_HeroDetail","Panel",.61f,.17f,.945f,.73f);
            ForestUI.Picture(detail.transform,"Forest_HeroPreviewPortrait",null,.20f,.50f,.80f,.95f,true);
            ForestUI.Label(detail.transform,"Forest_HeroPreviewName","","",38,.07f,.425f,.93f,.51f,TextAlignmentOptions.Center,ForestUI.Gold,true);
            ForestUI.Label(detail.transform,"Forest_HeroPreviewRole","","",24,.07f,.35f,.93f,.425f,TextAlignmentOptions.Center,ForestUI.Muted);
            ForestUI.Label(detail.transform,"Forest_HeroPreviewPassive","","",23,.07f,.18f,.93f,.34f,color:ForestUI.Ink);
            ForestUI.Label(detail.transform,"Forest_HeroPreviewSignature","","",23,.07f,.035f,.93f,.175f,color:ForestUI.Muted);
            var details=panel.GetComponent<EclipseCharacterLayout>()??panel.gameObject.AddComponent<EclipseCharacterLayout>();details.Detail=detail.transform;
            ForestUI.Label(panel.transform,"Oath_RosterHint","Chọn người đồng hành · Cuộn để xem thêm","Choose a companion · Scroll for more",18,.06f,.13f,.58f,.165f,color:ForestUI.Muted);
        }

        public static void StyleCard(CharacterItem item)
        {
            var config=item.Config;var button=item.GetComponent<Button>();button.targetGraphic=item.BackgroundImage;ForestUI.ButtonStyle(button);
            item.BackgroundImage.sprite=ForestUI.Art("Card");item.BackgroundImage.type=Image.Type.Sliced;item.BackgroundImage.color=Color.white;item.BackgroundImage.raycastTarget=true;
            var deco=item.transform.Find("Image");if(deco!=null)deco.gameObject.SetActive(false);
            var portrait=item.transform.Find("CharacterImage").GetComponent<Image>();portrait.sprite=HeroRosterPresentation.Portrait(config);portrait.preserveAspect=true;portrait.raycastTarget=false;ForestUI.Place(portrait.transform,.035f,.08f,.35f,.92f);
            var name=item.transform.Find("CharacterName").GetComponent<TMP_Text>();EclipseTypography.Apply(name,true);name.fontSize=32;name.enableAutoSizing=true;name.fontSizeMin=22;name.fontSizeMax=32;name.color=ForestUI.Ink;name.alignment=TextAlignmentOptions.MidlineLeft;name.raycastTarget=false;ForestUI.Place(name.transform,.39f,.60f,.88f,.84f);
            ForestUI.Label(item.transform,"Oath_HeroRole",HeroRosterPresentation.Role(config,true),HeroRosterPresentation.Role(config,false),18,.39f,.39f,.94f,.59f,color:ForestUI.Muted);
            var skill=item.transform.Find("Skill");if(skill!=null){ForestUI.Place(skill,.39f,.18f,.48f,.37f);var icon=skill.GetComponent<Image>();if(icon!=null){icon.preserveAspect=true;icon.raycastTarget=false;}}
            ForestUI.Label(item.transform,"Oath_StarterName",HeroRosterPresentation.Weapon(config,true),HeroRosterPresentation.Weapon(config,false),19,.50f,.18f,.94f,.38f,color:ForestUI.Ink);
            ForestUI.Label(item.transform,"Oath_HeroRange",HeroRosterPresentation.Range(config,true),HeroRosterPresentation.Range(config,false),17,.39f,.035f,.94f,.17f,color:ForestUI.Gold);
            foreach(string old in new[]{"Forest_Role","Forest_HeroPassive","Forest_HeroSignature"}){var label=item.transform.Find(old);if(label!=null)label.gameObject.SetActive(false);}
            var row=item.GetComponent<EclipseCharacterRow>()??item.gameObject.AddComponent<EclipseCharacterRow>();row.Item=item;
        }
    }
}
