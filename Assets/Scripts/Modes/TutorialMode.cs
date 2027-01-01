using DATN.Trial;
using DATN.UI;
using RGame.RoguelikeKit;
using UnityEngine;

namespace DATN.Modes
{
    // Primitive progress fields are captured by the existing mode checkpoint path.
    // Real input, actors, pickups and the upgrade panel complete the lessons.
    public sealed class TutorialMode : IGameMode
    {
        public const int LessonCount=7;
        GameModeContext _ctx;
        int _step, _killsBefore, _levelBefore, _choicesBefore, _goldBefore;
        bool _prepared, _sawPause, _confirmed, _finished;
        float _distance, _energyBefore;
        Vector3 _lastPosition;
        GameObject _target;
        public int Step=>_step;
        public GameObject Target=>_target;
        public float WalkedDistance=>_distance;
        public void Initialize(GameModeContext context)=>_ctx=context;
        public void Begin(){_step=0;_prepared=false;_finished=false;_confirmed=false;_distance=0;}
        public string UpdateObjective()
        {
            var round=Object.FindFirstObjectByType<TrialController>();
            var player=_ctx.GlobalConfig?.GlobalPlayer;
            if(round==null||player==null||_finished)return null;
            if(!RunCheckpointSession.HasPending&&!RunCheckpointSession.Restoring)
            {
                if(!_prepared&&Time.timeScale>0)Prepare(round);
                if(_prepared)
                {
                    var levels=Object.FindFirstObjectByType<LevelManager>();
                    switch(_step)
                    {
                        case 0:
                            if(Time.deltaTime>0&&player.GetComponent<PlayerMovement>().MovementInput.sqrMagnitude>.01f)
                                _distance+=Mathf.Min(1f,Vector3.Distance(player.transform.position,_lastPosition));
                            _lastPosition=player.transform.position;
                            if(_distance>=3)Advance();break;
                        case 1:
                            float energy=player.GetComponent<SurvivorDash>().Energy;
                            if(energy<_energyBefore-1)Advance();
                            else _energyBefore=energy; // Follow recharge: entering with zero charges must not deadlock.
                            break;
                        case 2:
                            if(_ctx.GlobalConfig.CurrentGetKill>_killsBefore)Advance();break;
                        case 3:
                            if(_ctx.PlayerStat.GetValue("Level")>_levelBefore&&levels.CompletedChoices>_choicesBefore&&
                                !levels.HasOpenChoice&&levels.PendingChoices==0&&Time.timeScale>0)Advance();break;
                        case 4:
                            if(_ctx.GlobalConfig.CurrentGetGold>_goldBefore&&_target==null)Advance();
                            else if(_target!=null&&!_target.activeInHierarchy&&_ctx.GlobalConfig.CurrentGetGold>_goldBefore)Advance();break;
                        case 5:
                            if(round.IsPaused)_sawPause=true;
                            else if(_sawPause&&Time.timeScale>0)Advance();break;
                    }
                }
            }
            return ForestUI.Tr("HƯỚNG DẪN · ","TUTORIAL · ")+(_step+1)+"/"+LessonCount;
        }
        void Prepare(TrialController round)
        {
            var player=_ctx.GlobalConfig.GlobalPlayer;
            var position=player.transform.position;
            var stage=Object.FindFirstObjectByType<StageManager>();
            switch(_step)
            {
                case 0:
                    _lastPosition=position;
                    // Keep the lesson unambiguous: ordinary map chests must not
                    // distract from or overlap the single guided reward chest.
                    foreach(var chest in Object.FindObjectsByType<DropBox>(FindObjectsSortMode.None))Object.Destroy(chest.gameObject);
                    break;
                case 1:_energyBefore=player.GetComponent<SurvivorDash>().Energy;break;
                case 2:
                    _killsBefore=_ctx.GlobalConfig.CurrentGetKill;
                    var enemy=stage.SpawnTutorialEnemy(position+Vector3.right*4);
                    if(enemy==null)return;
                    _target=enemy.gameObject;break;
                case 3:
                    var levels=Object.FindFirstObjectByType<LevelManager>();
                    _levelBefore=_ctx.PlayerStat.GetValue("Level")-(levels.HasOpenChoice?1:0);
                    _choicesBefore=levels.CompletedChoices;
                    if(!levels.HasOpenChoice)
                    {
                        _target=stage.RunPool.Request("Exp80");if(_target==null)return;
                        _target.transform.position=Nearby(position,Vector3.right*2.5f);
                        float growth=Mathf.Max(1,_ctx.PlayerStat.GetValue("Growth"));
                        _target.GetComponent<Exp>().SetTutorialAmount(Mathf.CeilToInt(levels.ExperienceToNextLevel*100f/growth)+1);
                    }
                    break;
                case 4:
                    _goldBefore=_ctx.GlobalConfig.CurrentGetGold;
                    _target=stage.RunPool.Request("Box");if(_target==null)return;
                    _target.transform.position=Nearby(position,Vector3.right*2.5f);break;
                case 5:_sawPause=false;break;
            }
            _prepared=true;
        }
        static Vector3 Nearby(Vector3 origin,Vector3 offset)
        {return DATN.World.StageLayout.ResolvePosition(origin+offset,.6f);}
        void Advance(){_step=Mathf.Min(LessonCount-1,_step+1);_prepared=false;_target=null;ShadowgroveAudio.Play(SoundCue.UiConfirm);}
        public void ConfirmCompletion(){if(_step==LessonCount-1&&_prepared)_confirmed=true;}
        public bool CheckWin(){if(_step!=LessonCount-1||!_confirmed||_finished)return false;_finished=true;return true;}
        public bool CheckLose()=>false;
        public void Cleanup(){_finished=true;}
    }
}
