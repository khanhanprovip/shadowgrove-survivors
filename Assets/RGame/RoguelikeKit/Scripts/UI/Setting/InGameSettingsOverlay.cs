using System.Linq;
using DATN.Trial;
using RGame.Framework;
using RGame.RoguelikeKit;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DATN.UI
{
    /// <summary>
    /// Adds a settings entry point to the pause screen. The panel is generated
    /// from the existing SettingsSO and SaveSettingEvent so it shares the same
    /// values and persistence path as the menu settings screen.
    /// </summary>
    public sealed class InGameSettingsOverlay : MonoBehaviour
    {
        private static InGameSettingsOverlay activeOverlay;

        private TrialController round;
        private Button openButton;
        private GameObject page;
        private SettingPanel settingPanel;
        private bool initialized;
        private bool isOpen;

        public static bool IsOpen => activeOverlay != null && activeOverlay.isOpen;

        public static bool IsOpenFor(TrialController controller)
        {
            return controller != null && activeOverlay != null && activeOverlay.isOpen && activeOverlay.round == controller;
        }

        public void Initialize()
        {
            if (initialized) return;
            initialized = true;
            round = FindFirstObjectByType<TrialController>();
            openButton = ForestUI.NewButton(transform, "Forest_PauseSettingsButton",
                "CÀI ĐẶT", "SETTINGS", Open, .065f, .14f, .285f, .205f);
            openButton.gameObject.SetActive(true);
        }

        public void Open()
        {
            if (round == null || !round.IsPaused || round.IsEnded) return;
            if (!EnsurePage()) return;

            if (activeOverlay != null && activeOverlay != this)
                activeOverlay.Close();

            activeOverlay = this;
            isOpen = true;
            page.SetActive(true);
            page.transform.SetAsLastSibling();
            ForestUI.Refresh();
        }

        public void Close()
        {
            if (!isOpen && (page == null || !page.activeSelf)) return;
            isOpen = false;
            if (activeOverlay == this) activeOverlay = null;
            if (page != null) page.SetActive(false);

            if (EventSystem.current != null && openButton != null && openButton.isActiveAndEnabled)
                EventSystem.current.SetSelectedGameObject(openButton.gameObject);
        }

        private bool EnsurePage()
        {
            if (page != null) return true;

            var settings = Resources.FindObjectsOfTypeAll<SettingsSO>()
                .FirstOrDefault(candidate => candidate != null && candidate.name == "Settings");
            var saveEvent = Resources.FindObjectsOfTypeAll<VoidEventChannelSO>()
                .FirstOrDefault(candidate => candidate != null && candidate.name == "SaveSettingEvent");
            if (settings == null || saveEvent == null)
            {
                if (openButton != null) openButton.interactable = false;
                return false;
            }

            page = new GameObject("Forest_InGameSettingsPanel",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
            page.transform.SetParent(transform, false);
            ForestUI.Place(page.transform, 0f, 0f, 1f, 1f);
            page.transform.SetAsLastSibling();
            var pageImage = page.GetComponent<Image>();
            pageImage.color = new Color(ForestUI.Dark.r, ForestUI.Dark.g, ForestUI.Dark.b, .96f);
            pageImage.raycastTarget = true;
            var canvasGroup = page.GetComponent<CanvasGroup>();
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;

            var group = new GameObject("SettingGroup", typeof(RectTransform));
            group.transform.SetParent(page.transform, false);
            var list = new GameObject("Setting Items", typeof(RectTransform));
            list.transform.SetParent(group.transform, false);

            var master = CreateRow(list.transform, "Setting_Item", "Âm lượng chung", "MASTER VOLUME");
            var music = CreateRow(list.transform, "Setting_Item (1)", "Âm lượng nhạc", "MUSIC VOLUME");
            var sfx = CreateRow(list.transform, "Setting_Item (2)", "Âm lượng hiệu ứng", "SOUND EFFECTS");
            var resolution = CreateRow(list.transform, "Setting_Item (3)", "Độ phân giải", "RESOLUTION");
            var fullscreen = CreateRow(list.transform, "Setting_Item (4)", "Toàn màn hình", "FULLSCREEN");
            var language = CreateRow(list.transform, "Setting_Item (6)", "Ngôn ngữ", "LANGUAGE");
            var showDamage = CreateRow(list.transform, "Setting_Item (5)", "Hiện sát thương", "SHOW DAMAGE");

            settingPanel = page.AddComponent<SettingPanel>();
            settingPanel.ConfigureRuntime(settings, saveEvent,
                master, music, sfx, resolution, fullscreen, language, showDamage);
            settingPanel.Closed += Close;
            ForestUI.NewButton(page.transform, "ButtonClose", "LƯU VÀ ĐÓNG", "SAVE & CLOSE",
                settingPanel.CloseButton, .77f, .05f, .94f, .12f, true);

            page.SetActive(false);
            return true;
        }

        private static SettingItem CreateRow(Transform parent, string name, string vi, string en)
        {
            var row = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(SettingItem));
            row.transform.SetParent(parent, false);
            var background = row.GetComponent<Image>();
            background.sprite = ForestUI.Art("Button");
            background.type = Image.Type.Sliced;
            background.color = Color.white;
            background.raycastTarget = false;

            var title = ForestUI.Label(row.transform, "Setting_Title", vi, en, 24,
                .01f, .05f, .43f, .95f, TextAlignmentOptions.MidlineLeft, ForestUI.Ink);
            var optionObject = new GameObject("CurrentOption", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            optionObject.transform.SetParent(row.transform, false);
            var value = optionObject.GetComponent<TextMeshProUGUI>();
            ForestUI.Place(value.transform, .53f, .08f, .90f, .92f);
            EclipseTypography.Apply(value);
            value.fontSize = 24f;
            value.enableAutoSizing = true;
            value.fontSizeMin = 18f;
            value.fontSizeMax = 24f;
            value.color = ForestUI.Ink;
            value.alignment = TextAlignmentOptions.MidlineLeft;
            value.raycastTarget = false;
            row.GetComponent<SettingItem>().BindRuntime(title as TextMeshProUGUI, value);
            return row.GetComponent<SettingItem>();
        }

        private void OnDisable()
        {
            Close();
        }

        private void OnDestroy()
        {
            if (activeOverlay == this) activeOverlay = null;
        }
    }
}
