#region

using System;
using System.Linq;
using DATN.Localization;
using RGame.Framework;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

#endregion

namespace RGame.RoguelikeKit
{
    public class SettingPanel : MonoBehaviour
    {
        [SerializeField] private SettingsSO _currentSettings;
        [SerializeField] private VoidEventChannelSO SaveSettingsEvent;

        [Header("Setting Items")] [SerializeField]
        private SettingItem masterVolumeItem;

        [SerializeField] private SettingItem musicVolumeItem;
        [SerializeField] private SettingItem sfxVolumeItem;
        [SerializeField] private SettingItem resolutionItem;
        [SerializeField] private SettingItem fullscreenItem;
        [SerializeField] private SettingItem languageItem;
        [SerializeField] private SettingItem showDamageItem;

        private Locale[] availableLocales;
        private bool settingItemsInitialized;
        private bool runtimeSettingsPanel;

        public UnityAction Closed;
        private string[] localeDisplayNames;
        private string[] resolutionDisplayTexts;

        public bool IsRuntimeSettingsPanel => runtimeSettingsPanel;

        private void OnEnable()
        {
            LocalizationSettings.SelectedLocaleChanged += RefreshLanguage;
            RefreshLanguage(LocalizationSettings.SelectedLocale);
        }

        private void OnDisable()
        {
            LocalizationSettings.SelectedLocaleChanged -= RefreshLanguage;
        }

        private void RefreshLanguage(Locale locale)
        {
            if (availableLocales == null || locale == null || languageItem == null) return;
            int index = Array.IndexOf(availableLocales, locale);
            if (index >= 0) languageItem.SetValueWithoutNotify(index);
        }

        private void Start()
        {
            if (settingItemsInitialized) return;
            InitializeLocales();
            InitializeResolutions();
            InitializeSettingItems();
        }

        /// <summary>
        /// Supplies the same settings model and save event used by the menu to a
        /// runtime-created panel shown over a paused match.
        /// </summary>
        public void ConfigureRuntime(SettingsSO settings, VoidEventChannelSO saveEvent,
            SettingItem master, SettingItem music, SettingItem sfx, SettingItem resolution,
            SettingItem fullscreen, SettingItem language, SettingItem showDamage)
        {
            _currentSettings = settings;
            SaveSettingsEvent = saveEvent;
            masterVolumeItem = master;
            musicVolumeItem = music;
            sfxVolumeItem = sfx;
            resolutionItem = resolution;
            fullscreenItem = fullscreen;
            languageItem = language;
            showDamageItem = showDamage;
            runtimeSettingsPanel = true;

            InitializeLocales();
            InitializeResolutions();
            InitializeSettingItems();
        }

        public void CloseButton()
        {
            ShadowgroveAudio.Play(SoundCue.UiSelect);
            Closed?.Invoke();
        }

        public void RequestRestoreDefaults()
        {
            DATN.UI.ConfirmationDialog.Show(transform,
                "Khôi phục mặc định?", "Restore defaults?",
                "Tự chọn hiển thị phù hợp máy và màn hình hiện tại; đặt lại âm thanh và ngôn ngữ. Giữ vàng, nâng cấp và trận đã lưu.",
                "Recommend display settings for this device and monitor; reset audio and language. Keep gold, upgrades and saved runs.",
                RestoreDefaults, "KHÔI PHỤC", "RESTORE");
        }

        private void RestoreDefaults()
        {
            if (_currentSettings == null) return;
            _currentSettings.ApplyRecommendedDefaults();
            SaveSettingsEvent?.RaiseEvent();
            string code = Application.systemLanguage == SystemLanguage.Vietnamese ? "vi" : "en";
            var locale = availableLocales?.FirstOrDefault(candidate => candidate.Identifier.Code == code);
            if (locale != null) LanguageManager.Instance?.SetLanguage(locale);
            InitializeResolutions();
            InitializeSettingItems();
        }

        private void InitializeLocales()
        {
            var locales = LocalizationSettings.AvailableLocales?.Locales;
            availableLocales = locales != null ? locales.ToArray() : Array.Empty<Locale>();
            localeDisplayNames = availableLocales.Select(locale =>
            {
                string code = locale.Identifier.Code;
                if (code == "vi") return "Vietnamese";
                if (code == "en") return "English";
                return locale.LocaleName;
            }).ToArray();
        }

