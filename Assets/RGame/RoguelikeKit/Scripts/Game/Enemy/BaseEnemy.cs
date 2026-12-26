using System;
using System.Collections.Generic;
using RGame.CommonStat;
using RGame.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

namespace RGame.RoguelikeKit
{
    /// <summary>
    /// Base class for enemies: handles stat initialization, movement, death, drops, and pooling.
    /// </summary>
    public abstract class BaseEnemy : MonoBehaviour, IPoolR
    {
        [SerializeField] protected GlobalConfigSO _globalConfig;
        [SerializeField] private ValueConfigSO _valueConfig;
        [SerializeField] protected PoolRuntimeSO _poolRuntime;
        [SerializeField] private List<string> _dropKeys;

        public Rigidbody2D MyRigidbody2D { get; private set; }
        public SpriteRenderer MySpriteRenderer { get; private set; }
        public EnemyHit MyHit { get; private set; }
        public BaseEnemyWeapon MyWeapon { get; private set; }
        public UnityAction<BaseEnemy> OnDeath { get; set; }
        public event Action<BaseEnemy> Returned;
        public CommonStatRuntimeSO StatRuntime => _stat;
        public GlobalConfigSO ContextGlobal=>_globalConfig;
        public PoolRuntimeSO ContextPool=>_poolRuntime;
        public string Key { get; set; }
        public Vector3 AimPoint => MyHit!=null&&MyHit.TryGetComponent<Collider2D>(out var hurtbox)&&hurtbox.enabled
            ? hurtbox.bounds.center : transform.position;
        public Vector3 TargetPoint(Vector3 from) => this is EndlessBossEnemy&&MyHit!=null&&MyHit.TryGetComponent<Collider2D>(out var hurtbox)&&hurtbox.enabled
            ? hurtbox.ClosestPoint(from) : transform.position;

        private CommonStatRuntimeSO _stat;
        protected Transform _playerTransform;
        private bool _isDead;
        private int MaxHP;
        private int encounterHealth,encounterAttack;
        private bool ordinarySpawnConfigured;
        private float ordinarySpawnSeconds;
        private int ordinarySpawnStage;

        public void ConfigureOrdinarySpawn(float seconds,int stage)
        {
            if(this is EndlessBossEnemy || GetComponent<BossMinion>()!=null || GetComponent<EnemyRank>()?.Tier==EnemyTier.Boss)return;
            ordinarySpawnConfigured=true;ordinarySpawnSeconds=seconds;ordinarySpawnStage=stage;
            if(_stat!=null)ApplyOrdinarySpawn();
        }

        private void ApplyOrdinarySpawn()
        {
            // Always derive from authored values, never multiply a pooled actor's last encounter.
            _stat.ResetValue("Attack");_stat.ResetValue("Speed");
            SetEncounterAttack(OrdinaryEnemyScaling.Attack(_stat.GetValue("Attack"),ordinarySpawnSeconds));
            int speed=OrdinaryEnemyScaling.Speed(_stat.GetValue("Speed"),ordinarySpawnSeconds);
            _stat.ModifyValue("Speed",speed-_stat.GetValue("Speed"));
            SetEncounterHealth(OrdinaryEnemyScaling.Health(ordinarySpawnSeconds,ordinarySpawnStage,GetComponent<EnemyRank>()?.Tier==EnemyTier.Elite));
        }
        public void ResetEncounterAttack(){encounterAttack=0;if(_stat!=null)_stat.ResetValue("Attack");}
        public void SetEncounterAttack(int attack){encounterAttack=Mathf.Max(1,attack);if(_stat!=null)_stat.ModifyValue("Attack",encounterAttack-_stat.GetValue("Attack"));}
        public int MaxHealth => MaxHP;
        public void ConfigureContext(GlobalConfigSO global,PoolRuntimeSO pool)
        {
            _globalConfig=global;_poolRuntime=pool;MyHit?.SetPool(pool);MyWeapon?.SetContext(global);
        }
        public void SetEncounterHealth(int health)
        {
            encounterHealth = Mathf.Max(1, health);
            MaxHP = encounterHealth;
            if (_stat != null) _stat.ModifyValue("HP", MaxHP - _stat.GetValue("HP"));
        }
        
        protected virtual void Awake()
        {
            if(GetComponent<EnemyFormationFollower>()==null)gameObject.AddComponent<EnemyFormationFollower>();
            MyRigidbody2D = GetComponentInChildren<Rigidbody2D>();
            MySpriteRenderer = GetComponentInChildren<SpriteRenderer>();
            MyHit = GetComponentInChildren<EnemyHit>();
            MyWeapon = GetComponentInChildren<BaseEnemyWeapon>();
        }

        protected virtual void Start()
        {
            _stat = ScriptableObject.CreateInstance<CommonStatRuntimeSO>();
            _stat.SetValueConfigSO(_valueConfig);

            MyWeapon?.SetStat(_stat);
            MyHit?.SetStat(_stat);

            if (MyHit != null)
            {
                MyHit.OnDeath += HandleDeath;
                MyHit.OnDeathEnd += HandleDeathEnd;
            }

            MaxHP = _stat.GetValue("HP");
            if (encounterHealth > 0) SetEncounterHealth(encounterHealth);
            if(encounterAttack>0)SetEncounterAttack(encounterAttack);
            if(ordinarySpawnConfigured)ApplyOrdinarySpawn();
        }

        private void OnEnable()
        {
           
        }

        protected virtual void OnDestroy()
        {
            if (MyHit != null)
            {
                MyHit.OnDeath -= HandleDeath;
                MyHit.OnDeathEnd -= HandleDeathEnd;
            }
        }

        protected virtual void FixedUpdate()
        {
            if (_isDead) return;

            if (_playerTransform == null && _globalConfig.GlobalPlayer != null)
                _playerTransform = _globalConfig.GlobalPlayer.transform;
         
            if (_playerTransform != null)
            {
                Move();
                MyRigidbody2D.linearVelocity=DATN.World.StageLayout.Constrain(MyRigidbody2D.position,MyRigidbody2D.linearVelocity,this is EndlessBossEnemy?2f:.55f);
            }
        }

        protected abstract void Move();

        private void HandleDeath()
        {
            _isDead = true;
            MyRigidbody2D.linearVelocity = Vector2.zero;

            if(GetComponent<BossMinion>()==null)foreach (var key in _dropKeys)
            {
                var drop = _poolRuntime.Request(key);
                drop.transform.position = transform.position;
            }
        }

        private void HandleDeathEnd()
        {
            // The themed controller disables this legacy movement component, but
            // its registered death callback must still finish drops/count/pooling.
            var themed=GetComponent<ThemedEnemyBrain>();
            if (!_isDead || !gameObject.activeInHierarchy || (!enabled&&(themed==null||!themed.isActiveAndEnabled))) return;
            OnDeath?.Invoke(this);
            _poolRuntime.Return(gameObject);
            _globalConfig.RegisterEnemyDefeat();
        }

        public virtual void Request() { }

        public virtual void Return()
        {
            _isDead = false;
            _playerTransform = null;
            MyRigidbody2D.linearVelocity = Vector2.zero;
            if (_stat != null) _stat.ModifyValue("HP", MaxHP - _stat.GetValue("HP"));
            Returned?.Invoke(this);
        }
    }

}
