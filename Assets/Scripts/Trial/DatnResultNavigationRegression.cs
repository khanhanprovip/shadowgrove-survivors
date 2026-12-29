using System.Collections;
using System.Linq;
using DATN.Modes;
using RGame.RoguelikeKit;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace DATN.Trial
{
    // Opt-in QA coverage for the Input System UI module and result navigation.
    public sealed partial class DatnRegression
    {
        void CheckResultGold(int expected)
        {
            var plate=GameObject.Find("TrialResultSummary").transform.Find("Forest_ResultPanel/Eclipse_RunGoldPlate");
            Require(plate!=null,"Run result contains a separate earned-gold summary");
            Require(plate.Find("Value").GetComponent<TMP_Text>().text==expected.ToString(),"Result gold is the actual full run earnings, including banked boss rewards");
            Require(plate.Find("Coin").GetComponent<Image>().sprite==DATN.UI.ForestUI.Art("CurrencyCoin"),"Result uses the shared game currency icon");
            Canvas.ForceUpdateCanvases();
            var card=(RectTransform)plate.parent;
            var result=GameObject.Find(Visible("GameWin")?"GameWin":"GameOver");
            foreach(var action in result.GetComponentsInChildren<Button>())
            {
                PanelContains((RectTransform)action.transform,card,"Result action stays inside its summary frame: "+action.name);
                var buttonCorners=new Vector3[4];var goldCorners=new Vector3[4];
                ((RectTransform)action.transform).GetWorldCorners(buttonCorners);((RectTransform)plate).GetWorldCorners(goldCorners);
                Require(buttonCorners[1].y<goldCorners[0].y,"Result action leaves a clear gap below the gold summary: "+action.name);
            }
        }
        private Mouse _resultNavigationMouse;

        IEnumerator CheckResultNavigation()
        {
            _resultNavigationMouse = InputSystem.AddDevice<Mouse>("DATN Result QA Mouse");
            // Native desktop input can otherwise merge with the synthetic UI
            // pointer while the user works in another window. Scope isolation
            // to this opt-in Player test, and restore every device afterwards.
            var nativeDevices=InputSystem.devices.Where(d=>d.native&&d.enabled&&(d is Mouse||d is Keyboard)).ToArray();
            foreach(var device in nativeDevices)InputSystem.DisableDevice(device);
            try
            {
                yield return CheckMouseInput();
                yield return CheckCampaignVictoryMainMenu();
                yield return CheckCampaignVictoryMainMenu(true);
                yield return CheckDefeatRestarts();
                yield return CheckBossRushDefeatExit();
            }
            finally
            {
                foreach(var device in nativeDevices)if(device.added)InputSystem.EnableDevice(device);
                if (_resultNavigationMouse != null && _resultNavigationMouse.added)
                    InputSystem.RemoveDevice(_resultNavigationMouse);
                _resultNavigationMouse = null;
            }
        }

        IEnumerator CheckMouseInput()
        {
            yield return Wait(() => FindFirstObjectByType<UIMainMenu>() != null && EventSystem.current != null,
                "Main menu is ready for queued mouse input");
            Require(_resultNavigationMouse != null && _resultNavigationMouse.added,
                "QA mouse is registered with the Input System");
            Require(EventSystem.current.currentInputModule is InputSystemUIInputModule,
                "Active EventSystem uses InputSystemUIInputModule");

            var menu = FindFirstObjectByType<UIMainMenu>();
            yield return MouseClick(ButtonIn(menu, "ButtonSetting"), "Mouse opens Settings");
            yield return Wait(() => FindFirstObjectByType<SettingPanel>() != null,
                "Queued mouse click opens Settings through the configured UI input module");
            var settings = FindFirstObjectByType<SettingPanel>();
            yield return CaptureFrame("mouse-before-settings-close");
            yield return MouseClick(ButtonIn(settings, "Button Close"), "Mouse closes Settings");
            yield return Wait(() => FindFirstObjectByType<SettingPanel>() == null,
                "Queued mouse click closes Settings");

            menu = FindFirstObjectByType<UIMainMenu>();
            yield return MouseClick(ButtonIn(menu, "ButtonNewGame"), "Mouse opens Character Select");
            yield return Wait(() => FindFirstObjectByType<CharacterSelectPanel>() != null,
                "New Game opens Character Select through mouse input");
            var characters = FindFirstObjectByType<CharacterSelectPanel>();
            var rowan = characters.GetComponentsInChildren<CharacterItem>().Single(item =>
                item.GetComponentsInChildren<TMP_Text>().Any(label => label.text == "Rowan"));
            yield return MouseClick(rowan.GetComponent<Button>(), "Mouse selects Rowan");
            Require(rowan.IsSelected, "Queued mouse click selects Rowan");
            yield return MouseClick(ButtonIn(characters, "ButtonConfirm"), "Mouse confirms Rowan");
            yield return Wait(() => FindFirstObjectByType<LevelSelectPanel>() != null,
                "Character Confirm opens Level Select through mouse input");

            var levels = FindFirstObjectByType<LevelSelectPanel>();
            var trial = levels.GetComponentsInChildren<LevelItem>().Single(
                item => item.Config.name == "TrialLevel");
            yield return MouseClick(trial.GetComponent<Button>(), "Mouse selects Trial Forest");
            yield return MouseClick(ButtonIn(levels, "ButtonConfirm"), "Mouse confirms Trial Forest");
            yield return Wait(() => GameObject.Find("Forest_Lobby") != null,
                "Level Confirm opens the lobby through mouse input");

            var lobby = GameObject.Find("Forest_Lobby").transform;
            yield return MouseClick(ButtonIn(lobby, "LobbyBackBtn"), "Mouse uses Lobby Back");
            yield return Wait(() => GameObject.Find("Forest_Lobby") == null &&
                                    FindFirstObjectByType<LevelSelectPanel>() != null,
                "Lobby Back returns to Level Select");
            yield return MouseClick(ButtonIn(FindFirstObjectByType<LevelSelectPanel>(), "ButtonBack"),
                "Mouse uses Level Back");
            yield return Wait(() => FindFirstObjectByType<LevelSelectPanel>() == null &&
                                    FindFirstObjectByType<CharacterSelectPanel>() != null,
                "Level Back returns to Character Select");
            yield return MouseClick(ButtonIn(FindFirstObjectByType<CharacterSelectPanel>(), "ButtonBack"),
                "Mouse uses Character Back");
            yield return Wait(() => FindFirstObjectByType<CharacterSelectPanel>() == null &&
                                    FindFirstObjectByType<UIMainMenu>() != null,
                "Character Back returns to the main menu");
        }

        private IEnumerator CheckCampaignVictoryMainMenu(bool restart = false)
        {
            var wallet = Resources.FindObjectsOfTypeAll<AttributeSO>().Single(asset => asset.name == "AttributeSO");
            int walletBefore = wallet.GoldCount;

            yield return EnterRound(2, "Kael");
            ExpansionBot();

            var director = FindFirstObjectByType<EndlessBossDirector>();
            Require(director != null && director.HasSurvivalBoss,
                "Campaign victory fixture is a configured final-boss stage");
            // Campaign results require the final real boss death. Inject only the
            // ordinary-survival milestones; the old match-clock-only shortcut is obsolete.
            for(int encounter=1;encounter<=CampaignRules.BossCount;encounter++)
            {
                ExpansionBot();
                yield return AdvanceResultCampaignBoss(encounter);
                yield return FinishFiniteBoss(director,"Result navigation campaign boss "+encounter);
                Require(director.DefeatedCount==encounter,"Campaign outcome records real boss defeat "+encounter);
            }
            yield return Wait(() => Visible("GameWin"), "Campaign boss victory result is visible");
            int runGold = _round.GlobalConfig.CurrentGetGold;
            CheckResultGold(runGold);
            yield return CaptureFrame("victory-gold-summary");
            int expectedWallet = walletBefore + runGold;
            Require(runGold >= 500, $"Campaign boss earns round gold ({runGold})");
            Require(wallet.GoldCount == expectedWallet && _round.GlobalConfig.UnbankedGold == 0,
                "Victory result banks the campaign run earnings once");

            if(restart)
            {
                var wonPlayer=_round.GlobalConfig.GlobalPlayer;
                yield return MouseClick(ButtonIn(GameObject.Find("GameWin").transform,"RestartBtn"),"Mouse requests victory Restart");
                yield return ConfirmResultRestart("GameWin");
                yield return Wait(()=>
                {
                    _round=FindFirstObjectByType<TrialController>();
                    return _round!=null&&_round.GlobalConfig.GlobalPlayer!=null&&_round.GlobalConfig.GlobalPlayer!=wonPlayer;
                },"Confirmed victory Restart creates a fresh survivor");
                Require(!_round.IsEnded&&!Visible("GameWin")&&_round.MatchSeconds<1f&&_round.GlobalConfig.CurrentGetKill==0&&
                    wallet.GoldCount==expectedWallet,"Victory Restart clears the attempt without duplicate gold");
                _round.ExitToMainMenu();yield return WaitForMenu();
                yield break;
            }

            var exit = ButtonIn(GameObject.Find("GameWin").transform, "ExitBtn");
            yield return MouseClick(exit, "Mouse exits from the victory result");
            yield return WaitForMenu();
            Require(_round == null && FindFirstObjectByType<UIMainMenu>() != null && Time.timeScale == 1f,
                "Victory Main Menu button tears down the run and returns to the menu");
            Require(wallet.GoldCount == expectedWallet,
                "Victory Main Menu action does not bank the same run earnings a second time");
        }

        private IEnumerator CheckDefeatRestarts()
        {
            foreach(int stageIndex in new[]{0,1,2,8})
            {
                yield return EnterRound(stageIndex,"Lyra");
                if(stageIndex==2)
                {
                    _round.GlobalConfig.GlobalPlayer.GetComponent<StarterWeaponProfile>().Range=0;
                    _round.PlayerStat.ModifyValue("HP",100000,true);
                    _round.PlayerStat.ModifyValue("HP",100000);
                    yield return AdvanceResultCampaignBoss(1);
                    var director=FindFirstObjectByType<EndlessBossDirector>();
                    yield return Wait(()=>director.ActiveBoss!=null&&!director.ActiveBoss.Entering,"Campaign boss is active before the defeat probe");
                }
                var wallet=Resources.FindObjectsOfTypeAll<AttributeSO>().Single(x=>x.name=="AttributeSO");
                int expectedGold=wallet.GoldCount+_round.GlobalConfig.UnbankedGold;
                var oldPlayer=_round.GlobalConfig.GlobalPlayer;
                _round.PlayerStat.ModifyValue("HP",1-_round.PlayerStat.GetValue("HP"));
                _round.PlayerStat.ModifyValue("Armor",-50-_round.PlayerStat.GetValue("Armor"));
                oldPlayer.GetComponentInChildren<PlayerHit>().OnHit(1000000);
                yield return Wait(()=>Visible("GameOver"),Levels[stageIndex]+" reaches defeat through real PlayerHit");
                CheckResultGold(_round.GlobalConfig.CurrentGetGold);
                Require(!Visible("GameWin")&&_round.PlayerStat.GetValue("HP")==0,Levels[stageIndex]+" shows defeat without a victory overlay");
                yield return CaptureFrame("defeat-restart-"+Levels[stageIndex]);
                yield return MouseClick(ButtonIn(GameObject.Find("GameOver").transform,"RestartBtn"),"Mouse restarts defeat in "+Levels[stageIndex]);
                yield return ConfirmResultRestart("GameOver");
                yield return Wait(()=>
                {
                    _round=FindFirstObjectByType<TrialController>();
                    return _round!=null&&_round.GlobalConfig.GlobalPlayer!=null&&_round.GlobalConfig.GlobalPlayer!=oldPlayer;
                },Levels[stageIndex]+" defeat Restart creates a fresh survivor");
                Require(!_round.IsEnded&&_round.PlayerStat.GetValue("HP")>0&&_round.PlayerStat.GetValue("Level")==1&&
                    _round.PlayerStat.GetValue("Exp")==0&&_round.GlobalConfig.CurrentGetKill==0&&_round.MatchSeconds<1f&&
                    !Visible("GameOver")&&!Visible("GameWin"),Levels[stageIndex]+" defeat Restart clears the previous attempt before new kills");
                Require(wallet.GoldCount==expectedGold,Levels[stageIndex]+" defeat Restart does not bank the same earnings twice");
                _round.ExitToMainMenu();yield return WaitForMenu();
            }
        }

        private IEnumerator CheckBossRushDefeatExit()
        {
            var wallet = Resources.FindObjectsOfTypeAll<AttributeSO>().Single(asset => asset.name == "AttributeSO");
            int walletBefore = wallet.GoldCount;

            yield return EnterRound(9, "Kael");
            Require(_selection.SelectLevelSO.GameMode.ModeId == GameModeId.BossRush,
                "Defeat fixture is Stage 10 Boss Rush");
            var global = _round.GlobalConfig;
            global.CurrentGetGold += 37; // Isolated fixture earnings expose duplicate result banking.
            int runGold = global.CurrentGetGold;
            int expectedWallet = walletBefore + runGold;

            _round.PlayerStat.ModifyValue("HP", 1 - _round.PlayerStat.GetValue("HP"));
            _round.PlayerStat.ModifyValue("Armor", -50 - _round.PlayerStat.GetValue("Armor"));
            global.GlobalPlayer.GetComponentInChildren<PlayerHit>().OnHit(1000000);
            Require(_round.PlayerStat.GetValue("HP") == 0,
                "Boss Rush defeat uses the real player hit and death path");
            yield return Wait(() => Visible("GameOver"), "Boss Rush defeat result is visible");
            CheckResultGold(runGold);
            yield return CaptureFrame("boss-rush-defeat-gold-summary");
            Require(wallet.GoldCount == expectedWallet && global.UnbankedGold == 0,
                "Boss Rush defeat result banks its earned gold once");

            var defeatedPlayer=global.GlobalPlayer;
            yield return MouseClick(ButtonIn(GameObject.Find("GameOver").transform,"RestartBtn"),"Mouse restarts Boss Rush after defeat");
            yield return ConfirmResultRestart("GameOver");
            yield return Wait(()=>
            {
                _round=FindFirstObjectByType<TrialController>();
                return _round!=null&&_round.GlobalConfig.GlobalPlayer!=null&&_round.GlobalConfig.GlobalPlayer!=defeatedPlayer&&_round.PlayerStat.GetValue("Level")==11;
            },"Boss Rush defeat Restart creates a fresh survivor with ten starting levels");
            Require(wallet.GoldCount==expectedWallet&&_round.GlobalConfig.CurrentGetKill==0&&!_round.IsEnded&&
                !Visible("GameOver")&&!Visible("GameWin"),"Boss Rush Restart clears result state and does not duplicate earned gold");
            int choicesBefore=_upgradeCount;
            float setupDeadline=Time.realtimeSinceStartup+45;
            while(FindFirstObjectByType<EndlessBossEnemy>()==null&&Time.realtimeSinceStartup<setupDeadline)
            {
                if(Time.timeScale<=0)PickUpgradeOrTreasure();
                yield return null;
            }
            Require(_upgradeCount-choicesBefore==10&&FindFirstObjectByType<EndlessBossEnemy>()!=null,
                "Restarted Boss Rush resolves exactly ten fresh upgrade choices before its boss");
            global=_round.GlobalConfig;
            global.CurrentGetGold+=37;
            expectedWallet=wallet.GoldCount+global.UnbankedGold;
            _round.PlayerStat.ModifyValue("HP",1-_round.PlayerStat.GetValue("HP"));
            _round.PlayerStat.ModifyValue("Armor",-50-_round.PlayerStat.GetValue("Armor"));
            global.GlobalPlayer.GetComponentInChildren<PlayerHit>().OnHit(1000000);
            yield return Wait(()=>Visible("GameOver"),"Restarted Boss Rush also reaches its defeat result");
            Require(wallet.GoldCount==expectedWallet&&global.UnbankedGold==0,"Restarted Boss Rush banks only its own earnings");

            var exit = ButtonIn(GameObject.Find("GameOver").transform, "ExitBtn");
            yield return MouseClick(exit, "Mouse exits from the Boss Rush defeat result");
            yield return WaitForMenu();
            Require(_round == null && FindFirstObjectByType<UIMainMenu>() != null && Time.timeScale == 1f,
                "Boss Rush defeat Exit button tears down the run and returns to the menu");
            Require(wallet.GoldCount == expectedWallet,
                "Boss Rush defeat Exit action does not bank the same run earnings a second time");
        }

        private IEnumerator ConfirmResultRestart(string resultPanel)
        {
            var oldPlayer=_round.GlobalConfig.GlobalPlayer;
            yield return Wait(()=>DATN.UI.ConfirmationDialog.IsOpen,"Result Restart opens a confirmation");
            yield return MouseClick(ButtonIn(GameObject.Find("ConfirmationDialog").transform,"CancelButton"),"Mouse cancels result Restart");
            Require(!DATN.UI.ConfirmationDialog.IsOpen&&Visible(resultPanel)&&_round.GlobalConfig.GlobalPlayer==oldPlayer,
                "Cancelling Restart preserves the existing result and player");
            yield return MouseClick(ButtonIn(GameObject.Find(resultPanel).transform,"RestartBtn"),"Mouse reopens result Restart");
            yield return Wait(()=>DATN.UI.ConfirmationDialog.IsOpen,"Result Restart confirmation reopens");
            var confirm=ButtonIn(GameObject.Find("ConfirmationDialog").transform,"ConfirmButton");
            yield return WaitForUiButton(confirm,"Result confirmation layout and its real pointer target are ready before capture");
            // New overlay canvases and TMP glyphs need a completed render before
            // their screenshot can be evidence of the visible dialog.
            yield return null;yield return null;
            Canvas.ForceUpdateCanvases();
            yield return CaptureFrame("restart-confirmation-"+resultPanel+"-"+Time.frameCount);
            yield return MouseClick(ButtonIn(GameObject.Find("ConfirmationDialog").transform,"ConfirmButton"),"Mouse confirms result Restart");
        }

        private IEnumerator AdvanceResultCampaignBoss(int encounter)
        {
            yield return WaitForSceneReveal();
            // The final reward card can still be visible after PendingChoices becomes
            // zero. Finish that real choice before asking the round to pause.
            var levels=FindFirstObjectByType<LevelManager>();
            float choiceDeadline=Time.realtimeSinceStartup+15;
            while((levels.PendingChoices>0||levels.HasOpenChoice)&&!_round.IsEnded&&Time.realtimeSinceStartup<choiceDeadline)
            {
                if(Time.timeScale<=0)PickUpgradeOrTreasure();
                yield return null;
            }
            Require(levels.PendingChoices==0&&!levels.HasOpenChoice,"Campaign result fixture resolves every boss reward card before the next milestone");
            _round.Pause();
            Require(_round.IsPaused,"Campaign result fixture pauses before milestone injection");
            _round.RestoreSurvivalClock(encounter*CampaignRules.BossInterval-.02f);
            _round.Resume();
            var director=FindFirstObjectByType<EndlessBossDirector>();
            yield return Wait(()=>director.ActiveBoss!=null&&!director.ActiveBoss.Entering,
                "Ordinary-survival clock starts campaign boss "+encounter);
            Require(Mathf.Abs(_round.SurvivalSeconds-encounter*CampaignRules.BossInterval)<.025f,
                "Campaign result fixture freezes the real survival clock at milestone "+encounter);
        }

        private IEnumerator MouseClick(Button button, string step)
        {
            // Opening a panel can move its serialized controls during LateUpdate.
            // Follow the actual button until both layout and the UI module agree,
            // rather than pressing a cached position from the previous layout.
            var module=EventSystem.current.currentInputModule as InputSystemUIInputModule;
            Require(module!=null,step+" retains the Input System UI module");
            Vector2 position=PointerAt(button).position,previous=position;
            float deadline=Time.realtimeSinceStartup+10,stableSince=Time.realtimeSinceStartup;
            bool ready=false;
            while(Time.realtimeSinceStartup<deadline)
            {
                Canvas.ForceUpdateCanvases();
                position=PointerAt(button).position;
                if(Vector2.Distance(position,previous)>.25f||!CanClick(button))stableSince=Time.realtimeSinceStartup;
                previous=position;
                InputSystem.QueueStateEvent(_resultNavigationMouse,new MouseState{position=position});
                yield return null;
                var actual=module.GetLastRaycastResult(_resultNavigationMouse.deviceId);
                bool onButton=actual.gameObject!=null&&ExecuteEvents.GetEventHandler<IPointerClickHandler>(actual.gameObject)==button.gameObject;
                if(onButton&&CanClick(button)&&Vector2.Distance(PointerAt(button).position,position)<=.25f&&Time.realtimeSinceStartup-stableSince>=.25f)
                {ready=true;break;}
            }
            Require(ready,step+" has a stable button and a matching real UI-module raycast before pressing");
            Record("INFO",$"{step}: button={button.name}, position={position}, screen={Screen.width}x{Screen.height}");
            InputSystem.QueueStateEvent(_resultNavigationMouse,
                new MouseState { position = position }.WithButton(MouseButton.Left));
            yield return new WaitForSecondsRealtime(.08f);
            var hit=module!=null?module.GetLastRaycastResult(_resultNavigationMouse.deviceId):default;
            Record("INFO",$"{step} down: currentMouse={Mouse.current?.name}, position={_resultNavigationMouse.position.ReadValue()}, pressed={_resultNavigationMouse.leftButton.isPressed}, hit={hit.gameObject?.name}");
            Require(Mouse.current==_resultNavigationMouse,step+" is delivered by the isolated QA mouse");
            InputSystem.QueueStateEvent(_resultNavigationMouse, new MouseState { position = position });
            yield return new WaitForSecondsRealtime(.08f);
        }
    }
}
