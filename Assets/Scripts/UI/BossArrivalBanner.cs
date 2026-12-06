using System;
using DATN.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using RGame.RoguelikeKit;

namespace DATN.UI
{
    [DisallowMultipleComponent]
    public sealed class BossArrivalBanner : MonoBehaviour
    {
        public const float DisplayDuration = BossEntrance.TotalSeconds + .8f;
        private const float FadeInDuration = 0.22f;
        private const float FadeOutDuration = 0.38f;
        private const float EntranceMotionDuration = 0.42f;

        private static readonly Sprite[] PortraitCache = new Sprite[5];
        private static readonly bool[] PortraitResolved = new bool[5];

        private CanvasGroup _canvasGroup;
        private RectTransform _bannerRect;
        private RectTransform _plateRect;
        private RectTransform _markRect;
        private Image _plate;
        private Image _accentRail;
        private Image _portrait;
        private Image _sigil;
        private TMP_Text _announcementLabel;
        private TMP_Text _bossNameLabel;
        private Vector2 _restPosition;
        private int _displayedKind = -1;
        private float _elapsed;
        private string _language;
        private bool _showing;

        public bool IsVisible => _showing && _canvasGroup != null && _canvasGroup.alpha > 0.01f;
        public int DisplayedKind => _displayedKind;
        public float ShownSeconds => _elapsed;

        private void Awake()
        {
            BuildView();
            RefreshLocale(true);
        }

