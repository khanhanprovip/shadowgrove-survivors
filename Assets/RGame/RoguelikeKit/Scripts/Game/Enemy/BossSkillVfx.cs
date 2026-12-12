using System;
using System.Collections.Generic;
using UnityEngine;

namespace RGame.RoguelikeKit
{
    internal static class BossVfxShared
    {
        private static Material _lineMaterial;
        private static readonly Dictionary<string, Sprite[]> SpriteFrames = new();
        private static readonly string[,] SkillSpritePaths =
        {
            { "SGJade/VFX/SpiritBloom", "SGJade/VFX/ThornFan", "SGJade/VFX/WardenHalo", "SGJade/VFX/Impact", "SGJade/VFX/SpiritBloom" },
            { "SGJade/VFX/ThornFan", "SGJade/VFX/RootLash", "SGJade/VFX/ThornOrbit", "SGJade/VFX/RootLash", "SGJade/VFX/ThornOrbit" },
            { "SGJade/VFX/CrossBolt", "SGJade/VFX/EclipseBolt", "SGJade/VFX/CrossBolt", "SGJade/VFX/CrossBolt", "SGJade/VFX/WardenHalo" },
            { "SGJade/VFX/ThornFan", "SGJade/VFX/ThornFan", "SGJade/VFX/CrossBolt", "SGJade/VFX/Impact", "SGJade/VFX/EclipseBolt" },
            { "SGJade/VFX/EclipseBolt", "SGJade/VFX/WildMagic", "SGJade/VFX/SpiritBloom", "SGJade/VFX/CrossBolt", "SGJade/VFX/CrossBolt" }
        };
        private static readonly string[] CastSpritePaths =
        {
            "SGJade/VFX/SpiritBloom", "SGJade/VFX/ThornOrbit", "SGJade/VFX/CrossBolt",
            "SGJade/VFX/ThornFan", "SGJade/VFX/WildMagic"
        };

        static BossVfxShared()
        {
            Application.quitting += DisposeLineMaterial;
#if UNITY_EDITOR
            UnityEditor.AssemblyReloadEvents.beforeAssemblyReload += DisposeLineMaterial;
#endif
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetForSubsystem()
        {
            DisposeLineMaterial();
            SpriteFrames.Clear();
        }

        public static Material LineMaterial
        {
            get
            {
                if (_lineMaterial != null)
                    return _lineMaterial;

                Shader shader = Shader.Find("Sprites/Default");
                if (shader == null)
                    shader = Shader.Find("Unlit/Transparent");
                if (shader == null)
                    return null;

                _lineMaterial = new Material(shader)
                {
                    name = "Shadowgrove Boss VFX Shared",
                    hideFlags = HideFlags.HideAndDontSave
                };
                return _lineMaterial;
            }
        }

        public static LineRenderer CreateLine(Transform parent, string name, int sortingOrder, float width)
        {
            var lineObject = new GameObject(name, typeof(LineRenderer));
            lineObject.transform.SetParent(parent, false);

            var line = lineObject.GetComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.sharedMaterial = LineMaterial;
            line.sortingOrder = sortingOrder;
            line.widthMultiplier = width;
            line.numCapVertices = 2;
            line.numCornerVertices = 1;
            line.positionCount = 0;
            line.enabled = false;
            return line;
        }

        public static void BindMaterial(LineRenderer line)
        {
            if (line == null)
                return;

            Material shared = LineMaterial;
            if (line.sharedMaterial != shared)
                line.sharedMaterial = shared;
        }

        public static SpriteRenderer CreateSprite(Transform parent, string name, int sortingOrder)
        {
            var spriteObject = new GameObject(name, typeof(SpriteRenderer));
            spriteObject.transform.SetParent(parent, false);
            var sprite = spriteObject.GetComponent<SpriteRenderer>();
            sprite.sharedMaterial = LineMaterial;
            sprite.sortingOrder = sortingOrder;
            sprite.enabled = false;
            return sprite;
        }

        public static void BindMaterial(SpriteRenderer sprite)
        {
            if (sprite == null)
                return;

            Material shared = LineMaterial;
            if (sprite.sharedMaterial != shared)
                sprite.sharedMaterial = shared;
        }

        public static Sprite[] SkillSprites(int kind, int skill)
        {
            int boss = Mathf.Clamp(kind, 0, 4);
            int attack = Mathf.Clamp(skill, 0, 4);
            return LoadSpriteFrames(SkillSpritePaths[boss, attack]);
        }

        public static Sprite[] CastSprites(int kind)
        {
            return LoadSpriteFrames(CastSpritePaths[Mathf.Clamp(kind, 0, CastSpritePaths.Length - 1)]);
        }

        private static Sprite[] LoadSpriteFrames(string resourcePath)
        {
            if (SpriteFrames.TryGetValue(resourcePath, out var frames))
                return frames;

            // These nine resources are complete motif illustrations, not frame
            // strips. Their imported sub-sprites are individual rays/leaves.
            // Cycling those slices made the boss effect look abruptly cut apart.
            var texture=Resources.Load<Texture2D>(resourcePath);
            if(texture==null)frames=Array.Empty<Sprite>();
            else
            {
                var whole=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),Vector2.one*.5f,100,0,SpriteMeshType.FullRect);
                whole.name=texture.name+"_BossWhole";whole.hideFlags=HideFlags.HideAndDontSave;
                frames=new[]{whole};
            }

