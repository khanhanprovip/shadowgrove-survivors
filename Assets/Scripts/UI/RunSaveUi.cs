using RGame.RoguelikeKit;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
namespace DATN.UI
{
    public sealed class RunContinueButton:MonoBehaviour
    {
        void OnEnable(){GetComponent<Button>().interactable=RunCheckpointSession.HasSavedRun;}
        void Start()
        {
            bool available=RunCheckpointSession.HasSavedRun;
            var button=GetComponent<Button>();button.interactable=available;
            ForestUI.ButtonStyle(button,available);
            var label=button.GetComponentInChildren<TMP_Text>(true);
            if(label!=null)
            {
                string vi=available?"TIẾP TỤC HÀNH TRÌNH":"CHƯA CÓ TRẬN ĐÃ LƯU";
                string en=available?"CONTINUE JOURNEY":"NO SAVED RUN";
                var binding=label.GetComponent<ForestText>();
                if(binding!=null){binding.Vietnamese=vi;binding.English=en;}
                label.text=ForestUI.Tr(vi,en);
            }
            var menu=GetComponentInParent<UIMainMenu>();
            if(menu!=null)foreach(var action in menu.GetComponentsInChildren<Button>(true))
                if(action.name=="ButtonNewGame")ForestUI.ButtonStyle(action,!available);
            if(!string.IsNullOrEmpty(RunCheckpointSession.LastError))ForestUI.Label(transform.parent,"Load status","Chưa tải được trận đã lưu. Bản lưu vẫn được giữ.","The run could not be loaded. Your checkpoint is retained.",23,.58f,.15f,.95f,.23f,color:ForestUI.Gold);
        }
    }
    public sealed class RunSaveStatus:MonoBehaviour
    {
        TMP_Text label;
        void Update()
        {
            if(label==null){label=ForestUI.Label(transform,"Save status","","",20,.32f,.075f,.735f,.14f,color:ForestUI.Gold);label.GetComponent<ForestText>().enabled=false;}
            label.text=!string.IsNullOrEmpty(RunCheckpointSession.LastError)?ForestUI.Tr("Chưa lưu được trận. Hãy thử lại; bạn vẫn đang tạm dừng.","The run could not be saved. Try again; the game remains paused."):
                RunCheckpointSession.DiscardedLegacyHazards>0?ForestUI.Tr("Đã bỏ vùng chiêu thiếu dữ liệu từ save cũ; các trạng thái khác được giữ.","Discarded legacy attacks with missing geometry; other recorded state is preserved."):
                ForestUI.Tr("Cuộn hoặc kéo thanh bên để xem hết mô tả.","Scroll or drag the side bar to read the full description.");
        }
    }
}
