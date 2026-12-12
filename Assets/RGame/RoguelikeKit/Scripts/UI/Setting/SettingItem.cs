using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace RGame.RoguelikeKit
{
    /// <summary>One settings row with either a discrete dropdown or a volume slider.</summary>
    public class SettingItem : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI valueText;
        [SerializeField] private Button leftButton;
        [SerializeField] private Button rightButton;

        private int currentValue;
        private string[] displayTexts;
        private bool isBoolean;
        private bool isVolumeSetting;
        private int maxValue;
        private int minValue;
        private UnityAction<int> onValueChanged;
        private Slider forestSlider;
        private TMP_Dropdown forestDropdown;
        private string displayLanguage;

        private void LateUpdate()
        {
            string language = DATN.Localization.LanguageManager.GetCurrentCode();
            if (displayLanguage == language) return;
            displayLanguage = language;
            RefreshDropdownOptions();
            SetValue(currentValue, false); // Presentation only; never reapply settings on locale changes.
        }

        /// <summary>Assigns the text references used by a runtime-created settings row.</summary>
        public void BindRuntime(TextMeshProUGUI title, TextMeshProUGUI value)
        {
            titleText = title;
            valueText = value;
        }

        /// <summary>Builds a broad, draggable slider for volume settings.</summary>
        public void AddForestSlider()
        {
            if (forestSlider != null || isBoolean || displayTexts != null) return;

            HideStepButtons();
            var go = new GameObject("Forest_VolumeSlider", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Slider));
            go.transform.SetParent(transform, false);
            DATN.UI.ForestUI.Place(go.transform, .48f, .08f, .84f, .92f);

            // The transparent full-row image is the generous pointer target.
            var hitArea = go.GetComponent<Image>();
            hitArea.color = new Color(0f, 0f, 0f, 0f);
            hitArea.raycastTarget = true;

            var track = new GameObject("Track", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            track.transform.SetParent(go.transform, false);
            var trackRect = track.GetComponent<RectTransform>();
            trackRect.anchorMin = new Vector2(0f, .5f);
            trackRect.anchorMax = new Vector2(1f, .5f);
            trackRect.pivot = new Vector2(.5f, .5f);
            trackRect.sizeDelta = new Vector2(0f, 12f);
            var trackImage = track.GetComponent<Image>();
            trackImage.sprite = DATN.UI.ForestUI.WhiteSprite;
            trackImage.color = DATN.UI.ForestUI.Line;
            trackImage.raycastTarget = false;

            var fill = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            fill.transform.SetParent(track.transform, false);
            var fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = fillRect.offsetMax = Vector2.zero;
            var fillImage = fill.GetComponent<Image>();
            fillImage.sprite = DATN.UI.ForestUI.WhiteSprite;
            fillImage.color = DATN.UI.ForestUI.Gold;
            fillImage.raycastTarget = false;

            var handle = new GameObject("Handle", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            handle.transform.SetParent(go.transform, false);
            var handleRect = handle.GetComponent<RectTransform>();
            handleRect.anchorMin = handleRect.anchorMax = new Vector2(0f, .5f);
            // Slider drives the perpendicular anchors to 0..1. Extra height here
            // would be added to the complete row and spill over its border.
            handleRect.sizeDelta = new Vector2(32f, 0f);
            var handleImage = handle.GetComponent<Image>();
            handleImage.sprite = DATN.UI.ForestUI.Art("Button");
            handleImage.type = Image.Type.Sliced;
            handleImage.color = Color.white;
            handleImage.raycastTarget = true;

            forestSlider = go.GetComponent<Slider>();
            forestSlider.direction = Slider.Direction.LeftToRight;
            forestSlider.fillRect = fillRect;
            forestSlider.handleRect = handleRect;
            forestSlider.targetGraphic = handleImage;
            forestSlider.minValue = minValue;
            forestSlider.maxValue = Mathf.Max(minValue, maxValue);
            forestSlider.wholeNumbers = true;
            forestSlider.SetValueWithoutNotify(currentValue);
            forestSlider.onValueChanged.AddListener(value => SetValue(Mathf.RoundToInt(value)));

            var hitLayout = go.AddComponent<LayoutElement>();
            hitLayout.minHeight = 48f;

            if (valueText != null)
            {
                DATN.UI.ForestUI.Place(valueText.transform, .85f, .08f, .99f, .92f);
                valueText.alignment = TextAlignmentOptions.Center;
                valueText.raycastTarget = false;
            }
            SetValue(currentValue, false);
        }

        public void Initialize(int defaultValue, int min, int max, bool isBool, UnityAction<int> callback)
        {
            minValue = min;
            maxValue = Mathf.Max(min, max);
            isBoolean = isBool;
            isVolumeSetting = !isBoolean;
            displayTexts = null;
            onValueChanged = callback;
            displayLanguage = DATN.Localization.LanguageManager.GetCurrentCode();

            if (isBoolean) EnsureDropdown();
            else HideStepButtons();
            SetValue(defaultValue, false);
        }

        public void Initialize(int defaultValue, string[] texts, UnityAction<int> callback)
        {
            displayTexts = texts ?? System.Array.Empty<string>();
            minValue = 0;
            maxValue = Mathf.Max(0, displayTexts.Length - 1);
            isBoolean = false;
            isVolumeSetting = false;
            onValueChanged = callback;
            displayLanguage = DATN.Localization.LanguageManager.GetCurrentCode();

            EnsureDropdown();
            HideStepButtons();
            RefreshDropdownOptions();
            SetValue(defaultValue, false);
        }

        private void HideStepButtons()
        {
            if (leftButton != null) leftButton.gameObject.SetActive(false);
            if (rightButton != null) rightButton.gameObject.SetActive(false);
        }

        private void EnsureDropdown()
        {
            if (forestDropdown != null) return;

            var standard = DATN.UI.ForestUI.Art("Button");
            var panel = DATN.UI.ForestUI.Art("Panel");
            var resources = new TMP_DefaultControls.Resources
            {
                standard = standard,
                background = panel,
                inputField = panel,
                knob = standard,
                checkmark = DATN.UI.ForestUI.WhiteSprite,
                dropdown = DATN.UI.ForestUI.WhiteSprite,
                mask = DATN.UI.ForestUI.WhiteSprite
            };

            var dropdownObject = TMP_DefaultControls.CreateDropdown(resources);
            dropdownObject.name = "Forest_SettingsDropdown";
            dropdownObject.transform.SetParent(transform, false);
            DATN.UI.ForestUI.Place(dropdownObject.transform, .45f, .06f, .99f, .94f);

            forestDropdown = dropdownObject.GetComponent<TMP_Dropdown>();
            forestDropdown.template.sizeDelta = new Vector2(0f, 240f);
            forestDropdown.onValueChanged.AddListener(value => SetValue(value));

            var background = dropdownObject.GetComponent<Image>();
            background.sprite = standard;
            background.type = Image.Type.Sliced;
            background.color = Color.white;
            background.raycastTarget = true;
            forestDropdown.targetGraphic = background;
            var colors = forestDropdown.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.06f, 1.12f, 1.08f, 1f);
            colors.selectedColor = new Color(1.03f, 1.08f, 1.05f, 1f);
            colors.pressedColor = new Color(.72f, .87f, .81f, 1f);
            colors.fadeDuration = .12f;
            forestDropdown.colors = colors;

            var generatedCaption = dropdownObject.transform.Find("Label")?.GetComponent<TMP_Text>();
            if (generatedCaption != null) generatedCaption.gameObject.SetActive(false);
            if (valueText != null)
            {
                DATN.UI.ForestUI.Place(valueText.transform, .53f, .08f, .90f, .92f);
                valueText.alignment = TextAlignmentOptions.MidlineLeft;
                valueText.raycastTarget = false;
                valueText.transform.SetAsLastSibling();
                forestDropdown.captionText = valueText;
            }
            else
            {
                forestDropdown.captionText = generatedCaption;
            }

            var arrow = dropdownObject.transform.Find("Arrow");
            if (arrow != null)
            {
                var arrowImage = arrow.GetComponent<Image>();
                if (arrowImage != null)
                {
                    arrowImage.sprite = DATN.UI.ForestUI.WhiteSprite;
                    arrowImage.color = DATN.UI.ForestUI.Gold;
                    arrowImage.raycastTarget = false;
                    arrowImage.enabled = false;
                }
                var glyph = DATN.UI.ForestUI.Label(arrow, "Forest_DropdownGlyph", "v", "v", 22,
                    0f, 0f, 1f, 1f, TextAlignmentOptions.Center, DATN.UI.ForestUI.Gold);
                glyph.raycastTarget = false;
            }

            var template = forestDropdown.template;
            if (template != null)
            {
                var templateImage = template.GetComponent<Image>();
                if (templateImage != null)
                {
                    templateImage.sprite = panel;
                    templateImage.type = Image.Type.Sliced;
                    templateImage.color = Color.white;
                    templateImage.raycastTarget = true;
                }

                var viewport = template.Find("Viewport");
                var viewportImage = viewport != null ? viewport.GetComponent<Image>() : null;
                if (viewportImage != null)
                {
                    viewportImage.sprite = DATN.UI.ForestUI.WhiteSprite;
                    viewportImage.color = Color.white;
                    viewportImage.raycastTarget = false;
                }

                var item = template.GetComponentInChildren<Toggle>(true);
                if (item != null)
                {
                    var itemRect = item.GetComponent<RectTransform>();
                    if (itemRect != null) itemRect.sizeDelta = new Vector2(0f, 44f);
                    var itemBackground = item.targetGraphic as Image;
                    if (itemBackground != null)
                    {
                        itemBackground.sprite = DATN.UI.ForestUI.WhiteSprite;
                        itemBackground.type = Image.Type.Simple;
                        itemBackground.color = DATN.UI.ForestUI.Surface;
                        itemBackground.raycastTarget = true;
                    }
                    var itemColors = item.colors;
                    itemColors.normalColor = DATN.UI.ForestUI.Surface;
                    itemColors.highlightedColor = DATN.UI.ForestUI.Line;
                    itemColors.selectedColor = new Color(.16f, .32f, .29f, 1f);
                    itemColors.pressedColor = new Color(.22f, .43f, .38f, 1f);
                    item.colors = itemColors;
                    var check = item.graphic as Image;
                    if (check != null) check.color = DATN.UI.ForestUI.Gold;
                }

                var itemText = forestDropdown.itemText;
                if (itemText != null)
                {
                    DATN.UI.EclipseTypography.Apply(itemText);
                    itemText.fontSize = 22f;
                    itemText.enableAutoSizing = true;
                    itemText.fontSizeMin = 18f;
                    itemText.fontSizeMax = 22f;
                    itemText.color = DATN.UI.ForestUI.Ink;
                    itemText.textWrappingMode = TextWrappingModes.NoWrap;
                    itemText.raycastTarget = false;
                }

                var scroll = template.GetComponent<ScrollRect>();
                if (scroll != null)
                {
                    scroll.horizontal = false;
                    scroll.vertical = true;
                    scroll.movementType = ScrollRect.MovementType.Clamped;
                    scroll.scrollSensitivity = 35f;
                    if (scroll.verticalScrollbar != null)
                        scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
                    DATN.UI.ForestUI.StyleScrollRect(scroll);
                }
            }

            RefreshDropdownOptions();
            SetValue(currentValue, false);
        }

        private void RefreshDropdownOptions()
        {
            if (forestDropdown == null) return;
            forestDropdown.options.Clear();
            if (isBoolean)
            {
                forestDropdown.options.Add(new TMP_Dropdown.OptionData(DATN.UI.ForestUI.Tr("Tắt", "OFF")));
                forestDropdown.options.Add(new TMP_Dropdown.OptionData(DATN.UI.ForestUI.Tr("Bật", "ON")));
            }
            else if (displayTexts != null)
            {
                foreach (var option in displayTexts)
                    forestDropdown.options.Add(new TMP_Dropdown.OptionData(LocalizedOption(option)));
            }

            forestDropdown.SetValueWithoutNotify(Mathf.Clamp(currentValue, 0, Mathf.Max(0, forestDropdown.options.Count - 1)));
            forestDropdown.RefreshShownValue();
        }

        private static string LocalizedOption(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            if (value.StartsWith("Vietnamese", System.StringComparison.OrdinalIgnoreCase))
                return DATN.UI.ForestUI.Tr("Tiếng Việt", "Vietnamese");
            if (value.StartsWith("English", System.StringComparison.OrdinalIgnoreCase))
                return DATN.UI.ForestUI.Tr("Tiếng Anh", "English");
            return value;
        }

        private void SetValue(int value, bool notify = true)
        {
            currentValue = Mathf.Clamp(value, minValue, Mathf.Max(minValue, maxValue));

            if (valueText != null)
            {
                if (displayTexts != null && displayTexts.Length > 0)
                    valueText.text = LocalizedOption(displayTexts[Mathf.Clamp(currentValue, 0, displayTexts.Length - 1)]);
                else if (isBoolean)
                    valueText.text = currentValue == 1 ? DATN.UI.ForestUI.Tr("Bật", "ON") : DATN.UI.ForestUI.Tr("Tắt", "OFF");
                else if (isVolumeSetting)
                {
                    float percentage = maxValue > minValue ? Mathf.InverseLerp(minValue, maxValue, currentValue) * 100f : 100f;
                    valueText.text = Mathf.RoundToInt(percentage) + "%";
                }
                else
                    valueText.text = currentValue.ToString();
            }

            if (forestSlider != null)
            {
                forestSlider.minValue = minValue;
                forestSlider.maxValue = Mathf.Max(minValue, maxValue);
                forestSlider.SetValueWithoutNotify(currentValue);
            }

            if (forestDropdown != null)
            {
                RefreshDropdownOptions();
                forestDropdown.SetValueWithoutNotify(Mathf.Clamp(currentValue, 0, Mathf.Max(0, forestDropdown.options.Count - 1)));
                forestDropdown.RefreshShownValue();
            }

            if (notify) onValueChanged?.Invoke(currentValue);
        }

        public void UpdateValue(int value) => SetValue(value);

        public void SetValueWithoutNotify(int value) => SetValue(value, false);
    }
}
