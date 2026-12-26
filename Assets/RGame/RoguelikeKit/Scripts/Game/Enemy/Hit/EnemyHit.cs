using System;
using RGame.CommonStat;
using RGame.Framework;
using UnityEngine;
using UnityEngine.Events;

namespace RGame.RoguelikeKit
{
    public class EnemyHit : MonoBehaviour
    {
        [SerializeField] private HitAnimationSO _hitAnimationSO;
        [SerializeField] private DissolveAnimationSO _dissolveAnimationSO;
        [SerializeField] private SpriteRenderer _spriteRenderers;
        [SerializeField] private PoolRuntimeSO poolRuntimeSo;
        private CommonStatRuntimeSO _selfStat;
        
        public UnityAction OnDeath { get; set; }
        public UnityAction OnDeathEnd { get; set; }
        
        private bool _isDead;
        private EndlessBossEnemy _boss;
        private void Awake(){_boss=GetComponentInParent<EndlessBossEnemy>();}
        public void SetPool(PoolRuntimeSO pool) { poolRuntimeSo=pool; }
        internal float CaptureDeathProgress()=>_isDead?_dissolveAnimationSO.CaptureProgress(_spriteRenderers):-1;
        internal Color RunNormalBlend=>_hitAnimationSO.NormalBlend;
        internal void ResumeDeathProgress(float progress)
        {if(progress>=0){_isDead=true;_dissolveAnimationSO.ResumeProgress(_spriteRenderers,progress,OnDeathEnd);}}

        private void OnEnable()
        {
            _dissolveAnimationSO.ResetMaterial(_spriteRenderers);
            _hitAnimationSO.ResetMaterial(_spriteRenderers.material);
        }

        public void SetStat(CommonStatRuntimeSO _stat)
        {
            _selfStat = _stat;
        }

        private void OnDisable()
        {
            _isDead = false;
            _hitAnimationSO.Stop(_spriteRenderers);
            _dissolveAnimationSO.Stop(_spriteRenderers);
        }

        public void Hit(int damage)
        {
            var themed=GetComponentInParent<ThemedEnemyBrain>();
            HitFrom(damage,themed!=null?themed.PlayerPosition:(Vector2)transform.position);
        }
        public void HitFrom(int damage,Vector2 source)
        {
            if(_isDead||(_boss!=null&&_boss.Entering)) return;
            var themed=GetComponentInParent<ThemedEnemyBrain>();
            if(themed!=null)damage=Mathf.RoundToInt(themed.DamageReceived(damage,source));
            
            _selfStat.ModifyValue("HP",damage * -1);
            ShadowgroveAudio.Play(SoundCue.EnemyHit);
            DATN.World.JadeImpact.Show(_spriteRenderers);

            var go = poolRuntimeSo.Request("DamagePopup");
            go.GetComponent<DamagePopup>().Show(transform.position,damage);
            
            if (_selfStat.GetValue("HP") <= 0)
            {
                _isDead = true;
                OnDeath?.Invoke();
                
                _dissolveAnimationSO.Play(_spriteRenderers, OnDeathEnd);
            }
            else
            {
                _hitAnimationSO.Play(_spriteRenderers);
            }
        }

    }
}
