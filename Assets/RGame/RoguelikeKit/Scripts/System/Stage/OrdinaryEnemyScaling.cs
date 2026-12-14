using UnityEngine;

namespace RGame.RoguelikeKit
{
    public static class OrdinaryEnemyScaling
    {
        public static float Minutes(float seconds) => Mathf.Max(0, seconds) / 60f;
        public static int Health(float seconds, int stage, bool elite)
        {
            float t=Minutes(seconds);
            float value=30f*(1f+.10f*t+.002f*t*t)*(1f+.05f*(Mathf.Clamp(stage,1,8)-1));
            return Mathf.Max(1,Mathf.FloorToInt(value+.5f))*(elite?3:1);
        }
        public static int Attack(int baseAttack,float seconds) => Mathf.Max(1,Mathf.FloorToInt(baseAttack*(1f+.06f*Minutes(seconds))+.5f));
        public static int Speed(int baseSpeed,float seconds) => Mathf.Max(1,Mathf.RoundToInt(baseSpeed*(1f+Mathf.Min(.20f,.01f*Minutes(seconds)))));
    }
}
