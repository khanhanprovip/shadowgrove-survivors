#region

using UnityEngine;

#endregion

namespace RGame.RoguelikeKit
{
    public class PlayerAnim : MonoBehaviour
    {
        [HideInInspector] public Animator MyAnimator;
        [HideInInspector] public Rigidbody2D MyRigidbody;

        private void Awake()
        {
            MyRigidbody = transform.GetComponent<Rigidbody2D>();
            MyAnimator = transform.GetComponent<Animator>();
            if(MyAnimator!=null&&MyAnimator.runtimeAnimatorController!=null)
                foreach(var clip in MyAnimator.runtimeAnimatorController.animationClips)
                    if(clip!=null&&clip.name.EndsWith("_Dash"))dashClipAvailable=true;
            SoftContactShadow.Configure(GetComponentInChildren<PlayerHit>()?.ContactShadow,GetComponent<SpriteRenderer>());
        }

        private float _attackLockUntil;
        private int _animationHash;
        private SurvivorDash dash;
        private bool wasDashing;
        private bool dashClipAvailable;

        private void LateUpdate()
        {
            if(dash==null)dash=GetComponent<SurvivorDash>();
            if(dash==null||!dash.IsDashing||MyAnimator==null||!dashClipAvailable)return;
            _attackLockUntil=0;wasDashing=true;
            _animationHash=Animator.StringToHash("Dash");
            float progress=1f-dash.DashRemaining/Mathf.Max(.001f,dash.ActiveDashDuration);
            MyAnimator.Play(_animationHash,0,Mathf.Clamp01(progress));
            MyAnimator.Update(0f);
        }

        private void Update()
        {
            if(dash==null)dash=GetComponent<SurvivorDash>();
            if(dash!=null&&dash.IsDashing)return;
            if(wasDashing){wasDashing=false;_animationHash=0;_attackLockUntil=0;}
            // Dang trong cua so attack → khong chuyen lai Idle/Run ngay
            if (Time.time < _attackLockUntil) return;

            if (MyRigidbody.linearVelocity.magnitude != 0)
                ChangeAnimation("Run");
            else
                ChangeAnimation("Idle");
        }

        /// <summary>
        ///     Shadowgrove (Moc 5): phat animation Attack khi ky nang duoc cast.
        ///     Khoa 0.35s de animation kip phat truoc khi Update chuyen lai Idle/Run.
        /// </summary>
        public void PlayAttack()
        {
            if(dash!=null&&dash.IsDashing)return;
            if (MyAnimator == null || Time.time < _attackLockUntil) return;
            _attackLockUntil = Time.time + 0.35f;
            _animationHash = Animator.StringToHash("Attack");
            MyAnimator.Play(_animationHash, 0, 0f);
        }

        public void ChangeAnimation(string _animationName)
        {
            if(dash!=null&&dash.IsDashing&&_animationName!="Dash")return;
            if (MyAnimator == null) return;
            int hash = Animator.StringToHash(_animationName);
            if (hash == _animationHash) return;
            _animationHash = hash;
            MyAnimator.Play(hash, 0, 0f);
        }
    }
}
