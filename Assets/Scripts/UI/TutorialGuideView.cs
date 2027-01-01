using DATN.Modes;
using DATN.Trial;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DATN.UI
{
    public sealed class TutorialGuideView : MonoBehaviour
    {
        static readonly string[] ViTitles={"Bước chân đầu tiên","Lướt để né đòn","Đưa quái vào tầm đánh","Nhặt EXP và nâng cấp","Chạm rương để nhận vàng","Tạm dừng và xem kỹ năng","Sẵn sàng cho hành trình"};
        static readonly string[] EnTitles={"Your first steps","Dash to evade","Bring a foe into range","Collect EXP and upgrade","Touch a chest for gold","Pause and inspect skills","Ready for the journey"};
        static readonly string[] Vi={
            "Giữ WASD hoặc phím mũi tên để di chuyển tổng cộng 3 mét. Nhìn dấu người chơi trên minimap.",
            "Bấm Space để lướt. Mỗi lần dùng mất 1 trong 3 lượt; các lượt tự hồi. Rowan lao tới, Lyra dịch chuyển, Kael nhảy lùi.",
            "Tiến lại gần quái được đánh dấu. Vũ khí tự đánh khi có mục tiêu trong tầm; không cần bấm chuột. Hạ 1 quái để tiếp tục.",
            "Đi tới viên EXP được đánh dấu. Lên cấp sẽ hồi đầy máu và mở ba lựa chọn: bấm CHỌN ở kỹ năng muốn nhận.",
            "Đi tới rương được đánh dấu rồi chạm vào. Vàng dùng mua nâng cấp vĩnh viễn ngoài menu.",
            "Bấm Esc hoặc TẠM DỪNG. Bạn có thể xem kỹ năng, chỉ số và cài đặt; sau đó bấm TIẾP TỤC. Lưu và về menu cho phép tiếp tục sau.",
            "Bạn đã biết các thao tác cơ bản. Màn tiếp theo cần sinh tồn 5 phút rồi hạ boss. Hoàn thành hướng dẫn để mở màn 2."};
        static readonly string[] En={
            "Hold WASD or the arrow keys to walk a total of 3 metres. Watch your marker on the minimap.",
            "Press Space to dash. Each dash spends one of three charges; charges regenerate. Rowan lunges, Lyra blinks, Kael hops backwards.",
            "Approach the marked foe. Weapons attack automatically only when a valid enemy is in range. Defeat one enemy to continue.",
            "Approach the marked EXP gem. Levelling up fully heals you and offers three upgrades: press SELECT on the one you want.",
            "Approach and touch the marked chest. Spend gold on permanent upgrades from the main menu.",
            "Press Esc or PAUSE. Inspect your skills, stats and settings, then press RESUME. Save & Main Menu lets you continue later.",
            "You know the basics. The next stage requires five survival minutes followed by a boss. Finish the tutorial to unlock stage 2."};
        TrialController _round;
        GameObject _root;
        TMP_Text _title,_body,_progress,_targetLabel;
        Button _finish;
        int _shown=-1;string _language;
        void Update()
        {
            if(_round==null)_round=GetComponent<TrialController>();
            var mode=_round?.RunMode as TutorialMode;
            if(mode==null)return;
            if(_root==null)Build();
            if(_root==null)return;
            bool visible=!_round.IsPaused&&!_round.IsEnded&&Time.timeScale>0;
            _root.SetActive(visible);if(!visible)return;
            int step=mode.Step;string lang=DATN.Localization.LanguageManager.GetCurrentCode();
            if(step!=_shown||lang!=_language)
            {
                _shown=step;_language=lang;_title.text=ForestUI.Tr(ViTitles[step],EnTitles[step]);
                _body.text=ForestUI.Tr(Vi[step],En[step]);
                _progress.text=ForestUI.Tr("BÀI HỌC ","LESSON ")+(step+1)+" / "+TutorialMode.LessonCount;
                _finish.gameObject.SetActive(step==TutorialMode.LessonCount-1);
            }
            _targetLabel.gameObject.SetActive(mode.Target!=null&&mode.Target.activeInHierarchy);
            if(_targetLabel.gameObject.activeSelf)
            {
                _targetLabel.text=ForestUI.Tr("▼ MỤC TIÊU","▼ TARGET");
                var screen=Camera.main.WorldToScreenPoint(mode.Target.transform.position+Vector3.up*1.7f);
                var canvas=_root.GetComponentInParent<Canvas>();
                RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)canvas.transform,screen,null,out var point);
                _targetLabel.rectTransform.anchoredPosition=point;
            }
        }
        void Build()
        {
            Canvas canvas=null;foreach(var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))if(c.name=="Canvas-GamePlay")canvas=c;
            if(canvas==null)return;
            _root=new GameObject("TutorialGuide",typeof(RectTransform));_root.transform.SetParent(canvas.transform,false);ForestUI.Place(_root.transform,0,0,1,1);
            // Root has no raycast surface. The compact guide leaves the playfield,
            // skill choices, pause controls and minimap available.
            ForestUI.Picture(_root.transform,"TutorialPanel","Panel",.02f,.29f,.30f,.73f);
            _progress=ForestUI.Label(_root.transform,"TutorialProgress","","",19,.04f,.665f,.28f,.71f,color:ForestUI.Gold);
            _title=ForestUI.Label(_root.transform,"TutorialTitle","","",28,.04f,.575f,.28f,.665f,color:ForestUI.Ink,title:true);
            _body=ForestUI.Label(_root.transform,"TutorialBody","","",23,.04f,.355f,.28f,.575f,TextAlignmentOptions.TopLeft,ForestUI.Ink);
            _finish=ForestUI.NewButton(_root.transform,"TutorialFinish","HOÀN THÀNH","FINISH TUTORIAL",()=>{
                if(_round.RunMode is TutorialMode tutorial)tutorial.ConfirmCompletion();},.04f,.305f,.28f,.355f);
            _finish.gameObject.SetActive(false);
            _targetLabel=ForestUI.Label(_root.transform,"TutorialTarget","","",22,0,0,0,0,TextAlignmentOptions.Center,ForestUI.Gold);
            _targetLabel.rectTransform.anchorMin=_targetLabel.rectTransform.anchorMax=Vector2.one*.5f;
            _targetLabel.rectTransform.sizeDelta=new Vector2(230,40);
        }
        void OnDestroy(){if(_root!=null)Destroy(_root);}
    }
}
