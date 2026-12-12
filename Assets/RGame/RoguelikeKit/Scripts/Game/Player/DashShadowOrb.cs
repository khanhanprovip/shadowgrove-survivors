using System;
using UnityEngine;

namespace RGame.RoguelikeKit
{
    [Serializable]
    public sealed class DashShadowOrbState
    {
        public float positionX;
        public float positionY;
        public float positionZ;
        public float detonationRemaining;
        public float damageRadius;
        public float visualLifetimeRemaining;
        public int damage;
        public int sortingOrder;
        public bool alreadyDetonated;
    }

    public sealed class DashShadowOrb : MonoBehaviour
    {
        private SpriteRenderer _renderer;
        private Sprite _sprite;
        private float _detonationRemaining;
        private float _damageRadius;
        private float _visualLifetime;
        private float _age;
        private int _damage;
        private int _sortingOrder;
        private bool _detonated;

        public bool CanCapture => !_detonated && isActiveAndEnabled;

        public static DashShadowOrb Spawn(StarterWeaponProfile profile, int damage, float radius, float delay)
        {
            if (profile == null || profile.Kind != StarterWeaponKind.DarkOrb || profile.Effect == null) return null;
            SpriteRenderer heroRenderer = profile.GetComponent<SpriteRenderer>();
            Vector3 position = profile.transform.position + Vector3.up * 0.2f;
            int sortingOrder = heroRenderer != null ? heroRenderer.sortingOrder - 2 : -2;
            return Create(profile, position, damage, radius, delay, Mathf.Max(0.12f, delay + 0.18f), sortingOrder);
        }

        public DashShadowOrbState CaptureCheckpointState()
        {
            if (!CanCapture) return null;
            return new DashShadowOrbState
            {
                positionX = transform.position.x,
                positionY = transform.position.y,
                positionZ = transform.position.z,
                detonationRemaining = _detonationRemaining,
                damageRadius = _damageRadius,
                visualLifetimeRemaining = Mathf.Max(0f, _visualLifetime - _age),
                damage = _damage,
                sortingOrder = _sortingOrder,
                alreadyDetonated = _detonated
            };
        }

        public static DashShadowOrb CreateForRestore(StarterWeaponProfile profile, DashShadowOrbState state)
        {
            if (profile == null || profile.Kind != StarterWeaponKind.DarkOrb || profile.Effect == null ||
                state == null || state.alreadyDetonated || state.visualLifetimeRemaining <= 0f)
                return null;

            return Create(profile, new Vector3(state.positionX, state.positionY, state.positionZ), state.damage,
                state.damageRadius, state.detonationRemaining, state.visualLifetimeRemaining, state.sortingOrder);
        }

        private static DashShadowOrb Create(StarterWeaponProfile profile, Vector3 position, int damage,
            float radius, float delay, float lifetime, int sortingOrder)
        {
            var orbObject = new GameObject("Lyra_Shadow_Dash_Orb", typeof(SpriteRenderer), typeof(DashShadowOrb));
            orbObject.transform.position = position;
            var renderer = orbObject.GetComponent<SpriteRenderer>();
            renderer.sprite = profile.Effect;
            renderer.color = new Color(0.72f, 0.56f, 1f, 0.88f);
            SpriteRenderer heroRenderer = profile.GetComponent<SpriteRenderer>();
            if (heroRenderer != null) renderer.sortingLayerID = heroRenderer.sortingLayerID;
            renderer.sortingOrder = sortingOrder;

            var orb = orbObject.GetComponent<DashShadowOrb>();
            orb.Initialize(renderer, profile.Effect, damage, radius, delay, lifetime, sortingOrder);
            return orb;
        }

        private void Initialize(SpriteRenderer renderer, Sprite sprite, int damage,
            float radius, float delay, float lifetime, int sortingOrder)
        {
            _renderer = renderer;
            _sprite = sprite;
            _damage = Mathf.Max(1, damage);
            _damageRadius = Mathf.Clamp(radius, 0.5f, 4f);
            _detonationRemaining = Mathf.Max(0f, delay);
            _visualLifetime = Mathf.Clamp(lifetime, 0.05f, 3f);
            _sortingOrder = sortingOrder;
            transform.localScale = Vector3.one * 0.42f;
        }

        private void Update()
        {
            if (_detonated) return;
            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f) return;

            _age += deltaTime;
            _detonationRemaining = Mathf.Max(0f, _detonationRemaining - deltaTime);
            float pulse = 0.5f + 0.5f * Mathf.Sin(_age * 24f);
            transform.localScale = Vector3.one * Mathf.Lerp(0.34f, 0.5f, pulse);
            Color color = new Color(0.72f, 0.56f, 1f, 0.88f);
            color.a *= Mathf.Clamp01((_visualLifetime - _age) / 0.12f);
            _renderer.color = color;

            if (_detonationRemaining <= 0f) Detonate();
        }

        private void Detonate()
        {
            if (_detonated) return;
            _detonated = true;

            Vector2 center = transform.position;
            BaseEnemy[] enemies = FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None);
            foreach (BaseEnemy enemy in enemies)
            {
                if (enemy == null || enemy.MyHit == null || enemy.StatRuntime == null ||
                    enemy.StatRuntime.GetValue("HP") <= 0) continue;
                if (((Vector2)enemy.transform.position - center).sqrMagnitude > _damageRadius * _damageRadius) continue;
                enemy.MyHit.Hit(_damage);
            }

            DashBurstVfx.Spawn(_sprite, transform.position, new Color(0.78f, 0.62f, 1f, 0.92f),
                _damageRadius * 1.15f, _sortingOrder + 3, 0.22f);
            Destroy(gameObject);
        }
    }
}
