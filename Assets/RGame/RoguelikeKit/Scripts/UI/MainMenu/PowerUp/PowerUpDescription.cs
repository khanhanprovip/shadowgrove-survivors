using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace RGame.RoguelikeKit
{
    public class PowerUpDescription : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI mTitle;
        [SerializeField] private TextMeshProUGUI mDescription;
        [SerializeField] private TextMeshProUGUI mGoldCount;

        private UnityAction mUpgradeAction;
        private string currentTitle, currentDescription, language;
        private int currentCost;
        private GameObject insufficientGoldNotice;
        private float noticeExpiresAt;

        public void SelectPowerUp(string _title, string _description, int _requireGold, UnityAction _upgrade)
        {
            HideGoldNotice();
            mUpgradeAction = null;
            mUpgradeAction += _upgrade;

            currentTitle = _title; currentDescription = _description; currentCost = _requireGold;
            RefreshText();
            var button = GetComponentInChildren<UnityEngine.UI.Button>();
            if (button != null) button.interactable = _upgrade != null;
        }

        private void Update()
        {
            if (currentTitle != null && language != DATN.Localization.LanguageManager.GetCurrentCode()) RefreshText();
            if (insufficientGoldNotice != null && insufficientGoldNotice.activeSelf && Time.unscaledTime >= noticeExpiresAt)
                HideGoldNotice();
        }

        public void ShowInsufficientGold(int required, int available)
        {
            int missing = Mathf.Max(0, required - available);
            ShowPurchaseNotice($"Không đủ vàng để nâng cấp.\nCần thêm {missing} vàng.",
                $"Not enough gold to upgrade.\nYou need {missing} more gold.");
        }

        public void ShowUpgradeSaveFailure()
        {
            ShowPurchaseNotice("Không thể lưu nâng cấp.\nChưa trừ vàng. Vui lòng thử lại.",
                "Could not save this upgrade.\nNo gold spent. Please try again.");
        }

        private void ShowPurchaseNotice(string vietnamese, string english)
        {
            var panel = GetComponentInParent<PowerUpPanel>();
            if (panel == null) return;
            var notice = DATN.UI.ForestUI.Picture(panel.transform, "Eclipse_InsufficientGold", "Panel", .25f, .035f, .73f, .14f);
            insufficientGoldNotice = notice.gameObject;
            notice.transform.SetAsLastSibling();
            DATN.UI.ForestUI.Label(notice.transform, "Message",
                vietnamese, english,
                23, .04f, .10f, .96f, .90f, TextAlignmentOptions.Center, new Color(1f, .78f, .45f));
            noticeExpiresAt = Time.unscaledTime + 4f;
            insufficientGoldNotice.SetActive(true);
        }

        private void HideGoldNotice()
        {
            if (insufficientGoldNotice != null) insufficientGoldNotice.SetActive(false);
        }

        private void RefreshText()
        {
            language = DATN.Localization.LanguageManager.GetCurrentCode();
            mTitle.text = DATN.UI.ForestUI.AttributeName(currentTitle);
            mTitle.color = DATN.UI.ForestUI.Gold;
            mDescription.color = DATN.UI.ForestUI.Ink;
            mGoldCount.color = DATN.UI.ForestUI.Ink;
            mDescription.text = PermanentBalance.Description(currentTitle, language == "vi");
            var panel=GetComponentInParent<PowerUpPanel>();
            PowerUpAttributeUpgrade selected=null;
            if(panel!=null)foreach(var card in panel.GetComponentsInChildren<PowerUpAttributeUpgrade>())
                if(card.name.Trim()==currentTitle){selected=card;break;}
            var coin=transform.Find("GlodIcon");if(coin!=null)coin.gameObject.SetActive(currentCost>=0);
            if(selected!=null)
            {
                int rank=selected.CurrentLevel,next=Mathf.Min(rank+1,selected.MaximumLevel);
                string unit=currentTitle=="HPMax"?" HP":currentTitle=="Recovery"?" HP/s":currentTitle=="Amount"?"":"%";
                int step=System.Math.Abs(PermanentBalance.Step(currentTitle));
                string sign=currentTitle=="Armor"||currentTitle=="Cooldown"?"−":"+";
                string value(int r)=>sign+(step*r)+unit;
                string comparison=currentCost<0?value(rank):value(rank)+" → "+value(next);
                DATN.UI.ForestUI.Label(transform,"Eclipse_ComparisonLabel","TỔNG HIỆU ỨNG","TOTAL BONUS",16,.10f,.415f,.90f,.46f,color:DATN.UI.ForestUI.Muted);
                var preview=DATN.UI.ForestUI.Label(transform,"Eclipse_Comparison",comparison,comparison,30,.10f,.31f,.90f,.41f,color:DATN.UI.ForestUI.Gold);
                preview.GetComponent<DATN.UI.ForestText>().enabled=false;preview.text=comparison;
                var selectedIcon=DATN.UI.ForestUI.Picture(transform,"Eclipse_SelectedIcon",null,.10f,.875f,.28f,.96f,true);
                selectedIcon.sprite=selected.transform.Find("Item/Icon")?.GetComponent<UnityEngine.UI.Image>()?.sprite;
                DATN.UI.ForestUI.Label(transform,"Eclipse_RankLabel",$"BẬC {rank}/{selected.MaximumLevel}",$"RANK {rank}/{selected.MaximumLevel}",16,.34f,.895f,.90f,.95f,color:DATN.UI.ForestUI.Muted);
            }
            var purchase=GetComponentInChildren<UnityEngine.UI.Button>(true);
            if(purchase!=null)
            {
                purchase.transition=UnityEngine.UI.Selectable.Transition.ColorTint;
                purchase.targetGraphic=purchase.GetComponent<UnityEngine.UI.Image>();
                var label=purchase.GetComponentInChildren<TMP_Text>(true);
                if(label!=null)
                {
                    var binding=label.GetComponent<DATN.UI.ForestText>();
                    string vi=currentCost<0?"ĐÃ TỐI ĐA":"NÂNG CẤP",en=currentCost<0?"FULLY UPGRADED":"UPGRADE";
                    if(binding!=null){binding.Vietnamese=vi;binding.English=en;}
                    label.text=DATN.UI.ForestUI.Tr(vi,en);
                }
            }
            mGoldCount.text = currentCost < 0 ? DATN.UI.ForestUI.Tr("TỐI ĐA", "MAX") : currentCost.ToString();
        }

        private static string VietnameseDescription(string key) => key switch
        {
            "Growth" => "Mỗi bậc nhận thêm 10% kinh nghiệm.",
            "Area" => "Mỗi bậc tăng 10% phạm vi tấn công.",
            "Armor" => "Mỗi bậc giảm 10% sát thương nhận vào.",
            "Might" => "Mỗi bậc tăng 5% sát thương gây ra.",
            "HPMax" => "Mỗi bậc tăng 10% máu tối đa.",
            "Amount" => "Bắn thêm 1 viên đạn.",
            "MoveSpeed" => "Mỗi bậc tăng 10% tốc độ di chuyển.",
            "Greed" => "Mỗi bậc nhận thêm 10% vàng.",
            "Cooldown" => "Mỗi bậc sử dụng vũ khí nhanh hơn 10%.",
            "SkillSpeed" => "Mỗi bậc tăng 10% tốc độ đạn.",
            "Magnet" => "Mỗi bậc tăng 25% phạm vi nhặt vật phẩm.",
            "Curse" => "Mỗi bậc tăng 10% tốc độ, máu, số lượng và tần suất xuất hiện của quái.",
            "Duration" => "Mỗi bậc tăng 15% thời gian hiệu lực vũ khí.",
            "Recovery" => "Mỗi bậc hồi thêm 1 HP mỗi giây.",
            _ => DATN.UI.ForestUI.AttributeName(key)
        };

        public void OnBuyButtonOnclick()
        {
            mUpgradeAction?.Invoke();
        }
    }
}
