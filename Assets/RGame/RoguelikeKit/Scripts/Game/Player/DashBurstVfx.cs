using UnityEngine;

namespace RGame.RoguelikeKit
{
    public sealed class DashBurstVfx : MonoBehaviour
    {
        private SpriteRenderer _renderer;
        private Color _baseColor;
        private float _duration;
        private float _remaining;
        private float _baseSize;

        public static void Spawn(Sprite sprite, Vector3 position, Color color, float size, int sortingOrder, float duration)
        {
            if (sprite == null) return;

            var effect = new GameObject("Survivor_Dash_Burst", typeof(SpriteRenderer), typeof(DashBurstVfx));
            effect.transform.position = position;
            effect.GetComponent<DashBurstVfx>().Initialize(sprite, color, size, sortingOrder, duration);
        }

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
        }

        private void Initialize(Sprite sprite, Color color, float size, int sortingOrder, float duration)
        {
            if (_renderer == null) _renderer = GetComponent<SpriteRenderer>();
            _renderer.sprite = sprite;
            _renderer.color = color;
            _renderer.sortingOrder = sortingOrder;
            _baseColor = color;
            _baseSize = Mathf.Max(0.05f, size);
            _duration = Mathf.Max(0.05f, duration);
            _remaining = _duration;
            transform.localScale = Vector3.one * _baseSize;
        }

        private void Update()
        {
            _remaining -= Time.deltaTime;
            if (_remaining <= 0f)
            {
                Destroy(gameObject);
                return;
            }

            float progress = 1f - _remaining / _duration;
            Color color = _baseColor;
            color.a = _baseColor.a * (1f - progress);
            _renderer.color = color;
            transform.localScale = Vector3.one * (_baseSize * Mathf.Lerp(0.72f, 1.12f, progress));
        }
    }
}
