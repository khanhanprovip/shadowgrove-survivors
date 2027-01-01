using System;
using System.Collections;
using System.Linq;
using DATN.Modes;
using DATN.UI;
using RGame.RoguelikeKit;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

namespace DATN.Trial
{
    public sealed partial class DatnRegression
    {
        TutorialMode Tutorial=>_round?.RunMode as TutorialMode;
        IEnumerator CheckTutorial()
        {
            Require(CampaignProgress.HighestUnlocked==0,"Fresh profile starts with tutorial only; stage 2 stays locked");
            _resultNavigationMouse=InputSystem.AddDevice<Mouse>("Tutorial QA Mouse");
            var native=InputSystem.devices.Where(d=>d.native&&d.enabled&&(d is Mouse||d is Keyboard)).ToArray();
            foreach(var d in native)InputSystem.DisableDevice(d);
            try
            {
                foreach(string hero in Heroes)yield return PlayTutorial(hero,hero=="Rowan");
                CampaignProgress.Reload();Require(CampaignProgress.HighestUnlocked==1,"Completing tutorials unlocks stage 2 exactly, not later stages");
                Require(!CampaignProgress.IsUnlocked(Levels[2]),"Stage 3 remains locked until stage 2 is completed");
            }
            finally
            {
                InputSystem.QueueStateEvent(_keyboard,new KeyboardState());
                foreach(var d in native)if(d.added)InputSystem.EnableDevice(d);
                if(_resultNavigationMouse!=null&&_resultNavigationMouse.added)InputSystem.RemoveDevice(_resultNavigationMouse);
                _resultNavigationMouse=null;
            }
        }
        IEnumerator PlayTutorial(string hero,bool save)
        {
            yield return EnterRound(0,hero);yield return WaitForSceneReveal();
            Require(_round.IsTutorial&&!_round.IsCampaign&&_round.RunModeConfig.ModeId==GameModeId.Tutorial,"First map actually runs Tutorial for "+hero);
            Require(_round.RunModeConfig.FinalBossKind==-1,"Tutorial has no final boss");
            yield return Wait(()=>GameObject.Find("TutorialGuide")!=null,"Guide is rendered");
            foreach(string locale in new[]{"vi","en"})
            {
                yield return SelectLanguage(locale);yield return null;
                var panel=GameObject.Find("TutorialPanel").GetComponent<RectTransform>();
                foreach(string name in new[]{"TutorialTitle","TutorialBody","TutorialProgress"})
                {
                    var label=GameObject.Find(name).GetComponent<TMP_Text>();label.ForceMeshUpdate();
                    PanelContains(label.rectTransform,panel,"Tutorial text remains inside its panel: "+name);
                    Require(!label.isTextOverflowing,"Tutorial text fits in "+locale+": "+name);
                }
                yield return CaptureFrame("tutorial-"+hero+"-"+locale);
            }
            Require(Tutorial.Step==0&&FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None).Length==0,"Waiting cannot complete movement or spawn ordinary waves");
            float clock=_round.SurvivalSeconds;
            _round.RestoreSurvivalClock(400);yield return null;
            Require(!_round.IsEnded&&FindFirstObjectByType<EndlessBossEnemy>()==null,"Passing the old five-minute milestone cannot win Tutorial or summon a boss");
            _round.RestoreSurvivalClock(clock);
            yield return TutorialWalk(()=>_round.GlobalConfig.GlobalPlayer.transform.position+Vector3.right*4,()=>Tutorial.Step!=0,9);
            Require(Tutorial.Step==1,"Real movement completes the movement lesson");
            if(hero=="Lyra")
            {
                yield return null;_round.Pause();yield return null;
                var dash=_round.GlobalConfig.GlobalPlayer.GetComponent<SurvivorDash>();
                var empty=dash.CaptureCheckpointState();empty.energy=0;empty.rechargeDelayRemaining=1;empty.dashRemaining=0;
                dash.RestoreCheckpointState(empty);
                typeof(TutorialMode).GetField("_energyBefore",Private).SetValue(Tutorial,0f);
                _round.Resume();
                yield return Wait(()=>dash.AvailableCharges>=1,"Empty dash charges regenerate during the dash lesson");
                Require(Tutorial.Step==1,"Recharge alone cannot complete the dash lesson");
            }
            InputSystem.QueueStateEvent(_keyboard,new KeyboardState(Key.D,Key.Space));yield return new WaitForSecondsRealtime(.1f);
            InputSystem.QueueStateEvent(_keyboard,new KeyboardState());
            yield return Wait(()=>Tutorial.Step==2,"Real Space input spends a charge and completes dash lesson");
            yield return Wait(()=>Tutorial.Target!=null,"One training enemy is spawned");
            Require(FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None).Length==1,"Combat lesson has exactly one ordinary enemy");
            float range=_round.GlobalConfig.GlobalPlayer.GetComponent<StarterWeaponProfile>().Range;
            yield return TutorialWalk(()=>Tutorial.Target!=null?Tutorial.Target.transform.position:_round.GlobalConfig.GlobalPlayer.transform.position,
                ()=>Tutorial.Step!=2||Tutorial.Target!=null&&Vector3.Distance(Tutorial.Target.transform.position,_round.GlobalConfig.GlobalPlayer.transform.position)<Mathf.Min(1.4f,range*.7f),12);
            yield return Wait(()=>Tutorial.Step==3,"Real auto-attacks kill the practice enemy");
            yield return Wait(()=>Tutorial.Target!=null||FindFirstObjectByType<LevelManager>().HasOpenChoice,"Experience lesson provides a collectible or a live upgrade choice");
            if(save&&!FindFirstObjectByType<LevelManager>().HasOpenChoice)
            {
                int expCount=FindObjectsByType<Exp>(FindObjectsSortMode.None).Count(e=>e.Key=="Exp80");
                yield return PressEscape();Require(_round.IsPaused,"Tutorial can be paused before collecting its EXP");
                yield return null;
                yield return MouseClick(GameObject.Find("SaveRunBtn").GetComponent<Button>(),"Mouse requests Tutorial save");
                yield return Wait(()=>ConfirmationDialog.IsOpen,"Tutorial save asks for confirmation");
                yield return MouseClick(ButtonIn(GameObject.Find("ConfirmationDialog").transform,"ConfirmButton"),"Mouse confirms Tutorial save");
                yield return WaitForMenu();Require(RunCheckpointStore.TryRead(out var saved),"Tutorial checkpoint is readable");
                Require(saved.mode.Any(f=>f.declaring==typeof(TutorialMode).FullName&&f.name=="_step"&&f.value=="3"),"Checkpoint records the current Tutorial lesson");
                yield return MouseClick(GameObject.Find("ButtonContinueRun").GetComponent<Button>(),"Mouse resumes saved Tutorial");
                yield return Wait(()=>{_round=FindFirstObjectByType<TrialController>();return _round!=null&&_round.IsPaused&&!RunCheckpointSession.HasPending&&!RunCheckpointSession.Restoring;},"Tutorial world restores into pause");
                Require(RunCheckpointSession.LastError==null,"Tutorial restore succeeds: "+RunCheckpointSession.LastError);
                Require(Tutorial.Step==3&&Tutorial.Target!=null,"Lesson and its existing EXP target survive save/load");
                Require(FindObjectsByType<Exp>(FindObjectsSortMode.None).Count(e=>e.Key=="Exp80")==expCount,"Resume preserves the EXP pickup count without duplication");
                yield return WaitForSceneReveal();yield return PressEscape();
            }
            if(Tutorial.Target!=null)
                yield return TutorialWalk(()=>Tutorial.Target!=null?Tutorial.Target.transform.position:_round.GlobalConfig.GlobalPlayer.transform.position,
                    ()=>Time.timeScale<=0||Tutorial.Step!=3,12);
            yield return Wait(()=>FindFirstObjectByType<UpgradeSkillPanel>().IsVisible,"Collecting EXP opens real skill choices");
            yield return null;
            var choice=FindFirstObjectByType<UpgradeSkillPanel>().GetComponentsInChildren<Button>().First(CanClick);
            yield return MouseClick(choice,"Mouse chooses an actual level upgrade");
            yield return Wait(()=>Tutorial.Step==4,"Upgrade selection advances the lesson");
            yield return Wait(()=>Tutorial.Target!=null,"Tutorial chest appears");
            Require(Vector3.Distance(Tutorial.Target.transform.position,_round.GlobalConfig.GlobalPlayer.transform.position)<3.5f,"Guided chest is nearby, not moved to the eight-metre enemy spawn ring");
            int gold=_round.GlobalConfig.CurrentGetGold;
            yield return TutorialWalk(()=>Tutorial.Target!=null?Tutorial.Target.transform.position:_round.GlobalConfig.GlobalPlayer.transform.position,()=>Tutorial.Step==5,12);
            Require(_round.GlobalConfig.CurrentGetGold==gold+50,$"Touching the guided chest awards exactly 50 gold: {gold} → {_round.GlobalConfig.CurrentGetGold}");
            yield return PressEscape();Require(_round.IsPaused,"Escape opens the actual pause/skills panel");
            yield return null;Require(Tutorial.Step==5,"Opening pause alone does not complete the pause/resume lesson");
            yield return PressEscape();yield return Wait(()=>Tutorial.Step==6,"Resuming completes the pause lesson");
            Require(!_round.IsEnded,"Completing input lessons still waits for the visible Finish button");
            yield return CaptureFrame("tutorial-"+hero+"-ready");
            yield return MouseClick(GameObject.Find("TutorialFinish").GetComponent<Button>(),"Mouse finishes Tutorial");
            yield return Wait(()=>Visible("GameWin"),"Tutorial victory is shown");
            Require(CampaignProgress.IsUnlocked(Levels[1]),"Tutorial victory unlocks stage 2");
            Require(FindFirstObjectByType<EndlessBossEnemy>()==null,"No boss is spawned at Tutorial completion");
            _round.ExitToMainMenu();yield return WaitForMenu();
        }
        IEnumerator TutorialWalk(Func<Vector3> target,Func<bool> done,float timeout)
        {
            float until=Time.realtimeSinceStartup+timeout;
            while(!done()&&Time.realtimeSinceStartup<until)
            {
                Vector3 offset=target()-_round.GlobalConfig.GlobalPlayer.transform.position;
                var keys=new System.Collections.Generic.List<Key>();
                if(offset.x>.12f)keys.Add(Key.D);else if(offset.x<-.12f)keys.Add(Key.A);
                if(offset.y>.12f)keys.Add(Key.W);else if(offset.y<-.12f)keys.Add(Key.S);
                InputSystem.QueueStateEvent(_keyboard,new KeyboardState(keys.ToArray()));yield return null;
            }
            InputSystem.QueueStateEvent(_keyboard,new KeyboardState());yield return null;
            Require(done(),"Keyboard movement reaches the current guided target");
        }
    }
}
