using System.Collections;
using System.Linq;
using DATN.UI;
using RGame.RoguelikeKit;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace DATN.Trial
{
    public sealed partial class DatnRegression
    {
        private IEnumerator CheckHoverFeedback(bool onlyScroll = false)
        {
            _resultNavigationMouse = InputSystem.AddDevice<Mouse>("DATN Hover QA Mouse");
            var native = InputSystem.devices.Where(d => d.native && d.enabled && (d is Mouse || d is Keyboard)).ToArray();
            foreach (var device in native) InputSystem.DisableDevice(device);
            try
            {
                yield return Wait(() => FindFirstObjectByType<UIMainMenu>() != null, "Hover menu loaded");
                var menu = FindFirstObjectByType<UIMainMenu>();
                var actions = menu.GetComponentsInChildren<Button>().Where(b => b.GetComponent<OathInteractionFeedback>() != null).ToArray();
                Require(actions.Length >= 4, "Menu actions share the Oath interaction feedback");
                if(!onlyScroll) foreach (var button in actions) yield return ProbeHoverFeedback(button, "menu-" + button.name);
                yield return MouseClick(ButtonIn(menu, "ButtonNewGame"), "Real mouse opens character selection");
                yield return Wait(() => FindFirstObjectByType<CharacterSelectPanel>() != null, "Hover character cards loaded");
                var characters = FindFirstObjectByType<CharacterSelectPanel>();
                if(!onlyScroll) foreach (var item in characters.GetComponentsInChildren<CharacterItem>())
                {
                    yield return ProbeHoverFeedback(item.GetComponent<Button>(), "hero-" + item.CharacterID);
                    yield return MouseClick(item.GetComponent<Button>(), "Real mouse selects hero " + item.CharacterID);
                    yield return HoverMove(new Vector2(Screen.width - 2, 2));
                    yield return new WaitForSecondsRealtime(.2f);
                    Require(item.IsSelected, "Hero choice remains selected after pointer exit");
                    Require(GlowAlpha(item.GetComponentInChildren<OathInteractionGlow>()) > .5f,
                        "Chosen hero keeps a visible whole-card selection frame");
                }
                yield return MouseClick(ButtonIn(characters, "ButtonConfirm"), "Real mouse confirms hero");
                yield return Wait(() => FindFirstObjectByType<LevelSelectPanel>() != null, "Hover stage cards loaded");
                var stages = FindFirstObjectByType<LevelSelectPanel>();
                var first = stages.GetComponentsInChildren<LevelItem>().First(i => i.Config.name == "TrialLevel");
                yield return ProbeHoverFeedback(first.GetComponent<Button>(), "stage-unlocked");
                var locked = stages.GetComponentsInChildren<LevelItem>().First(i => i.Config.name == "LV2_MoonlitRuins");
                Require(!CampaignProgress.IsUnlocked(locked.Config.name), "Locked hover fixture uses real campaign locks");
                // Cards can be inspected while locked; the lock and product click rules stay in force.
                yield return ProbeHoverFeedback(locked.GetComponent<Button>(), "stage-locked", true);
                Require(locked.GetComponentsInChildren<CampaignLockIcon>().Length == 1, "Hover retains the visible lock icon");
                yield return HoverMove(new Vector2(Screen.width - 2, 2));
                yield return CaptureFrame("hover-stages-selected-and-locked");
                yield return ProbeNativeScroll(stages.GetComponentInChildren<ScrollRect>());
                yield return MouseClick(ButtonIn(stages,"ButtonConfirm"),"Mouse opens the redesigned briefing");
                yield return Wait(()=>GameObject.Find("Forest_Lobby")!=null,"Briefing is visible");
                var lobby=GameObject.Find("Forest_Lobby").transform;
                foreach(string locale in new[]{"vi","en"})
                {
                    yield return SelectLanguage(locale);
                    yield return new WaitForSecondsRealtime(.2f);
                    foreach(string element in new[]{"Forest_LobbyHero","Forest_LobbyName","Forest_LobbyHeroPassive","Forest_LobbyHeroSignature"})
                        PanelContains((RectTransform)lobby.Find(element),(RectTransform)lobby.Find("Forest_LobbySeal"),"Briefing hero information is inside its card: "+element);
                    foreach(string element in new[]{"Forest_LobbyLevel","Forest_LobbyObjective","Forest_LobbyControls","Forest_LobbyPreview"})
                        PanelContains((RectTransform)lobby.Find(element),(RectTransform)lobby.Find("Forest_LobbyBriefing"),"Briefing stage information is inside its panel: "+element);
                    Require(CanClick(ButtonIn(lobby,"StartBattleBtn"))&&CanClick(ButtonIn(lobby,"LobbyBackBtn")),"Briefing actions receive real raycasts / "+locale);
                    yield return CaptureFrame("briefing-"+locale);
                }
                yield return MouseClick(ButtonIn(lobby,"LobbyBackBtn"),"Mouse returns from briefing to stage selection");
                Require(GameObject.Find("Forest_Lobby")==null,"Change land closes the briefing");
            }
            finally
            {
                if (_resultNavigationMouse != null) InputSystem.RemoveDevice(_resultNavigationMouse);
                _resultNavigationMouse = null;
                foreach (var device in native) InputSystem.EnableDevice(device);
            }
        }

        private IEnumerator ProbeNativeScroll(ScrollRect scroll)
        {
            Canvas.ForceUpdateCanvases();
            var input=EventSystem.current.currentInputModule as InputSystemUIInputModule;
            Require(input.scrollWheel!=null&&input.scrollWheel.action!=null&&input.scrollWheel.action.enabled,"Shared UI module enables the actual scroll wheel action");
            Require(scroll.content.rect.height > scroll.viewport.rect.height + 2, "Stage list has actual overflow");
            scroll.StopMovement(); scroll.verticalNormalizedPosition = 1;
            yield return null;
            var position = RectTransformUtility.WorldToScreenPoint(null, scroll.viewport.TransformPoint(scroll.viewport.rect.center));
            yield return HoverMove(position);
            for(int n=0;n<4;n++)
            {
                InputSystem.QueueStateEvent(_resultNavigationMouse, new MouseState {position=position,scroll=new Vector2(0,-120)});
                yield return new WaitForSecondsRealtime(.08f);
            }
            Record("INFO", $"Native scroll wheel position={scroll.verticalNormalizedPosition}, content={scroll.content.rect}, viewport={scroll.viewport.rect}");
            yield return CaptureFrame("scroll-wheel-bottom");
            Require(scroll.verticalNormalizedPosition < .8f, "Real mouse wheel scrolls the stage list down");
            scroll.StopMovement(); scroll.verticalNormalizedPosition = 1;
            yield return HoverMove(position);
            InputSystem.QueueStateEvent(_resultNavigationMouse, new MouseState {position=position}.WithButton(MouseButton.Left));
            yield return new WaitForSecondsRealtime(.08f);
            for(int n=1;n<=8;n++)
            {
                InputSystem.QueueStateEvent(_resultNavigationMouse, new MouseState {position=position+Vector2.up*(n*18)}.WithButton(MouseButton.Left));
                yield return new WaitForSecondsRealtime(.04f);
            }
            InputSystem.QueueStateEvent(_resultNavigationMouse,new MouseState {position=position+Vector2.up*144});
            yield return new WaitForSecondsRealtime(.15f);
            Require(scroll.verticalNormalizedPosition < .8f, "Real mouse drag scrolls the stage list down");
            scroll.StopMovement(); scroll.verticalNormalizedPosition = 1;
            yield return null;
            var handle=scroll.verticalScrollbar.handleRect;
            var from=RectTransformUtility.WorldToScreenPoint(null,handle.TransformPoint(handle.rect.center));
            yield return HoverMove(from);
            InputSystem.QueueStateEvent(_resultNavigationMouse,new MouseState{position=from}.WithButton(MouseButton.Left));
            yield return new WaitForSecondsRealtime(.08f);
            for(int n=1;n<=8;n++)
            {
                InputSystem.QueueStateEvent(_resultNavigationMouse,new MouseState{position=from-Vector2.up*(n*22)}.WithButton(MouseButton.Left));
                yield return new WaitForSecondsRealtime(.04f);
            }
            InputSystem.QueueStateEvent(_resultNavigationMouse,new MouseState{position=from-Vector2.up*176});
            yield return new WaitForSecondsRealtime(.15f);
            Require(scroll.verticalNormalizedPosition < .3f, "Real mouse drags the scrollbar down to the final stage");
            yield return CaptureFrame("scroll-handle-bottom");
        }

        private IEnumerator HoverMove(Vector2 position)
        {
            InputSystem.QueueStateEvent(_resultNavigationMouse, new MouseState { position = position });
            yield return new WaitForSecondsRealtime(.24f);
        }

        private IEnumerator ProbeHoverFeedback(Button button, string label, bool lockedCard = false)
        {
            yield return null;
            Canvas.ForceUpdateCanvases();
            yield return HoverMove(new Vector2(Screen.width - 2, 2));
            var glow = button.GetComponentInChildren<OathInteractionGlow>();
            Require(glow != null && !glow.raycastTarget, label + " glow never intercepts input");
            float idle = GlowAlpha(glow);
            yield return CaptureFrame("hover-" + label + "-idle");
            var position = PointerAt(button).position;
            yield return HoverMove(position);
            var module = EventSystem.current.currentInputModule as InputSystemUIInputModule;
            var hit = module.GetLastRaycastResult(_resultNavigationMouse.deviceId).gameObject;
            Require(hit != null && (hit == button.gameObject || hit.transform.IsChildOf(button.transform)), label + " actual mouse raycast reaches the card");
            bool interactive = button.IsInteractable() || lockedCard;
            float highlighted = GlowAlpha(glow);
            Require(interactive ? highlighted > idle + .15f : highlighted == 0,
                label + (interactive ? " hover visibly strengthens the full surface and border" : " disabled action stays visually disabled"));
            yield return CaptureFrame("hover-" + label + "-active");
            if (interactive)
            {
                var mesh = glow.canvasRenderer.GetMesh();
                Require(mesh.bounds.size.x > ((RectTransform)button.transform).rect.width * .95f &&
                    mesh.bounds.size.y > ((RectTransform)button.transform).rect.height * .95f,
                    label + " illumination covers the entire card");
            }
            yield return HoverMove(new Vector2(Screen.width - 2, 2));
            Require(Mathf.Abs(GlowAlpha(glow) - idle) < .025f, label + " pointer exit restores the normal or selected state");
        }

        private static float GlowAlpha(OathInteractionGlow glow)
        {
            var mesh = glow.canvasRenderer.GetMesh();
            var colors = mesh != null ? mesh.colors32 : new Color32[0];
            float alpha = colors.Length == 0 ? 0 : colors.Max(c => c.a) / 255f;
            return alpha;
        }
    }
}
