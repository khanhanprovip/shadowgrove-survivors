using System.Collections.Generic;
using System.Linq;
using DATN.Localization;
using DATN.Modes;
using DATN.Trial;
using DATN.World;
using RGame.RoguelikeKit;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DATN.UI
{
    /// <summary>
    /// Adds the minimap to the live HUD and installs the pause stats toggle when the
    /// pause inventory is first opened. Keeping this on MainPanel leaves gameplay
    /// prefab transform paths untouched.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameplayHudAddons : MonoBehaviour
    {
        private GameplayMinimapHud _minimap;
        private TrialController _round;
        private float _nextMinimapRefresh;
        private float _nextPauseLookup;

        private void Awake()
        {
            var existing = transform.Find("GameplayMinimap");
            if (existing != null) _minimap = existing.GetComponent<GameplayMinimapHud>();
            if (_minimap == null)
            {
                var root = new GameObject("GameplayMinimap", typeof(RectTransform));
                root.transform.SetParent(transform, false);
                _minimap = root.AddComponent<GameplayMinimapHud>();
            }
        }

        private void Update()
        {
            if (_round == null) _round = FindFirstObjectByType<TrialController>();

            // Minimap motion is intentionally clocked from unscaled time. It stays
            // responsive while the pause view is open and does not inherit slow-mo.
            if (Time.unscaledTime >= _nextMinimapRefresh)
            {
                _nextMinimapRefresh = Time.unscaledTime + 0.1f;
                if (_minimap != null) _minimap.Refresh(_round);
            }

            if (Time.unscaledTime < _nextPauseLookup) return;
            _nextPauseLookup = Time.unscaledTime + 0.2f;
            if (_round == null || !_round.IsPaused) return;

            var inventory = FindFirstObjectByType<PauseSkillInventory>();
            if (inventory != null && inventory.GetComponent<PauseStatsToggle>() == null)
                inventory.gameObject.AddComponent<PauseStatsToggle>();
        }
    }

    /// <summary>Draws the walkable stage cells in the HUD minimap.</summary>
    internal sealed class StageMinimapTopologyGraphic : MaskableGraphic
    {
        private bool[] _walkable;
        private int _columns;
        private int _rows;

        public void SetTopology(bool[] walkable, int columns, int rows)
        {
            _walkable = walkable;
            _columns = Mathf.Max(1, columns);
            _rows = Mathf.Max(1, rows);
            raycastTarget = false;
            color = Color.white;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (_walkable == null || _walkable.Length != _columns * _rows) return;

            Rect rect = rectTransform.rect;
            float cellWidth = rect.width / _columns;
            float cellHeight = rect.height / _rows;
            float inset = 0f; // Continuous floor silhouette; a cell grid obscures corridors when reduced.
            Color ground = new Color(0.20f, 0.40f, 0.32f, 0.96f);

            for (int y = 0; y < _rows; y++)
            {
                for (int x = 0; x < _columns; x++)
                {
                    if (!_walkable[y * _columns + x]) continue;
                    float x0 = rect.xMin + x * cellWidth + inset;
                    float x1 = rect.xMin + (x + 1) * cellWidth - inset;
                    float y0 = rect.yMin + y * cellHeight + inset;
                    float y1 = rect.yMin + (y + 1) * cellHeight - inset;
                    AddQuad(vh, new Vector2(x0, y0), new Vector2(x1, y1), ground);
                }
            }
        }

        internal static void AddQuad(VertexHelper vh, Vector2 min, Vector2 max, Color tint)
        {
            int first = vh.currentVertCount;
            UIVertex vertex = UIVertex.simpleVert;
            vertex.color = tint;
            vertex.position = new Vector3(min.x, min.y, 0f); vh.AddVert(vertex);
            vertex.position = new Vector3(min.x, max.y, 0f); vh.AddVert(vertex);
            vertex.position = new Vector3(max.x, max.y, 0f); vh.AddVert(vertex);
            vertex.position = new Vector3(max.x, min.y, 0f); vh.AddVert(vertex);
            vh.AddTriangle(first, first + 1, first + 2);
            vh.AddTriangle(first, first + 2, first + 3);
        }
    }

    internal struct StageMinimapMarker
    {
        public Vector2 Position;
        public bool IsBoss;
        public bool IsBossMinion;

        public StageMinimapMarker(Vector2 position, bool isBoss, bool isBossMinion)
        {
            Position = position;
            IsBoss = isBoss;
            IsBossMinion = isBossMinion;
        }
    }

    /// <summary>Draws heading and enemy markers over the walkable cell mesh.</summary>
    internal sealed class StageMinimapMarkerGraphic : MaskableGraphic
    {
        private Vector2 _playerPosition = new Vector2(0.5f, 0.5f);
        private Vector2 _heading = Vector2.right;
        private List<StageMinimapMarker> _enemies;
        private int _columns = 1;
        private int _rows = 1;

        public void SetGridSize(int columns, int rows)
        {
            _columns = Mathf.Max(1, columns);
            _rows = Mathf.Max(1, rows);
            SetVerticesDirty();
        }

        public void SetMarkers(Vector2 playerPosition, Vector2 heading, List<StageMinimapMarker> enemies)
        {
            _playerPosition = playerPosition;
            _heading = heading.sqrMagnitude > 0.001f ? heading.normalized : Vector2.right;
            _enemies = enemies;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect rect = rectTransform.rect;
            float cellSize = Mathf.Min(rect.width / _columns, rect.height / _rows);
            Vector2 player = ToLocal(_playerPosition, rect);
            DrawPlayerArrow(vh, player, Mathf.Max(7f, cellSize * 1.9f), _heading);

            if (_enemies == null) return;
            foreach (var enemy in _enemies)
            {
                Vector2 point = ToLocal(enemy.Position, rect);
                if (enemy.IsBoss)
                {
                    AddDiamond(vh, point, Mathf.Max(4.4f, cellSize * 1.35f), new Color(1f, 0.28f, 0.35f, 1f));
                }
                else if (enemy.IsBossMinion)
                {
                    AddCircle(vh, point, Mathf.Max(3.5f, cellSize * 1.1f), new Color(1f, 0.65f, 0.28f, 1f), 8);
                }
                else
                {
                    AddCircle(vh, point, Mathf.Max(2.6f, cellSize * 0.82f), new Color(0.77f, 0.85f, 0.78f, 0.94f), 7);
                }
            }
        }

        private static Vector2 ToLocal(Vector2 normalized, Rect rect)
        {
            return new Vector2(rect.xMin + Mathf.Clamp01(normalized.x) * rect.width,
                rect.yMin + Mathf.Clamp01(normalized.y) * rect.height);
        }

        private static void DrawPlayerArrow(VertexHelper vh, Vector2 center, float size, Vector2 heading)
        {
            // The triangle points along Player.MoveDirection, including the default
            // right-facing heading before the first movement input.
            Vector2 forward = heading.sqrMagnitude > 0.001f ? heading.normalized : Vector2.right;
            Vector2 side = new Vector2(-forward.y, forward.x);
            Vector2 nose = center + forward * size;
            Vector2 left = center - forward * (size * 0.72f) + side * (size * 0.68f);
            Vector2 right = center - forward * (size * 0.72f) - side * (size * 0.68f);
            int first = vh.currentVertCount;
            AddVert(vh, nose, new Color(1f, 0.82f, 0.34f, 1f));
            AddVert(vh, left, new Color(0.98f, 0.66f, 0.22f, 1f));
            AddVert(vh, right, new Color(0.98f, 0.66f, 0.22f, 1f));
            vh.AddTriangle(first, first + 1, first + 2);
        }

        private static void AddDiamond(VertexHelper vh, Vector2 center, float radius, Color tint)
        {
            int first = vh.currentVertCount;
            AddVert(vh, center + Vector2.up * radius, tint);
            AddVert(vh, center + Vector2.right * radius, tint);
            AddVert(vh, center + Vector2.down * radius, tint);
            AddVert(vh, center + Vector2.left * radius, tint);
            vh.AddTriangle(first, first + 1, first + 2);
            vh.AddTriangle(first, first + 2, first + 3);
        }

        private static void AddCircle(VertexHelper vh, Vector2 center, float radius, Color tint, int segments)
        {
            int first = vh.currentVertCount;
            AddVert(vh, center, tint);
            for (int i = 0; i < segments; i++)
            {
                float angle = Mathf.PI * 2f * i / segments;
                AddVert(vh, center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius, tint);
            }
            for (int i = 0; i < segments; i++)
                vh.AddTriangle(first, first + 1 + i, first + 1 + ((i + 1) % segments));
        }

        private static void AddVert(VertexHelper vh, Vector2 position, Color tint)
        {
            UIVertex vertex = UIVertex.simpleVert;
            vertex.position = new Vector3(position.x, position.y, 0f);
            vertex.color = tint;
            vh.AddVert(vertex);
        }
    }

    /// <summary>
    /// Live minimap built from the same StageLayout walkability function used by
    /// movement and enemy pathing. It also shows the player's heading and active
    /// boss, boss-minion, and ordinary enemy positions.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameplayMinimapHud : MonoBehaviour
    {
        private AspectRatioFitter _aspectFitter;
        private StageMinimapTopologyGraphic _topology;
        private StageMinimapMarkerGraphic _markers;
        private TMP_Text _positionText;
        private TMP_Text _legendText;
        private string _lastLanguage;
        private string _stageKey;
        private int _mapWidth;
        private int _mapHeight;
        private bool _followsPlayer;
        private bool _topologyBuilt;
        private bool _expanded;
        private Button _expandButton;
        public bool ShowsWholeStage=>!_followsPlayer;
        public bool Expanded=>_expanded;
        private readonly List<StageMinimapMarker> _enemyMarkers = new(48);

        private void Awake()
        {
            var plate = GetComponent<Image>() ?? gameObject.AddComponent<Image>();
            plate.sprite = ForestUI.Art("Panel");
            plate.type = plate.sprite != null && plate.sprite.border.sqrMagnitude > 0 ? Image.Type.Sliced : Image.Type.Simple;
            plate.color = ForestUI.Surface;
            plate.raycastTarget = false;
            ForestUI.Place(transform, 0.825f, 0.58f, 0.975f, 0.82f);

            ForestUI.Label(transform, "MinimapTitle", "ĐỊA HÌNH", "FIELD MAP", 22f,
                0.04f, 0.88f, 0.96f, 0.99f, TextAlignmentOptions.Center, ForestUI.Gold, true);
            _positionText = ForestUI.Label(transform, "MinimapCoordinates", "", "", 16f,
                0.06f, 0.80f, 0.94f, 0.89f, TextAlignmentOptions.Center, ForestUI.Muted);
            DisableLanguageBinding(_positionText);

            var viewport = new GameObject("MapViewport",typeof(RectTransform));
            viewport.transform.SetParent(transform,false);ForestUI.Place(viewport.transform,.06f,.13f,.94f,.79f);
            var map = new GameObject("WalkableMap", typeof(RectTransform), typeof(Image), typeof(AspectRatioFitter));
            map.transform.SetParent(viewport.transform, false);
            ForestUI.Place(map.transform, 0, 0, 1, 1);
            var mapImage = map.GetComponent<Image>();
            mapImage.sprite = ForestUI.Art("Panel");
            mapImage.type = mapImage.sprite != null && mapImage.sprite.border.sqrMagnitude > 0 ? Image.Type.Sliced : Image.Type.Simple;
            mapImage.color = new Color(0.018f, 0.045f, 0.05f, 0.98f);
            mapImage.raycastTarget = false;

            _aspectFitter = map.GetComponent<AspectRatioFitter>();
            _aspectFitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            _aspectFitter.aspectRatio = 1f;

            var topologyObject = new GameObject("StageTopology", typeof(RectTransform), typeof(CanvasRenderer), typeof(StageMinimapTopologyGraphic));
            topologyObject.transform.SetParent(map.transform, false);
            Stretch(topologyObject.transform);
            _topology = topologyObject.GetComponent<StageMinimapTopologyGraphic>();

            var markerObject = new GameObject("PlayerAndThreatMarkers", typeof(RectTransform), typeof(CanvasRenderer), typeof(StageMinimapMarkerGraphic));
            markerObject.transform.SetParent(map.transform, false);
            Stretch(markerObject.transform);
            _markers = markerObject.GetComponent<StageMinimapMarkerGraphic>();

            _legendText = ForestUI.Label(transform, "MinimapLegend", "BẠN   TRÙM   QUÁI", "YOU   BOSS   MOBS", 16f,
                0.015f, 0.015f, 0.985f, 0.095f, TextAlignmentOptions.Center, ForestUI.Ink);
            _legendText.richText = true;
            DisableLanguageBinding(_legendText);
            _expandButton=ForestUI.NewButton(transform,"MinimapExpand","M · MỞ RỘNG","M · EXPAND",ToggleExpanded,.10f,-.18f,.90f,-.03f);
        }

        public void ToggleExpanded()
        {
            _expanded=!_expanded;
            if(_expanded)ForestUI.Place(transform,.24f,.19f,.76f,.84f);
            else ForestUI.Place(transform,.825f,.58f,.975f,.82f);
            if(_expandButton!=null)
            {
                var label=_expandButton.GetComponentInChildren<TMP_Text>();var binding=label.GetComponent<ForestText>();
                binding.Vietnamese=_expanded?"M · THU NHỎ":"M · MỞ RỘNG";binding.English=_expanded?"M · COLLAPSE":"M · EXPAND";
                label.text=ForestUI.Tr(binding.Vietnamese,binding.English);
            }
        }

        private void Update()
        {
            // Localized copy follows the same frame as the other HUD labels;
            // expensive topology/actor updates keep their existing 10 Hz cadence.
            RefreshLegendLanguage();
            if(UnityEngine.InputSystem.Keyboard.current?.mKey.wasPressedThisFrame==true)ToggleExpanded();
        }

        public void Refresh(TrialController round)
        {
            if (round == null || round.GlobalConfig == null || round.GlobalConfig.GlobalPlayer == null)
            {
                if (gameObject.activeSelf) gameObject.SetActive(false);
                return;
            }

            if (!gameObject.activeSelf) gameObject.SetActive(true);

            var player = round.GlobalConfig.GlobalPlayer;
            RefreshLegendLanguage();
            var level = round.RunSelection != null ? round.RunSelection.SelectLevelSO : null;
            var stageKey = level != null ? level.name : "";
            if (!_topologyBuilt || _stageKey != stageKey)
                BuildTopology(level, stageKey);
            if (!_topologyBuilt) return;

            Vector2 playerWorld = player.transform.position;
            Vector2 playerPoint = ToMapPoint(playerWorld, playerWorld);
            Vector2 heading = player.MoveDirection;
            _enemyMarkers.Clear();
            foreach (var enemy in FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None))
            {
                if (enemy == null || !enemy.gameObject.activeInHierarchy || enemy.StatRuntime == null) continue;
                if (enemy.StatRuntime.GetValue("HP") <= 0) continue;

                bool isBoss = enemy.GetComponent<BossBrain>() != null;
                bool isBossMinion = !isBoss && enemy.GetComponent<BossMinion>() != null;
                Vector2 marker = ToMapPoint(enemy.transform.position, playerWorld);
                if (marker.x < 0f || marker.x > 1f || marker.y < 0f || marker.y > 1f) continue;
                _enemyMarkers.Add(new StageMinimapMarker(marker, isBoss, isBossMinion));
            }

            _markers.SetMarkers(playerPoint, heading, _enemyMarkers);
            if (_positionText != null)
                _positionText.text = $"X {playerWorld.x:+0;-0;0}   Y {playerWorld.y:+0;-0;0}";
        }

        private void BuildTopology(LevelConfigSO level, string stageKey)
        {
            if (_topology == null || _markers == null) return;

            var mapConfig = level != null ? level.MapConfig : null;
            _mapWidth = Mathf.Max(1, mapConfig != null ? mapConfig.Width : 50);
            _mapHeight = Mathf.Max(1, mapConfig != null ? mapConfig.Height : 50);
            _stageKey = stageKey;
            _followsPlayer = level != null && level.GameMode != null && level.GameMode.ModeId == GameModeId.Endless;

            var currentLayout = StageLayout.Current;
            bool useStageLayout = currentLayout != null && currentLayout.StageKey == stageKey;
            var walkable = new bool[_mapWidth * _mapHeight];
            float originX = -_mapWidth * 0.5f;
            float originY = -_mapHeight * 0.5f;
            for (int y = 0; y < _mapHeight; y++)
            {
                for (int x = 0; x < _mapWidth; x++)
                {
                    var world = new Vector2(originX + x, originY + y);
                    walkable[y * _mapWidth + x] = !useStageLayout || StageLayout.IsOpen(world, 0f);
                }
            }

            _aspectFitter.aspectRatio = _mapWidth / (float)_mapHeight;
            _topology.SetTopology(walkable, _mapWidth, _mapHeight);
            _markers.SetGridSize(_mapWidth, _mapHeight);
            _topologyBuilt = true;
        }

        private void RefreshLegendLanguage()
        {
            if (_legendText == null) return;
            string language = LanguageManager.GetCurrentCode();
            if (language == _lastLanguage) return;
            _lastLanguage = language;
            _legendText.text = language == "vi"
                ? "<color=#FFD16B>BẠN</color>   <color=#F54658>TRÙM</color>   <color=#D5DDD4>QUÁI</color>"
                : "<color=#FFD16B>YOU</color>   <color=#F54658>BOSS</color>   <color=#D5DDD4>MOBS</color>";
        }

        private Vector2 ToMapPoint(Vector2 world, Vector2 playerWorld)
        {
            if (_followsPlayer)
                return new Vector2(0.5f + (world.x - playerWorld.x) / _mapWidth,
                    0.5f + (world.y - playerWorld.y) / _mapHeight);

            float originX = -_mapWidth * 0.5f;
            float originY = -_mapHeight * 0.5f;
            return new Vector2((world.x - originX + 0.5f) / _mapWidth,
                (world.y - originY + 0.5f) / _mapHeight);
        }

        private static void Stretch(Transform child)
        {
            var rect = child as RectTransform;
            if (rect == null) return;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.localScale = Vector3.one;
        }

        private static void DisableLanguageBinding(TMP_Text label)
        {
            if (label == null) return;
            var binding = label.GetComponent<ForestText>();
            if (binding != null) binding.enabled = false;
        }
    }

    /// <summary>
    /// Toggles the pause screen's right pane between skill details and live combat
    /// stats, so both panels never occupy the pane at once.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PauseStatsToggle : MonoBehaviour
    {
        private GameObject _skillDetail;
        private GameObject _statsPanel;
        private Button _toggleButton;
        private TMP_Text _hpText;
        private TMP_Text _bodyText;
        private bool _showingStats;
        private float _nextRefresh;
        private TrialController _round;

        private void Awake()
        {
            BuildView();
            SetStatsVisible(false);
        }

        private void OnEnable()
        {
            _showingStats = false;
            SetStatsVisible(false);
            _nextRefresh = 0f;
        }

        private void OnDisable()
        {
            SetStatsVisible(false);
        }

        private void Update()
        {
            if (_round == null) _round = FindFirstObjectByType<TrialController>();
            if (_skillDetail == null)
            {
                var detail = transform.Find("Skill detail scroll");
                if (detail != null) _skillDetail = detail.gameObject;
            }

            if (_round == null || !_round.IsPaused)
            {
                if (_showingStats) SetStatsVisible(false);
                return;
            }

            if (Time.unscaledTime >= _nextRefresh)
            {
                _nextRefresh = Time.unscaledTime + 0.2f;
                RefreshStats();
            }
        }

        private void BuildView()
        {
            _skillDetail = transform.Find("Skill detail scroll")?.gameObject;
            _toggleButton = ForestUI.NewButton(transform, "PauseStatsToggleButton", "CHỈ SỐ", "STATS",
                ToggleStats, 0.76f, 0.075f, 0.94f, 0.13f);
            _statsPanel = new GameObject("PauseStatsReadout", typeof(RectTransform), typeof(Image));
            _statsPanel.transform.SetParent(transform, false);
            ForestUI.Place(_statsPanel.transform, 0.58f, 0.17f, 0.94f, 0.84f);
            var background = _statsPanel.GetComponent<Image>();
            background.sprite = ForestUI.Art("Panel");
            background.type = background.sprite != null && background.sprite.border.sqrMagnitude > 0 ? Image.Type.Sliced : Image.Type.Simple;
            background.color = ForestUI.Surface;
            background.raycastTarget = false;

            var title = ForestUI.Label(_statsPanel.transform, "PauseStatsTitle", "CHỈ SỐ TRONG TRẬN", "RUN STATS", 29f,
                0.04f, 0.89f, 0.96f, 0.99f, TextAlignmentOptions.Center, ForestUI.Gold, true);
            var hp = ForestUI.Label(_statsPanel.transform, "PauseStatsHealth", "", "", 37f,
                0.06f, 0.78f, 0.94f, 0.90f, TextAlignmentOptions.Center, ForestUI.Ink, true);
            _hpText = hp;
            DisableLanguageBinding(hp);

            var body = ForestUI.Label(_statsPanel.transform, "PauseStatsBody", "", "", 23f,
                0.07f, 0.07f, 0.93f, 0.77f, TextAlignmentOptions.TopLeft, ForestUI.Ink);
            _bodyText = body;
            DisableLanguageBinding(body);
            body.enableAutoSizing = true;
            body.fontSizeMin = 18f;
            body.fontSizeMax = 23f;
            body.enableWordWrapping = true;
            body.overflowMode = TextOverflowModes.Overflow;
            body.richText = true;

            title.raycastTarget = false;
            hp.raycastTarget = false;
            body.raycastTarget = false;
        }

        private void ToggleStats()
        {
            if (_round == null) _round = FindFirstObjectByType<TrialController>();
            if (_round == null || !_round.IsPaused) return;
            ShadowgroveAudio.Play(SoundCue.UiSelect);
            SetStatsVisible(!_showingStats);
        }

        private void SetStatsVisible(bool visible)
        {
            _showingStats = visible;
            if (_skillDetail == null)
            {
                var detail = transform.Find("Skill detail scroll");
                if (detail != null) _skillDetail = detail.gameObject;
            }
            if (_skillDetail != null) _skillDetail.SetActive(!visible);
            if (_statsPanel != null) _statsPanel.SetActive(visible);
            if (_toggleButton != null)
            {
                var label = _toggleButton.GetComponentInChildren<TMP_Text>(true);
                if (label != null)
                {
                    bool vi = LanguageManager.GetCurrentCode() == "vi";
                    string vietnamese = visible ? "KỸ NĂNG" : "CHỈ SỐ";
                    string english = visible ? "SKILLS" : "STATS";
                    var binding = label.GetComponent<ForestText>();
                    if (binding != null)
                    {
                        binding.Vietnamese = vietnamese;
                        binding.English = english;
                    }
                    label.text = vi ? vietnamese : english;
                }
            }
            if (visible && _statsPanel != null) _statsPanel.transform.SetAsLastSibling();
        }

        private void RefreshStats()
        {
            if (_round == null || _round.PlayerStat == null || _round.GlobalConfig == null) return;
            var stats = _round.PlayerStat;
            var player = _round.GlobalConfig.GlobalPlayer;
            if (player == null) return;

            bool vi = LanguageManager.GetCurrentCode() == "vi";
            int hp = stats.GetValue("HP");
            int maxHp = stats.GetMaxValue("HP");
            int might = SafeValue(stats, "Might", 100);
            int armor = SafeValue(stats, "Armor", 100);
            int cooldownPercent = SafeValue(stats, "Cooldown", 100);
            int moveStat = SafeValue(stats, "MoveSpeed", 0);
            int recovery = SafeValue(stats, "Recovery", 0);
            int amountBonus = SafeValue(stats, "Amount", 0);
            int area = SafeValue(stats, "Area", 100);
            int skillSpeed = SafeValue(stats, "SkillSpeed", 100);
            int duration = SafeValue(stats, "Duration", 100);
            int magnet = SafeValue(stats, "Magnet", 100);
            int growth = SafeValue(stats, "Growth", 100);
            int greed = SafeValue(stats, "Greed", 100);
            int curse = SafeValue(stats, "Curse", 100);

            if (_hpText != null) _hpText.text = $"HP   {hp} / {maxHp}";

            var manager = FindFirstObjectByType<SkillManager>();
            var profile = player.GetComponent<StarterWeaponProfile>();
            SkillDataSO weapon = null;
            if (manager != null)
            {
                var owned = manager.OwnedSkills.Where(skill => skill != null && skill.SkillType == SkillType.AttackSkill).ToArray();
                if (profile != null && profile.Kind != StarterWeaponKind.Legacy)
                    weapon = owned.FirstOrDefault(skill => skill.StarterWeapon == profile.Kind);
                if (weapon == null)
                    weapon = owned.FirstOrDefault(skill => skill.Key == "ToNearestSkill") ?? owned.FirstOrDefault();
            }

            string weaponName = weapon != null
                ? SkillInspection.Name(weapon, vi)
                : vi ? "Chưa có vũ khí" : "No weapon yet";
            string weaponLevel = weapon != null ? $"{(vi ? "Cấp" : "Lv.")} {weapon.Level}" : "";
            int hitDamage = 0;
            int targetsPerCast = 0;
            float attackCooldown = 0f;
            float attacksPerSecond = 0f;
            float maxDamagePerSecond = 0f;
            if (weapon != null)
            {
                hitDamage = (int)(might * weapon.Damage * 0.01f) + 1;
                int projectilesOrTargets = Mathf.Max(1, amountBonus + weapon.Amount);
                targetsPerCast = profile != null && !profile.UsesLegacyStarter &&
                    profile.Kind == StarterWeaponKind.ThornSlash && weapon.StarterWeapon == profile.Kind
                    ? 2 + projectilesOrTargets
                    : projectilesOrTargets;
                attackCooldown = weapon.CurrentCD != null && weapon.CurrentCD.Value > 0.01f
                    ? weapon.CurrentCD.Value
                    : weapon.CD * cooldownPercent * 0.01f;
                if (attackCooldown > 0.01f)
                {
                    attacksPerSecond = 1f / attackCooldown;
                    maxDamagePerSecond = hitDamage * targetsPerCast * attacksPerSecond;
                }
            }

            float moveSpeed = moveStat * _round.GlobalConfig.MoveSpeedBalanceFactor * 0.5f;
            int armorReduction = 100 - Mathf.Max(0, armor);
            string cooldownBonus = cooldownPercent <= 100
                ? $"{100 - cooldownPercent}% {(vi ? "nhanh hơn" : "faster")}" 
                : $"{cooldownPercent - 100}% {(vi ? "chậm hơn" : "slower")}";
            string mightBonus = (might - 100).ToString("+0;-0;0");
            string armorLine = vi
                ? $"{armor}% sát thương nhận · {(armorReduction >= 0 ? $"giảm {armorReduction}%" : $"tăng {-armorReduction}%")}" 
                : $"{armor}% damage taken · {(armorReduction >= 0 ? $"{armorReduction}% less" : $"{-armorReduction}% more")}";

            string weaponSection = weapon == null
                ? (vi ? "Chọn vũ khí ở lượt nâng cấp kế tiếp." : "Choose a weapon at your next level-up.")
                : $"<color=#9BD9C6>{T(vi, "VŨ KHÍ CHÍNH", "SIGNATURE WEAPON")}</color>  {weaponName} {weaponLevel}\n" +
                  $"{hitDamage} {(vi ? "sát thương/đòn" : "damage/hit")} · {targetsPerCast} {(vi ? "mục tiêu/lượt" : "targets/cast")}\n" +
                  $"{attackCooldown:0.00}s {(vi ? "hồi chiêu" : "cooldown")} · {attacksPerSecond:0.00} {(vi ? "lần đánh/s" : "casts/s")}\n" +
                  $"{T(vi, "Tối đa", "Up to")} {maxDamagePerSecond:0.0} {(vi ? "sát thương/s" : "damage/s")}";

            if (_bodyText == null) return;
            _bodyText.text =
                $"{weaponSection}\n\n" +
                $"<color=#9BD9C6>{T(vi, "CHIẾN ĐẤU", "COMBAT")}</color>\n" +
                $"{T(vi, "Sức mạnh", "Might")}: {might}% ({mightBonus}%) · {T(vi, "Giáp", "Armor")}: {armorLine}\n" +
                $"{T(vi, "Hồi phục", "Recovery")}: {recovery:+0;-0;0} HP/s · {T(vi, "Hồi chiêu", "Cooldown")}: {cooldownPercent}% ({cooldownBonus})\n\n" +
                $"<color=#9BD9C6>{T(vi, "DI CHUYỂN", "MOVEMENT")}</color>\n" +
                $"{T(vi, "Tốc độ", "Move speed")}: {moveSpeed:0.00} u/s ({moveStat})\n\n" +
                $"<color=#9BD9C6>{T(vi, "THƯỞNG HIỆN TẠI", "CURRENT BONUSES")}</color>\n" +
                $"{T(vi, "Số lượng", "Amount")}: {amountBonus:+0;-0;0} · {T(vi, "Diện tích", "Area")}: {PercentBonus(area)} · {T(vi, "Tốc độ kỹ năng", "Skill speed")}: {PercentBonus(skillSpeed)}\n" +
                $"{T(vi, "Thời lượng", "Duration")}: {PercentBonus(duration)} · {T(vi, "Nam châm", "Magnet")}: {PercentBonus(magnet)}\n" +
                $"{T(vi, "Tăng trưởng", "Growth")}: {PercentBonus(growth)} · {T(vi, "Vàng", "Greed")}: {PercentBonus(greed)} · {T(vi, "Nguyền rủa", "Curse")}: {PercentBonus(curse)}";
        }

        private static int SafeValue(RGame.CommonStat.CommonStatRuntimeSO stats, string key, int fallback)
        {
            try { return stats.GetValue(key); }
            catch { return fallback; }
        }

        private static string T(bool vietnamese, string vi, string en) => vietnamese ? vi : en;

        private static string PercentBonus(int value) => $"{value}% ({(value - 100).ToString("+0;-0;0")}%)";

        private static void DisableLanguageBinding(TMP_Text label)
        {
            if (label == null) return;
            var binding = label.GetComponent<ForestText>();
            if (binding != null) binding.enabled = false;
        }
    }
}
