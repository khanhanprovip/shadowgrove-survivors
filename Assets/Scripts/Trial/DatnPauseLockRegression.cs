using System.Collections;
using System.Linq;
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
        static Rect UiBounds(Transform target)
        {
            var rect=(RectTransform)target;var corners=new Vector3[4];rect.GetWorldCorners(corners);
            var canvas=target.GetComponentInParent<Canvas>().rootCanvas;
            var camera=canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera;
            Vector2 lo=RectTransformUtility.WorldToScreenPoint(camera,corners[0]),hi=RectTransformUtility.WorldToScreenPoint(camera,corners[2]);
            return Rect.MinMaxRect(lo.x,lo.y,hi.x,hi.y);
        }
        IEnumerator CheckPauseLockLayout()
        {
            Require(CampaignProgress.UnlockThrough(1)&&CampaignProgress.HighestUnlocked==1,"Isolated fixture opens only the first two stages");
            yield return EnterRound(0,"Kael");_round.Pause();yield return new WaitForSecondsRealtime(.5f);
            foreach(string language in new[]{"vi","en"})
            {
                yield return SelectLanguage(language);yield return new WaitForSecondsRealtime(.3f);Canvas.ForceUpdateCanvases();
                var pause=GameObject.Find("TrialPausePanel");var plate=UiBounds(pause.transform.Find("Forest_PausePlate"));
                foreach(string name in new[]{"TiepTucBtn","ChoiLaiBtn","SaveRunBtn","VeMenuBtn","Forest_PauseSettingsButton","PauseStatsToggleButton"})
                {
                    var button=ButtonIn(pause.transform,name);var bounds=UiBounds(button.transform);
                    Require(bounds.xMin>=plate.xMin+2&&bounds.xMax<=plate.xMax-2&&bounds.yMin>=plate.yMin+2&&bounds.yMax<=plate.yMax-2,"Pause button stays inside the frame: "+name+"/"+language);
                    Require(CanClick(button),"Pause button receives pointer input: "+name);
                }
                Require(plate.Contains(UiBounds(GameObject.Find("LangButton").transform).center),"Language switch stays within the pause frame");
                var detail=pause.transform.Find("Skill detail scroll").GetComponent<ScrollRect>();
                if(detail.content.rect.height<=detail.viewport.rect.height+1)
                {
                    Require(detail.content.GetComponentInChildren<TMP_Text>().preferredHeight+12<=detail.viewport.rect.height,"Short localized description fits without clipping");
                    yield return CaptureFrame("pause-layout-"+language);continue;
                }
                Require(detail.verticalScrollbar!=null&&detail.verticalScrollbar.gameObject.activeInHierarchy,"Long skill description exposes a visible scrollbar");
                Require(detail.content.rect.height>detail.viewport.rect.height+1,"Skill description has genuine scrollable overflow");
                yield return CaptureFrame("pause-layout-"+language);
                var pointer=PointerAt(detail.viewport);var hits=Raycast(pointer);pointer.scrollDelta=new Vector2(0,-3);
                ExecuteEvents.ExecuteHierarchy(hits[0].gameObject,pointer,ExecuteEvents.scrollHandler);yield return null;
                Require(detail.verticalNormalizedPosition<.99f,"Mouse wheel scrolls the description");
                var bar=detail.verticalScrollbar;pointer=PointerAt(bar.handleRect);hits=Raycast(pointer);
                Require(hits.Count>0&&ExecuteEvents.GetEventHandler<IDragHandler>(hits[0].gameObject)==bar.gameObject,"Scrollbar handle receives the actual drag raycast");
                ExecuteEvents.Execute(bar.gameObject,pointer,ExecuteEvents.initializePotentialDrag);
                ExecuteEvents.Execute(bar.gameObject,pointer,ExecuteEvents.pointerDownHandler);
                ExecuteEvents.Execute(bar.gameObject,pointer,ExecuteEvents.beginDragHandler);
                pointer.position=new Vector2(pointer.position.x,UiBounds(bar.transform).yMin+1);
                ExecuteEvents.Execute(bar.gameObject,pointer,ExecuteEvents.dragHandler);
                ExecuteEvents.Execute(bar.gameObject,pointer,ExecuteEvents.pointerUpHandler);yield return null;
                Require(detail.verticalNormalizedPosition<.03f,"Dragging the handle reaches the final description lines");
                var text=detail.content.GetComponentInChildren<TMP_Text>();text.ForceMeshUpdate();
                var last=text.textInfo.characterInfo.Take(text.textInfo.characterCount).Last(c=>!char.IsWhiteSpace(c.character));
                var canvas=text.GetComponentInParent<Canvas>().rootCanvas;
                var screen=RectTransformUtility.WorldToScreenPoint(canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera,text.transform.TransformPoint(last.bottomLeft));
                Require(UiBounds(detail.viewport).Contains(screen),"Final skill-description glyph is visible at the bottom");
                yield return CaptureFrame("pause-description-bottom-"+language);
            }
            _round.Resume();_round.ExitToMainMenu();yield return WaitForMenu();
            Click(ButtonIn(FindFirstObjectByType<UIMainMenu>(),"ButtonNewGame"));
            yield return Wait(()=>FindFirstObjectByType<CharacterSelectPanel>()!=null,"Character screen opens");
            yield return Wait(()=>CanClick(ButtonIn(FindFirstObjectByType<CharacterSelectPanel>(),"ButtonConfirm")),"Character confirm has raycast depth");
            Click(ButtonIn(FindFirstObjectByType<CharacterSelectPanel>(),"ButtonConfirm"));
            yield return Wait(()=>FindFirstObjectByType<LevelSelectPanel>()?.GetComponentsInChildren<LevelItem>().Length==10,"Ten stage cards appear");
            yield return new WaitForSecondsRealtime(.5f);
            var panel=FindFirstObjectByType<LevelSelectPanel>();var items=panel.GetComponentsInChildren<LevelItem>();
            foreach(var item in items)
            {
                bool unlocked=CampaignProgress.IsUnlocked(item.Config.name);var icon=item.transform.Find("Campaign_LockIcon");
                Require(icon!=null&&icon.gameObject.activeSelf==!unlocked,"Padlock visibility matches unlock progress: "+item.Config.name);
                Require(item.GetComponent<Button>().interactable==unlocked,"Stage interaction matches unlock progress: "+item.Config.name);
                Require(!icon.GetComponent<Image>().raycastTarget&&!icon.GetComponentInChildren<CampaignLockIcon>(true).raycastTarget,"Lock decoration does not block stage scrolling");
            }
            yield return CaptureFrame("stage-lock-icons-top");
            var scroll=panel.GetComponentInChildren<ScrollRect>();scroll.StopMovement();scroll.verticalNormalizedPosition=0;yield return null;
            var locked=items.Single(i=>i.Config.name==Levels[9]);var hit=Raycast(PointerAt(locked.transform));
            Require(hit.Count>0&&hit[0].gameObject.GetComponentInParent<LevelItem>()==locked,"Bottom locked stage is exposed by the real scroll view");
            string previous=_selection.SelectLevelSO.name;
            ExecuteEvents.ExecuteHierarchy(hit[0].gameObject,PointerAt(locked.transform),ExecuteEvents.pointerDownHandler);yield return null;
            Require(_selection.SelectLevelSO.name==previous,"Pointer input cannot select a locked stage");
            var mesh=locked.GetComponentInChildren<CampaignLockIcon>().canvasRenderer.GetMesh();
            Require(mesh!=null&&mesh.vertexCount>30,"Visible padlock has rendered geometry rather than a font placeholder");
            yield return CaptureFrame("stage-lock-icons-bottom");
        }
    }
}
