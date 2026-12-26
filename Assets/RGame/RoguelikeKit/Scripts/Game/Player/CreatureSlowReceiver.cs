using UnityEngine;
namespace RGame.RoguelikeKit
{
    public sealed class CreatureSlowReceiver : MonoBehaviour
    {
        float remaining;
        public float Multiplier=>remaining>0?.65f:1f;
        public float Remaining=>remaining;
        public void Apply(float seconds){remaining=Mathf.Max(remaining,seconds);}
        void Update(){if(Time.deltaTime>0)remaining=Mathf.Max(0,remaining-Time.deltaTime);}
    }
}
