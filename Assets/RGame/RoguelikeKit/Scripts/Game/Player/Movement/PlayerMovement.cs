#region

using System;
using RGame.CommonStat;
using RGame.Framework;
using UnityEngine;

#endregion

namespace RGame.RoguelikeKit
{
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private InputReader inputReader;
        [SerializeField] private GlobalConfigSO globalConfigSO;
        [SerializeField] private CommonStatRuntimeSO stat;
        [SerializeField] private Vector2WrapperSO joystickInputWrapperSo;
        
        private Player _player;
        private PlayerHit _playerHit;
        private SurvivorDash _survivorDash;
        private Vector2 _inputMove;
        private Rigidbody2D _myRigidbody;
        private bool _isDie;
        private CreatureSlowReceiver _creatureSlow;

        public bool IsDead => _isDie;
        public bool GameplayInputAllowed => inputReader == null || inputReader.GameplayInputEnabled;
        public Vector2 MovementInput
        {
            get
            {
                if (!GameplayInputAllowed) return Vector2.zero;
                Vector2 movement = _inputMove;
                if (movement == Vector2.zero && joystickInputWrapperSo != null)
                    movement = joystickInputWrapperSo.Value;
                return movement.sqrMagnitude > 1f ? movement.normalized : movement;
            }
        }
        public Vector2 FacingDirection
        {
            get
            {
                if (_player != null && _player.MoveDirection.sqrMagnitude > 0.0001f)
                    return _player.MoveDirection.normalized;
                float facingX = Mathf.Sign(transform.localScale.x);
                return new Vector2(facingX == 0 ? 1f : facingX, 0f);
            }
        }

        private void Awake()
        {
            _creatureSlow=GetComponent<CreatureSlowReceiver>();if(_creatureSlow==null)_creatureSlow=gameObject.AddComponent<CreatureSlowReceiver>();
            _myRigidbody = GetComponent<Rigidbody2D>();
            _playerHit = GetComponentInChildren<PlayerHit>();
            _player = GetComponentInChildren<Player>();

            var profile = GetComponent<StarterWeaponProfile>();
            if (profile != null && profile.Kind != StarterWeaponKind.Legacy)
            {
                _survivorDash = GetComponent<SurvivorDash>();
                if (_survivorDash == null) _survivorDash = gameObject.AddComponent<SurvivorDash>();
                _survivorDash.Initialize(this, _myRigidbody, _playerHit, _player, profile, stat);
                if (_playerHit != null) _playerHit.BindDash(_survivorDash);
            }
        }

        private void FixedUpdate()
        {
            if (_myRigidbody == null) return;
            if (_isDie)
            {
                _myRigidbody.linearVelocity = Vector2.zero;
                return;
            }

            Vector2 move = MovementInput;
            if (!GameplayInputAllowed)
            {
                _inputMove = Vector2.zero;
                _myRigidbody.linearVelocity = Vector2.zero;
                return;
            }

            move.Normalize();
            if (move.x != 0 || move.y != 0)
            {
                _player.MoveDirection = move;
            }

            Vector2 velocity = _survivorDash != null && _survivorDash.IsDashing
                ? _survivorDash.DashVelocity
                : move * (stat.GetValue("MoveSpeed") * globalConfigSO.MoveSpeedBalanceFactor * 0.5f * (_creatureSlow!=null?_creatureSlow.Multiplier:1f));
            velocity = DATN.World.StageLayout.Constrain(_myRigidbody.position, velocity);
            if (_survivorDash != null && _survivorDash.IsDashing)
                velocity = _survivorDash.ClampDashVelocity(velocity, Time.fixedDeltaTime);

            _myRigidbody.linearVelocity = velocity;
            if (_survivorDash != null && _survivorDash.IsDashing)
                _survivorDash.AdvanceDashStep(Time.fixedDeltaTime);
            
            if (move.x != 0) transform.localScale = new Vector3(Mathf.Sign(move.x), 1, 1);
        }

        private void Start()
        {
            if (_survivorDash != null) DashEnergyHud.Ensure(_survivorDash);
        }

        private void OnEnable()
        {
            if (inputReader != null) inputReader.MoveEvent += Move;
            if (_playerHit != null) _playerHit.OnDie += Die;
        }

        private void OnDisable()
        {
            if (inputReader != null) inputReader.MoveEvent -= Move;
            if (_playerHit != null) _playerHit.OnDie -= Die;
        }

        private void Move(Vector2 _movement)
        {
            _inputMove = _movement;
        }

        private void Die()
        {
            _isDie = true;
            if (_myRigidbody != null) _myRigidbody.linearVelocity = Vector2.zero;
            if (_survivorDash != null) _survivorDash.CancelDash();
        }
    }
}
