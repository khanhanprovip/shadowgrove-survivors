using System;
using RGame.CommonStat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RGame.RoguelikeKit
{
    [Serializable]
    public sealed class SurvivorDashState
    {
        public float energy = 100f;
        public float rechargeDelayRemaining;
        public float dashRemaining;
        public float dashDuration;
        public float dashSpeed;
        public float immunityRemaining;
        public float dashDirectionX;
        public float dashDirectionY;
        public float facingDirectionX = 1f;
        public float facingDirectionY;
        public int profileKind;
    }

    [DisallowMultipleComponent]
    public sealed class SurvivorDash : MonoBehaviour
    {
        public const float MaxEnergy = 100f;
        public const int MaximumCharges = 3;
        public const float EnergyCost = MaxEnergy / MaximumCharges;
        public const float RechargePerSecond = 15f;
        public const float RechargeDelaySeconds = 1f;
        public const float DamageImmunitySeconds = 0.2f;
        public const float DashDurationSeconds = 0.22f;
        public const float DashSpeed = 14f;

        private const float CollisionSkin = 0.025f;

        private PlayerMovement _movement;
        private Rigidbody2D _body;
        private PlayerHit _playerHit;
        private Player _player;
        private StarterWeaponProfile _profile;
        private CommonStatRuntimeSO _playerStats;
        private Collider2D[] _bodyColliders = Array.Empty<Collider2D>();
        private readonly RaycastHit2D[] _castResults = new RaycastHit2D[24];
        private ContactFilter2D _collisionFilter;
        private float _energy = MaxEnergy;
        private float _rechargeDelayRemaining;
        private float _dashRemaining;
        private float _dashDuration = DashDurationSeconds;
        private float _dashSpeed = DashSpeed;
        private float _immunityRemaining;
        private Vector2 _dashDirection;
        private bool _initialized;

        public float Energy => _energy;
        public int AvailableCharges => Mathf.Clamp(Mathf.FloorToInt((_energy + .0001f) / EnergyCost), 0, MaximumCharges);
        public float EnergyFraction => Mathf.Clamp01(_energy / MaxEnergy);
        public float RechargeDelayRemaining => _rechargeDelayRemaining;
        public float DashRemaining => _dashRemaining;
        public float ImmunityRemaining => _immunityRemaining;
        public Vector2 DashDirection => _dashDirection;
        public bool IsDashing => _dashRemaining > 0f;
        public bool IsDamageImmune => _immunityRemaining > 0f;
        public float ActiveDashDuration => _dashDuration;
        public float ActiveDashSpeed => _dashSpeed;
        public Vector2 DashVelocity => IsDashing ? _dashDirection * _dashSpeed : Vector2.zero;
        public StarterWeaponKind Kind => _profile != null ? _profile.Kind : StarterWeaponKind.Legacy;

        private void Awake()
        {
            if (_movement == null) _movement = GetComponent<PlayerMovement>();
            if (_body == null) _body = GetComponent<Rigidbody2D>();
            if (_playerHit == null) _playerHit = GetComponentInChildren<PlayerHit>();
            if (_player == null) _player = GetComponentInChildren<Player>();
            if (_profile == null) _profile = GetComponent<StarterWeaponProfile>();
            if (!_initialized && _movement != null && _profile != null)
                Initialize(_movement, _body, _playerHit, _player, _profile, null);
        }

        public void Initialize(PlayerMovement movement, Rigidbody2D body, PlayerHit playerHit,
            Player player, StarterWeaponProfile profile, CommonStatRuntimeSO playerStats)
        {
            _movement = movement;
            _body = body;
            _playerHit = playerHit;
            _player = player;
            _profile = profile;
            _playerStats = playerStats;
            _bodyColliders = _body != null ? _body.GetComponentsInChildren<Collider2D>(false) : Array.Empty<Collider2D>();
            _collisionFilter = new ContactFilter2D().NoFilter();
            _collisionFilter.useTriggers = false;
            _initialized = _profile != null && _profile.Kind != StarterWeaponKind.Legacy;
        }

        private void Update()
        {
            if (!_initialized) return;

            bool gameplayActive = CanAdvanceGameplay();
            bool startedDash = false;
            if (gameplayActive && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
                startedDash = TryStartDash();

            if (!gameplayActive || startedDash) return;
            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f) return;

            _immunityRemaining = Mathf.Max(0f, _immunityRemaining - deltaTime);
            if (_rechargeDelayRemaining > 0f)
            {
                float delayStep = Mathf.Min(_rechargeDelayRemaining, deltaTime);
                _rechargeDelayRemaining -= delayStep;
                deltaTime -= delayStep;
            }
            if (deltaTime > 0f && _energy < MaxEnergy)
                _energy = Mathf.Min(MaxEnergy, _energy + RechargePerSecond * deltaTime);
        }

        private bool CanAdvanceGameplay()
        {
            return Time.timeScale > 0f && !_isDead &&
                   (_movement == null || _movement.GameplayInputAllowed);
        }

        private bool _isDead => (_movement != null && _movement.IsDead) ||
                                (_playerHit != null && _playerHit.IsDead) ||
                                (_playerStats != null && _playerStats.GetValue("HP") <= 0);

        private bool CanStartDash()
        {
            return _initialized && isActiveAndEnabled && CanAdvanceGameplay() && !IsDashing &&
                   _energy + 0.0001f >= EnergyCost;
        }

        public bool TryStartDash()
        {
            Vector2 movementDirection = _movement != null ? _movement.MovementInput : Vector2.zero;
            return TryStartDash(movementDirection);
        }

        public bool TryStartDash(Vector2 movementDirection)
        {
            if (!CanStartDash()) return false;

            Vector2 facing = _movement != null ? _movement.FacingDirection :
                (_player != null ? _player.MoveDirection : Vector2.right);
            Vector2 forward = movementDirection.sqrMagnitude > 0.0001f ? movementDirection.normalized : facing.normalized;
            if (forward.sqrMagnitude <= 0.0001f) forward = Vector2.right;

            _dashDirection = ResolveDashDirection(_profile.Kind, movementDirection, forward);
            if (_dashDirection.sqrMagnitude <= 0.0001f) return false;

            _energy = Mathf.Max(0f, _energy - EnergyCost);
            _rechargeDelayRemaining = RechargeDelaySeconds;
            _dashDuration = DurationFor(_profile.Kind);
            _dashSpeed = SpeedFor(_profile.Kind);
            _dashRemaining = _dashDuration;
            _immunityRemaining = DamageImmunitySeconds;

            // Kael retreats along -forward; the counter-arrow still uses forward.
            Vector2 attackDirection = _profile.Kind == StarterWeaponKind.Arrow ? forward : _dashDirection;
            _profile.PlayDashSignature(_dashDirection, attackDirection, _playerStats);
            return true;
        }

        public static float DurationFor(StarterWeaponKind kind)
        {
            return kind switch
            {
                StarterWeaponKind.ThornSlash => 0.18f,
                StarterWeaponKind.DarkOrb => 0.12f,
                StarterWeaponKind.Arrow => 0.24f,
                _ => DashDurationSeconds
            };
        }

        public static float SpeedFor(StarterWeaponKind kind)
        {
            return kind switch
            {
                StarterWeaponKind.ThornSlash => 12f,
                StarterWeaponKind.DarkOrb => 24f,
                StarterWeaponKind.Arrow => 18f,
                _ => DashSpeed
            };
        }

        public static Vector2 ResolveDashDirection(StarterWeaponKind kind, Vector2 movementDirection, Vector2 facingDirection)
        {
            Vector2 forward = movementDirection.sqrMagnitude > 0.0001f ? movementDirection : facingDirection;
            if (forward.sqrMagnitude <= 0.0001f) forward = Vector2.right;
            forward.Normalize();
            return kind == StarterWeaponKind.Arrow ? -forward : forward;
        }

        public Vector2 ClampDashVelocity(Vector2 desiredVelocity, float stepSeconds)
        {
            if (!IsDashing || stepSeconds <= 0f || desiredVelocity.sqrMagnitude <= 0.0001f)
            {
                if (IsDashing && desiredVelocity.sqrMagnitude <= 0.0001f) FinishDash();
                return Vector2.zero;
            }

            Vector2 direction = desiredVelocity.normalized;
            float requestedDistance = desiredVelocity.magnitude * stepSeconds;
            float safeDistance = SafeTravelDistance(direction, requestedDistance);
            if (safeDistance <= 0.0001f)
            {
                FinishDash();
                return Vector2.zero;
            }

            return direction * (safeDistance / stepSeconds);
        }

        public float SafeTravelDistance(Vector2 direction, float requestedDistance)
        {
            if (requestedDistance <= 0f || direction.sqrMagnitude <= 0.0001f) return 0f;
            direction.Normalize();
            float allowedDistance = requestedDistance;

            if (_bodyColliders != null)
            {
                foreach (Collider2D collider in _bodyColliders)
                {
                    if (collider == null || !collider.enabled || collider.attachedRigidbody != _body) continue;

                    int count = collider.Cast(direction, _collisionFilter, _castResults,
                        requestedDistance + CollisionSkin, true);
                    for (int i = 0; i < count; i++)
                    {
                        RaycastHit2D hit = _castResults[i];
                        if (hit.collider == null || hit.collider.attachedRigidbody == _body || hit.collider.isTrigger) continue;
                        allowedDistance = Mathf.Min(allowedDistance, Mathf.Max(0f, hit.distance - CollisionSkin));
                        break;
                    }
                }
            }

            return allowedDistance;
        }

        public void AdvanceDashStep(float fixedDeltaTime)
        {
            if (!IsDashing || fixedDeltaTime <= 0f) return;
            _dashRemaining = Mathf.Max(0f, _dashRemaining - fixedDeltaTime);
            if (_dashRemaining <= 0f) FinishDash();
        }

        public void CancelDash()
        {
            _dashRemaining = 0f;
            _dashDirection = Vector2.zero;
            _immunityRemaining = 0f;
        }

        private void FinishDash()
        {
            if (_dashRemaining <= 0f && _dashDirection.sqrMagnitude <= 0.0001f) return;
            _dashRemaining = 0f;
            _dashDirection = Vector2.zero;
            _profile?.CompleteDashSignature(_body != null ? _body.position : (Vector2)transform.position);
        }

        public SurvivorDashState CaptureCheckpointState()
        {
            Vector2 facing = _movement != null ? _movement.FacingDirection :
                (_player != null ? _player.MoveDirection.normalized : Vector2.right);
            return new SurvivorDashState
            {
                energy = _energy,
                rechargeDelayRemaining = _rechargeDelayRemaining,
                dashRemaining = _dashRemaining,
                dashDuration = _dashDuration,
                dashSpeed = _dashSpeed,
                immunityRemaining = _immunityRemaining,
                dashDirectionX = _dashDirection.x,
                dashDirectionY = _dashDirection.y,
                facingDirectionX = facing.x,
                facingDirectionY = facing.y,
                profileKind = (int)Kind
            };
        }

        public void RestoreCheckpointState(SurvivorDashState state)
        {
            if (state == null) return;
            _energy = Mathf.Clamp(state.energy, 0f, MaxEnergy);
            _rechargeDelayRemaining = Mathf.Clamp(state.rechargeDelayRemaining, 0f, RechargeDelaySeconds);
            float profileDuration = DurationFor(Kind);
            float profileSpeed = SpeedFor(Kind);
            _dashDuration = state.dashDuration > 0f ? Mathf.Clamp(state.dashDuration, 0.01f, 1f) : profileDuration;
            _dashSpeed = state.dashSpeed > 0f ? Mathf.Clamp(state.dashSpeed, 1f, 100f) : profileSpeed;
            _dashRemaining = Mathf.Clamp(state.dashRemaining, 0f, _dashDuration);
            _immunityRemaining = Mathf.Clamp(state.immunityRemaining, 0f, DamageImmunitySeconds);
            _dashDirection = _dashRemaining > 0f
                ? new Vector2(state.dashDirectionX, state.dashDirectionY).normalized
                : Vector2.zero;
            if (_dashDirection.sqrMagnitude <= 0.0001f) _dashRemaining = 0f;

            Vector2 facing = new Vector2(state.facingDirectionX, state.facingDirectionY);
            if (facing.sqrMagnitude > 0.0001f && _player != null)
            {
                _player.MoveDirection = facing.normalized;
                if (Mathf.Abs(facing.x) > 0.0001f)
                    transform.localScale = new Vector3(Mathf.Sign(facing.x), transform.localScale.y, transform.localScale.z);
            }
        }
    }
}