        private void Update()
        {
            if (_canvasGroup == null || !_showing)
                return;

            RefreshLocale(false);

            // Scaled time keeps the warning, its entrance motion, and hold frozen on pause.
            if (Time.timeScale <= 0f)
            {
                _canvasGroup.alpha = 0f;
                return;
            }

            _elapsed += Time.deltaTime;
            if (_elapsed >= DisplayDuration)
            {
                Hide();
                return;
            }

            float enter = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(_elapsed / FadeInDuration));
            float fadeOutStart = DisplayDuration - FadeOutDuration;
            float exit = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((_elapsed - fadeOutStart) / FadeOutDuration));
            _canvasGroup.alpha = enter * (1f - exit);
            UpdateEntranceMotion();
        }

        public void Show(int kind)
        {
            if (kind < 0 || kind >= BossCatalog.Colors.Length)
            {
                Hide();
                return;
            }

            if (_canvasGroup == null)
                BuildView();

            _displayedKind = kind;
            _elapsed = 0f;
            _showing = true;
            RefreshLocale(true);
            ResetEntranceMotion();
            _canvasGroup.alpha = 0f;
        }

        public void Hide()
        {
            _showing = false;
            _displayedKind = -1;
            _elapsed = 0f;

            if (_canvasGroup != null)
                _canvasGroup.alpha = 0f;
            ResetEntranceMotion();
        }

        private void BuildView()
        {
            if (_canvasGroup != null)
                return;

            var canvasObject = new GameObject(
                "BossArrivalBannerCanvas",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(CanvasGroup));
            canvasObject.transform.SetParent(transform, false);

            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 220;

            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            _canvasGroup = canvasObject.GetComponent<CanvasGroup>();
            _canvasGroup.alpha = 0f;
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;

            var contentObject = new GameObject("BossArrivalContent", typeof(RectTransform));
            contentObject.transform.SetParent(canvasObject.transform, false);
            var contentRect = contentObject.GetComponent<RectTransform>();
            contentRect.anchorMin = Vector2.zero;
            contentRect.anchorMax = Vector2.one;
            contentRect.offsetMin = Vector2.zero;
            contentRect.offsetMax = Vector2.zero;
            contentRect.pivot = new Vector2(0.5f, 0.5f);
            contentRect.localScale = Vector3.one;
            _bannerRect = contentRect;
            _restPosition = contentRect.anchoredPosition;

            _plate = ForestUI.Picture(contentRect, "BossArrivalPlate", "Panel", 0.24f, 0.64f, 0.76f, 0.82f);
            _plate.type = Image.Type.Sliced;
            _plate.preserveAspect = false;
            _plate.raycastTarget = false;
            _plateRect = _plate.rectTransform;

            _accentRail = CreateImage(contentRect, "BossArrivalAccentRail", 0.24f, 0.647f, 0.244f, 0.813f);

            _sigil = CreateImage(contentRect, "BossArrivalSigil", 0.257f, 0.681f, 0.315f, 0.779f);
            _sigil.sprite = Resources.Load<Sprite>("SGJade/EclipseEmblem");
            if (_sigil.sprite == null)
                _sigil.sprite = ForestUI.Art("sigil");
            _sigil.preserveAspect = true;
            _markRect = _sigil.rectTransform;

            _portrait = CreateImage(contentRect, "BossArrivalPortrait", 0.265f, 0.672f, 0.31f, 0.788f);
            _portrait.preserveAspect = true;

            _announcementLabel = ForestUI.Label(
                contentRect,
                "BossArrivalAnnouncement",
                "BOSS ĐANG ĐẾN",
                "BOSS INCOMING",
                18f,
                0.337f, 0.765f, 0.735f, 0.802f,
                TextAlignmentOptions.MidlineLeft,
                ForestUI.Muted);
            _bossNameLabel = ForestUI.Label(
                contentRect,
                "BossArrivalName",
                string.Empty,
                string.Empty,
                42f,
                0.337f, 0.682f, 0.735f, 0.758f,
                TextAlignmentOptions.MidlineLeft,
                ForestUI.Ink, true);

            StyleLabel(_announcementLabel, 16f, 18f, false);
            StyleLabel(_bossNameLabel, 29f, 42f, true);
            DisableForestLocalizer(_announcementLabel);
            DisableForestLocalizer(_bossNameLabel);
            EclipseTypography.Apply(_announcementLabel);
            EclipseTypography.Apply(_bossNameLabel, true);
        }

        private static Image CreateImage(Transform parent, string name, float xMin, float yMin, float xMax, float yMax)
        {
            var imageObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            imageObject.transform.SetParent(parent, false);
            ForestUI.Place(imageObject.transform, xMin, yMin, xMax, yMax);

            var image = imageObject.GetComponent<Image>();
            image.raycastTarget = false;
            return image;
        }

        private static void StyleLabel(TMP_Text label, float minimumSize, float maximumSize, bool title)
        {
            label.fontStyle = title ? FontStyles.Bold : FontStyles.Normal;
            label.enableAutoSizing = true;
            label.fontSizeMin = minimumSize;
            label.fontSizeMax = maximumSize;
            label.enableWordWrapping = false;
            label.overflowMode = TextOverflowModes.Truncate;
            label.raycastTarget = false;
            label.outlineWidth = 0.12f;
            label.outlineColor = Color.black;
        }

        private static void DisableForestLocalizer(TMP_Text label)
        {
            var localizer = label.GetComponent<ForestText>();
            if (localizer != null)
                localizer.enabled = false;
        }

        private static Sprite LoadPortrait(int kind)
        {
            if (PortraitResolved[kind])
                return PortraitCache[kind];

            PortraitResolved[kind] = true;
            Sprite[] frames = Resources.LoadAll<Sprite>("SGBosses/AnimationSheets/" + BossCatalog.Ids[kind]);
            if (frames == null || frames.Length == 0)
                return null;

            int firstFrameIndex = int.MaxValue;
            Sprite firstFrame = null;
            foreach (Sprite frame in frames)
            {
                if (frame == null || !TryGetFrameIndex(frame.name, out int frameIndex) || frameIndex >= firstFrameIndex)
                    continue;
                if (!HasVisiblePixels(frame))
                    continue;

                firstFrameIndex = frameIndex;
                firstFrame = frame;
            }

            PortraitCache[kind] = firstFrame;
            return firstFrame;
        }

        private static bool TryGetFrameIndex(string spriteName, out int frameIndex)
        {
            frameIndex = int.MaxValue;
            int separator = spriteName.LastIndexOf('_');
            return separator >= 0 && int.TryParse(spriteName.Substring(separator + 1), out frameIndex);
        }

        private static bool HasVisiblePixels(Sprite sprite)
        {
            if (sprite == null || sprite.texture == null || sprite.rect.width < 1f || sprite.rect.height < 1f)
                return false;
            if (!sprite.texture.isReadable)
                return false;

            try
            {
                Rect rect = sprite.textureRect;
                Color[] pixels = sprite.texture.GetPixels(
                    Mathf.RoundToInt(rect.x),
                    Mathf.RoundToInt(rect.y),
                    Mathf.RoundToInt(rect.width),
                    Mathf.RoundToInt(rect.height));
                for (int i = 0; i < pixels.Length; i++)
                    if (pixels[i].a > 0.02f)
                        return true;
            }
            catch (UnityException)
            {
                return false;
            }

            return false;
        }

        private void ResetEntranceMotion()
        {
            if (_bannerRect != null)
                _bannerRect.anchoredPosition = _restPosition;
            if (_plateRect != null)
                _plateRect.localScale = Vector3.one;
            if (_markRect != null)
                _markRect.localRotation = Quaternion.identity;

            Sprite portrait = _displayedKind >= 0 ? LoadPortrait(_displayedKind) : null;
            if (_portrait != null)
            {
                _portrait.type = Image.Type.Simple;
                _portrait.fillAmount = 1f;
                _portrait.sprite = portrait;
                _portrait.enabled = portrait != null;
            }

            if (_sigil != null)
            {
                _sigil.enabled = _sigil.sprite != null &&
                    (_displayedKind == 0 || _displayedKind == 4 || (_displayedKind >= 0 && portrait == null));
                _sigil.type = Image.Type.Simple;
                _sigil.fillAmount = 1f;
                _sigil.color = _displayedKind >= 0 ? BossCatalog.Colors[_displayedKind] : Color.white;
            }

            if (_accentRail != null)
                _accentRail.color = _displayedKind >= 0 ? BossCatalog.Colors[_displayedKind] : ForestUI.Gold;

            if (_displayedKind == 1 && _portrait != null)
            {
                _portrait.type = Image.Type.Filled;
                _portrait.fillMethod = Image.FillMethod.Horizontal;
                _portrait.fillOrigin = (int)Image.OriginHorizontal.Left;
                _portrait.fillAmount = 0f;
            }
            else if (_displayedKind == 0 && _sigil != null)
            {
                _sigil.type = Image.Type.Filled;
                _sigil.fillMethod = Image.FillMethod.Radial360;
                _sigil.fillOrigin = (int)Image.Origin360.Top;
                _sigil.fillClockwise = false;
                _sigil.fillAmount = 0f;
            }
            else if (_displayedKind == 4 && _markRect != null)
                _markRect.localRotation = Quaternion.Euler(0f, 0f, -25f);

            if (_displayedKind == 2 && _bannerRect != null)
                _bannerRect.anchoredPosition = _restPosition + Vector2.up * 10f;
            else if (_displayedKind == 3 && _bannerRect != null)
                _bannerRect.anchoredPosition = _restPosition + Vector2.right * 24f;
            else if (_displayedKind == 1 && _plateRect != null)
                _plateRect.localScale = new Vector3(0.84f, 1f, 1f);
        }

        private void UpdateEntranceMotion()
        {
            if (_displayedKind < 0)
                return;

            float progress = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(_elapsed / EntranceMotionDuration));
            switch (_displayedKind)
            {
                case 0:
                    if (_sigil != null)
                        _sigil.fillAmount = progress;
                    break;
                case 1:
                    if (_plateRect != null)
                        _plateRect.localScale = new Vector3(Mathf.Lerp(0.84f, 1f, progress), 1f, 1f);
                    if (_portrait != null)
                        _portrait.fillAmount = progress;
                    break;
                case 2:
                    if (_bannerRect != null)
                        _bannerRect.anchoredPosition = _restPosition + Vector2.up * (10f * (1f - progress));
                    break;
                case 3:
                    if (_bannerRect != null)
                        _bannerRect.anchoredPosition = _restPosition + Vector2.right * (24f * (1f - progress));
                    break;
                case 4:
                    if (_markRect != null)
                        _markRect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-25f, 0f, progress));
                    break;
            }
        }

        private void RefreshLocale(bool force)
        {
            string code = LanguageManager.GetCurrentCode();
            if (!force && code == _language)
                return;

            _language = code;
            bool vietnamese = code == "vi";

            if (_announcementLabel != null)
                _announcementLabel.text = vietnamese ? "BOSS ĐANG ĐẾN" : "BOSS INCOMING";

            if (_bossNameLabel != null && _displayedKind >= 0)
            {
                _bossNameLabel.text = BossCatalog.Name(_displayedKind, vietnamese);
                _bossNameLabel.color = BossCatalog.Colors[_displayedKind];
            }
        }

        private void OnDisable()
        {
            Hide();
        }
    }
}
