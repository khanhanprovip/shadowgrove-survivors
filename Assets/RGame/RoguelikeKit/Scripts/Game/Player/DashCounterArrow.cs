using System;
using UnityEngine;

namespace RGame.RoguelikeKit
{
    [Serializable]
    public sealed class DashCounterArrowState
    {
        public float positionX;
        public float positionY;
        public float directionX;
        public float directionY;
        public float speed;
        public float range;
        public float travelled;
        public float lifetimeRemaining;
        public int damage;
        public int sortingOrder;
        public bool alreadyHit;
    }

    public sealed class DashCounterArrow : MonoBehaviour
    {
        private const float MaximumLifetime = 2f;

        private Rigidbody2D _body;
        private Vector2 _direction;
        private float _speed;
        private float _range;
        private float _travelled;
        private float _lifetimeRemaining;
        private int _damage;
        private int _sortingOrder;
        private bool _spent;

        public bool CanCapture => !_spent && isActiveAndEnabled;

        public static DashCounterArrow Fire(StarterWeaponProfile profile, Vector2 direction, int damage, float speed, float range)
        {
            if (profile == null || profile.Effect == null || direction.sqrMagnitude <= 0.0001f) return null;

            direction.Normalize();
            SpriteRenderer heroRenderer = profile.GetComponent<SpriteRenderer>();
            Vector3 origin = profile.transform.position + (Vector3)(direction * 0.38f) + Vector3.up * 0.2f;
            int sortingOrder = heroRenderer != null ? heroRenderer.sortingOrder + 2 : 2;
            return Create(profile, origin, direction, damage, speed, range, 0f, MaximumLifetime, sortingOrder);
        }

        public DashCounterArrowState CaptureCheckpointState()
        {
            if (!CanCapture) return null;
            Vector2 position = transform.position;
            return new DashCounterArrowState
            {
                positionX = position.x,
                positionY = position.y,
                directionX = _direction.x,
                directionY = _direction.y,
                speed = _speed,
                range = _range,
                travelled = _travelled,
                lifetimeRemaining = _lifetimeRemaining,
                damage = _damage,
                sortingOrder = _sortingOrder,
                alreadyHit = _spent
            };
        }

        public static DashCounterArrow CreateForRestore(StarterWeaponProfile profile, DashCounterArrowState state)
        {
            if (profile == null || profile.Kind != StarterWeaponKind.Arrow || profile.Effect == null ||
                state == null || state.alreadyHit || state.lifetimeRemaining <= 0f ||
                state.directionX * state.directionX + state.directionY * state.directionY <= 0.0001f)
                return null;

            return Create(profile, new Vector2(state.positionX, state.positionY),
                new Vector2(state.directionX, state.directionY), state.damage, state.speed, state.range,
                state.travelled, state.lifetimeRemaining, state.sortingOrder);
        }

        private static DashCounterArrow Create(StarterWeaponProfile profile, Vector2 position, Vector2 direction,
            int damage, float speed, float range, float travelled, float lifetimeRemaining, int sortingOrder)
        {
            var arrowObject = new GameObject("Kael_CounterArrow", typeof(SpriteRenderer), typeof(Rigidbody2D),
                typeof(BoxCollider2D), typeof(DashCounterArrow));
            arrowObject.transform.SetPositionAndRotation(new Vector3(position.x, position.y, profile.transform.position.z),
                Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg));
            arrowObject.transform.localScale = Vector3.one * 0.54f;

            var renderer = arrowObject.GetComponent<SpriteRenderer>();
            renderer.sprite = profile.Effect;
            renderer.color = new Color(1f, 0.88f, 0.58f, 1f);
            SpriteRenderer heroRenderer = profile.GetComponent<SpriteRenderer>();
            if (heroRenderer != null) renderer.sortingLayerID = heroRenderer.sortingLayerID;
            renderer.sortingOrder = sortingOrder;

            var body = arrowObject.GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = 0f;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            var collider = arrowObject.GetComponent<BoxCollider2D>();
            collider.isTrigger = true;
            collider.size = new Vector2(0.62f, 0.18f);

            var arrow = arrowObject.GetComponent<DashCounterArrow>();
            arrow.Initialize(body, direction, damage, speed, range, travelled, lifetimeRemaining, sortingOrder);
            return arrow;
        }

        private void Initialize(Rigidbody2D body, Vector2 direction, int damage, float speed, float range,
            float travelled, float lifetimeRemaining, int sortingOrder)
        {
            _body = body;
            _direction = direction.normalized;
            _damage = Mathf.Max(1, damage);
            _speed = Mathf.Max(1f, speed);
            _range = Mathf.Max(0.5f, range);
            _travelled = Mathf.Clamp(travelled, 0f, _range);
            _lifetimeRemaining = Mathf.Clamp(lifetimeRemaining, 0f, MaximumLifetime);
            _sortingOrder = sortingOrder;
            _body.linearVelocity = _direction * _speed;
        }

        private void FixedUpdate()
        {
            if (_spent || _body == null) return;
            float deltaTime = Time.fixedDeltaTime;
            _lifetimeRemaining = Mathf.Max(0f, _lifetimeRemaining - deltaTime);
            if (_lifetimeRemaining <= 0f || _travelled >= _range)
            {
                _body.linearVelocity = Vector2.zero;
                Destroy(gameObject);
                return;
            }

            float step = Mathf.Min(_speed * deltaTime, _range - _travelled);
            _body.linearVelocity = _direction * _speed;
            _travelled += step;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_spent || other == null) return;
            if (!other.CompareTag("EnemyHit") && other.GetComponentInParent<BaseEnemy>() == null) return;

            var hit = other.GetComponent<EnemyHit>() ?? other.GetComponentInParent<EnemyHit>();
            if (hit == null) return;

            _spent = true;
            _body.linearVelocity = Vector2.zero;
            hit.Hit(_damage);
            Destroy(gameObject);
        }
    }
}
