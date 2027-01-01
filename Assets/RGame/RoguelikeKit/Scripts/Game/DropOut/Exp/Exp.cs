using RGame.CommonStat;
using UnityEngine;

namespace RGame.RoguelikeKit
{
    public class Exp : IDropOut
    {
        [SerializeField] private int _exp = 1;
        // The guided pickup uses this instance only; the authored prefab is unchanged.
        private int _tutorialAmount;
        internal void SetTutorialAmount(int amount)=>_tutorialAmount=Mathf.Max(1,amount);
        public override void Request(){_tutorialAmount=0;base.Request();}
        
        public override void Do()
        {
            ShadowgroveAudio.Play(SoundCue.Experience);
            int amount=_tutorialAmount>0?_tutorialAmount:_exp;_tutorialAmount=0;
            _stat.ModifyValue("Exp", (int)Mathf.Round(amount * _stat.GetValue("Growth") * 0.01f));
        }
    }
}
