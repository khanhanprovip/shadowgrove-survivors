#region

using UnityEngine;

#endregion

namespace RGame.RoguelikeKit
{
    public class BouncingSkill : SkillBase
    {
        private Vector3 _moveDir;
        private float _velocity;
        private int _damage;
        private float _duration;
        
        private float _timer;

        internal static Bounds GetLogicalBounceBounds(Camera camera)
        {
            if (camera == null) return default;

            float logicalSize = CameraFollow.LogicalSize(camera);
            float halfHeight = logicalSize * 0.9f;
            float halfWidth = halfHeight * camera.aspect;
            var center = camera.transform.position;
            center.z = 0f;
            return new Bounds(center, new Vector3(halfWidth * 2f, halfHeight * 2f, 0f));
        }
        
        private void FixedUpdate()
        {
            _timer += Time.fixedDeltaTime;

            if (_timer >= _duration)
            {
                _timer = 0;
                OnDeath?.Invoke(this);
                return;
            }

            // A scene transition may unload the arena camera before this pooled
            // projectile is returned. Do not keep moving in the discarded arena.
            var camera = Camera.main;
            if (camera == null)
            {
                OnDeath?.Invoke(this);
                return;
            }
            
            transform.position += _moveDir * (_velocity * Time.fixedDeltaTime);

            Bounds bounceBounds = GetLogicalBounceBounds(camera);
            Vector3 position = transform.position;
            if (position.x < bounceBounds.min.x || position.x > bounceBounds.max.x)
            {
                _moveDir.x = -_moveDir.x;
            }

            if (position.y < bounceBounds.min.y || position.y > bounceBounds.max.y)
            {
                _moveDir.y = -_moveDir.y;
            }
            transform.position = position;
        }

        public void Init(float velocity, int damage, float duration)
        {
            _timer = 0;
            _velocity = velocity;
            _damage = damage;
            _duration = duration;
            
            _moveDir = new Vector2(Random.Range(-1,1f), Random.Range(-1,1f)).normalized;
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("EnemyHit"))
            {
                Attack(other.transform.parent.GetComponent<BaseEnemy>());
                other.GetComponent<EnemyHit>().Hit(_damage);
            }
        }
    }
}
