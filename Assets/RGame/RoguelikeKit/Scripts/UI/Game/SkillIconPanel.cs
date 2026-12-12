using System.Collections.Generic;
using System.Linq;
using RGame.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace RGame.RoguelikeKit
{
    public class SkillIconPanel : MonoBehaviour
    {
        [SerializeField] private AddSkillChannel _addIconEventChannel;
        [SerializeField] private GameObject[] _skillIcons;

        private readonly List<string> _acquisitionOrder = new();
        private readonly Dictionary<string, SkillDataSO> _skillsByKey = new();

        /// <summary>
        /// The keys in the order their icons were first acquired. This can be stored
        /// with a run checkpoint to keep the HUD's visual order stable on resume.
        /// </summary>
        public string[] CaptureOrder() => _acquisitionOrder.ToArray();

        /// <summary>
        /// Applies a saved icon order after the skill restore events have been raised.
        /// Missing or duplicate keys are ignored; keys not in an older checkpoint are
        /// appended in their current event order so legacy saves remain compact.
        /// </summary>
        public void RestoreOrder(string[] savedOrder)
        {
            if (savedOrder == null || savedOrder.Length == 0)
            {
                RenderAllIcons();
                return;
            }

            var restored = new List<string>(_acquisitionOrder.Count);
            var seen = new HashSet<string>();
            foreach (string key in savedOrder)
            {
                if (string.IsNullOrEmpty(key) || !seen.Add(key) || !_skillsByKey.ContainsKey(key))
                    continue;
                restored.Add(key);
            }

            foreach (string key in _acquisitionOrder)
            {
                if (seen.Add(key)) restored.Add(key);
            }

            _acquisitionOrder.Clear();
            _acquisitionOrder.AddRange(restored);
            RenderAllIcons();
        }

        internal void ResetForRunRestore()
        {
            _acquisitionOrder.Clear();
            _skillsByKey.Clear();
            ClearIcons();
        }

        private void Awake()
        {
            var mainPanel = GetComponentInParent<MainPanel>();
            if (mainPanel != null && mainPanel.GetComponent<DATN.UI.GameplayHudAddons>() == null)
                mainPanel.gameObject.AddComponent<DATN.UI.GameplayHudAddons>();
        }

        private void OnEnable()
        {
            if (_addIconEventChannel != null)
                _addIconEventChannel.RegisterListener(AddIcon);
        }

        private void OnDisable()
        {
            if (_addIconEventChannel != null)
                _addIconEventChannel.UnregisterListener(AddIcon);
        }

        private void AddIcon(SkillDataSO skillData)
        {
            if (skillData == null || string.IsNullOrEmpty(skillData.Key)) return;
            if (skillData.SkillType != SkillType.AttackSkill && skillData.SkillType != SkillType.AttributeSkill)
                return;

            if (_skillsByKey.ContainsKey(skillData.Key))
            {
                // Upgrade events can repeat an existing skill. Refresh its icon data
                // without giving it a new position in the acquisition sequence.
                _skillsByKey[skillData.Key] = skillData;
            }
            else
            {
                _skillsByKey.Add(skillData.Key, skillData);
                _acquisitionOrder.Add(skillData.Key);
            }

            RenderAllIcons();
        }

        private void RenderAllIcons()
        {
            ClearIcons();
            int visibleCount = Mathf.Min(_acquisitionOrder.Count, _skillIcons != null ? _skillIcons.Length : 0);
            for (int index = 0; index < visibleCount; index++)
            {
                string key = _acquisitionOrder[index];
                if (_skillsByKey.TryGetValue(key, out var skillData))
                    SetSkillIcon(index, skillData);
            }

            if (_acquisitionOrder.Count > visibleCount && _skillIcons != null && _skillIcons.Length > 0)
                Debug.LogWarning("SkillIconPanel: Not enough skill icon slots for all acquired skills.");
        }

        private void ClearIcons()
        {
            if (_skillIcons == null) return;
            foreach (var slot in _skillIcons)
            {
                if (slot == null) continue;
                var image = GetIconImage(slot);
                if (image != null)
                {
                    image.sprite = null;
                    image.color = Color.clear;
                }
            }
        }

        private void SetSkillIcon(int index, SkillDataSO skillData)
        {
            if (_skillIcons == null || index < 0 || index >= _skillIcons.Length || _skillIcons[index] == null)
                return;

            Image image = GetIconImage(_skillIcons[index]);
            if (image == null)
            {
                Debug.LogError($"SkillIconPanel: Missing Image component on skill icon at index {index}");
                return;
            }

            image.sprite = skillData.SkillIcon;
            image.color = skillData.SkillIcon != null ? Color.white : Color.clear;
        }

        private static Image GetIconImage(GameObject slot)
        {
            var forestIcon = slot.transform.Find("Forest_SkillIcon");
            return forestIcon != null ? forestIcon.GetComponent<Image>() : slot.GetComponent<Image>();
        }
    }
}
