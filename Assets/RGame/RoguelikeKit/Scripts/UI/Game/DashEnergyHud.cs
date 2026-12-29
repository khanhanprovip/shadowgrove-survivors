using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RGame.RoguelikeKit
{
    public sealed class DashEnergyHud : MonoBehaviour
    {
        private SurvivorDash _source;
        private RectTransform _uiRoot;
        private Image _fill;
        private readonly Image[] _charges = new Image[SurvivorDash.MaximumCharges];
        private TextMeshProUGUI _label;
        private Canvas _canvas;

        public static DashEnergyHud Ensure(SurvivorDash source)
        {
            if (source == null) return null;

            var existing = FindFirstObjectByType<DashEnergyHud>();
            if (existing != null)
            {
                existing.Bind(source);
                return existing;
            }

            var host = new GameObject("DashEnergyHudRuntime");
            var hud = host.AddComponent<DashEnergyHud>();
            hud.Bind(source);
            return hud;
        }

        private void Bind(SurvivorDash source)
        {
            _source = source;
            TryBuild();
        }

        private void Update()
        {
            if (_source == null)
            {
                if (_uiRoot != null) _uiRoot.gameObject.SetActive(false);
                Destroy(gameObject);
                return;
            }

            if (_uiRoot == null && !TryBuild()) return;
            var round = FindFirstObjectByType<DATN.Trial.TrialController>();
            bool visible = round != null && !round.IsPaused && !round.IsEnded && Time.timeScale > 0f;
            _uiRoot.gameObject.SetActive(visible);
            if (!visible) return;
            if (_fill == null || _label == null) return;

            Color tint = Accent(_source.Kind);
            for(int i=0;i<_charges.Length;i++)
            {
                float progress=Mathf.Clamp01(_source.Energy/SurvivorDash.EnergyCost-i);
                _charges[i].fillAmount=progress;
                _charges[i].color=progress>=.999f?tint:Color.Lerp(tint,Color.gray,.4f);
            }
            _label.text = $"SPACE  {_source.AvailableCharges} / {SurvivorDash.MaximumCharges}";
        }

        private bool TryBuild()
        {
            if (_uiRoot != null) return true;

            _canvas = GameObject.Find("Canvas-GamePlay")?.GetComponent<Canvas>();
            if (_canvas == null)
            {
                Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
                foreach (Canvas candidate in canvases)
                {
                    if (candidate != null && candidate.isActiveAndEnabled &&
                        candidate.renderMode != RenderMode.WorldSpace)
                    {
                        _canvas = candidate;
                        break;
                    }
                }
            }
            if (_canvas == null) return false;

            var backgroundObject = new GameObject("DashEnergyBar", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            _uiRoot = backgroundObject.GetComponent<RectTransform>();
            _uiRoot.SetParent(_canvas.transform, false);
            _uiRoot.anchorMin = new Vector2(0.077f, 0.858f);
            _uiRoot.anchorMax = new Vector2(0.238f, 0.882f);
            _uiRoot.offsetMin = Vector2.zero;
            _uiRoot.offsetMax = Vector2.zero;
            _uiRoot.pivot = new Vector2(0.5f, 0.5f);

            var background = backgroundObject.GetComponent<Image>();
            background.color = new Color(0.055f, 0.073f, 0.08f, 0.9f);
            background.raycastTarget = false;

            var fillObject = new GameObject("EnergyFill", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            var fillRect = fillObject.GetComponent<RectTransform>();
            fillRect.SetParent(_uiRoot, false);
            fillRect.anchorMin = new Vector2(0.015f, 0.12f);
            fillRect.anchorMax = new Vector2(0.985f, 0.88f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            fillRect.pivot = new Vector2(0.5f, 0.5f);
            _fill = fillObject.GetComponent<Image>();
            _fill.sprite = DATN.UI.ForestUI.WhiteSprite;
            _fill.type = Image.Type.Filled;
            _fill.fillMethod = Image.FillMethod.Horizontal;
            _fill.fillOrigin = (int)Image.OriginHorizontal.Left;
            _fill.fillAmount = _source != null ? _source.EnergyFraction : 1f;
            _fill.color = Accent(_source != null ? _source.Kind : StarterWeaponKind.ThornSlash);
            _fill.raycastTarget = false;
            for(int i=0;i<_charges.Length;i++)
            {
                float x=.40f+i*.195f;
                var track=new GameObject("ChargeTrack"+i,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
                track.transform.SetParent(_uiRoot,false);
                DATN.UI.ForestUI.Place(track.transform,x,.08f,x+.18f,.92f);
                track.GetComponent<Image>().color=new Color(.22f,.29f,.28f,1f);
                track.GetComponent<Image>().raycastTarget=false;
                var image=i==0?_fill:Instantiate(_fill,_uiRoot);
                image.name=i==0?"EnergyFill":"ChargeFill"+i;
                image.transform.SetParent(track.transform,false);
                DATN.UI.ForestUI.Place(image.transform,.035f,.15f,.965f,.85f);
                _charges[i]=image;
            }

            var labelObject = new GameObject("EnergyLabel", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            var labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.SetParent(_uiRoot, false);
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = new Vector2(.39f,1f);
            labelRect.offsetMin = new Vector2(8f, 0f);
            labelRect.offsetMax = new Vector2(-6f, 0f);
            labelRect.pivot = new Vector2(0.5f, 0.5f);

            _label = labelObject.GetComponent<TextMeshProUGUI>();
            TMP_Text template = FindFirstObjectByType<TMP_Text>();
            if (template != null) _label.font = template.font;
            if (_label.font == null)
            {
                _label.font = Resources.Load<TMP_FontAsset>("Fonts & Materials/ArialVN-Dynamic SDF") ??
                              Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            }
            _label.fontSize = 18f;
            _label.enableAutoSizing = true;
            _label.fontSizeMin = 14f;
            _label.fontSizeMax = 18f;
            _label.textWrappingMode = TextWrappingModes.NoWrap;
            _label.color = new Color(0.96f, 0.97f, 0.95f, 1f);
            _label.alignment = TextAlignmentOptions.MidlineLeft;
            _label.raycastTarget = false;
            _label.margin = Vector4.zero;
            _label.outlineColor = new Color(0.015f, 0.02f, 0.025f, 1f);
            _label.outlineWidth = 0.12f;
            return true;
        }

        private static Color Accent(StarterWeaponKind kind)
        {
            return kind switch
            {
                StarterWeaponKind.ThornSlash => new Color(0.42f, 0.74f, 0.4f, 1f),
                StarterWeaponKind.DarkOrb => new Color(0.56f, 0.42f, 0.84f, 1f),
                StarterWeaponKind.Arrow => new Color(0.88f, 0.64f, 0.29f, 1f),
                _ => new Color(0.42f, 0.74f, 0.4f, 1f)
            };
        }

        private void OnDestroy()
        {
            if (_uiRoot != null) Destroy(_uiRoot.gameObject);
        }
    }
}