        private void InitializeResolutions()
        {
            var resolutions = RecommendedSettings.DisplayModes();
            resolutionDisplayTexts = resolutions
                .Select(r => $"{r.width}x{r.height} @{Math.Round(r.refreshRateRatio.value)}Hz")
                .ToArray();
            if (resolutionDisplayTexts.Length == 0)
                resolutionDisplayTexts = new[] { $"{Screen.width}x{Screen.height}" };
        }


        private void InitializeSettingItems()
        {
            if (_currentSettings == null) return;

            masterVolumeItem.Initialize(
                Mathf.RoundToInt(_currentSettings.MasterVolume * 10),
                0, 10, false,
                value => SettingMasterVolume(value));

            musicVolumeItem.Initialize(
                Mathf.RoundToInt(_currentSettings.MusicVolume * 10),
                0, 10, false,
                value => SettingMusicVolume(value));

            sfxVolumeItem.Initialize(
                Mathf.RoundToInt(_currentSettings.SfxVolume * 10),
                0, 10, false,
                value => SettingSFXVolume(value));

            resolutionItem.Initialize(
                _currentSettings.ResolutionsIndex,
                resolutionDisplayTexts,
                value => SettingResolution(value));

            fullscreenItem.Initialize(
                _currentSettings.IsFullscreen ? 1 : 0,
                0, 1, true,
                value => SettingFullscreen(value == 1));

            var currentLocaleIndex = Array.FindIndex(availableLocales,
                locale => locale.Identifier.Code == LanguageManager.GetCurrentCode());
            languageItem.Initialize(
                currentLocaleIndex,
                localeDisplayNames,
                value => SettingLanguage(value));

            showDamageItem.Initialize(
                _currentSettings.IsShowDamage ? 1 : 0,
                0, 1, true,
                value => SettingShowDamage(value == 1));

            settingItemsInitialized = true;
        }

        private void SettingMasterVolume(int value)
        {
            var normalizedValue = value / 10f;
            SaveSettings(
                _currentSettings.MusicVolume,
                _currentSettings.SfxVolume,
                normalizedValue,
                _currentSettings.ResolutionsIndex,
                _currentSettings.IsFullscreen,
                _currentSettings.IsShowDamage
            );
        }

        private void SettingMusicVolume(int value)
        {
            var normalizedValue = value / 10f;
            SaveSettings(
                normalizedValue,
                _currentSettings.SfxVolume,
                _currentSettings.MasterVolume,
                _currentSettings.ResolutionsIndex,
                _currentSettings.IsFullscreen,
                _currentSettings.IsShowDamage
            );
        }

        private void SettingSFXVolume(int value)
        {
            var normalizedValue = value / 10f;
            SaveSettings(
                _currentSettings.MusicVolume,
                normalizedValue,
                _currentSettings.MasterVolume,
                _currentSettings.ResolutionsIndex,
                _currentSettings.IsFullscreen,
                _currentSettings.IsShowDamage
            );
            ShadowgroveAudio.Play(SoundCue.UiSelect);
        }

        private void SettingResolution(int value)
        {
            _currentSettings.SetManualDisplay();
            SaveSettings(
                _currentSettings.MusicVolume,
                _currentSettings.SfxVolume,
                _currentSettings.MasterVolume,
                value,
                _currentSettings.IsFullscreen,
                _currentSettings.IsShowDamage
            );
        }

        private void SettingFullscreen(bool isFullscreen)
        {
            _currentSettings.SetManualDisplay();
            SaveSettings(
                _currentSettings.MusicVolume,
                _currentSettings.SfxVolume,
                _currentSettings.MasterVolume,
                _currentSettings.ResolutionsIndex,
                isFullscreen,
                _currentSettings.IsShowDamage
            );
        }

        private void SettingLanguage(int localeIndex)
        {
            if (availableLocales != null && localeIndex >= 0 && localeIndex < availableLocales.Length)
                LanguageManager.Instance?.SetLanguage(availableLocales[localeIndex]);
        }

        private void SettingShowDamage(bool showDamage)
        {
            SaveSettings(
                _currentSettings.MusicVolume,
                _currentSettings.SfxVolume,
                _currentSettings.MasterVolume,
                _currentSettings.ResolutionsIndex,
                _currentSettings.IsFullscreen,
                showDamage
            );
        }

        private void SaveSettings(float _musicVolume, float _sfxVolume, float _masterVolume, int _resolutionsIndex, bool _isFullscreen, bool _damageShow)
        {
            if (_currentSettings == null) return;
            _currentSettings.SaveSettings(_musicVolume, _sfxVolume, _masterVolume, _resolutionsIndex, _isFullscreen, _damageShow);
            SaveSettingsEvent?.RaiseEvent();
        }
    }
}
