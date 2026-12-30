using System;
using System.Collections;
using System.Globalization;
using System.Linq;
using DATN.Localization;
using DATN.Modes;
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
        private IEnumerator CheckOathUi()
        {
            Color expectedGold = new Color32(210, 177, 108, 255);
            Require(ColorUtility.ToHtmlStringRGB(ForestUI.Gold) == "D2B16C" && ForestUI.Gold == expectedGold,
                "Oath antique gold remains exactly #D2B16C");

            var bodyFont = EclipseTypography.BodyFont;
            var titleFont = EclipseTypography.TitleFont;
            foreach (var font in new[] { bodyFont, titleFont })
            {
                Require(font != null, "Be Vietnam Pro TMP font asset is present");
                Require(font.faceInfo.familyName == "Be Vietnam Pro", "Oath typography uses the Be Vietnam Pro family");
                Require(font.HasCharacters("Tiếng Việt: ă â đ ê ô ơ ư Ắ Ằ Ẳ Ẵ Ặ Ế Ề Ể Ễ Ệ Ớ Ờ Ở Ỡ Ợ Ứ Ừ Ử Ữ Ự",
                    out System.Collections.Generic.List<char> missing), "Be Vietnam Pro contains Vietnamese glyphs: " + missing);
            }

            var sanctuary = Resources.Load<Sprite>("SGOath/Camp");
            var panelArt = Resources.Load<Sprite>("SGOath/Panel");
            var buttonArt = Resources.Load<Sprite>("SGOath/Button");
            var cardArt = Resources.Load<Sprite>("SGOath/Card");
            var primaryArt = Resources.Load<Sprite>("SGOath/Primary");
            Require(sanctuary != null && panelArt != null && buttonArt != null && cardArt != null && primaryArt != null,
                "All approved SGOath Sanctuary, Panel, Button, Card and Primary sprites load as sprites");
            Require(ForestUI.Art("Forest") == sanctuary && ForestUI.Art("Panel") == panelArt &&
                    ForestUI.Art("Button") == buttonArt && ForestUI.Art("Card") == cardArt &&
                    ForestUI.Art("Primary") == primaryArt,
                "ForestUI resolves each approved Oath sprite to the exact imported asset");

            yield return SelectLanguage("vi");
            var menu = FindFirstObjectByType<UIMainMenu>();
            var menuBackground = menu.transform.Find("Forest_Background")?.GetComponent<Image>();
            Require(menuBackground != null && menuBackground.sprite == sanctuary,
                "Main menu uses the approved Sanctuary background sprite");
            yield return Wait(() => HasText(menu, "HÀNH TRÌNH MỚI"), "Vietnamese Oath labels finish their locale frame");
            Require(HasText(menu, "HÀNH TRÌNH MỚI"), "Vietnamese main-menu copy is present");
            var newJourney = ButtonIn(menu, "ButtonNewGame");
            var shopButton = ButtonIn(menu, "ButtonPowerUp");
            var settingsButton = ButtonIn(menu, "ButtonSetting");
            Require(CanClick(newJourney) && CanClick(shopButton) && CanClick(settingsButton),
                "Main-menu journey, permanent-upgrade and settings buttons receive real pointer raycasts");
            bool hasCheckpoint=RunCheckpointSession.HasSavedRun;
            Require(ButtonIn(menu, "ButtonContinueRun").GetComponent<Image>().sprite == buttonArt &&
                    ButtonIn(menu, "ButtonContinueRun").interactable == hasCheckpoint,
                "Continue uses the shared menu surface while preserving checkpoint availability");
            Require(newJourney.GetComponent<Image>().sprite==buttonArt && shopButton.GetComponent<Image>().sprite==buttonArt &&
                    settingsButton.GetComponent<Image>().sprite==buttonArt && ButtonIn(menu,"ButtonExit").GetComponent<Image>().sprite==buttonArt,
                "All menu actions share one neutral surface; hover/focus supplies the emphasis");
            for(int stage=0;stage<8;stage++)
                Require(LanguageManager.GetLevelObjective(Levels[stage]).Contains("5 phút") &&
                        !LanguageManager.GetLevelObjective(Levels[stage]).Contains("15 phút"),
                    "Vietnamese stage objective describes the current five-minute rule: "+Levels[stage]);
            yield return CaptureFrame("oath-menu-vi");

            yield return SelectLanguage("en");
            yield return Wait(() => HasText(menu, "NEW JOURNEY"), "English Oath menu copy");
            for(int stage=0;stage<8;stage++)
                Require(LanguageManager.GetLevelObjective(Levels[stage]).Contains("5 minutes") &&
                        !LanguageManager.GetLevelObjective(Levels[stage]).Contains("15 minutes"),
                    "English stage objective describes the current five-minute rule: "+Levels[stage]);
            yield return CaptureFrame("oath-menu-en");

            Click(newJourney);
            yield return Wait(() => FindFirstObjectByType<CharacterSelectPanel>()?.GetComponentsInChildren<CharacterItem>().Length == 3,
                "Oath hero selection creates three survivor cards");
            var characters = FindFirstObjectByType<CharacterSelectPanel>();
            var heroList = characters.GetComponentInChildren<OathHeroGrid>().transform;
            Require(heroList != null, "Hero selection exposes its live card list");
            var heroGrid = heroList.GetComponent<GridLayoutGroup>();
            var adaptiveHeroGrid = heroList.GetComponent<OathHeroGrid>();
            Require(heroGrid != null && heroGrid.enabled && heroGrid.constraint == GridLayoutGroup.Constraint.FixedColumnCount &&
                    heroGrid.constraintCount == 2 && adaptiveHeroGrid != null,
                "The expandable portrait roster has one responsive, two-column grid owner");
            var oldAdaptive = heroList.GetComponent<EclipseAdaptiveGrid>();
            Require(oldAdaptive == null || !oldAdaptive.enabled, "The retired adaptive grid cannot overwrite the Oath hero grid");
            Canvas.ForceUpdateCanvases();
            yield return null;
            float expectedHeroWidth = (heroList.GetComponent<RectTransform>().rect.width - heroGrid.padding.horizontal - heroGrid.spacing.x) / 2f;
            Require(expectedHeroWidth > 0f && Mathf.Abs(heroGrid.cellSize.x - expectedHeroWidth) < 1f &&
                    Mathf.Abs(heroGrid.cellSize.y - adaptiveHeroGrid.RowHeight) < 1f,
                "Hero card dimensions follow the live list bounds at the current aspect ratio");

            var heroItems = characters.GetComponentsInChildren<CharacterItem>().OrderBy(item => item.CharacterID).ToArray();
            foreach (var item in heroItems)
            {
                string hero = item.transform.Find("CharacterName").GetComponent<TMP_Text>().text;
                var portrait = item.transform.Find("CharacterImage")?.GetComponent<Image>();
                Require(portrait != null && portrait.sprite != null && portrait.preserveAspect,
                    hero + " has a real aspect-preserving portrait");
                Require(item.BackgroundImage.sprite == cardArt && item.BackgroundImage.raycastTarget,
                    hero + " card uses Oath Card art as its full pointer target");
                Require(item.transform.Find("Oath_HeroRole") != null && item.transform.Find("Oath_StarterName") != null &&
                        item.transform.Find("Oath_HeroRange") != null,
                    hero + " card exposes role, starter weapon and range copy");
                var button = item.GetComponent<Button>();
                Require(CanClick(button), hero + " card receives a real top-hit pointer raycast");
                Click(button);
                Require(item.IsSelected && _selection.SelectCharacterSo.CharacterName == hero,
                    hero + " card click selects the matching survivor");
            }
            yield return CaptureFrame("oath-heroes-en");
            yield return SelectLanguage("vi");
            yield return CaptureFrame("oath-heroes-vi");
            var confirmHero = ButtonIn(characters, "ButtonConfirm");
            Require(CanClick(confirmHero), "Hero confirmation receives a real pointer raycast");
            Click(confirmHero);
            yield return Wait(() => FindFirstObjectByType<LevelSelectPanel>() != null, "Hero confirmation returns to stage selection");
            var stageBack=ButtonIn(FindFirstObjectByType<LevelSelectPanel>(), "ButtonBack");
            yield return Wait(()=>CanClick(stageBack),"Stage Back acquires its final theme layout and raycast depth");
            Click(stageBack);
            var heroBack=ButtonIn(characters, "ButtonBack");
            yield return Wait(()=>CanClick(heroBack),"Hero Back is exposed after the stage overlay closes");
            Click(heroBack);
            yield return WaitForMenu();

            var currentMenu = FindFirstObjectByType<UIMainMenu>();
            Click(ButtonIn(currentMenu, "ButtonPowerUp"));
            yield return Wait(() => FindFirstObjectByType<PowerUpPanel>()?.GetComponentsInChildren<PowerUpAttributeUpgrade>().Length == 14,
                "Permanent-upgrade shop creates all fourteen cards");
            var shop = FindFirstObjectByType<PowerUpPanel>();
            yield return Wait(() => shop.transform.Find("CharacterList")?.GetComponent<EclipseAdaptiveGrid>() != null,
                "Oath shop theme and responsive grid finish initialization");
            var shopList = shop.transform.Find("CharacterList");
            Require(shopList != null, "Permanent-upgrade shop exposes its live card list");
            var shopGrid = shopList.GetComponent<GridLayoutGroup>();
            var adaptiveShopGrid = shopList.GetComponent<EclipseAdaptiveGrid>();
            Canvas.ForceUpdateCanvases();
            yield return null;
            Require(shopGrid != null && adaptiveShopGrid != null,
                "Permanent-upgrade shop keeps its grid and responsive sizing component");
            float expectedShopWidth = (shopList.GetComponent<RectTransform>().rect.width - shopGrid.padding.horizontal - shopGrid.spacing.x) / 2f;
            Require(shopGrid != null && shopGrid.enabled && shopGrid.constraint == GridLayoutGroup.Constraint.FixedColumnCount &&
                    shopGrid.constraintCount == 2 && adaptiveShopGrid != null && adaptiveShopGrid.Columns == 2,
                "Permanent-upgrade shop uses a responsive two-column grid");
            Require(expectedShopWidth > 0f && Mathf.Abs(shopGrid.cellSize.x - expectedShopWidth) < 1f &&
                    shopGrid.cellSize.y == adaptiveShopGrid.RowHeight,
                "Shop card dimensions follow the live list width instead of fixed 480-pixel cells");
            var upgrades = shop.GetComponentsInChildren<PowerUpAttributeUpgrade>().ToArray();
            Require(upgrades.Length == 14 && upgrades.All(item => item.GetComponent<Image>()?.sprite == buttonArt),
                "All shop tiles use the approved Oath Button sprite");
            var descriptionRoot=shop.transform.Find("Description");
            var shopDescription = descriptionRoot?.GetComponent<Image>() ?? descriptionRoot?.Find("BG")?.GetComponent<Image>();
            Require(shopDescription != null && shopDescription.sprite == panelArt,
                "Shop description plate uses the approved Oath Panel sprite");

            var firstRow = (RectTransform)upgrades[0].transform;
            var secondRow = (RectTransform)upgrades[1].transform;
            var nextLine = (RectTransform)upgrades[2].transform;
            Require(Mathf.Abs(firstRow.anchoredPosition.y - secondRow.anchoredPosition.y) < 1f &&
                    Mathf.Abs(firstRow.anchoredPosition.x - secondRow.anchoredPosition.x) > shopGrid.cellSize.x * .8f &&
                    nextLine.anchoredPosition.y < firstRow.anchoredPosition.y,
                "Shop cards occupy two columns and wrap into another row");
            foreach (var item in upgrades)
            {
                var pointer = PointerAt(item.transform);
                var hits = Raycast(pointer);
                Require(hits.Count > 0 && ExecuteEvents.GetEventHandler<IPointerDownHandler>(hits[0].gameObject) == item.gameObject,
                    item.name + " full tile is the actual pointer-down target");
            }
            var detailTitle=descriptionRoot.Find("Title").GetComponent<TMP_Text>();
            var detailPrice=descriptionRoot.Find("GlodCount").GetComponent<TMP_Text>();
            yield return Wait(()=>detailTitle.text==ForestUI.AttributeName(upgrades[0].name) &&
                    !string.IsNullOrEmpty(detailPrice.text),
                "Shop finishes binding its initial description and price before interaction checks");
            Require(upgrades.All(item => item.transform.Find("Eclipse_SelectedStrip").gameObject.activeSelf==(item==upgrades[0]) &&
                    item.transform.Find("Eclipse_SelectedCheck").gameObject.activeSelf==(item==upgrades[0])),
                "The shop initially marks only its existing default selection");
            foreach(var chosen in new[]{upgrades[0],upgrades[upgrades.Length-1],upgrades[0]})
            {
                var pointer=PointerAt(chosen.transform);var hits=Raycast(pointer);
                Require(hits.Count>0 && ExecuteEvents.GetEventHandler<IPointerDownHandler>(hits[0].gameObject)==chosen.gameObject,
                    chosen.name+" receives the pointer used to change shop selection");
                ExecuteEvents.ExecuteHierarchy(hits[0].gameObject,pointer,ExecuteEvents.pointerDownHandler);
                ExecuteEvents.ExecuteHierarchy(hits[0].gameObject,pointer,ExecuteEvents.pointerUpHandler);
                yield return null;
                Require(upgrades.All(item => item.transform.Find("Eclipse_SelectedStrip").gameObject.activeSelf==(item==chosen) &&
                        item.transform.Find("Eclipse_SelectedCheck").gameObject.activeSelf==(item==chosen)),
                    chosen.name+" is the only marked upgrade after real pointer selection");
                Require(detailTitle.text==ForestUI.AttributeName(chosen.name) && !string.IsNullOrEmpty(detailPrice.text),
                    chosen.name+" pointer selection updates the actual detail title and price");
            }
            yield return CaptureFrame("oath-shop-vi");
            yield return SelectLanguage("en");
            yield return CaptureFrame("oath-shop-en");
            var closeShop = ButtonIn(shop, "Button Close");
            Require(CanClick(closeShop), "Shop close button receives a real pointer raycast");
            Click(closeShop);
            yield return WaitForMenu();

            yield return SelectLanguage("vi");
            yield return EnterRound(0, "Rowan");
            Require(_round.IsCampaign && _round.RunModeConfig.Duration == 300 && CampaignRules.Duration == 300,
                "Oath presentation retains the current five-minute campaign rule");
            var timer = GameObject.Find("TrialTimeHud")?.GetComponent<TMP_Text>();
            Require(timer != null, "Current campaign objective HUD remains present");
            yield return Wait(() => timer.text.StartsWith("Sống sót: ", StringComparison.Ordinal), "Vietnamese five-minute objective copy");
            Require(IsCurrentCampaignClockCopy(timer.text, "Sống sót: "),
                "Vietnamese objective remains the five-minute mm:ss countdown, not the retired 90-second copy");
            yield return CaptureFrame("oath-hud-vi");
            var dashLabel=GameObject.Find("EnergyLabel").GetComponent<TMP_Text>();
            dashLabel.ForceMeshUpdate();
            Require(dashLabel.textInfo.lineCount==1 && !dashLabel.isTextOverflowing,
                "Dash key and charge count stay readable on one line");
            yield return SelectLanguage("en");
            yield return Wait(() => timer.text.StartsWith("Survive: ", StringComparison.Ordinal), "English five-minute objective copy");
            yield return Wait(()=>GameObject.Find("MinimapLegend").GetComponent<TMP_Text>().text.Contains("YOU") &&
                    !GameObject.Find("MinimapLegend").GetComponent<TMP_Text>().text.Contains("BẠN"),
                "The minimap legend follows the selected English locale");
            Require(IsCurrentCampaignClockCopy(timer.text, "Survive: "),
                "English objective remains the five-minute mm:ss countdown, not the retired 90-second copy");
            yield return CaptureFrame("oath-hud-en");
            _round.Pause();
        }

        private static bool IsCurrentCampaignClockCopy(string text, string prefix)
        {
            if (!text.StartsWith(prefix, StringComparison.Ordinal)) return false;
            string value = text.Substring(prefix.Length);
            return TimeSpan.TryParseExact(value, @"mm\:ss", CultureInfo.InvariantCulture, out TimeSpan remaining) &&
                   remaining.TotalSeconds <= CampaignRules.Duration && remaining.TotalSeconds >= CampaignRules.Duration - 30;
        }
    }
}
