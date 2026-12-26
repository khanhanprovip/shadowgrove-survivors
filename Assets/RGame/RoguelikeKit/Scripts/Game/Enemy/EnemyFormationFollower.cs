using UnityEngine;
namespace RGame.RoguelikeKit
{
    [DefaultExecutionOrder(900)]
    public sealed class EnemyFormationFollower : MonoBehaviour
    {
        BaseEnemy actor,leader;Vector2 offset;
        public BaseEnemy Leader=>leader;
        void Awake(){actor=GetComponent<BaseEnemy>();}
        void OnDisable(){leader=null;}
        public void Join(BaseEnemy owner,Vector2 formationOffset){leader=owner;offset=formationOffset;}
        public void Release(BaseEnemy owner){if(leader==owner)leader=null;}
        void FixedUpdate()
        {
            if(leader==null||!leader.gameObject.activeInHierarchy||leader.StatRuntime==null||leader.StatRuntime.GetValue("HP")<=0){leader=null;return;}
            if(actor==null||actor.StatRuntime==null||actor.StatRuntime.GetValue("HP")<=0||Time.deltaTime<=0)return;
            if(actor.StatRuntime.GetValue("Speed")<=0){actor.MyRigidbody2D.linearVelocity=Vector2.zero;return;}
            var themed=actor.GetComponent<ThemedEnemyBrain>();if(themed!=null&&themed.Phase!=0)return;
            Vector2 desired=DATN.World.StageLayout.ResolvePosition((Vector2)leader.transform.position+offset,.55f);
            Vector2 delta=desired-actor.MyRigidbody2D.position;
            Vector2 velocity=delta.magnitude<.35f?leader.MyRigidbody2D.linearVelocity:delta.normalized*actor.StatRuntime.GetValue("Speed")*actor.ContextGlobal.MoveSpeedBalanceFactor;
            actor.MyRigidbody2D.linearVelocity=DATN.World.StageLayout.Constrain(actor.MyRigidbody2D.position,velocity,.55f);
            if(Mathf.Abs(velocity.x)>.05f)actor.MySpriteRenderer.flipX=velocity.x*Mathf.Sign(transform.lossyScale.x)<0;
        }
    }
}
