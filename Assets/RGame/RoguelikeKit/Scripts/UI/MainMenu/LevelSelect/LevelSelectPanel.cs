#region

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#endregion

namespace RGame.RoguelikeKit
{
    public class LevelSelectPanel : MonoBehaviour
    {
        private static readonly Color NormalColor = Color.white;
        private static readonly Color FocusColor = new Color(1.1f, 1.1f, 0.87f, 1f);
        [SerializeField] private GameObject mSelectList;
        [SerializeField] private LevelItem mLevelPrefab;
        [SerializeField] private List<LevelConfigSO> mLevelSos;
        private List<LevelItem> _levelItems = new List<LevelItem>();
        public UnityAction Closed;
        public UnityAction Confirm;

        private void Start()
        {
            CreateLevelItem();
        }

        private void CreateLevelItem()
        {
            foreach (var item in mLevelSos)
            {
                var levelItem = Instantiate(mLevelPrefab, mSelectList.transform);

                levelItem.Initialization(item);
                
                levelItem.OnPointerEnterAction += PointerEnterAction;
                levelItem.OnPointerExitAction += PointerExitAction;
                levelItem.OnPointerDownAction += PointerDownAction;
                _levelItems.Add(levelItem);
            }
            var selection=Resources.FindObjectsOfTypeAll<LevelAndCharacterSO>();
            if(selection.Length>0&&(selection[0].SelectLevelSO==null||!CampaignProgress.IsUnlocked(selection[0].SelectLevelSO.name)))
                selection[0].SelectLevelSO=mLevelSos.Find(x=>CampaignProgress.IsUnlocked(x.name));
            DATN.UI.ForestUI.Refresh();
        }

        public void ClosedButton()
        {
            ShadowgroveAudio.Play(SoundCue.UiSelect);
            Closed.Invoke();
        }

        public void ConfirmButton()
        {
            var selection=Resources.FindObjectsOfTypeAll<LevelAndCharacterSO>();
            if(selection.Length==0||selection[0].SelectLevelSO==null)return;
            if(!CampaignProgress.IsUnlocked(selection[0].SelectLevelSO.name)){ShowLockNotice(selection[0].SelectLevelSO.name);return;}
            ShadowgroveAudio.Play(SoundCue.UiConfirm);
            Confirm.Invoke();
        }
        
        private void PointerEnterAction(LevelItem item)
        {
            item.BackgroundImage.color = FocusColor;
        }

        private void PointerExitAction(LevelItem item)
        {
            if (item.IsSelected) return;
            item.BackgroundImage.color = NormalColor;
        }

        private void PointerDownAction(LevelItem item)
        {
            if(!CampaignProgress.IsUnlocked(item.Config.name)){ShowLockNotice(item.Config.name);return;}
            for (int i = 0; i < _levelItems.Count; i++)
            {
                _levelItems[i].BackgroundImage.color = NormalColor;
                _levelItems[i].IsSelected = false;
            }
            item.BackgroundImage.color = FocusColor;
            item.IsSelected = true;
            ShadowgroveAudio.Play(SoundCue.UiSelect);
        }

        private float noticeUntil;
        public void ShowLockNotice(string key)
        {
            var notice=DATN.UI.ForestUI.Picture(transform,"Campaign_LockNotice","Panel",.25f,.055f,.72f,.145f);
            DATN.UI.ForestUI.Label(notice.transform,"Text",CampaignProgress.LockReason(key),CampaignProgress.LockReason(key),21,.04f,.05f,.96f,.95f,TMPro.TextAlignmentOptions.Center);
            notice.gameObject.SetActive(true);noticeUntil=Time.unscaledTime+4;
        }
        void Update(){var notice=transform.Find("Campaign_LockNotice");if(notice!=null&&Time.unscaledTime>noticeUntil)notice.gameObject.SetActive(false);}
        private void OnDestroy()
        {
            for (int i = 0; i < _levelItems.Count; i++)
            {
                _levelItems[i].OnPointerEnterAction -= PointerEnterAction;
                _levelItems[i].OnPointerExitAction -= PointerExitAction;
                _levelItems[i].OnPointerDownAction -= PointerDownAction;
            }
        }
    }
}

