using System;
using System.Collections.Generic;
using System.Linq;
using DATN.Localization;
using DATN.Trial;
using RGame.RoguelikeKit;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace DATN.UI
{
    // Presentation only: retain the kit's serialized references and callbacks.
    public static class ForestUI
    {
        // Approved Oath direction: charcoal-green stone, ivory and antique gold.
        public static readonly Color Dark = new(17f/255f,22f/255f,18f/255f);
        public static readonly Color Surface = new(25f/255f,31f/255f,24f/255f);
        public static readonly Color Ink = new(238f/255f,229f/255f,207f/255f);
        public static readonly Color Muted = new(163f/255f,181f/255f,151f/255f);
        public static readonly Color Gold = new(210f/255f,177f/255f,108f/255f);
        public static readonly Color Line = new(93f/255f,83f/255f,55f/255f);
        private static readonly Dictionary<string,Sprite> Cache = new();
        public static readonly string[] LevelKeys = { "TrialLevel","LV2_MoonlitRuins","LV3_SunkenMarsh","LV4_AshenQuarry","LV5_FrostHollow","LV6_CursedVillage","LV7_ClockworkCitadel","LV8_CrimsonCathedral","LV9_EndlessAbyss","LV10_EclipseThrone" };
        public static string Tr(string vi,string en) => LanguageManager.GetCurrentCode()=="vi"?vi:en;
        public static Sprite Art(string key)
        {
            if(string.IsNullOrEmpty(key)) return null;
            if(Cache.TryGetValue(key,out var s))return s;
            if(key=="Forest"||key=="Panel"||key=="Button"||key=="Primary"||key=="Card")
            {
                s=Resources.Load<Sprite>("SGOath/"+(key=="Forest"?"Sanctuary":key));
                if(s!=null){Cache.Add(key,s);return s;}
            }
            s=Resources.Load<Sprite>("SGJade/"+key);
            if(s!=null){Cache.Add(key,s);return s;}
            var t=Resources.Load<Texture2D>("SGForest/"+key); if(t==null)return null;
            s=Sprite.Create(t,new Rect(0,0,t.width,t.height),Vector2.one*.5f,100,0,SpriteMeshType.FullRect);s.name="SGForest_"+key;Cache.Add(key,s);return s;
        }
        public static void Currency(Transform target)
        {
            var image=target!=null?target.GetComponent<Image>():null;
            if(image==null)return;
            var coin=Art("CurrencyCoin");if(coin!=null)image.sprite=coin;image.type=Image.Type.Simple;
            image.color=Color.white;image.preserveAspect=true;
        }
        public static Sprite LevelArt(string key)=>Art("Level"+Mathf.Max(0,Array.IndexOf(LevelKeys,key)));
        private static Sprite White
        {
            get { if(!Cache.TryGetValue("White",out var s)){s=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,1,1),Vector2.one*.5f,100,0,SpriteMeshType.FullRect);Cache["White"]=s;}return s; }
        }
        public static Sprite WhiteSprite => White;
        public static Sprite HeroArt(string hero)
        {
            var jade=Resources.Load<Sprite>("SGJade/"+hero);if(jade!=null)return jade;
            string key="Portrait_"+hero;if(Cache.TryGetValue(key,out var sprite))return sprite;
            var texture=Resources.Load<Texture2D>("SGForest/"+hero);if(texture==null)return null;
            texture.filterMode=FilterMode.Point;
            sprite=Sprite.Create(texture,new Rect(0,texture.height-96,96,96),Vector2.one*.5f,100,0,SpriteMeshType.FullRect);Cache[key]=sprite;return sprite;
        }
        public static void Place(Transform t,float x0,float y0,float x1,float y1)
        {
            if(t is not RectTransform r)return;
            r.anchorMin=new Vector2(x0,y0);r.anchorMax=new Vector2(x1,y1);r.offsetMin=r.offsetMax=Vector2.zero;r.pivot=Vector2.one*.5f;r.localScale=Vector3.one;
        }
        public static void StopLayout(Transform t)
        {
            foreach(var l in t.GetComponents<LayoutGroup>())l.enabled=false;
            foreach(var f in t.GetComponents<ContentSizeFitter>())f.enabled=false;
        }
        public static Image Picture(Transform p,string name,string key,float x0,float y0,float x1,float y1,bool aspect=false)
        {
            var t=p.Find(name);if(t==null){var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));go.transform.SetParent(p,false);t=go.transform;}
            var i=t.GetComponent<Image>();i.sprite=Art(key);i.color=Color.white;i.type=i.sprite!=null&&i.sprite.border.sqrMagnitude>0?Image.Type.Sliced:Image.Type.Simple;i.preserveAspect=aspect;i.raycastTarget=false;Place(t,x0,y0,x1,y1);return i;
        }
        public static TMP_Text Label(Transform p,string name,string vi,string en,float size,float x0,float y0,float x1,float y1,TextAlignmentOptions align=TextAlignmentOptions.MidlineLeft,Color? color=null,bool title=false)
        {
            var t=p.Find(name);if(t==null){var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(TextMeshProUGUI));go.transform.SetParent(p,false);t=go.transform;}
            var l=t.GetComponent<TMP_Text>();EclipseTypography.Apply(l,title);l.fontSize=size;l.enableAutoSizing=true;l.fontSizeMin=size*.72f;l.fontSizeMax=size;l.color=color??Ink;l.alignment=align;l.raycastTarget=false;l.text=Tr(vi,en);
            var b=t.GetComponent<ForestText>()??t.gameObject.AddComponent<ForestText>();b.Vietnamese=vi;b.English=en;Place(t,x0,y0,x1,y1);return l;
        }
        public static void ButtonStyle(Button b,bool primary=false)
        {
            if(b==null)return;
            if(b.TryGetComponent<Image>(out var i)){i.sprite=Art(primary?"Primary":"Button");i.type=Image.Type.Sliced;i.preserveAspect=false;i.color=Color.white;}
            b.transition=Selectable.Transition.ColorTint;
            var c=b.colors;c.normalColor=Color.white;c.selectedColor=new Color(1.12f,1.10f,.94f);c.highlightedColor=new Color(1.22f,1.18f,1.02f);c.pressedColor=new Color(.75f,.67f,.46f);c.disabledColor=primary?new Color(.80f,.80f,.80f,1f):new Color(.48f,.47f,.40f,.72f);c.fadeDuration=.12f;b.colors=c;
            var effect=b.transform.Find("SelectEffect");if(effect!=null)effect.gameObject.SetActive(false);
            foreach(var l in b.GetComponentsInChildren<TMP_Text>(true)){EclipseTypography.Apply(l);l.color=primary?Dark:Ink;l.enableAutoSizing=true;l.fontSizeMin=20;l.fontSizeMax=28;l.alignment=TextAlignmentOptions.Center;l.raycastTarget=false;Place(l.transform,.04f,.05f,.96f,.95f);}
            foreach(var l in b.GetComponentsInChildren<Text>(true)){l.color=primary?Dark:Ink;l.resizeTextForBestFit=true;l.resizeTextMinSize=20;l.resizeTextMaxSize=28;l.alignment=TextAnchor.MiddleCenter;l.raycastTarget=false;Place(l.transform,.04f,.05f,.96f,.95f);}
        }
        public static Button NewButton(Transform p,string name,string vi,string en,UnityAction action,float x0,float y0,float x1,float y1,bool primary=false)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Image),typeof(Button));go.transform.SetParent(p,false);Place(go.transform,x0,y0,x1,y1);var b=go.GetComponent<Button>();b.onClick.AddListener(action);Label(go.transform,"Forest_Label",vi,en,28,0,0,1,1,TextAlignmentOptions.Center);ButtonStyle(b,primary);return b;
        }
        private static bool First(Component c){if(c.GetComponent<ForestLayout>()!=null)return false;c.gameObject.AddComponent<ForestLayout>();return true;}
        public static void Background(Transform p,bool dim=true)
        {
            var old=p.Find("BG");if(old!=null)old.gameObject.SetActive(false);
            var background=Picture(p,"Forest_Background","Forest",0,0,1,1);background.transform.SetAsFirstSibling();
            if(background.GetComponent<UiCoverImage>()==null)background.gameObject.AddComponent<UiCoverImage>();
            if(!dim)return;
            var shade=Picture(p,"Forest_Shade",null,0,0,1,1);shade.color=new Color(Dark.r,Dark.g,Dark.b,.52f);shade.raycastTarget=true;shade.transform.SetSiblingIndex(1);
        }
        private static void Header(Transform p,string vi,string en,string noteVi,string noteEn)
        {
            Label(p,"Forest_Chapter","SHADOWGROVE · RỪNG CỔ","SHADOWGROVE · ANCIENT FOREST",18,.04f,.925f,.70f,.97f,color:Muted);
            Label(p,"Forest_Title",vi,en,46,.14f,.79f,.86f,.86f,TextAlignmentOptions.Center,Ink,true);
            Label(p,"Forest_Subtitle",noteVi,noteEn,22,.12f,.745f,.88f,.79f,TextAlignmentOptions.Center,Muted);
        }
        private static void Existing(Button b,string vi,string en,float x0,float y0,float x1,float y1,bool primary=false)
        {
            Place(b.transform,x0,y0,x1,y1);
            foreach(var localizer in b.GetComponentsInChildren<UnityEngine.Localization.Components.LocalizeStringEvent>(true))localizer.enabled=false;
            var l=b.GetComponentInChildren<TMP_Text>(true);if(l==null)l=Label(b.transform,"Forest_Label",vi,en,28,0,0,1,1,TextAlignmentOptions.Center);
            else{l.text=Tr(vi,en);var bind=l.GetComponent<ForestText>()??l.gameObject.AddComponent<ForestText>();bind.Vietnamese=vi;bind.English=en;}ButtonStyle(b,primary);
        }
        private static void Footer(Component p)
        {
            foreach(var b in p.GetComponentsInChildren<Button>(true)){
                if(b.name.Trim()=="ButtonBack")Existing(b,"QUAY LẠI","BACK",.06f,.06f,.23f,.125f);
                if(b.name.Trim()=="ButtonConfirm")Existing(b,"XÁC NHẬN","CONFIRM",.77f,.06f,.94f,.125f,true);}
        }
        private static void Close(Component p)
        {
            var wrapper=p.transform.Find("ButtonClose");if(wrapper==null)return;Place(wrapper,.77f,.05f,.94f,.12f);
            foreach(var i in wrapper.GetComponentsInChildren<Image>(true))if(i.GetComponent<Button>()==null)i.enabled=false;
            var b=wrapper.GetComponentInChildren<Button>(true);
            if(b!=null)
            {
                if(b.transform==wrapper)Existing(b,"LƯU VÀ ĐÓNG","SAVE & CLOSE",.77f,.05f,.94f,.12f,true);
                else Existing(b,"LƯU VÀ ĐÓNG","SAVE & CLOSE",0,0,1,1,true);
            }
        }
        public static void Refresh()
        {
            foreach(var p in UnityEngine.Object.FindObjectsByType<UIMainMenu>(FindObjectsSortMode.None))if(First(p))Menu(p);
            foreach(var p in UnityEngine.Object.FindObjectsByType<CharacterSelectPanel>(FindObjectsSortMode.None))if(p.GetComponentsInChildren<CharacterItem>().Length>0&&First(p))Characters(p);
            foreach(var i in UnityEngine.Object.FindObjectsByType<CharacterItem>(FindObjectsSortMode.None))if(First(i))CharacterCard(i);
            foreach(var p in UnityEngine.Object.FindObjectsByType<LevelSelectPanel>(FindObjectsSortMode.None))if(p.GetComponentsInChildren<LevelItem>().Length>0&&First(p))Levels(p);
            foreach(var i in UnityEngine.Object.FindObjectsByType<LevelItem>(FindObjectsSortMode.None))if(First(i))LevelCard(i);
            foreach(var p in UnityEngine.Object.FindObjectsByType<SettingPanel>(FindObjectsSortMode.None))if(First(p))Settings(p);
            foreach(var p in UnityEngine.Object.FindObjectsByType<PowerUpPanel>(FindObjectsSortMode.None))if(p.GetComponentsInChildren<PowerUpAttributeUpgrade>().Length>0&&First(p))Powers(p);
            foreach(var p in UnityEngine.Object.FindObjectsByType<MainPanel>(FindObjectsSortMode.None))if(First(p))Hud(p);
            foreach(var p in UnityEngine.Object.FindObjectsByType<UpgradeSkillPanel>(FindObjectsSortMode.None))if(First(p))Upgrade(p);
            foreach(var p in UnityEngine.Object.FindObjectsByType<TreasurePanel>(FindObjectsSortMode.None))if(First(p)){var bg=p.GetComponent<Image>();if(bg!=null){bg.sprite=Art("Panel");bg.color=Color.white;bg.type=Image.Type.Sliced;}var buttons=p.GetComponentsInChildren<Button>(true);for(int n=0;n<buttons.Length;n++)ButtonStyle(buttons[n],n==0);}
            var pause=GameObject.Find("TrialPausePanel");if(pause!=null&&First(pause.transform))Pause(pause.transform);
            var lang=GameObject.Find("LangButton");if(lang!=null&&First(lang.transform)){ButtonStyle(lang.GetComponent<Button>());Place(lang.transform,.935f,.925f,.985f,.975f);}
            RefreshScrollControls();
        }
        private static void Menu(UIMainMenu p)
        {
            Background(p.transform,false);
            var shade=Picture(p.transform,"Forest_MenuShade",null,0,0,1,1);shade.color=new Color(Dark.r,Dark.g,Dark.b,.30f);shade.transform.SetSiblingIndex(1);
            Label(p.transform,"Forest_Tag","SHADOWGROVE · RỪNG CỔ","SHADOWGROVE · ANCIENT FOREST",18,.04f,.925f,.7f,.97f,color:Muted);
            Picture(p.transform,"Oath_BrandSeal","EclipseEmblem",.012f,.925f,.036f,.97f,true);
            Picture(p.transform,"Oath_MenuLogo","Logo",.27f,.58f,.73f,.87f,true);
            Label(p.transform,"Forest_Copy","Bước vào rừng cổ. Viết tiếp cuộc sinh tồn.","Enter the ancient forest. Survive what wakes within.",23,.22f,.525f,.78f,.575f,TextAlignmentOptions.Center,Muted);
            var continueObject=new GameObject("ButtonContinueRun",typeof(RectTransform),typeof(Image),typeof(Button),typeof(RunContinueButton));continueObject.transform.SetParent(p.transform,false);
            var continueButton=continueObject.GetComponent<Button>();continueButton.targetGraphic=continueObject.GetComponent<Image>();
            Existing(continueButton,"TIẾP TỤC HÀNH TRÌNH","CONTINUE JOURNEY",.31f,.425f,.69f,.50f,true);
            continueButton.onClick.AddListener(()=>UnityEngine.Object.FindFirstObjectByType<UIMenuManager>()?.ContinueSavedRun());
            var group=p.transform.Find("PanelButtons");if(group!=null){StopLayout(group);Place(group,0,0,1,1);}
            foreach(var b in p.GetComponentsInChildren<Button>(true)){
                if(b.name=="ButtonNewGame")Existing(b,"HÀNH TRÌNH MỚI","NEW JOURNEY",.31f,.34f,.493f,.405f);
                if(b.name=="ButtonPowerUp")Existing(b,"NÂNG CẤP VĨNH VIỄN","PERMANENT UPGRADES",.507f,.34f,.69f,.405f);
                if(b.name=="ButtonSetting")Existing(b,"CÀI ĐẶT","SETTINGS",.31f,.255f,.493f,.32f);
                if(b.name=="ButtonExit")Existing(b,"THOÁT GAME","QUIT GAME",.507f,.255f,.69f,.32f);}
            Label(p.transform,"Forest_Footer","MƯỜI VÙNG ĐẤT · MỘT CUỘC SĂN\nSinh tồn · Vô tận · Liên chiến boss","TEN LANDS · ONE HUNT\nSurvival · Endless · Boss Rush",21,.24f,.105f,.76f,.205f,TextAlignmentOptions.Center,Muted);
            Label(p.transform,"Oath_MenuBottom","Rừng cổ không ngủ yên.","The old forest never sleeps.",17,.25f,.035f,.75f,.075f,TextAlignmentOptions.Center,Muted);
        }

        private static void Characters(CharacterSelectPanel p)
        {
            Background(p.transform);Header(p.transform,"Chọn người kề vai","Choose your companion","Ba kẻ lữ hành. Một khu rừng chưa có lối về.","Three wanderers. One forest without a way home.");Footer(p);
            var list=p.transform.Find("CharacterList");if(list==null)return;StopLayout(list);Place(list,.085f,.15f,.915f,.735f);
            // Stretch cells across the actual canvas: equal portrait cards at every supported aspect ratio.
            var grid=list.GetComponent<GridLayoutGroup>()??list.gameObject.AddComponent<GridLayoutGroup>();grid.enabled=true;grid.constraint=GridLayoutGroup.Constraint.FixedColumnCount;grid.constraintCount=3;grid.spacing=new Vector2(28,0);grid.padding=new RectOffset();grid.childAlignment=TextAnchor.UpperCenter;
            var fit=list.GetComponent<OathHeroGrid>()??list.gameObject.AddComponent<OathHeroGrid>();
            var adaptive=list.GetComponent<EclipseAdaptiveGrid>();if(adaptive!=null)adaptive.enabled=false;
            var details=p.GetComponent<EclipseCharacterLayout>()??p.gameObject.AddComponent<EclipseCharacterLayout>();details.Detail=null;
            var detail=p.transform.Find("Forest_HeroDetail");if(detail!=null)detail.gameObject.SetActive(false);
        }

        private static void CharacterCard(CharacterItem i)
        {
            var button=i.GetComponent<Button>();if(button!=null){button.targetGraphic=i.BackgroundImage;ButtonStyle(button);}
            i.BackgroundImage.sprite=Art("Card");i.BackgroundImage.type=Image.Type.Sliced;i.BackgroundImage.color=Color.white;i.BackgroundImage.raycastTarget=true;
            var deco=i.transform.Find("Image");if(deco!=null)deco.gameObject.SetActive(false);
            var title=i.transform.Find("CharacterName");string hero=title.GetComponent<TMP_Text>().text;
            Place(i.transform.Find("CharacterImage"),.12f,.45f,.88f,.91f);
            var portrait=i.transform.Find("CharacterImage")?.GetComponent<Image>();if(portrait!=null){portrait.preserveAspect=true;portrait.sprite=HeroArt(hero);portrait.raycastTarget=false;}
            Place(title,.06f,.365f,.94f,.465f);var text=title.GetComponent<TMP_Text>();EclipseTypography.Apply(text,true);text.fontSize=42;text.enableAutoSizing=true;text.fontSizeMin=30;text.fontSizeMax=42;text.color=Ink;text.alignment=TextAlignmentOptions.Center;text.raycastTarget=false;
            var skill=i.transform.Find("Skill");Place(skill,.13f,.235f,.25f,.32f);if(skill!=null){var image=skill.GetComponent<Image>();if(image!=null){image.preserveAspect=true;image.raycastTarget=false;}}
            bool rowan=hero=="Rowan",lyra=hero=="Lyra";
            Label(i.transform,"Oath_HeroRole",rowan?"CẬN CHIẾN":lyra?"PHÁP THUẬT":"TẦM XA",rowan?"MELEE":lyra?"MAGIC":"RANGED",19,.08f,.91f,.92f,.97f,TextAlignmentOptions.Center,Gold);
            Label(i.transform,"Forest_Role",rowan?"Chiến binh rừng cổ":lyra?"Pháp sư nhật thực":"Xạ thủ cơ động",rowan?"Old-growth warden":lyra?"Eclipse arcanist":"Mobile ranger",20,.05f,.315f,.95f,.37f,TextAlignmentOptions.Center,Muted);
            Label(i.transform,"Oath_StarterName",rowan?"Nhát Chém Gai":lyra?"Cầu Bóng Đêm":"Tên Tàn Lửa",rowan?"Thorn Cleave":lyra?"Dark Orb":"Ember Arrow",22,.28f,.23f,.94f,.32f,color:Ink);
            var passive=Label(i.transform,"Forest_HeroPassive",HeroLocalization.SelectionPassiveCopy(hero,true),HeroLocalization.SelectionPassiveCopy(hero,false),20,.07f,.10f,.93f,.225f,TextAlignmentOptions.Center,Muted);passive.gameObject.SetActive(true);
            var signature=i.transform.Find("Forest_HeroSignature");if(signature!=null)signature.gameObject.SetActive(false);
            Label(i.transform,"Oath_HeroRange",rowan?"TẦM ĐÁNH 2,2":lyra?"TẦM ĐÁNH 7":"TẦM ĐÁNH 10,5",rowan?"RANGE 2.2":lyra?"RANGE 7":"RANGE 10.5",17,.07f,.025f,.93f,.09f,TextAlignmentOptions.Center,Gold);
            var row=i.GetComponent<EclipseCharacterRow>()??i.gameObject.AddComponent<EclipseCharacterRow>();row.Item=i;
        }

        private static void Levels(LevelSelectPanel p)
        {
            Background(p.transform);Header(p.transform,"Chọn vùng đất","Choose a land","Mỗi vùng đất là một thử thách khác nhau.","Every land holds a different challenge.");Footer(p);
            var s=p.GetComponentInChildren<ScrollRect>(true);if(s==null)return;Place(s.transform,.045f,.155f,.665f,.72f);
            s.horizontal=false;s.vertical=true;
            if(s.horizontalScrollbar!=null){s.horizontalScrollbar.gameObject.SetActive(false);s.horizontalScrollbar=null;}
            s.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.Permanent;
            var viewport=s.viewport;if(viewport!=null){Place(viewport,0,0,1,1);viewport.offsetMax=new Vector2(-28,0);var mask=viewport.GetComponent<Image>();if(mask!=null){mask.color=Color.white;mask.raycastTarget=true;}var stencil=viewport.GetComponent<Mask>();if(stencil!=null)stencil.showMaskGraphic=false;}
            StopLayout(s.content);
            var oldVertical=s.content.GetComponent<VerticalLayoutGroup>()??s.content.gameObject.AddComponent<VerticalLayoutGroup>();oldVertical.enabled=true;oldVertical.padding=new RectOffset();oldVertical.spacing=0;oldVertical.childControlHeight=oldVertical.childControlWidth=true;oldVertical.childForceExpandHeight=false;oldVertical.childForceExpandWidth=true;
            var gridObject=new GameObject("Eclipse_LevelGrid",typeof(RectTransform),typeof(GridLayoutGroup));gridObject.transform.SetParent(s.content,false);
            foreach(var item in p.GetComponentsInChildren<LevelItem>(true))item.transform.SetParent(gridObject.transform,false);
            var l=gridObject.GetComponent<GridLayoutGroup>();l.cellSize=new Vector2(360,180);l.spacing=new Vector2(14,12);l.padding=new RectOffset(0,14,4,4);l.constraint=GridLayoutGroup.Constraint.FixedColumnCount;l.constraintCount=3;l.startAxis=GridLayoutGroup.Axis.Horizontal;l.childAlignment=TextAnchor.UpperLeft;
            var fit=gridObject.AddComponent<EclipseAdaptiveGrid>();fit.Columns=3;fit.RowHeight=180;fit.Scroll=s;
            var contentRect=s.content;contentRect.anchorMin=new Vector2(0,1);contentRect.anchorMax=new Vector2(1,1);contentRect.pivot=new Vector2(.5f,1);contentRect.offsetMin=contentRect.offsetMax=Vector2.zero;
            var f=s.content.GetComponent<ContentSizeFitter>()??s.content.gameObject.AddComponent<ContentSizeFitter>();f.enabled=true;f.horizontalFit=ContentSizeFitter.FitMode.Unconstrained;f.verticalFit=ContentSizeFitter.FitMode.PreferredSize;s.scrollSensitivity=45;s.movementType=ScrollRect.MovementType.Clamped;
            foreach(var bar in s.GetComponentsInChildren<Scrollbar>(true))foreach(var image in bar.GetComponentsInChildren<Image>(true)){image.sprite=White;image.type=Image.Type.Sliced;image.color=image.name=="Handle"?Gold:Dark;}
            if(s.verticalScrollbar!=null){var bar=(RectTransform)s.verticalScrollbar.transform;bar.anchorMin=new Vector2(1,0);bar.anchorMax=Vector2.one;bar.pivot=new Vector2(1,.5f);bar.offsetMin=new Vector2(-10,0);bar.offsetMax=Vector2.zero;s.verticalScrollbar.gameObject.SetActive(true);}
            var d=Picture(p.transform,"Forest_LevelDetail","Panel",.69f,.155f,.955f,.72f);Picture(d.transform,"Forest_Preview","Level0",.045f,.71f,.955f,.95f);
            Label(d.transform,"Forest_LevelMode","","",18,.05f,.65f,.95f,.71f,color:Gold);
            Label(d.transform,"Forest_LevelName","","",35,.05f,.54f,.95f,.65f,color:Ink,title:true);
            Label(d.transform,"Forest_LevelObjective","","",23,.05f,.40f,.95f,.52f,color:Ink);
            Label(d.transform,"Forest_LevelDescription","","",19,.05f,.20f,.95f,.39f,color:Muted);
            Label(d.transform,"Forest_LevelCompanion","","",18,.05f,.08f,.95f,.17f,color:Muted);
            var view=p.GetComponent<ForestLevelPreview>()??p.gameObject.AddComponent<ForestLevelPreview>();view.Panel=p;view.Detail=d.transform;
            var selectedLevel=Resources.FindObjectsOfTypeAll<LevelAndCharacterSO>().FirstOrDefault(x=>x.name=="LevelAndCharacterSO")?.SelectLevelSO;
            foreach(var item in p.GetComponentsInChildren<LevelItem>(true))
            {
                if(selectedLevel!=null&&item.Config!=null)item.IsSelected=item.Config==selectedLevel;
                var tile=item.GetComponent<EclipseLevelTile>()??item.gameObject.AddComponent<EclipseLevelTile>();tile.Item=item;
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(s.content);s.StopMovement();s.verticalNormalizedPosition=1f;
        }
        private static void LevelCard(LevelItem i)
        {
            i.BackgroundImage.sprite=Art("Button");i.BackgroundImage.type=Image.Type.Sliced;i.BackgroundImage.color=Color.white;i.BackgroundImage.raycastTarget=true;
            var button=i.GetComponent<Button>();if(button!=null){button.targetGraphic=i.BackgroundImage;ButtonStyle(button);}
            var e=i.GetComponent<LayoutElement>()??i.gameObject.AddComponent<LayoutElement>();e.preferredHeight=e.minHeight=150;
            foreach(Transform c in i.transform)if(c!=i.PreviewImage.transform&&c!=i.BackgroundImage.transform&&c.GetComponent<TMP_Text>()==null)c.gameObject.SetActive(false);
            i.Description.enabled=false;
            Place(i.PreviewImage.transform,.035f,.43f,.965f,.96f);i.PreviewImage.preserveAspect=false;i.PreviewImage.raycastTarget=false;i.PreviewImage.sprite=LevelArt(i.Config.name);i.PreviewImage.color=Color.white;
            int index=Mathf.Max(0,Array.IndexOf(LevelKeys,i.Config.name));
            var title=Label(i.transform,"Forest_LevelTitle",$"{index+1:00} · {LanguageManager.GetLevelName(i.Config.name,i.Config.name)}",$"{index+1:00} · {LanguageManager.GetLevelName(i.Config.name,i.Config.name)}",23,.055f,.125f,.88f,.40f,color:Ink,title:true);
            var nameBind=title.GetComponent<ForestText>();nameBind.LevelAsset=i.Config.name;nameBind.LevelFallback=i.Config.name;nameBind.LevelPrefix=$"{index+1:00} · ";nameBind.IsLevelName=true;
            var mode=i.Config.GameMode!=null?i.Config.GameMode.ModeId:DATN.Modes.GameModeId.Survival;
            Label(i.transform,"Forest_LevelCardMode",ModeVi(mode),ModeEn(mode),16,.055f,.025f,.90f,.12f,color:Muted);
            var tile=i.GetComponent<EclipseLevelTile>()??i.gameObject.AddComponent<EclipseLevelTile>();tile.Item=i;
        }
        private static void Settings(SettingPanel p)
        {
            Background(p.transform);Header(p.transform,"Cài đặt","Settings","Điều chỉnh trải nghiệm theo cách của bạn.","Make the experience your own.");Close(p);
            NewButton(p.transform,"Forest_RestoreDefaults","KHÔI PHỤC MẶC ĐỊNH","RESTORE DEFAULTS",p.RequestRestoreDefaults,.47f,.05f,.73f,.12f);
            Picture(p.transform,"Forest_SettingsSeal","EclipseEmblem",.13f,.40f,.28f,.65f,true);
            var wordmark=Label(p.transform,"Forest_SettingsWordmark","SHADOWGROVE","SHADOWGROVE",30,.07f,.31f,.33f,.38f,TextAlignmentOptions.Center,Gold,true);
            wordmark.characterSpacing=1.2f;wordmark.textWrappingMode=TextWrappingModes.NoWrap;wordmark.overflowMode=TextOverflowModes.Ellipsis;wordmark.margin=Vector4.zero;wordmark.fontSizeMin=25f;wordmark.fontSizeMax=36f;
            Label(p.transform,"Forest_SettingsLore","Âm thanh, hình ảnh và ngôn ngữ.","Sound, visuals and language.",20,.07f,.24f,.33f,.30f,TextAlignmentOptions.Center,Muted);
            Label(p.transform,"Forest_SettingsNote","Khôi phục để tự chọn cấu hình phù hợp máy.","Restore defaults to fit this device.",18,.07f,.18f,.33f,.24f,TextAlignmentOptions.Center,Muted);
            var group=p.transform.Find("SettingGroup");if(group==null)return;StopLayout(group);Place(group,.36f,.18f,.90f,.715f);var list=group.Find("Setting Items");if(list==null)return;StopLayout(list);Place(list,0,0,1,1);
            Picture(group,"Forest_SettingsPlate","Panel",-.03f,-.04f,1.03f,1.04f).transform.SetAsFirstSibling();
            var names=new[]{"Setting_Item","Setting_Item (1)","Setting_Item (2)","Setting_Item (3)","Setting_Item (4)","Setting_Item (6)","Setting_Item (5)"};
            var viTitles=new[]{"Âm lượng chung","Âm lượng nhạc","Âm lượng hiệu ứng","Độ phân giải","Toàn màn hình","Hiện số sát thương","Ngôn ngữ"};
            var enTitles=new[]{"Master volume","Music volume","Sound effects","Resolution","Fullscreen","Show damage","Language"};
            for(int n=0;n<names.Length;n++){
                var row=list.Find(names[n]);if(row==null)continue;StopLayout(row);float y=.97f-n*.137f;Place(row,.025f,y-.12f,.975f,y);Place(row.Find("Setting_Title"),.01f,.05f,.43f,.95f);
                var title=row.Find("Setting_Title");
                var legacyTitle=title!=null?title.GetComponent<UnityEngine.Localization.Components.LocalizeStringEvent>():null;
                if(legacyTitle!=null)legacyTitle.enabled=false;
                Label(row,"Setting_Title",viTitles[n],enTitles[n],24,.01f,.05f,.43f,.95f);
                var option=row.Find("CurrentOption");if(n<3){Place(option,.85f,.08f,.99f,.92f);var value=option!=null?option.GetComponent<TMP_Text>():null;if(value!=null)value.alignment=TextAlignmentOptions.Center;}
                else Place(option,.53f,.08f,.90f,.92f);
                foreach(var b in row.GetComponentsInChildren<Button>(true)){bool left=b.name=="ButtonPrevious";Place(b.transform,left?.45f:.92f,.18f,left?.53f:1,.82f);ButtonStyle(b);Label(b.transform,"Forest_Arrow",left?"‹":"›",left?"‹":"›",32,0,0,1,1,TextAlignmentOptions.Center,Gold);}
                foreach(var t in row.GetComponentsInChildren<TMP_Text>(true)){EclipseTypography.Apply(t);t.fontSize=24;t.enableAutoSizing=true;t.fontSizeMin=18;t.fontSizeMax=24;t.color=Ink;t.raycastTarget=false;}
                if(n<3)row.GetComponent<SettingItem>().AddForestSlider();
            }
        }
        public static string AttributeName(string key){key=key.Trim();string v=LanguageManager.Get("SkillAttr_"+key);return v=="SkillAttr_"+key?key:v;}
        public static string ModeVi(DATN.Modes.GameModeId mode)=>mode switch
        {
            DATN.Modes.GameModeId.KillTarget=>"DIỆT QUÁI",
            DATN.Modes.GameModeId.Endless=>"VÔ TẬN",
            DATN.Modes.GameModeId.BossRush=>"LIÊN CHIẾN BOSS",
            _=>"SINH TỒN"
        };
        public static string ModeEn(DATN.Modes.GameModeId mode)=>mode switch
        {
            DATN.Modes.GameModeId.KillTarget=>"KILL TARGET",
            DATN.Modes.GameModeId.Endless=>"ENDLESS",
            DATN.Modes.GameModeId.BossRush=>"BOSS RUSH",
            _=>"SURVIVAL"
        };
        private static void Powers(PowerUpPanel p)
        {
            Background(p.transform);Header(p.transform,"Nâng cấp vĩnh viễn","Permanent upgrades","Khắc sức mạnh mới cho những hành trình tiếp theo.","Grow stronger for every journey ahead.");Close(p);
            var list=p.transform.Find("CharacterList");if(list==null)return;StopLayout(list);Place(list,.07f,.155f,.64f,.735f);var all=p.GetComponentsInChildren<PowerUpAttributeUpgrade>(true);foreach(var a in all)a.transform.SetParent(list,false);
            var g=list.GetComponent<GridLayoutGroup>()??list.gameObject.AddComponent<GridLayoutGroup>();g.enabled=true;g.constraint=GridLayoutGroup.Constraint.FixedColumnCount;g.constraintCount=2;g.cellSize=new Vector2(480,76);g.spacing=new Vector2(14,10);g.padding=new RectOffset(0,10,0,0);g.childAlignment=TextAnchor.UpperLeft;
            var fit=list.GetComponent<EclipseAdaptiveGrid>()??list.gameObject.AddComponent<EclipseAdaptiveGrid>();fit.Columns=2;fit.RowHeight=76;
            foreach(var a in all){foreach(var i in a.GetComponentsInChildren<Image>(true)){if(i.transform==a.transform){i.sprite=Art("Button");i.color=Color.white;i.type=Image.Type.Sliced;}else if(i.name=="BG"||(i.name=="Image"&&i.transform.parent==a.transform))i.enabled=false;}
                // The tile's full rectangle is its hit target; decorative child
                // graphics must not be the only (small) clickable area.
                foreach(var graphic in a.GetComponentsInChildren<Graphic>(true))graphic.raycastTarget=false;
                var surface=a.GetComponent<Image>()??a.gameObject.AddComponent<Image>();surface.sprite=Art("Button");surface.type=Image.Type.Sliced;surface.color=Color.white;
                a.SetHitSurface(surface);
                var tile=a.GetComponent<EclipsePermanentTile>()??a.gameObject.AddComponent<EclipsePermanentTile>();tile.Initialize(a,surface);
                var item=a.transform.Find("Item");if(item==null)continue;Place(item,0,0,1,1);Place(item.Find("Icon"),.06f,.23f,.26f,.82f);Place(item.Find("Text (TMP)"),.32f,.44f,.84f,.91f);Place(item.Find("Level"),.32f,.10f,.84f,.32f);
                var oldRanks=item.Find("Level");if(oldRanks!=null)oldRanks.gameObject.SetActive(false);
                var ranks=item.GetComponent<EclipseRankView>()??item.gameObject.AddComponent<EclipseRankView>();ranks.Initialize(a);
                var icon=item.Find("Icon")?.GetComponent<Image>();if(icon!=null)icon.preserveAspect=true;
                var t=item.GetComponentInChildren<TMP_Text>();if(t!=null){t.text=AttributeName(a.name);EclipseTypography.Apply(t);t.fontSize=25;t.enableAutoSizing=true;t.fontSizeMin=18;t.fontSizeMax=25;t.color=Ink;t.raycastTarget=false;t.enableWordWrapping=true;var bind=t.gameObject.GetComponent<ForestAttributeText>()??t.gameObject.AddComponent<ForestAttributeText>();bind.Key=a.name.Trim();}}
            var selection=p.GetComponent<EclipsePermanentLayout>()??p.gameObject.AddComponent<EclipsePermanentLayout>();selection.Initialize(all);
            var d=p.transform.Find("Description");if(d!=null){Place(d,.665f,.155f,.93f,.735f);var bg=d.Find("BG")?.GetComponent<Image>();if(bg!=null){bg.sprite=Art("Panel");bg.color=Color.white;bg.type=Image.Type.Sliced;}
                var rootImage=d.GetComponent<Image>();if(rootImage!=null){rootImage.sprite=Art("Panel");rootImage.color=Color.white;rootImage.type=Image.Type.Sliced;}foreach(Transform c in d)if(c.name=="Image")c.gameObject.SetActive(false);
                Place(d.Find("Title"),.10f,.76f,.90f,.89f);Place(d.Find("Description"),.10f,.49f,.90f,.73f);Place(d.Find("GlodCount"),.30f,.19f,.90f,.28f);Place(d.Find("GlodIcon"),.10f,.19f,.25f,.28f);Currency(d.Find("GlodIcon"));foreach(var text in d.GetComponentsInChildren<TMP_Text>()){text.enableAutoSizing=true;text.fontSizeMin=20;text.fontSizeMax=32;text.color=Ink;if(text.text=="New Text")text.text=text.name=="Title"?Tr("Chọn nâng cấp","Choose an upgrade"):text.name=="Description"?Tr("Chọn thuộc tính để xem hiệu ứng và giá.","Select an attribute to view its effect and cost."):"";}
                var b=d.GetComponentInChildren<Button>(true);if(b!=null)Existing(b,"NÂNG CẤP","UPGRADE",.1f,.05f,.9f,.17f,true);}
            var gold=p.transform.Find("Gold");if(gold!=null){Place(gold,.79f,.905f,.93f,.965f);
                foreach(var image in gold.GetComponentsInChildren<Image>(true))if(image.name=="BG"||image.name=="Image")image.enabled=false;
                var root=gold.GetComponent<Image>();if(root!=null)root.enabled=false;
                Picture(gold,"Eclipse_WalletPlate","Panel",0,0,1,1).transform.SetAsFirstSibling();
                Place(gold.Find("GoldIcon"),.07f,.20f,.23f,.80f);Currency(gold.Find("GoldIcon"));
                Place(gold.Find("GoldCount"),.29f,.10f,.94f,.65f);
                foreach(var text in gold.GetComponentsInChildren<TMP_Text>()){text.color=Ink;text.fontSize=30;text.alignment=TextAlignmentOptions.MidlineLeft;}
                Label(gold,"Eclipse_WalletLabel","VÀNG HIỆN CÓ","YOUR GOLD",16,.29f,.65f,.94f,.92f,color:Muted);
            }

            Label(p.transform,"Forest_CampNote","Sức mạnh được giữ lại qua mọi trận.","Your upgrades carry over to every run.",18,.25f,.055f,.69f,.10f,color:Muted);
            Picture(p.transform,"Forest_Camp","EclipseEmblem",.035f,.04f,.075f,.115f,true);
        }
        private static void Hud(MainPanel p)
        {
            Place(p.transform,0,0,1,1);Picture(p.transform,"Jade_HealthPlate","Panel",.02f,.795f,.255f,.97f).transform.SetAsFirstSibling();Picture(p.transform,"Jade_TimePlate","Panel",.405f,.855f,.595f,.97f).transform.SetAsFirstSibling();var health=p.transform.Find("Health");Place(health,.077f,.889f,.238f,.903f);
            if(health!=null)foreach(var i in health.GetComponentsInChildren<Image>(true)){i.sprite=White;i.color=i.name=="HPValue"?new Color(.72f,.48f,.37f):i.name=="HPTransition"?Gold:new Color(Surface.r,Surface.g,Surface.b,1f);}
            var slots=p.transform.Find("SkillIcons");Place(slots,.355f,.035f,.645f,.19f);if(slots!=null){StopLayout(slots);var g=slots.GetComponent<GridLayoutGroup>()??slots.gameObject.AddComponent<GridLayoutGroup>();g.enabled=true;g.cellSize=new Vector2(72,72);g.spacing=new Vector2(8,8);g.constraint=GridLayoutGroup.Constraint.FixedColumnCount;g.constraintCount=6;g.startCorner=GridLayoutGroup.Corner.UpperLeft;g.startAxis=GridLayoutGroup.Axis.Horizontal;g.childAlignment=TextAnchor.UpperLeft;
                foreach(Transform slot in slots){var image=slot.GetComponent<Image>();var original=image.sprite;var bg=slot.Find("BG");if(bg!=null)bg.gameObject.SetActive(false);var icon=Picture(slot,"Forest_SkillIcon",null,.12f,.12f,.88f,.88f,true);icon.sprite=original;icon.color=original!=null?Color.white:Color.clear;image.sprite=Art("Button");image.color=Color.white;image.type=Image.Type.Sliced;image.raycastTarget=false;}}
            var level=p.transform.Find("Level");Place(level,.035f,.805f,.238f,.845f);if(level!=null)foreach(var i in level.GetComponentsInChildren<Image>(true)){i.sprite=White;i.color=i.name=="LevelValue"?Gold:Dark;i.raycastTarget=false;}
            Place(level?.Find("Text (TMP)"),.02f,.05f,.98f,.95f);if(level!=null)foreach(var t in level.GetComponentsInChildren<TMP_Text>(true)){EclipseTypography.Apply(t);t.color=Ink;t.fontSize=22;t.enableAutoSizing=true;t.fontSizeMin=18;t.fontSizeMax=22;t.textWrappingMode=TextWrappingModes.NoWrap;t.alignment=TextAlignmentOptions.Center;t.outlineColor=Dark;t.outlineWidth=.18f;t.raycastTarget=false;}
            Currency(p.transform.Find("GoldIcon"));
            Picture(p.transform,"Oath_CounterPlate","Panel",.02f,.727f,.21f,.78f).transform.SetAsFirstSibling();Place(p.transform.Find("GoldIcon"),.031f,.738f,.052f,.77f);Place(p.transform.Find("KillCount"),.125f,.738f,.146f,.77f);
            foreach(string counter in new[]{"GoldIcon","KillCount"}){var icon=p.transform.Find(counter);if(icon==null)continue;var image=icon.GetComponent<Image>();if(image!=null)image.preserveAspect=true;foreach(var text in icon.GetComponentsInChildren<TMP_Text>(true)){Place(text.transform,1.15f,0,3.4f,1);text.color=Ink;text.fontSize=28;text.alignment=TextAlignmentOptions.MidlineLeft;}}
        Label(p.transform,"Forest_PlayerName","","",25,.077f,.913f,.238f,.957f);var round=UnityEngine.Object.FindFirstObjectByType<TrialController>();if(round!=null)NewButton(p.transform,"Forest_PauseButton","TẠM DỪNG","PAUSE",round.Pause,.825f,.925f,.922f,.975f);Picture(p.transform,"Oath_PlayerPortrait",null,.032f,.868f,.069f,.951f,true);p.gameObject.AddComponent<ForestHud>();
        }
        private static void Upgrade(UpgradeSkillPanel p)
        {
            // The inherited HorizontalLayoutGroup must not drive manually anchored
            // cards or the new heading: it collapses their widths to zero.
            StopLayout(p.transform);
            Place(p.transform,0,0,1,1);var shade=p.GetComponent<Image>()??p.gameObject.AddComponent<Image>();shade.sprite=White;shade.type=Image.Type.Simple;shade.color=new Color(Dark.r,Dark.g,Dark.b,1f);shade.raycastTarget=true;
            Label(p.transform,"Forest_UpgradeTitle","Chọn sức mạnh tiếp theo","Choose your next strength",42,.12f,.855f,.88f,.93f,TextAlignmentOptions.Center,Gold,true);Label(p.transform,"Forest_UpgradeNote","Một lựa chọn cho chặng đường dài hơn.","One choice for a longer journey.",22,.12f,.79f,.88f,.845f,TextAlignmentOptions.Center,Muted);
            var cards=p.GetComponentsInChildren<UpgradeSkillItem>(true);for(int n=0;n<cards.Length;n++){float x=.08f+n*.285f;Place(cards[n].transform,x,.075f,x+.27f,.765f);var bg=cards[n].GetComponent<Image>()??cards[n].gameObject.AddComponent<Image>();bg.sprite=Art("Card");bg.type=Image.Type.Sliced;bg.color=Color.white;foreach(var text in cards[n].GetComponentsInChildren<TMP_Text>(true))EclipseTypography.Apply(text,text.fontSize>=36f||text.name.Contains("Title"));var buttons=cards[n].GetComponentsInChildren<Button>(true);for(int j=0;j<buttons.Length;j++){Place(buttons[j].transform,.08f,.045f,.92f,.145f);ButtonStyle(buttons[j]);buttons[j].transition=Selectable.Transition.ColorTint;}}
        }
        public static void Pause(Transform p)
        {
            Picture(p,"Forest_PausePlate","Panel",.025f,.04f,.975f,.96f).transform.SetAsFirstSibling();Picture(p,"Forest_PauseSeal","EclipseEmblem",.105f,.73f,.245f,.91f,true);
            foreach(var l in p.GetComponentsInChildren<TMP_Text>(true))if(l.transform.parent==p&&l.name.StartsWith("Label_")){Place(l.transform,.065f,.635f,.285f,.71f);EclipseTypography.Apply(l,true);l.color=Gold;}
            foreach(var b in p.GetComponentsInChildren<Button>(true))if(b.transform.parent==p&&new[]{"TiepTucBtn","ChoiLaiBtn","SaveRunBtn","VeMenuBtn"}.Contains(b.name)){float y=b.name=="TiepTucBtn"?.53f:b.name=="ChoiLaiBtn"?.43f:b.name=="SaveRunBtn"?.33f:.23f;Place(b.transform,.065f,y,.285f,y+.065f);ButtonStyle(b,b.name=="TiepTucBtn");}
            Label(p,"Forest_OwnedHeading","KỸ NĂNG ĐANG SỞ HỮU","YOUR CURRENT SKILLS",32,.32f,.855f,.85f,.93f,color:Gold,title:true);
            if(p.GetComponent<PauseSkillInventory>()==null)p.gameObject.AddComponent<PauseSkillInventory>();
            if(p.GetComponent<RunSaveStatus>()==null)p.gameObject.AddComponent<RunSaveStatus>();
            var inGameSettings=p.GetComponent<InGameSettingsOverlay>()??p.gameObject.AddComponent<InGameSettingsOverlay>();
            inGameSettings.Initialize();
        }

        private static void RefreshScrollControls()
        {
            foreach(var scroll in UnityEngine.Object.FindObjectsByType<ScrollRect>(FindObjectsSortMode.None))
                StyleScrollRect(scroll);

            foreach(var bar in UnityEngine.Object.FindObjectsByType<Scrollbar>(FindObjectsSortMode.None))
            {
                bool vertical=bar.direction==Scrollbar.Direction.BottomToTop||bar.direction==Scrollbar.Direction.TopToBottom;
                StyleScrollbar(bar,vertical,false);
            }
        }

        public static void StyleScrollRect(ScrollRect scroll)
        {
            if(scroll==null)return;
            scroll.movementType=ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity=Mathf.Clamp(scroll.scrollSensitivity,25f,70f);

            bool hasVertical=scroll.vertical&&scroll.verticalScrollbar!=null;
            bool hasHorizontal=scroll.horizontal&&scroll.horizontalScrollbar!=null;
            if(hasVertical)
            {
                StyleScrollbar(scroll.verticalScrollbar,true,hasHorizontal);
                var bar=scroll.verticalScrollbar.GetComponent<RectTransform>();
                if(bar!=null){bar.anchorMin=new Vector2(1f,hasHorizontal?0f:0f);bar.anchorMax=Vector2.one;bar.pivot=new Vector2(1f,.5f);bar.offsetMin=new Vector2(-24f,hasHorizontal?24f:0f);bar.offsetMax=Vector2.zero;}
                if(scroll.viewport!=null){var max=scroll.viewport.offsetMax;max.x=Mathf.Min(max.x,-28f);scroll.viewport.offsetMax=max;}
            }
            if(hasHorizontal)
            {
                StyleScrollbar(scroll.horizontalScrollbar,false,hasVertical);
                var bar=scroll.horizontalScrollbar.GetComponent<RectTransform>();
                if(bar!=null){bar.anchorMin=Vector2.zero;bar.anchorMax=new Vector2(1f,0f);bar.pivot=new Vector2(.5f,0f);bar.offsetMin=Vector2.zero;bar.offsetMax=new Vector2(hasVertical?-24f:0f,24f);}
                if(scroll.viewport!=null){var min=scroll.viewport.offsetMin;min.y=Mathf.Max(min.y,28f);scroll.viewport.offsetMin=min;}
            }
            if(hasVertical)scroll.verticalNormalizedPosition=Mathf.Clamp01(scroll.verticalNormalizedPosition);
            if(hasHorizontal)scroll.horizontalNormalizedPosition=Mathf.Clamp01(scroll.horizontalNormalizedPosition);
        }

        public static void StyleScrollbar(Scrollbar bar,bool vertical,bool hasPerpendicularScrollbar)
        {
            if(bar==null)return;
            bar.SetDirection(vertical?Scrollbar.Direction.BottomToTop:Scrollbar.Direction.LeftToRight,true);
            bar.value=Mathf.Clamp01(bar.value);
            if(bar.size<.10f)bar.size=.10f;
            bar.numberOfSteps=0;
            var background=bar.GetComponent<Image>();
            if(background!=null){background.sprite=White;background.type=Image.Type.Simple;background.color=Dark;background.raycastTarget=true;}
            if(bar.handleRect!=null)
            {
                var handle=bar.handleRect.GetComponent<Image>();
                if(handle!=null){handle.sprite=White;handle.type=Image.Type.Simple;handle.color=Gold;handle.raycastTarget=true;bar.targetGraphic=handle;}
                var area=bar.transform.Find("Sliding Area") as RectTransform;
                if(area!=null)area.sizeDelta=vertical?new Vector2(-8f,-8f):new Vector2(-8f,-8f);
            }
        }
        public static void Result(Canvas canvas,bool won,int seconds,int kills,int level,string hero,int earnedGold)
        {
            var go=new GameObject("TrialResultSummary",typeof(RectTransform),typeof(CanvasGroup));go.transform.SetParent(canvas.transform,false);Place(go.transform,0,0,1,1);go.GetComponent<CanvasGroup>().blocksRaycasts=false;Background(go.transform);
        var card=Picture(go.transform,"Forest_ResultPanel","Panel",.23f,.10f,.77f,.86f);
            Label(card.transform,"Forest_ResultKicker",won?"CHIẾN THẮNG":"HÀNH TRÌNH KHÉP LẠI",won?"VICTORY":"RUN COMPLETE",19,.1f,.90f,.9f,.96f,TextAlignmentOptions.Center,Gold);
            var emblem=Picture(card.transform,"Forest_ResultSeal","EclipseEmblem",.42f,.76f,.58f,.90f,true);if(!won)emblem.color=new Color(.82f,.67f,.65f);
            Label(card.transform,"Forest_ResultTitle",won?"Bình minh còn đó":"Hành trình khép lại",won?"Dawn is still here":"The journey ends",54,.1f,.62f,.9f,.75f,TextAlignmentOptions.Center,Ink,true);
            Label(card.transform,"Forest_ResultCopy",won?"Bạn đã vượt qua bóng tối của vùng đất này.":"Khu rừng vẫn chờ bạn trở lại.",won?"You survived the shadows of this land.":"The forest awaits your return.",25,.12f,.54f,.88f,.61f,TextAlignmentOptions.Center,Muted);
            Label(card.transform,"Forest_ResultHero",hero,hero,28,.12f,.47f,.88f,.53f,TextAlignmentOptions.Center);
            string[] values={$"{seconds/60:00}:{seconds%60:00}",kills.ToString(),level.ToString()};for(int n=0;n<3;n++){float x=.16f+n*.24f;Label(card.transform,"Forest_ResultValue"+n,values[n],values[n],45,x,.34f,x+.2f,.44f,TextAlignmentOptions.Center,Gold,true);Label(card.transform,"Forest_ResultCaption"+n,new[]{"Thời gian","Quái đã hạ","Cấp đạt được"}[n],new[]{"Time","Enemies defeated","Level reached"}[n],22,x,.285f,x+.2f,.34f,TextAlignmentOptions.Center,Muted);}
            var earnings=Picture(card.transform,"Eclipse_RunGoldPlate","Button",.16f,.16f,.84f,.27f);
            Picture(earnings.transform,"Coin","CurrencyCoin",.04f,.19f,.17f,.81f,true);
            Label(earnings.transform,"Caption","Vàng kiếm được trong ván","Gold earned this run",21,.21f,.52f,.94f,.90f,color:Muted);
            Label(earnings.transform,"Value",earnedGold.ToString(),earnedGold.ToString(),33,.21f,.08f,.94f,.54f,color:Gold);
            var native=canvas.transform.Find(won?"GameWin":"GameOver");if(native==null)return;
            foreach(var i in native.GetComponentsInChildren<Image>(true))if(i.GetComponentInParent<Button>()==null)i.enabled=false;
            foreach(var l in native.GetComponentsInChildren<TMP_Text>(true))if(l.GetComponentInParent<Button>()==null)l.enabled=false;
            foreach(var b in native.GetComponentsInChildren<Button>(true)){bool r=b.name=="RestartBtn";Existing(b,r?"CHƠI LẠI":"VỀ TRANG CHỦ",r?"PLAY AGAIN":"MAIN MENU",r?.32f:.52f,.12f,r?.49f:.69f,.19f,r);}native.SetAsLastSibling();
        }
    }
    public sealed class ForestLayout:MonoBehaviour{}
    public sealed class ForestAttributeText:MonoBehaviour
    {
        public string Key;private string language;
        private void LateUpdate(){var code=LanguageManager.GetCurrentCode();if(code==language)return;language=code;GetComponent<TMP_Text>().text=ForestUI.AttributeName(Key);}
    }
    public sealed class ForestText:MonoBehaviour
    {
        public string Vietnamese,English,LevelAsset,LevelFallback,LevelPrefix;public bool IsLevelName,IsLevelObjective;private string _language;private TMP_Text _label;
        private void LateUpdate()
        {
            string code=LanguageManager.GetCurrentCode();if(_language==code)return;_language=code;if(_label==null)_label=GetComponent<TMP_Text>();
            if(!string.IsNullOrEmpty(LevelAsset))_label.text=IsLevelName?LevelPrefix+LanguageManager.GetLevelName(LevelAsset,LevelFallback):IsLevelObjective?LanguageManager.GetLevelObjective(LevelAsset,LevelFallback):LanguageManager.GetLevelDescription(LevelAsset,LevelFallback);
            else _label.text=code=="vi"?Vietnamese:English;
        }
    }
    public sealed class ForestLevelPreview:MonoBehaviour
    {
        public LevelSelectPanel Panel;public Transform Detail;
        private string lastKey,lastLanguage,lastHero;private LevelAndCharacterSO selection;
        private void Update()
        {
            if(Panel==null||Detail==null)return;
            var all=Panel.GetComponentsInChildren<LevelItem>(true);var i=all.FirstOrDefault(x=>x.IsSelected)??all.FirstOrDefault();if(i==null||i.Config==null)return;
            if(selection==null)selection=Resources.FindObjectsOfTypeAll<LevelAndCharacterSO>().FirstOrDefault(x=>x.name=="LevelAndCharacterSO");
            string hero=selection!=null&&selection.SelectCharacterSo!=null?selection.SelectCharacterSo.CharacterName:"";
            string code=LanguageManager.GetCurrentCode();if(lastKey==i.Config.name&&lastLanguage==code&&lastHero==hero)return;
            lastKey=i.Config.name;lastLanguage=code;lastHero=hero;
            var preview=Detail.Find("Forest_Preview")?.GetComponent<Image>();if(preview!=null)preview.sprite=ForestUI.LevelArt(i.Config.name);
            var mode=i.Config.GameMode!=null?i.Config.GameMode.ModeId:DATN.Modes.GameModeId.Survival;
            var modeLabel=Detail.Find("Forest_LevelMode")?.GetComponent<TMP_Text>();if(modeLabel!=null){var bind=modeLabel.GetComponent<ForestText>();if(bind!=null)bind.enabled=false;modeLabel.text=code=="vi"?ForestUI.ModeVi(mode):ForestUI.ModeEn(mode);}
            string levelName=LanguageManager.GetLevelName(i.Config.name,i.Config.name);
            string levelObjective=LanguageManager.GetLevelObjective(i.Config.name,i.Config.LevelDescription);
            var title=Detail.Find("Forest_LevelName")?.GetComponent<TMP_Text>();if(title!=null){var bind=title.GetComponent<ForestText>();if(bind!=null)bind.enabled=false;title.text=levelName;}
            var objective=Detail.Find("Forest_LevelObjective")?.GetComponent<TMP_Text>();if(objective!=null){var bind=objective.GetComponent<ForestText>();if(bind!=null)bind.enabled=false;objective.text=levelObjective;}
            var description=Detail.Find("Forest_LevelDescription")?.GetComponent<TMP_Text>();
            string levelDescription=LanguageManager.GetLevelDescription(i.Config.name,i.Config.LevelDescription);
            bool repeated=(!string.IsNullOrWhiteSpace(levelObjective)&&(levelDescription==levelName+" — "+levelObjective||levelDescription==levelObjective))||levelDescription==levelName;
            if(description!=null){var bind=description.GetComponent<ForestText>();if(bind!=null)bind.enabled=false;description.text=repeated?"":levelDescription;description.gameObject.SetActive(!repeated);}
            var companion=Detail.Find("Forest_LevelCompanion")?.GetComponent<TMP_Text>();if(companion!=null){var bind=companion.GetComponent<ForestText>();if(bind!=null)bind.enabled=false;companion.text=(code=="vi"?"Người đồng hành: ":"Companion: ")+hero;ForestUI.Place(companion.transform,.05f,repeated?.23f:.08f,.95f,repeated?.34f:.17f);}
        }
    }
    public sealed class EclipseSelectionMarker:MonoBehaviour
    {
        private Transform owner;private Image strip;private RectTransform check;
        public void Bind(Transform parent,float stripRight,float checkLeft,float checkRight,float checkBottom=.22f,float checkTop=.78f)
        {
            if(owner==parent&&strip!=null&&check!=null)return;owner=parent;
            strip=ForestUI.Picture(parent,"Eclipse_SelectedStrip",null,0,0,stripRight,1);strip.color=ForestUI.Gold;strip.raycastTarget=false;
            var tick=new GameObject("Eclipse_SelectedCheck",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));tick.transform.SetParent(parent,false);check=(RectTransform)tick.transform;
            check.anchorMin=check.anchorMax=new Vector2((checkLeft+checkRight)*.5f,(checkBottom+checkTop)*.5f);check.sizeDelta=new Vector2(18,18);check.localRotation=Quaternion.Euler(0,0,45);
            var border=tick.GetComponent<Image>();border.color=ForestUI.Gold;border.raycastTarget=false;
            ForestUI.Picture(check,"DiamondCore",null,.22f,.22f,.78f,.78f).color=ForestUI.Dark;
        }
        public void Set(bool selected){if(strip!=null)strip.gameObject.SetActive(selected);if(check!=null)check.gameObject.SetActive(selected);}
    }
    public sealed class EclipseCharacterRow:MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
    {
        public CharacterItem Item;private EclipseSelectionMarker marker;private bool hovering;
        public void OnPointerEnter(PointerEventData eventData){hovering=true;}
        public void OnPointerExit(PointerEventData eventData){hovering=false;}
        private void LateUpdate()
        {
            if(Item==null)return;if(marker==null){marker=GetComponent<EclipseSelectionMarker>()??gameObject.AddComponent<EclipseSelectionMarker>();marker.Bind(transform,.006f,.90f,.98f,.93f,.97f);}
            if(Item.BackgroundImage!=null)Item.BackgroundImage.color=hovering?new Color(1.05f,1.09f,1.08f,1f):Color.white;marker.Set(Item.IsSelected);
        }
    }
    public sealed class EclipseCharacterLayout:MonoBehaviour
    {
        public Transform Detail;private CharacterSelectPanel panel;private LevelAndCharacterSO selection;private string shownHero,shownLanguage;
        private void Update()
        {
            if(panel==null)panel=GetComponent<CharacterSelectPanel>();if(panel==null)return;
            var items=panel.GetComponentsInChildren<CharacterItem>(true);if(items.Length==0)return;
            if(selection==null)selection=Resources.FindObjectsOfTypeAll<LevelAndCharacterSO>().FirstOrDefault(x=>x.name=="LevelAndCharacterSO");
            string selectedName=selection!=null&&selection.SelectCharacterSo!=null?selection.SelectCharacterSo.CharacterName:"";
            var active=!string.IsNullOrEmpty(selectedName)?items.FirstOrDefault(x=>x.transform.Find("CharacterName")?.GetComponent<TMP_Text>()?.text==selectedName):null;
            active??=items.FirstOrDefault(x=>x.IsSelected)??items[0];
            foreach(var item in items)item.IsSelected=item==active;
            if(Detail==null)return;
            string hero=active.transform.Find("CharacterName")?.GetComponent<TMP_Text>()?.text;if(string.IsNullOrEmpty(hero))return;
            string code=LanguageManager.GetCurrentCode();if(shownHero==hero&&shownLanguage==code)return;shownHero=hero;shownLanguage=code;
            var portrait=Detail.Find("Forest_HeroPreviewPortrait")?.GetComponent<Image>();if(portrait!=null)portrait.sprite=ForestUI.HeroArt(hero);
            var title=Detail.Find("Forest_HeroPreviewName")?.GetComponent<TMP_Text>();if(title!=null){var bind=title.GetComponent<ForestText>();if(bind!=null)bind.enabled=false;title.text=hero;}
            var role=Detail.Find("Forest_HeroPreviewRole")?.GetComponent<TMP_Text>();if(role!=null){var bind=role.GetComponent<ForestText>();if(bind!=null)bind.enabled=false;role.text=HeroRole(hero,code=="vi");}
            var passive=Detail.Find("Forest_HeroPreviewPassive")?.GetComponent<TMP_Text>();if(passive!=null){var bind=passive.GetComponent<ForestText>();if(bind!=null)bind.enabled=false;passive.text=HeroLocalization.SelectionPassiveCopy(hero,code=="vi");}
            var signature=Detail.Find("Forest_HeroPreviewSignature")?.GetComponent<TMP_Text>();if(signature!=null){var bind=signature.GetComponent<ForestText>();if(bind!=null)bind.enabled=false;signature.text=HeroLocalization.SelectionSignatureCopy(hero,code=="vi");}
        }
        private static string HeroRole(string hero,bool vi)=>hero switch
        {
            "Rowan"=>vi?"Chiến binh rừng cổ":"Old-growth warden",
            "Lyra"=>vi?"Pháp sư nhật thực":"Eclipse arcanist",
            _=>vi?"Xạ thủ cơ động":"Mobile ranger"
        };
    }
    public sealed class EclipseLevelTile:MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
    {
        public LevelItem Item;private EclipseSelectionMarker marker;private bool hovering;
        public void OnPointerEnter(PointerEventData eventData){hovering=true;}
        public void OnPointerExit(PointerEventData eventData){hovering=false;}
        private void LateUpdate()
        {
            if(Item==null)return;if(marker==null){marker=GetComponent<EclipseSelectionMarker>()??gameObject.AddComponent<EclipseSelectionMarker>();marker.Bind(transform,.012f,.90f,.98f,.58f,.91f);}
            if(Item.BackgroundImage!=null)Item.BackgroundImage.color=hovering?new Color(1.05f,1.09f,1.08f,1f):Color.white;marker.Set(Item.IsSelected);
        }
    }
    public sealed class EclipsePermanentTile:MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
    {
        private Image surface;private EclipseSelectionMarker marker;private PowerUpAttributeUpgrade item;private bool hovering;
        public void OnPointerEnter(PointerEventData eventData){hovering=true;}
        public void OnPointerExit(PointerEventData eventData){hovering=false;}
        public void Initialize(PowerUpAttributeUpgrade upgrade,Image hitSurface)
        {
            if(item==upgrade&&surface==hitSurface&&marker!=null)return;item=upgrade;surface=hitSurface;
            marker=GetComponent<EclipseSelectionMarker>()??gameObject.AddComponent<EclipseSelectionMarker>();marker.Bind(transform,.012f,.86f,.97f,.60f,.94f);
            marker.Set(false);
        }
        public void SetSelected(bool selected){if(marker!=null)marker.Set(selected);}
        private void LateUpdate(){if(surface!=null)surface.color=hovering?new Color(1.05f,1.09f,1.08f,1f):Color.white;}
    }
    public sealed class EclipsePermanentLayout:MonoBehaviour
    {
        private PowerUpAttributeUpgrade[] items=Array.Empty<PowerUpAttributeUpgrade>();private string selected;
        public void Initialize(PowerUpAttributeUpgrade[] upgrades)
        {
            if(items.Length>0)foreach(var item in items)if(item!=null)item.SelectAction-=OnSelected;
            items=upgrades??Array.Empty<PowerUpAttributeUpgrade>();foreach(var item in items)if(item!=null)item.SelectAction+=OnSelected;
            selected??=items.FirstOrDefault()?.name;
            ApplySelection(selected??string.Empty);
        }
        private void OnSelected(string key,string description,int cost,UnityAction action){selected=key;ApplySelection(key);}
        private void ApplySelection(string key)
        {
            foreach(var item in items)if(item!=null)item.GetComponent<EclipsePermanentTile>()?.SetSelected(item.name.Trim()==key.Trim());
        }
        private void OnDestroy(){foreach(var item in items)if(item!=null)item.SelectAction-=OnSelected;}
    }
    public sealed class ForestHud:MonoBehaviour
    {
        private TrialController _round;
        private Transform languageButton;
        private bool? pausedLayout;
        private void OnDisable(){if(languageButton!=null)ForestUI.Place(languageButton,.935f,.925f,.985f,.975f);pausedLayout=null;}
        private void Update()
        {
            if(_round==null)_round=FindFirstObjectByType<TrialController>();if(_round==null||_round.GlobalConfig.GlobalPlayer==null)return;
            if(languageButton==null)languageButton=GameObject.Find("LangButton")?.transform;
            if(pausedLayout!=_round.IsPaused)
            {
                pausedLayout=_round.IsPaused;
                if(_round.IsPaused)ForestUI.Place(languageButton,.885f,.885f,.95f,.935f);else ForestUI.Place(languageButton,.935f,.925f,.985f,.975f);
            }
            var t=transform.Find("Forest_PlayerName").GetComponent<TMP_Text>();t.GetComponent<ForestText>().enabled=false;var portrait=transform.Find("Oath_PlayerPortrait")?.GetComponent<Image>();if(portrait!=null)portrait.sprite=ForestUI.HeroArt(_round.GlobalConfig.GlobalPlayer.name.Replace("(Clone)",""));
            string level=ForestUI.Tr("Cấp ","Level ")+_round.PlayerStat.GetValue("Level");t.text=_round.GlobalConfig.GlobalPlayer.name.Replace("(Clone)","")+" · "+level;
            // LevelUI owns the EXP readout; survivor level remains beside the name.
        }
    }
}
