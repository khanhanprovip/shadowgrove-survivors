#region

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

#endregion

namespace RGame.RoguelikeKit
{
    public class LevelItem : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler, IPointerExitHandler
    {
        [SerializeField] private LevelAndCharacterSO mLevelAndCharacterSO;

        [SerializeField] private TextMeshProUGUI mDescription;
        [SerializeField] private Image mPreviewImage;
        public Image BackgroundImage;
        public UnityAction<LevelItem> OnPointerEnterAction;
        public UnityAction<LevelItem> OnPointerDownAction;
        public UnityAction<LevelItem> OnPointerExitAction;
        public bool IsSelected;
        private LevelConfigSO _config;
        public LevelConfigSO Config => _config;
        public Image PreviewImage => mPreviewImage;
        public TextMeshProUGUI Description => mDescription;
        private string _lastLocale;
        private TMP_Text lockBadge;
        private GameObject lockIcon;

        public void Initialization(LevelConfigSO _configSo)
        {
            _config = _configSo;
            // Each card uses its own level configuration. The inherited kit
            // LocalizeStringEvent otherwise overwrites it after a locale switch.
            if (mDescription.TryGetComponent<LocalizeStringEvent>(out var defaultDescription))
                defaultDescription.enabled = false;
            RefreshDescription();
            mPreviewImage.sprite = _configSo.PreviewImage;
            mPreviewImage.preserveAspect = true;
            mPreviewImage.color = _configSo.PreviewImage == null
                ? new Color(0.055f, 0.105f, 0.075f, 1f)
                : Color.white;

            GetComponent<Button>().onClick.AddListener(() => { if(CampaignProgress.IsUnlocked(_configSo.name))mLevelAndCharacterSO.SelectLevelSO = _configSo; });
        }

        private void Update()
        {
            string locale = DATN.Localization.LanguageManager.Instance != null
                ? DATN.Localization.LanguageManager.Instance.CurrentCode
                : PlayerPrefs.GetString(DATN.Localization.LanguageManager.PrefsKey, "");
            if (locale != _lastLocale) RefreshDescription();
            if(_config!=null)
            {
                bool unlocked=CampaignProgress.IsUnlocked(_config.name);GetComponent<Button>().interactable=unlocked;
                if(lockBadge==null)lockBadge=DATN.UI.ForestUI.Label(transform,"Campaign_Lock","KHÓA","LOCKED",17,.58f,.015f,.95f,.13f,color:DATN.UI.ForestUI.Muted);
                lockBadge.gameObject.SetActive(!unlocked);
                if(lockIcon==null)
                {
                    var plate=DATN.UI.ForestUI.Picture(transform,"Campaign_LockIcon","Button",.77f,.52f,.96f,.95f);
                    plate.color=new Color(.8f,.9f,.85f,.96f);plate.raycastTarget=false;lockIcon=plate.gameObject;
                    var icon=new GameObject("Padlock",typeof(RectTransform),typeof(CanvasRenderer),typeof(DATN.UI.CampaignLockIcon));icon.transform.SetParent(lockIcon.transform,false);
                    var rect=icon.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=Vector2.one*.5f;rect.sizeDelta=new Vector2(48,48);icon.GetComponent<DATN.UI.CampaignLockIcon>().color=DATN.UI.ForestUI.Gold;icon.GetComponent<DATN.UI.CampaignLockIcon>().raycastTarget=false;
                }
                lockIcon.SetActive(!unlocked);if(!unlocked)lockIcon.transform.SetAsLastSibling();
            }
        }

        private void RefreshDescription()
        {
            if (_config == null || mDescription == null) return;
            _lastLocale = DATN.Localization.LanguageManager.Instance != null
                ? DATN.Localization.LanguageManager.Instance.CurrentCode
                : PlayerPrefs.GetString(DATN.Localization.LanguageManager.PrefsKey, "");
            mDescription.text = DATN.Localization.LanguageManager.GetLevelDescription(
                _config.name, _config.LevelDescription);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            OnPointerEnterAction?.Invoke(this);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if(_config!=null&&!CampaignProgress.IsUnlocked(_config.name)){GetComponentInParent<LevelSelectPanel>()?.ShowLockNotice(_config.name);return;}
            OnPointerDownAction?.Invoke(this);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            OnPointerExitAction?.Invoke(this);
        }
    }
}
