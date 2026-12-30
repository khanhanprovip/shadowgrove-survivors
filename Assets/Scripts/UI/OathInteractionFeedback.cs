using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace DATN.UI
{
    // A separate overlay brightens dark artwork without multiplying its nearly
    // black pixels. It never changes layout, hit areas or the underlying action.
    public sealed class OathInteractionFeedback : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        private Button button;
        private OathInteractionGlow glow;
        private bool hovering, pressed, selected, card, keyboardFocus;
        private float hoverBlend, pressBlend, selectionBlend;

        public static OathInteractionFeedback Bind(GameObject owner)
        {
            var feedback = owner.GetComponent<OathInteractionFeedback>() ?? owner.AddComponent<OathInteractionFeedback>();
            feedback.EnsureOverlay();
            return feedback;
        }

        public void SetCardSelected(bool value)
        {
            card = true;
            selected = value;
        }

        private void EnsureOverlay()
        {
            if (button == null) button = GetComponent<Button>();
            if (glow != null) return;
            var overlay = new GameObject("Oath_InteractionGlow", typeof(RectTransform), typeof(CanvasRenderer));
            overlay.transform.SetParent(transform, false);
            var rect = (RectTransform)overlay.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            glow = overlay.AddComponent<OathInteractionGlow>();
            glow.raycastTarget = false;
        }

        public void OnPointerEnter(PointerEventData data) { hovering = true; keyboardFocus = false; }
        public void OnPointerExit(PointerEventData data) { hovering = pressed = false; }
        public void OnPointerDown(PointerEventData data)
        {
            if (data.button == PointerEventData.InputButton.Left) pressed = true;
        }
        public void OnPointerUp(PointerEventData data) { pressed = false; }

        private void OnDisable()
        {
            hovering = pressed = keyboardFocus = false;
            hoverBlend = pressBlend = selectionBlend = 0;
            if (glow != null) glow.SetState(0, 0, 0);
        }

        private void LateUpdate()
        {
            EnsureOverlay();
            // Initial EventSystem focus must not make the first action look hovered.
            var keys = Keyboard.current;
            var pad = Gamepad.current;
            if ((keys != null && (keys.tabKey.wasPressedThisFrame || keys.upArrowKey.wasPressedThisFrame ||
                keys.downArrowKey.wasPressedThisFrame || keys.leftArrowKey.wasPressedThisFrame || keys.rightArrowKey.wasPressedThisFrame)) ||
                (pad != null && (pad.dpad.ReadValue().sqrMagnitude > .1f || pad.leftStick.ReadValue().sqrMagnitude > .25f)))
                keyboardFocus = true;
            if (Mouse.current != null && (Mouse.current.delta.ReadValue().sqrMagnitude > .1f || Mouse.current.leftButton.wasPressedThisFrame))
                keyboardFocus = false;
            bool enabledAction = button == null || button.IsInteractable();
            bool focus = keyboardFocus && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject;
            float dt = Time.unscaledDeltaTime;
            hoverBlend = Mathf.MoveTowards(hoverBlend, (enabledAction || card) && (hovering || focus) ? 1 : 0, dt * 8);
            pressBlend = Mathf.MoveTowards(pressBlend, enabledAction && pressed ? 1 : 0, dt * 16);
            selectionBlend = Mathf.MoveTowards(selectionBlend, card && selected ? 1 : 0, dt * 8);
            // Existing card authors can add labels/locks after ButtonStyle runs.
            glow.gameObject.SetActive(true);
            var lockPlate = transform.Find("Campaign_LockIcon");
            int overlayIndex = lockPlate != null && lockPlate.gameObject.activeSelf ? transform.childCount - 2 : transform.childCount - 1;
            if (glow.transform.GetSiblingIndex() != overlayIndex) glow.transform.SetSiblingIndex(overlayIndex);
            glow.SetState(hoverBlend, pressBlend, selectionBlend);
        }
    }

    public sealed class OathInteractionGlow : MaskableGraphic
    {
        private float hover, press, selection;
        public void SetState(float h, float p, float s)
        {
            if (Mathf.Approximately(hover, h) && Mathf.Approximately(press, p) && Mathf.Approximately(selection, s)) return;
            hover = h; press = p; selection = s;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            float strength = Mathf.Max(hover, selection * .66f, press);
            if (strength <= .001f) return;
            var rect = GetPixelAdjustedRect();
            float cut = Mathf.Min(7, Mathf.Min(rect.width, rect.height) * .12f);
            var tint = Color.Lerp(new Color(1f, .83f, .43f), new Color(1f, .67f, .24f), press);
            Color fill = tint; fill.a = .025f * selection + .085f * hover + .055f * press;
            Color rim = tint; rim.a = strength * .96f;
            AddOctagon(mesh, rect, cut, fill);
            float inset = 2f;
            var inner = new Rect(rect.x + inset, rect.y + inset, Mathf.Max(0, rect.width - 2 * inset), Mathf.Max(0, rect.height - 2 * inset));
            int start = mesh.currentVertCount;
            for (int n = 0; n < 8; n++) mesh.AddVert(Corner(rect, cut, n), rim, Vector2.zero);
            for (int n = 0; n < 8; n++) mesh.AddVert(Corner(inner, Mathf.Max(0, cut - inset * .5f), n), rim, Vector2.zero);
            for (int n = 0; n < 8; n++)
            {
                int next = (n + 1) % 8;
                mesh.AddTriangle(start + n, start + next, start + 8 + n);
                mesh.AddTriangle(start + next, start + 8 + next, start + 8 + n);
            }
        }

        private static void AddOctagon(VertexHelper mesh, Rect rect, float cut, Color tint)
        {
            mesh.AddVert(rect.center, tint, Vector2.zero);
            for (int n = 0; n < 8; n++) mesh.AddVert(Corner(rect, cut, n), tint, Vector2.zero);
            for (int n = 0; n < 8; n++) mesh.AddTriangle(0, n + 1, (n + 1) % 8 + 1);
        }

        private static Vector2 Corner(Rect r, float c, int n) => n switch
        {
            0 => new Vector2(r.xMin + c, r.yMin), 1 => new Vector2(r.xMax - c, r.yMin),
            2 => new Vector2(r.xMax, r.yMin + c), 3 => new Vector2(r.xMax, r.yMax - c),
            4 => new Vector2(r.xMax - c, r.yMax), 5 => new Vector2(r.xMin + c, r.yMax),
            6 => new Vector2(r.xMin, r.yMax - c), _ => new Vector2(r.xMin, r.yMin + c)
        };
    }
}