            SpriteFrames.Add(resourcePath, frames);
            return frames;
        }

        private static int CompareSpriteFrames(Sprite left, Sprite right)
        {
            return FrameNumber(left).CompareTo(FrameNumber(right));
        }

        private static int FrameNumber(Sprite sprite)
        {
            if (sprite == null)
                return 0;

            int separator = sprite.name.LastIndexOf('_');
            return separator >= 0 && int.TryParse(sprite.name.Substring(separator + 1), out int frame) ? frame : 0;
        }

        private static void DisposeLineMaterial()
        {
            foreach(var frames in SpriteFrames.Values)foreach(var sprite in frames)
                if(sprite!=null&&sprite.hideFlags.HasFlag(HideFlags.DontSave))
                {
#if UNITY_EDITOR
                    if(Application.isPlaying)UnityEngine.Object.Destroy(sprite);else UnityEngine.Object.DestroyImmediate(sprite);
#else
                    UnityEngine.Object.Destroy(sprite);
#endif
                }
            SpriteFrames.Clear();
            if (_lineMaterial == null)
            {
                _lineMaterial = null;
                return;
            }

#if UNITY_EDITOR
            if (Application.isPlaying)
                UnityEngine.Object.Destroy(_lineMaterial);
            else
                UnityEngine.Object.DestroyImmediate(_lineMaterial);
#else
            UnityEngine.Object.Destroy(_lineMaterial);
#endif
            _lineMaterial = null;
        }
    }

    [DisallowMultipleComponent]
    public sealed class BossSkillVfx : MonoBehaviour
    {
        private const int PointCount = 32;
        private const int TrailCapacity = 8;

        private static int _activeVisualCount;

        private readonly Vector3[] _mainBuffer = new Vector3[PointCount];
        private readonly Vector3[] _coreBuffer = new Vector3[PointCount];
        private readonly Vector3[] _accentBuffer = new Vector3[PointCount];
        private readonly Vector3[] _trailHistory = new Vector3[TrailCapacity];
        private readonly Vector3[] _trailBuffer = new Vector3[TrailCapacity];

        private LineRenderer _mainLine;
        private LineRenderer _coreLine;
        private LineRenderer _accentLine;
        private SpriteRenderer _motifSprite;
        private readonly LineRenderer[] _details=new LineRenderer[5];
        private readonly Vector3[] _detailBuffer=new Vector3[16];
        private BossHazard.Shape _shape;
        private Vector2 _from;
        private Vector2 _to;
        private Vector2 _lastCenter;
        private float _radius;
        private float _bodyHeight,_bodyScale;
        private Color _tint;
        private int _kind;
        private int _skillIndex = -1;
        private int _trailNext;
        private int _trailCount;
        private Vector2 _moverDirection;
        private bool _initialized;
        private bool _visible;
        private bool _hasMoverSample;

        public static int ActiveVisualCount => _activeVisualCount;

        private void Awake()
        {
            BuildLines();
        }

        public void Init(int kind, BossHazard.Shape shape, Vector2 from, Vector2 to, float radius, Color tint, float bodyHeight=0, int skillIndex=-1)
        {
            BuildLines();
            Hide();

            _kind = Mathf.Clamp(kind, 0, 4);
            _shape = shape;
            _from = from;
            _to = to;
            _radius = Mathf.Max(0.04f, radius);
            _bodyHeight=Mathf.Max(0,bodyHeight);
            _bodyScale=Mathf.Clamp(bodyHeight*.18f,1f,2.6f);
            _tint = tint;
            _skillIndex = skillIndex;
            _trailNext = 0;
            _trailCount = 0;
            _moverDirection = Vector2.zero;
            _lastCenter = from;
            _hasMoverSample = false;
            _initialized = true;
        }

        public void Tick(float activeAge, float duration, Vector2 center, Vector2 currentFrom, Vector2 currentTo)
        {
            if (!_initialized || duration <= 0f)
                return;

            if (activeAge >= duration)
            {
                Hide();
                return;
            }

            if (!_visible)
            {
                _visible = true;
                _activeVisualCount++;
            }

            BindMaterials();

            float fadeIn = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(activeAge / 0.07f));
            float fadeOut = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((duration - activeAge) / 0.20f));
            float pulse = 0.96f + 0.04f * Mathf.Sin(activeAge * 5f + _kind * 0.6f);
            float opacity = fadeIn * fadeOut * pulse;

            SetPalette(opacity);

            switch (_shape)
            {
                case BossHazard.Shape.Line:
                    DrawLine(currentFrom, currentTo, activeAge);
                    break;
                case BossHazard.Shape.Bolt:
                case BossHazard.Shape.Orbit:
                    DrawMover(center, activeAge);
                    break;
                default:
                    DrawImpact(center, activeAge);
                    break;
            }
            DrawDetails(center,currentFrom,currentTo,activeAge,opacity);
            DrawMotif(center,currentFrom,currentTo,activeAge,duration,opacity);
        }

        public void Hide()
        {
            if (_visible)
            {
                _activeVisualCount = Mathf.Max(0, _activeVisualCount - 1);
                _visible = false;
            }

            if (_mainLine != null) _mainLine.enabled = false;
            if (_coreLine != null) _coreLine.enabled = false;
            if (_accentLine != null) _accentLine.enabled = false;
            if (_motifSprite != null) _motifSprite.enabled = false;
            foreach(var detail in _details)if(detail!=null)detail.enabled=false;
            _trailCount = 0;
            _trailNext = 0;
            _hasMoverSample = false;
        }

        private void BuildLines()
        {
            if (_mainLine == null)
                _mainLine = BossVfxShared.CreateLine(transform, "Boss VFX Motif", 19982, 0.20f);
            if (_accentLine == null)
                _accentLine = BossVfxShared.CreateLine(transform, "Boss VFX Accent", 19985, 0.11f);
            if (_coreLine == null)
                _coreLine = BossVfxShared.CreateLine(transform, "Boss VFX Core", 19988, 0.045f);
            if (_motifSprite == null)
                _motifSprite = BossVfxShared.CreateSprite(transform, "Boss VFX Filled Motif", 19980);
            for(int i=0;i<_details.Length;i++)if(_details[i]==null)
                _details[i]=BossVfxShared.CreateLine(transform,"Boss themed stroke "+i,19986,.09f);
            BindMaterials();
        }

        private void BindMaterials()
        {
            BossVfxShared.BindMaterial(_mainLine);
            BossVfxShared.BindMaterial(_accentLine);
            BossVfxShared.BindMaterial(_coreLine);
            BossVfxShared.BindMaterial(_motifSprite);
            foreach(var detail in _details)BossVfxShared.BindMaterial(detail);
        }

        private void DrawMotif(Vector2 center, Vector2 from, Vector2 to, float age, float duration, float opacity)
        {
            if (_motifSprite == null)
                return;

            Sprite[] frames = BossVfxShared.SkillSprites(_kind, _skillIndex);
            if (frames.Length == 0)
            {
                _motifSprite.enabled = false;
                return;
            }

            int frameIndex = frames.Length == 1
                ? 0
                : Mathf.Clamp(Mathf.FloorToInt(Mathf.Clamp01(age / duration) * frames.Length), 0, frames.Length - 1);
            Sprite sprite = frames[frameIndex];
            if (sprite == null)
            {
                _motifSprite.enabled = false;
                return;
            }

            Vector2 direction = Vector2.right;
            if (_shape == BossHazard.Shape.Line)
                direction = (to - from).sqrMagnitude > 0.0001f ? (to - from).normalized : Vector2.right;
            else if (_shape == BossHazard.Shape.Bolt && _moverDirection.sqrMagnitude > 0.0001f)
                direction = _moverDirection;
            else if (_shape == BossHazard.Shape.Orbit)
            {
                Vector2 radial = center - _from;
                direction = radial.sqrMagnitude > 0.0001f ? new Vector2(-radial.y, radial.x).normalized : Vector2.right;
            }

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            if (_shape != BossHazard.Shape.Line && _shape != BossHazard.Shape.Bolt && _shape != BossHazard.Shape.Orbit)
                angle += age * (_kind == 3 ? -42f : 34f) + _skillIndex * 13f;

            float height;
            float width;
            if (_shape == BossHazard.Shape.Line)
            {
                Vector2 delta = to - from;
                width = Mathf.Max(delta.magnitude, _bodyHeight * 0.18f);
                height = Mathf.Max(_radius * 1.45f, _bodyHeight * 0.12f);
                center = (from + to) * 0.5f;
            }
            else if (_shape == BossHazard.Shape.Ring)
            {
                width = Mathf.Max(_radius * 2f, _bodyHeight * 0.16f);
                height = width;
            }
            else
            {
                height = Mathf.Max(_radius * 1.8f, _bodyHeight * 0.15f);
                float aspect = sprite.bounds.size.y > 0.0001f ? sprite.bounds.size.x / sprite.bounds.size.y : 1f;
                width = height * Mathf.Clamp(aspect, 0.72f, 2.2f);
            }

            Vector3 size = sprite.bounds.size;
            if (size.x <= 0.0001f || size.y <= 0.0001f)
            {
                _motifSprite.enabled = false;
                return;
            }

            var spriteTransform = _motifSprite.transform;
            spriteTransform.rotation = Quaternion.Euler(0f, 0f, angle);
            spriteTransform.localScale = new Vector3(width / size.x, height / size.y, 1f);
            Vector3 scaledPivot = Vector3.Scale(sprite.bounds.center, spriteTransform.localScale);
            spriteTransform.position = (Vector3)center - spriteTransform.rotation * scaledPivot;
            _motifSprite.sprite = sprite;
            Color color = Color.Lerp(Color.white, _tint, 0.48f);
            color.a = opacity * 0.58f;
            _motifSprite.color = color;
            _motifSprite.enabled = true;
        }

        // Distinct silhouettes complement the exact damage border. These strokes
        // are cosmetic, pooled with the hazard and use only fixed-size buffers.
        private void DrawDetails(Vector2 center,Vector2 from,Vector2 to,float age,float opacity)
        {
            bool moving=_shape==BossHazard.Shape.Bolt||_shape==BossHazard.Shape.Orbit;
            float extent=moving?Mathf.Max(_radius*.8f,_bodyHeight*.065f):Mathf.Max(_radius*.78f,_bodyHeight*.12f);
            float growth=Mathf.SmoothStep(0,1,Mathf.Clamp01(age/.18f));
            for(int n=0;n<_details.Length;n++)
            {
                Vector2 origin=_shape==BossHazard.Shape.Line?Vector2.Lerp(from,to,(n+.5f)/5):center;
                float angle=n*Mathf.PI*2/5+(_kind==3?-age*.7f:age*.18f);
                Vector2 axis=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle)),side=new Vector2(-axis.y,axis.x);
                for(int i=0;i<_detailBuffer.Length;i++)
                {
                    float t=i/15f;Vector2 p;
                    switch(_kind)
                    {
                        case 0: // Tapering spirit flames with a drifting wisp tip.
                            p=origin+axis*(extent*(.25f+t*.85f))+side*(Mathf.Sin(t*Mathf.PI*2-age*4+n)*extent*.19f*(1-t));break;
                        case 1: // Forked angular roots: trunk, thorn, and sharp tip.
                            float branch=t<.55f?t/.55f:1-(t-.55f)/.45f;
                            p=origin+axis*(extent*t)+side*(extent*.25f*branch*(i%3==0?1:-.35f));break;
                        case 2: // Five pointed crystal shards, not a circular snow ring.
                            Vector2 a=origin+axis*extent*.22f,b=origin+axis*extent*.62f+side*extent*.17f,c=origin+axis*extent*1.12f,d=origin+axis*extent*.62f-side*extent*.17f;
                            float edge=t*4;p=edge<1?Vector2.Lerp(a,b,edge):edge<2?Vector2.Lerp(b,c,edge-1):edge<3?Vector2.Lerp(c,d,edge-2):Vector2.Lerp(d,a,edge-3);break;
                        case 3: // Layered scythe crescents with tapered outer tips.
                            float arc=-1.05f+t*2.1f;
                            p=origin+axis*(Mathf.Cos(arc)*extent*(.65f+n*.075f))+side*(Mathf.Sin(arc)*extent);break;
                        default: // Almond eyes, a slit pupil, and two curved tentacles.
                            if(n<2){float x=(t*2-1)*extent;p=origin+new Vector2(x,Mathf.Sin(t*Mathf.PI)*extent*.42f*(n==0?1:-1));}
                            else if(n==2)p=origin+new Vector2(0,(t-.5f)*extent*.65f);
                            else p=origin+new Vector2((t-.5f)*extent*1.8f,Mathf.Sin(t*Mathf.PI*2+age*2)*extent*.22f+(n==3?1:-1)*extent*.65f);
                            break;
                    }
                    _detailBuffer[i]=ToPoint(Vector2.Lerp(origin,p,growth));
                }
                var line=_details[n];line.loop=_kind==2;
                line.widthMultiplier=1;
                line.startWidth=(_kind==3?.15f:.10f)*Mathf.Min(_bodyScale,1.65f);line.endWidth=.018f;
                Color color=Color.Lerp(_tint,_coreLine.startColor,.5f);color.a=opacity*(_kind==1?.65f:.48f);
                line.startColor=color;color.a*=.45f;line.endColor=color;line.positionCount=16;line.SetPositions(_detailBuffer);line.enabled=true;
            }
        }

        private void SetPalette(float opacity)
        {
            Color outer;
            Color core;
            Color accent;
            switch (_kind)
            {
                case 0: // Jade spirits
                    outer = new Color(0.14f, 0.72f, 0.48f);
                    core = new Color(0.88f, 1f, 0.78f);
                    accent = new Color(0.42f, 1f, 0.74f);
                    break;
                case 1: // Bark, roots, and gold leaves
                    outer = new Color(0.35f, 0.20f, 0.09f);
                    core = new Color(1f, 0.80f, 0.38f);
                    accent = new Color(0.38f, 0.72f, 0.29f);
                    break;
                case 2: // Cyan ice and glints
                    outer = new Color(0.10f, 0.54f, 0.78f);
                    core = new Color(0.82f, 1f, 1f);
                    accent = new Color(0.34f, 0.90f, 1f);
                    break;
                case 3: // Crimson and gold crescents
                    outer = new Color(0.72f, 0.12f, 0.19f);
                    core = new Color(1f, 0.83f, 0.37f);
                    accent = new Color(1f, 0.35f, 0.28f);
                    break;
                default: // Violet eyes and tendrils
                    outer = new Color(0.38f, 0.18f, 0.72f);
                    core = new Color(1f, 0.83f, 0.40f);
                    accent = new Color(0.73f, 0.50f, 1f);
                    break;
            }

            core = Color.Lerp(core, _tint, 0.24f);
            outer.a = 0.12f * opacity;
            core.a = 0.42f * opacity;
            accent.a = 0.22f * opacity;

            if (_mainLine != null)
            {
                _mainLine.startColor = outer;
                _mainLine.endColor = outer;
            }
            if (_coreLine != null)
            {
                _coreLine.startColor = core;
                _coreLine.endColor = core;
            }
            if (_accentLine != null)
            {
                Color trailHead = accent;
                Color trailTail = accent;
                trailTail.a *= 0.16f;
                _accentLine.startColor = trailTail;
                _accentLine.endColor = trailHead;
            }
        }

        private void DrawLine(Vector2 from, Vector2 to, float age)
        {
            Vector2 direction = (to - from).normalized;
            if (direction.sqrMagnitude < 0.001f)
                direction = (_to - _from).normalized;
            if (direction.sqrMagnitude < 0.001f)
                direction = Vector2.right;

            Vector2 normal = new Vector2(-direction.y, direction.x);
            float amplitude = Mathf.Max(0.035f, _radius * 0.34f);
            const int count = PointCount;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / (count - 1);
                float envelope = Mathf.Sin(t * Mathf.PI);
                float wave;
                switch (_kind)
                {
                    case 0:
                        wave = Mathf.Sin(t * Mathf.PI * 3f + age * 3.2f) * envelope;
                        break;
                    case 1:
                        wave = ((i & 1) == 0 ? 1f : -0.52f) * envelope;
                        break;
                    case 2:
                        wave = (((i / 2) & 1) == 0 ? 0.72f : -0.72f) * envelope;
                        break;
                    case 3:
                        wave = Mathf.Sin(t * Mathf.PI) * envelope;
                        break;
                    default:
                        wave = Mathf.Sin(t * Mathf.PI * 4f + age * 2.4f) * envelope;
                        break;
                }

                Vector2 point = Vector2.Lerp(from, to, t) + normal * (wave * amplitude);
                _mainBuffer[i] = ToPoint(point);

                float mirrored = _kind == 3
                    ? -Mathf.Sin(t * Mathf.PI) * envelope
                    : Mathf.Sin(t * Mathf.PI * 2f + age * 2.0f + 1.2f) * envelope * 0.22f;
                _accentBuffer[i] = ToPoint(Vector2.Lerp(from, to, t) + normal * (mirrored * amplitude));
                _coreBuffer[i] = ToPoint(Vector2.Lerp(from, to, t));
            }

            Apply(_mainLine, _mainBuffer, count, false, 0.20f);
            Apply(_accentLine, _accentBuffer, count, false, 0.11f);
            Apply(_coreLine, _coreBuffer, count, false, 0.045f);
        }

        private void DrawImpact(Vector2 center, float age)
        {
            float pop = 0.78f + 0.22f * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(age / 0.12f));
            float baseRadius = _shape==BossHazard.Shape.Ring?_radius*pop*.96f:
                Mathf.Max(_radius*.84f,_bodyHeight*.16f)*pop;
            float rotation = age * (_kind == 3 ? -0.55f : 0.45f);
            int mainCount = PointCount;
            bool mainLoop = _kind != 3;

            for (int i = 0; i < mainCount; i++)
            {
                float t = (float)i / (mainCount - 1);
                float angle = (t * Mathf.PI * 2f) + rotation;
                float shapeScale = 1f;
                switch (_kind)
                {
                    case 0:
                        shapeScale += 0.07f * Mathf.Sin(angle * 3f + age * 2f);
                        break;
                    case 1:
                        shapeScale = (i % 4 == 0) ? 1.08f : 0.88f;
                        break;
                    case 2:
                        shapeScale = (i % 4 < 2) ? 0.86f : 1f;
                        break;
                    case 3:
                        angle = (t * Mathf.PI * 1.52f) + rotation + 0.35f;
                        break;
                    default:
                        break;
                }

                Vector2 point;
                if (_kind == 4)
                    point = center + new Vector2(Mathf.Cos(angle) * baseRadius, Mathf.Sin(angle) * baseRadius * 0.48f);
                else
                    point = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (baseRadius * shapeScale);
                _mainBuffer[i] = ToPoint(point);
            }

            int coreCount = PointCount;
            float coreRadius = baseRadius * (_kind == 4 ? 0.28f : 0.58f);
            for (int i = 0; i < coreCount; i++)
            {
                float t = (float)i / (coreCount - 1);
                float angle = t * Mathf.PI * 2f - rotation * 1.6f;
                float shapeScale = _kind == 2 && (i % 2 == 0) ? 0.72f : 1f;
                Vector2 point = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (coreRadius * shapeScale);
                if (_kind == 4)
                    point = center + new Vector2(Mathf.Cos(angle) * coreRadius, Mathf.Sin(angle) * coreRadius * 0.58f);
                _coreBuffer[i] = ToPoint(point);
            }

            int accentCount = PointCount;
            for (int i = 0; i < accentCount; i++)
            {
                float t = (float)i / (accentCount - 1);
                float angle = t * Mathf.PI * 2f + age * 1.8f + 1.1f;
                float scale;
                if (_kind == 1)
                    scale = (i % 3 == 0) ? 1.05f : 0.48f;
                else if (_kind == 2)
                    scale = (i % 4 < 2) ? 0.46f : 0.94f;
                else if (_kind == 3)
                {
                    angle = t * Mathf.PI * 1.34f - rotation - 0.5f;
                    scale = 0.67f;
                }
                else if (_kind == 4)
                    scale = 0.52f + 0.24f * Mathf.Sin(t * Mathf.PI * 3f + age * 2f);
                else
                    scale = 0.56f + 0.12f * Mathf.Sin(t * Mathf.PI * 4f + age * 2.8f);

                Vector2 point = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (baseRadius * scale);
                if (_kind == 4)
                    point.y = center.y + Mathf.Sin(angle) * baseRadius * 0.48f * scale;
                _accentBuffer[i] = ToPoint(point);
            }

            Apply(_mainLine, _mainBuffer, mainCount, mainLoop, 0.20f);
            Apply(_coreLine, _coreBuffer, coreCount, true, 0.045f);
            Apply(_accentLine, _accentBuffer, accentCount, _kind != 3, 0.11f);
        }

        private void DrawMover(Vector2 center, float age)
        {
            RecordTrail(center);
            float r = Mathf.Max(0.08f, Mathf.Max(_radius * 0.68f * _bodyScale,_bodyHeight*.065f));
            float rotation = age * (_kind == 3 ? -2.1f : 1.7f);
            int count = PointCount;
            bool loop = _kind != 3;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / (count - 1);
                float angle = t * Mathf.PI * 2f + rotation;
                float scale = 1f;
                switch (_kind)
                {
                    case 0:
                        scale = 0.56f + 0.44f * t;
                        break;
                    case 1:
                        scale = (i % 4 == 0) ? 1.12f : 0.72f;
                        break;
                    case 2:
                        scale = (i % 4 < 2) ? 0.76f : 1f;
                        break;
                    case 3:
                        angle = t * Mathf.PI * 1.45f + rotation;
                        break;
                    default:
                        break;
                }

                Vector2 point;
                if (_kind == 4)
                    point = center + new Vector2(Mathf.Cos(angle) * r, Mathf.Sin(angle) * r * 0.50f);
                else
                    point = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (r * scale);
                _mainBuffer[i] = ToPoint(point);
            }

            Vector2 movement = center - _lastCenter;
            bool hasDirection = _hasMoverSample && movement.sqrMagnitude >= 0.00000001f;
            _moverDirection = hasDirection ? movement.normalized : Vector2.zero;
            _lastCenter = center;
            _hasMoverSample = true;

            Apply(_mainLine, _mainBuffer, count, loop, 0.20f);
            if (!hasDirection)
            {
                _coreLine.enabled = false;
                _accentLine.enabled = false;
                return;
            }

            Vector2 direction = movement.normalized;
            Vector2 normal = new Vector2(-direction.y, direction.x);
            for (int i = 0; i < PointCount; i++)
            {
                float t = (float)i / (PointCount - 1);
                float side = ((i & 1) == 0 ? 1f : -1f) * Mathf.Sin(t * Mathf.PI);
                Vector2 point = center - direction * (r * 0.9f * (1f - t)) + normal * (side * r * 0.36f);
                _coreBuffer[i] = ToPoint(point);
            }

            int trailCount = FillTrailBuffer();
            Apply(_coreLine, _coreBuffer, PointCount, false, 0.045f);
            if (trailCount >= 2)
                Apply(_accentLine, _trailBuffer, TrailCapacity, false, 0.11f);
            else
                _accentLine.enabled = false;

        }

        private void RecordTrail(Vector2 center)
        {
            if (_trailCount > 0)
            {
                int previousIndex = (_trailNext - 1 + TrailCapacity) % TrailCapacity;
                Vector3 previous = _trailHistory[previousIndex];
                float dx = previous.x - center.x;
                float dy = previous.y - center.y;
                if (dx * dx + dy * dy < 0.0004f)
                    return;
            }

            _trailHistory[_trailNext] = ToPoint(center);
            _trailNext = (_trailNext + 1) % TrailCapacity;
            if (_trailCount < TrailCapacity)
                _trailCount++;
        }

        private int FillTrailBuffer()
        {
            int first = (_trailNext - _trailCount + TrailCapacity) % TrailCapacity;
            int newest = (_trailNext - 1 + TrailCapacity) % TrailCapacity;
            for (int i = 0; i < TrailCapacity; i++)
            {
                int trailIndex = i < _trailCount ? (first + i) % TrailCapacity : newest;
                _trailBuffer[i] = _trailHistory[trailIndex];
            }
            return _trailCount;
        }

        private void Apply(LineRenderer line, Vector3[] buffer, int count, bool loop, float width)
        {
            line.loop = loop;
            line.widthMultiplier = width*Mathf.Min(_bodyScale,1.65f);
            line.positionCount = count;
            line.SetPositions(buffer);
            line.enabled = true;
        }

        private static Vector3 ToPoint(Vector2 point) => new Vector3(point.x, point.y, 0f);

        private void OnDisable()
        {
            Hide();
        }
    }
}
