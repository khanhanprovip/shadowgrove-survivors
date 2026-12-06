using TMPro;
using UnityEngine;

namespace DATN.UI
{
    /// <summary>Shared typography for the approved Eclipse Seal presentation.</summary>
    public static class EclipseTypography
    {
        private static TMP_FontAsset body;
        private static TMP_FontAsset title;
        public static TMP_FontAsset BodyFont
        {
            get { if (body == null) body = Resources.Load<TMP_FontAsset>("SGEclipse/Fonts/EclipseBody"); return body; }
        }
        public static TMP_FontAsset TitleFont
        {
            get { if (title == null) title = Resources.Load<TMP_FontAsset>("SGEclipse/Fonts/EclipseTitle"); return title; }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() { body = null; title = null; }

        public static void Apply(TMP_Text label, bool isTitle = false)
        {
            if (label == null) return;
            var font = isTitle ? TitleFont : BodyFont;
            if (font == null) return;
            if (label.font != font)
            {
                label.font = font;
                label.fontSharedMaterial = font.material;
                // TMP caches an instance when an outline is set. Recreate that
                // instance from the new font so it cannot keep the old atlas.
                if (label.outlineWidth > 0f)
                {
                    var material = label.fontMaterial;
                    material.SetFloat(ShaderUtilities.ID_OutlineWidth, label.outlineWidth);
                    material.SetColor(ShaderUtilities.ID_OutlineColor, label.outlineColor);
                }
            }
            // The title source is already Semibold; do not synthesize bold twice.
            label.fontStyle &= ~FontStyles.Bold;
            label.fontWeight = FontWeight.Regular;
        }

        public static void Refresh()
        {
            if (BodyFont == null || TitleFont == null) return;
            foreach (var label in Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None))
            {
                string name = label.gameObject.name;
                bool heading = label.font == TitleFont || label.fontSize >= 36f ||
                    name.Contains("Title") || name.Contains("BossArrivalName") ||
                    name.Contains("BossName") || name.Contains("CharacterName");
                Apply(label, heading);
            }
        }
    }
}
