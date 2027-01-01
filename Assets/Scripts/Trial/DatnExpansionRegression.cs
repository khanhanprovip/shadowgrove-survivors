using System;
using System.Collections;
using System.Linq;
using DATN.Modes;
using DATN.UI;
using RGame.RoguelikeKit;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;
namespace DATN.Trial
{
    public sealed partial class DatnRegression
    {
        [Serializable] sealed class ExpansionSettingsExpected {public float master;public bool damage;public string language;}
        string ExpansionSettingsFixture=>System.IO.Path.Combine(Environment.GetEnvironmentVariable("DATN_TEST_PROFILE_DIR"),"qa-settings-expected.json");
        IEnumerator CheckExpansionSettingsRead()
        {
            var expected=JsonUtility.FromJson<ExpansionSettingsExpected>(System.IO.File.ReadAllText(ExpansionSettingsFixture));
            var model=Resources.FindObjectsOfTypeAll<SettingsSO>().Single(s=>s.name=="Settings");
            Require(Mathf.Abs(model.MasterVolume-expected.master)<.001f&&model.IsShowDamage==expected.damage,"New native process reloads volume and damage settings changed in-match");
            Require(DATN.Localization.LanguageManager.GetCurrentCode()==expected.language,"New native process reloads the selected language");
            Click(ButtonIn(FindFirstObjectByType<UIMainMenu>(),"ButtonSetting"));
            yield return Wait(()=>FindFirstObjectByType<SettingPanel>()!=null,"Menu settings opens with persisted in-game values");yield return null;
            Require(FindFirstObjectByType<SettingPanel>().GetComponentsInChildren<TMP_Dropdown>().Length==4,"Menu settings uses the same four dropdowns");
            yield return CaptureFrame("settings-persisted-after-restart");
        }
        void ExpansionBot()
        {
            // Keep the survival fixture below integer modifier overflow (value * 10000).
            _round.PlayerStat.ModifyValue("HP",10000-_round.PlayerStat.GetMaxValue("HP"),true);
            _round.PlayerStat.ModifyValue("HP",10000-_round.PlayerStat.GetValue("HP"));
            _round.GlobalConfig.GlobalPlayer.GetComponent<StarterWeaponProfile>().Range=0;
            // Isolate milestone timing from incidental weapon kills in this QA profile.
            foreach(var skill in FindFirstObjectByType<SkillManager>().OwnedSkills)
                if(skill.CurrentCD!=null)skill.CurrentCD.Value=100000;
        }
        void ExpansionStep(float scale=18)
        {ExpansionBot();if(Time.timeScale<=0)PickUpgradeOrTreasure();else {Time.timeScale=scale;Time.fixedDeltaTime=.02f*scale;}}
        IEnumerator KillExpansionBoss()
        {
            var director=FindFirstObjectByType<EndlessBossDirector>();var boss=director.ActiveBoss;
            Require(boss!=null&&!boss.Entering,"Real boss is damageable before the finishing hit");
            boss.MyHit.Hit(boss.StatRuntime.GetValue("HP")+1);float until=Time.realtimeSinceStartup+20;
            while(director.ActiveBoss!=null&&Time.realtimeSinceStartup<until){ExpansionStep(8);yield return null;}
            Require(director.ActiveBoss==null,"Boss death finishes and returns the actor");
            Require(FindObjectsByType<BossMinion>(FindObjectsSortMode.None).Length==0,"Boss death clears every summoned servant");
        }
        IEnumerator CheckExpansionCampaign()
        {
            Require(CampaignProgress.HighestUnlocked==0,"Fresh profile starts with only stage one unlocked");
            Require(!CampaignProgress.IsUnlocked(Levels[1])&&!CampaignProgress.IsUnlocked(Levels[9]),"Stage two and Boss Rush are initially locked");
            yield return CheckTutorial();
            yield return EnterRound(1,"Rowan",true);ExpansionBot();
            var configurations=Resources.FindObjectsOfTypeAll<LevelConfigSO>().Where(x=>Levels.Contains(x.name)).ToArray();
            Require(configurations.Length==10,"All ten actual stage configurations are available");
            for(int i=0;i<10;i++)
            {
                var mode=configurations.Single(x=>x.name==Levels[i]).GameMode;
                Require(mode.ModeId==(i==0?GameModeId.Tutorial:i<8?GameModeId.Survival:i==8?GameModeId.Endless:GameModeId.BossRush),"Stage mode migration: "+Levels[i]);
                if(i>0&&i<8)Require(mode.CampaignProgression&&mode.Duration==300&&mode.FinalBossKind==CampaignRules.BossKinds[i],"Campaign stage has five minutes and its own final boss: "+Levels[i]);
            }
            float deadline=Time.realtimeSinceStartup+350;
            for(int encounter=0;encounter<CampaignRules.BossCount;encounter++)
            {
                var director=FindFirstObjectByType<EndlessBossDirector>();
                while(director.ActiveBoss==null&&Time.realtimeSinceStartup<deadline){ExpansionStep();yield return null;}
                Require(director.ActiveBoss!=null,"Real simulated survival clock reaches boss milestone "+(encounter+1));
                var boss=director.ActiveBoss;
                while(boss.Entering&&Time.realtimeSinceStartup<deadline){ExpansionStep(8);yield return null;}
                Require(Mathf.Abs(_round.SurvivalSeconds-(encounter+1)*300)<.02f,"Survival clock stops exactly at minute "+((encounter+1)*5));
                Require(boss.MaxHealth==new[]{600,780,1014}[encounter]&&boss.StatRuntime.GetValue("Attack")==new[]{30,39,51}[encounter],"Campaign boss HP and attack grow by thirty percent");
                Require(boss.GetComponent<BossBrain>().Kind==CampaignRules.BossKinds[1],"The stage repeats its own boss instead of rotating kinds");
                float frozen=_round.SurvivalSeconds, match=_round.MatchSeconds;float observe=Time.time+6;
                while(Time.time<observe&&Time.realtimeSinceStartup<deadline){ExpansionStep(8);yield return null;}
                Require(_round.SurvivalSeconds==frozen&&_round.MatchSeconds>match+5,"Boss combat advances match time while excluding it from the five-minute requirement");
                Require(!CampaignProgress.IsUnlocked(Levels[2]),"A boss milestone alone does not unlock stage three");
                if(encounter==0&&boss.GetComponent<BossSummoner>().CanSummon)
                {
                    var summoner=boss.GetComponent<BossSummoner>();
                    while(summoner.SpawnedCount<4&&Time.realtimeSinceStartup<deadline){ExpansionStep(8);yield return null;}
                    var minions=FindObjectsByType<BossMinion>(FindObjectsSortMode.None);
                    Require(minions.Length>=4,"Summoner continues every fifteen seconds beyond the former three-servant limit");
                    Require(minions.All(m=>m.Owner==boss&&m.SpawnHealth==60&&m.SpawnAttack==6),"Servants snapshot ten-percent boss HP and twenty-percent attack");
                    Require(FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None).Length<=40,"Summoning respects the shared active enemy cap");
                    int gold=_round.GlobalConfig.CurrentGetGold,exp=_round.PlayerStat.GetValue("Exp");
                    var minion=minions[0].GetComponent<BaseEnemy>();minion.MyHit.Hit(minion.StatRuntime.GetValue("HP")+1);
                    while(minion.gameObject.activeSelf&&Time.realtimeSinceStartup<deadline){ExpansionStep(8);yield return null;}
                    Require(_round.GlobalConfig.CurrentGetGold==gold&&_round.PlayerStat.GetValue("Exp")==exp,"Summoned servant deaths do not farm gold or EXP");
                    Time.timeScale=1;var dash=_round.GlobalConfig.GlobalPlayer.GetComponent<SurvivorDash>();
                    Require(dash.TryStartDash(Vector2.right),"Dash starts before a mid-dash checkpoint fixture");_round.Pause();
                    yield return RoundTripCurrentRun("campaign-restored-minions-and-dash");
                    director=FindFirstObjectByType<EndlessBossDirector>();boss=director.ActiveBoss;
                    Require(_round.SurvivalSeconds==frozen&&FindObjectsByType<BossMinion>(FindObjectsSortMode.None).Length>=3,"Checkpoint restores combat-excluded time and all on-field minions");
                    Require(FindObjectsByType<BossMinion>(FindObjectsSortMode.None).All(m=>m.Owner==boss),"Restored servants retain their exact boss owner");
                    Require(_round.GlobalConfig.GlobalPlayer.GetComponent<SurvivorDash>().Energy<100&&_round.GlobalConfig.GlobalPlayer.GetComponent<SurvivorDash>().IsDashing,"Checkpoint preserves spent energy and paused mid-dash movement");
                    _round.Resume();
                }
                yield return CaptureFrame("campaign-boss-"+encounter);yield return KillExpansionBoss();
            }
            yield return Wait(()=>Visible("GameWin"),"Final boss victory completes the five-minute stage");
            Require(_round.SurvivalSeconds==300&&CampaignProgress.HighestUnlocked==2,"Only completing stage two unlocks stage three");
            CampaignProgress.Reload();Require(CampaignProgress.HighestUnlocked==2,"Unlock progress is durable on disk");
            yield return CaptureFrame("campaign-victory-unlock");
        }
        IEnumerator CheckExpansionEndless()
        {
            Require(CampaignProgress.UnlockThrough(8),"Isolated fixture grants access through Endless, not Boss Rush");
            yield return EnterRound(8,"Lyra");ExpansionBot();float deadline=Time.realtimeSinceStartup+350;
            bool remainedLocked=true;
            while(_round.SurvivalSeconds<1200&&Time.realtimeSinceStartup<deadline)
            {
                remainedLocked&=!CampaignProgress.IsUnlocked(Levels[9]);
                var director=FindFirstObjectByType<EndlessBossDirector>();
                if(director.ActiveBoss!=null&&!director.ActiveBoss.Entering){yield return KillExpansionBoss();}
                else{ExpansionStep();yield return null;}
            }
            Require(remainedLocked,"Boss Rush remains locked before twenty combat-excluded minutes");
            Require(_round.SurvivalSeconds>=1200&&CampaignProgress.HighestUnlocked==9,"Twenty real simulated ordinary minutes unlock Boss Rush");
            Require(!_round.IsEnded&&!Visible("GameWin"),"Unlocking Boss Rush does not finish Endless");
            _round.Pause();yield return CaptureFrame("endless-twenty-minute-unlock");
            _round.ExitToMainMenu();yield return WaitForMenu();
        }
        IEnumerator CheckExpansionDash()
        {
            var hardware=InputSystem.devices.Where(d=>d.native&&d.enabled&&d is Keyboard).ToArray();
            foreach(var device in hardware)InputSystem.DisableDevice(device);
            try
            {
            foreach(string hero in Heroes)
            {
                yield return EnterRound(1,hero);
                var player=_round.GlobalConfig.GlobalPlayer;var dash=player.GetComponent<SurvivorDash>();
                Require(dash!=null,"Real survivor has dash component: "+hero);
                yield return SurvivorDashQa.Run(dash,message=>Require(!message.Contains("FAIL"),message));
                var body=player.GetComponent<Rigidbody2D>();Vector2 start=body.position;
                InputSystem.QueueStateEvent(_keyboard,new KeyboardState(Key.D,Key.Space));yield return null;
                InputSystem.QueueStateEvent(_keyboard,new KeyboardState());
                Require(dash.Energy<=SurvivorDash.MaxEnergy-SurvivorDash.EnergyCost+.01f&&dash.IsDashing,hero+" Space triggers a real dash and spends one of three charges");
                int hp=_round.PlayerStat.GetValue("HP");player.GetComponentInChildren<PlayerHit>().OnHit(100);
                Require(_round.PlayerStat.GetValue("HP")==hp,hero+" first 0.2-second dash window prevents real hit damage");
                _round.Pause();
                var before=new RunCheckpointWorld(_round).Capture();
                if(hero=="Kael")Require(before.dashArrows.Count>0,"Kael checkpoint contains its live forward counter-arrow");
                if(hero=="Lyra")Require(before.dashOrbs.Count>0,"Lyra checkpoint contains its undetonated shadow orb");
                yield return RoundTripCurrentRun("dash-restored-"+hero);
                dash=_round.GlobalConfig.GlobalPlayer.GetComponent<SurvivorDash>();
                Require(Mathf.Abs(dash.Energy-before.dashState.energy)<.001f,"Resume preserves dash energy exactly");
                if(hero=="Kael")Require(FindObjectsByType<DashCounterArrow>(FindObjectsSortMode.None).Length==before.dashArrows.Count,"Resume recreates counter-arrows exactly once");
                if(hero=="Lyra")Require(FindObjectsByType<DashShadowOrb>(FindObjectsSortMode.None).Length==before.dashOrbs.Count,"Resume recreates undetonated orbs exactly once");
                _round.Resume();yield return new WaitForSeconds(.32f);
                Vector2 moved=_round.GlobalConfig.GlobalPlayer.GetComponent<Rigidbody2D>().position-start;
                Require(hero=="Kael"?moved.x<-3.5f:moved.x>1.7f,hero+" dash travels in its actual forward/backward direction");
                Require(!dash.IsDamageImmune,hero+" dash immunity expires instead of becoming permanent");
                Require(dash.TryStartDash(Vector2.up),"Second dash is affordable before recharge");
                yield return new WaitForSeconds(.28f);
                Require(dash.TryStartDash(Vector2.up),"Third dash is affordable from a full three-charge reserve");
                yield return new WaitForSeconds(.28f);
                Require(dash.AvailableCharges==0,"Three rapid dashes consume every available charge");
                Require(!dash.TryStartDash(Vector2.up),"Insufficient energy blocks repeated dash use");
                yield return new WaitForSeconds(8f);
                Require(dash.Energy>=99.9f,"Dash energy regenerates to full after the delay");
                Require(dash.AvailableCharges==3,"Full recovery restores exactly three dash charges");
                var chargeImages=GameObject.Find("DashEnergyBar").GetComponentsInChildren<Image>();
                Require(chargeImages.Count(i=>i.name.StartsWith("ChargeTrack"))==3,"Live dash HUD has three separate charge tracks");
                Require(GameObject.Find("EnergyLabel").GetComponent<TMP_Text>().text.Contains("3 / 3"),"HUD shows charges rather than the old 100-energy value");
                yield return CaptureFrame("dash-energy-"+hero);_round.ExitToMainMenu();yield return WaitForMenu();
            }
            }
            finally{foreach(var device in hardware)if(device.added)InputSystem.EnableDevice(device);}
        }
        IEnumerator CheckExpansionProgressRead()
        {
            Require(CampaignProgress.HighestUnlocked==2,"New process reloads the stage-three unlock from the preceding campaign run");
            Click(ButtonIn(FindFirstObjectByType<UIMainMenu>(),"ButtonNewGame"));
            yield return Wait(()=>FindFirstObjectByType<CharacterSelectPanel>()!=null,"Character selection opens for persisted locks");
            yield return Wait(()=>CanClick(ButtonIn(FindFirstObjectByType<CharacterSelectPanel>(),"ButtonConfirm")),"Character confirmation acquires its raycast depth");
            Click(ButtonIn(FindFirstObjectByType<CharacterSelectPanel>(),"ButtonConfirm"));
            yield return Wait(()=>FindFirstObjectByType<LevelSelectPanel>()?.GetComponentsInChildren<LevelItem>().Length==10,"All stage locks are visible after restart");
            yield return new WaitForSecondsRealtime(.4f);
            var items=FindFirstObjectByType<LevelSelectPanel>().GetComponentsInChildren<LevelItem>();
            Require(items.Single(x=>x.Config.name==Levels[2]).GetComponent<Button>().interactable,"Completed stage two makes stage three selectable after restart");
            Require(!items.Single(x=>x.Config.name==Levels[3]).GetComponent<Button>().interactable&&!items.Single(x=>x.Config.name==Levels[9]).GetComponent<Button>().interactable,"Later stages remain unselectable after restart");
            yield return CaptureFrame("progression-locks-after-restart");
        }
        IEnumerator CheckExpansionMigration()
        {
            foreach(int index in new[]{0,1})
            {
                yield return EnterRound(index,"Kael");_round.PlayerStat.ModifyValue("HP",71-_round.PlayerStat.GetValue("HP"));_round.Pause();
                var old=new RunCheckpointWorld(_round).Capture();old.rulesRevision=0;old.survivalSeconds=0;old.dashState=null;old.dashArrows.Clear();old.dashOrbs.Clear();old.skillIconOrder=null;
                old.clock=index==0?50:42;
                var rootFields=old.systems.Single(x=>x.type==typeof(TrialController).FullName).fields;
                rootFields.RemoveAll(x=>x.name=="_survivalSeconds"||x.name=="endlessUnlockGranted"||x.name=="progressRetry");
                rootFields.Single(x=>x.name=="_matchSeconds").value=old.clock.ToString(System.Globalization.CultureInfo.InvariantCulture);
                old.systems.Single(x=>x.type==typeof(EndlessBossDirector).FullName).fields.RemoveAll(x=>x.name=="campaign");
                old.mode=index==0?new System.Collections.Generic.List<RunField>{new RunField{name="_remaining",declaring=typeof(SurvivalMode).FullName,value="40"},new RunField{name="_finished",declaring=typeof(SurvivalMode).FullName,value="False"}}:
                    new System.Collections.Generic.List<RunField>{new RunField{name="_finished",declaring=typeof(KillTargetMode).FullName,value="False"}};
                Require(RunCheckpointStore.Save(old),"Writes isolated legacy-mode migration fixture");
                _round.ExitToMainMenu();yield return WaitForMenu();
                var resume=GameObject.Find("ButtonContinueRun").GetComponent<Button>();yield return Wait(()=>CanClick(resume),"Legacy fixture is resumable through the real menu");Click(resume);
                yield return Wait(()=>{_round=FindFirstObjectByType<TrialController>();return _round!=null&&_round.IsPaused&&!RunCheckpointSession.HasPending;},"Legacy checkpoint resumes into pause with the new rules");
                Require(RunCheckpointSession.LastError==null,"Legacy migration preserves the functional world: "+RunCheckpointSession.LastError);
                Require(_round.IsCampaign&&_round.RunMode is SurvivalMode&&_round.RunModeConfig.Duration==300,"Old short Survival/KillTarget converts to a five-minute campaign");
                Require(Mathf.Abs(_round.SurvivalSeconds-old.clock)<.01f&&_round.PlayerStat.GetValue("HP")==71,"Migration preserves elapsed ordinary time and the saved player HP");
                Require(FindFirstObjectByType<EndlessBossDirector>().IsCampaign,"Migrated director uses one final campaign boss");
                yield return WaitForSceneReveal();yield return CaptureFrame("migrated-legacy-mode-"+index);
                _round.ExitToMainMenu();yield return WaitForMenu();
            }
        }
        IEnumerator CheckFiveMinuteCheckpointMigration()
        {
            yield return EnterRound(1,"Lyra");int expectedGold=_round.GlobalConfig.CurrentGetGold;_round.Pause();
            var old=new RunCheckpointWorld(_round).Capture();old.rulesRevision=1;old.actorColliderRevision=0;old.survivalSeconds=650;old.clock=700;
            old.systems.Single(x=>x.type==typeof(TrialController).FullName).fields.Single(x=>x.name=="_matchSeconds").value="700";
            old.mode.Single(x=>x.name=="_remaining").value="250";
            foreach(var entity in old.entities)foreach(var c in entity.components.Where(c=>c.type==typeof(BoxCollider2D).FullName))
            {c.velocity=Vector3.zero;c.color=new Color(.3f,.44f,0,0);}
            Require(RunCheckpointStore.Save(old),"Writes a revision-one fifteen-minute checkpoint with obsolete actor colliders");
            _round.ExitToMainMenu();yield return WaitForMenu();
            var resume=GameObject.Find("ButtonContinueRun").GetComponent<Button>();yield return Wait(()=>CanClick(resume),"Revision-one save has a clickable Continue button");Click(resume);
            yield return Wait(()=>{_round=FindFirstObjectByType<TrialController>();return _round!=null&&_round.IsPaused&&!RunCheckpointSession.HasPending;},"Revision-one checkpoint restores safely into pause");
            Require(RunCheckpointSession.LastError==null,"Revision-one migration has no restore errors");
            Require(_round.SurvivalSeconds==300&&_round.RunModeConfig.Duration==300,"A long old campaign is clamped to the five-minute milestone");
            var hurt=_round.GlobalConfig.GlobalPlayer.GetComponentInChildren<PlayerHit>().GetComponent<BoxCollider2D>();
            Require(hurt.size.y>.8f&&hurt.offset.y>.3f,"Loading old actor data retains the corrected authored torso hitbox");
            Require(_round.GlobalConfig.CurrentGetGold==expectedGold,"Migration does not grant or remove round gold");
            var endless=new RunCheckpoint{stage=Levels[8],rulesRevision=1,survivalSeconds=1100};
            Require(RunCampaignMigration.Upgrade(endless)&&endless.survivalSeconds==1100,"Revision-two rules preserve existing Endless unlock-clock progress");
            _round.Resume();yield return Wait(()=>FindFirstObjectByType<EndlessBossDirector>().ActiveBoss!=null,"A resumed long campaign proceeds to its final boss instead of granting an immediate win");
            Require(!Visible("GameWin"),"Time alone never completes the migrated campaign before its final boss");
        }
        void ClickExpansionControl(Transform target)
        {
            var pointer=PointerAt(target);var hits=Raycast(pointer);Require(hits.Count>0,"Control receives real raycast: "+target.name);
            var handler=ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject);
            Require(handler==target.gameObject,"Pointer reaches requested control "+target.name+"; actual: "+(handler!=null?handler.name:hits[0].gameObject.name));
            ExecuteEvents.ExecuteHierarchy(hits[0].gameObject,pointer,ExecuteEvents.pointerClickHandler);
        }
        IEnumerator SelectExpansionDropdown(TMP_Dropdown dropdown,int index)
        {
            // Newly created runtime graphics acquire their raycast depth next frame.
            yield return null;
            yield return Wait(()=>{Canvas.ForceUpdateCanvases();var hits=Raycast(PointerAt(dropdown.transform));return hits.Count>0&&ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject)==dropdown.gameObject;},"Dropdown acquires its real canvas raycast depth");
            ClickExpansionControl(dropdown.transform);yield return new WaitForSecondsRealtime(.2f);
            var toggles=dropdown.GetComponentsInChildren<Toggle>().Where(t=>t.gameObject.name.StartsWith("Item ")).ToArray();
            Require(toggles.Length==dropdown.options.Count,"Dropdown exposes every selectable option: "+toggles.Length+" / "+dropdown.options.Count+"; expanded="+dropdown.IsExpanded);
            var toggle=toggles[index];var scroll=toggle.GetComponentInParent<ScrollRect>();
            if(scroll!=null){scroll.verticalNormalizedPosition=toggles.Length<=1?1:1f-index/(toggles.Length-1f);Canvas.ForceUpdateCanvases();yield return null;}
            ClickExpansionControl(toggle.transform);yield return new WaitForSecondsRealtime(.2f);
            Require(dropdown.value==index,"Dropdown selection updates through pointer input");
        }
        IEnumerator CheckExpansionUi()
        {
            yield return EnterRound(1,"Kael");
            var args=Environment.GetCommandLineArgs();int wi=Array.IndexOf(args,"-screen-width"),hi=Array.IndexOf(args,"-screen-height");
            if(wi>=0&&hi>=0)Require(Screen.width==int.Parse(args[wi+1])&&Screen.height==int.Parse(args[hi+1]),"Rendered UI uses the requested native resolution: "+Screen.width+"x"+Screen.height);
            Require(GameObject.Find("GameplayMinimap")!=null,"Gameplay has a visible topology minimap");
            var minimap=FindFirstObjectByType<GameplayMinimapHud>();
            Require(minimap.ShowsWholeStage,"Structured stage minimap covers the complete stage rather than a player crop");
            Click(ButtonIn(minimap,"MinimapExpand"));yield return null;
            Require(minimap.Expanded,"Minimap expands through real pointer input");yield return CaptureFrame("expansion-whole-map");
            Click(ButtonIn(minimap,"MinimapExpand"));yield return null;
            var energyRect=GameObject.Find("DashEnergyBar").GetComponent<RectTransform>();
            var healthPlate=GameObject.Find("Jade_HealthPlate").GetComponent<RectTransform>();
            var health=GameObject.Find("Health").GetComponent<RectTransform>();
            Require(energyRect.anchorMin.y>healthPlate.anchorMin.y&&energyRect.anchorMax.y<health.anchorMin.y,"Energy bar fits inside the health plate with a gap below HP");
            yield return CaptureFrame("expansion-gameplay-minimap-energy");
            yield return CheckMovement();_round.Pause();yield return new WaitForSecondsRealtime(.4f);
            var manager=FindFirstObjectByType<SkillManager>();
            var catalog=(System.Collections.Generic.Dictionary<string,SkillDataSO>)typeof(SkillManager).GetField("_skillDataDictionary",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(manager);
            var mixed=catalog.Values.Where(s=>s.SkillType==SkillType.AttributeSkill&&s.Level==0).Take(3)
                .Concat(catalog.Values.Where(s=>s.SkillType==SkillType.AttackSkill&&s.Level==0&&s.Key!="ToNearestSkill").Take(3)).ToArray();
            Require(mixed.Length==6,"Mixed inventory fixture has three passive and three attack upgrades");
            foreach(var skill in mixed)manager.UpgradeSkill(skill.Key);
            var icons=FindFirstObjectByType<SkillIconPanel>();var expectedOrder=icons.CaptureOrder();
            Require(expectedOrder.Length==7&&expectedOrder.Skip(1).SequenceEqual(mixed.Select(s=>s.Key)),"Mixed attack/passive icons preserve acquisition order");
            var slots=(GameObject[])typeof(SkillIconPanel).GetField("_skillIcons",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(icons);
            for(int i=0;i<7;i++)Require(slots[i].transform.Find("Forest_SkillIcon").GetComponent<Image>().sprite!=null,"HUD fills slot before advancing: "+i);
            Require(slots[0].transform.position.y>slots[6].transform.position.y&&slots[5].transform.position.x>slots[0].transform.position.x,"HUD fills left to right before the second row");
            yield return RoundTripCurrentRun("mixed-inventory-order");
            Require(FindFirstObjectByType<SkillIconPanel>().CaptureOrder().SequenceEqual(expectedOrder),"Mixed HUD icon order survives save/load");
            var pause=GameObject.Find("TrialPausePanel");Click(ButtonIn(pause.transform,"PauseStatsToggleButton"));yield return null;
            var stats=pause.transform.Find("PauseStatsReadout");Require(stats!=null&&stats.gameObject.activeInHierarchy,"Pause shows actual character statistics");
            Require(HasText(stats,"HP")&&stats.GetComponentsInChildren<TMP_Text>().Any(t=>t.text.Contains("%")),"Stats include health and real stat modifiers");
            yield return CaptureFrame("expansion-pause-stats");Click(ButtonIn(pause.transform,"Forest_PauseSettingsButton"));
            yield return Wait(()=>InGameSettingsOverlay.IsOpenFor(_round),"Settings opens while the round remains paused");
            float clock=_round.MatchSeconds,energy=_round.GlobalConfig.GlobalPlayer.GetComponent<SurvivorDash>().Energy;
            var settings=pause.GetComponentInChildren<SettingPanel>();var dropdowns=settings.GetComponentsInChildren<TMP_Dropdown>();
            Require(dropdowns.Length==4,"Discrete settings use four dropdown menus");
            var damage=dropdowns.Single(d=>d.transform.parent.name=="Setting_Item (5)");
            int next=1-damage.value;yield return SelectExpansionDropdown(damage,next);
            var language=dropdowns.Single(d=>d.transform.parent.name=="Setting_Item (6)");
            int originalLanguage=language.value;yield return SelectExpansionDropdown(language,1-originalLanguage);
            yield return new WaitForSecondsRealtime(.4f);yield return CaptureFrame("expansion-settings-other-language");
            yield return SelectExpansionDropdown(language,originalLanguage);yield return new WaitForSecondsRealtime(.4f);
            var slider=settings.GetComponentsInChildren<Slider>().First();
            foreach(var volume in settings.GetComponentsInChildren<Slider>())
                Require(volume.handleRect.rect.height<=volume.GetComponent<RectTransform>().rect.height+1,"Slider handle stays inside its row: "+volume.transform.parent.name);
            var drag=PointerAt(slider.transform);var dragHits=Raycast(drag);
            Require(dragHits.Count>0&&ExecuteEvents.GetEventHandler<IDragHandler>(dragHits[0].gameObject)==slider.gameObject,"Volume slider receives real drag raycasts");
            float oldVolume=slider.value;
            ExecuteEvents.ExecuteHierarchy(dragHits[0].gameObject,drag,ExecuteEvents.pointerDownHandler);
            drag.position+=new Vector2(oldVolume>5?-100:100,0);
            ExecuteEvents.Execute(slider.gameObject,drag,ExecuteEvents.dragHandler);
            ExecuteEvents.Execute(slider.gameObject,drag,ExecuteEvents.pointerUpHandler);yield return null;
            Require(slider.value!=oldVolume,"Dragging volume changes the saved settings model");
            Require(GameObject.Find("DashEnergyBar")==null,"Energy HUD does not cover paused settings");
            Require(_round.IsPaused&&Time.timeScale==0&&_round.MatchSeconds==clock&&Mathf.Abs(_round.GlobalConfig.GlobalPlayer.GetComponent<SurvivorDash>().Energy-energy)<.01f,"In-game settings freezes clocks, energy and gameplay input");
            yield return CaptureFrame("expansion-settings-dropdown");Click(ButtonIn(settings,"ButtonClose"));yield return null;
            Require(!InGameSettingsOverlay.IsOpen&&_round.IsPaused,"Closing settings returns to pause without resuming");
            _round.Resume();yield return new WaitForSeconds(.1f);_round.ExitToMainMenu();yield return WaitForMenu();
            var model=Resources.FindObjectsOfTypeAll<SettingsSO>().Single(s=>s.name=="Settings");
            System.IO.File.WriteAllText(ExpansionSettingsFixture,JsonUtility.ToJson(new ExpansionSettingsExpected{master=model.MasterVolume,damage=model.IsShowDamage,language=DATN.Localization.LanguageManager.GetCurrentCode()}));
        }
        IEnumerator CheckBossReadability()
        {
            for(int kind=0;kind<5;kind++)for(int skill=0;skill<5;skill++)
            {
                var frames=BossVfxShared.SkillSprites(kind,skill);
                Require(frames.Length==1&&frames[0].rect.size==new Vector2(frames[0].texture.width,frames[0].texture.height),"Boss motif uses the complete illustration: "+kind+"/"+skill);
            }
            yield return EnterRound(1,"Rowan");ExpansionBot();
            var director=FindFirstObjectByType<EndlessBossDirector>();director.RequestSurvivalBoss();
            yield return Wait(()=>director.ActiveBoss!=null&&!director.ActiveBoss.Entering,"Boss is present for visual hazard inspection");
            var boss=director.ActiveBoss;boss.GetComponent<BossBrain>().StopFight();BossHazard.ClearAll();
            var hero=_round.GlobalConfig.GlobalPlayer;var target=hero.GetComponentInChildren<PlayerHit>();
            boss.Casting=true;boss.transform.position=hero.transform.position+new Vector3(8,6);boss.MyRigidbody2D.linearVelocity=Vector2.zero;
            IEnumerator RestoreHazardPhase(bool windup)
            {
                Time.timeScale=1;_round.Pause();var before=new RunCheckpointWorld(_round).Capture();
                var fieldsBefore=before.entities.Single(e=>e.id.StartsWith("hazard:")).components.Single(c=>c.type==typeof(BossHazard).FullName).fields;
                Require(fieldsBefore.Any(f=>f.name=="shape")&&fieldsBefore.Any(f=>f.name=="age"),"Checkpoint records functional hazard fields despite its LineRenderer");
                yield return RoundTripCurrentRun(windup?"restored-hazard-warning":"restored-hazard-active");
                var after=new RunCheckpointWorld(_round).Capture();
                var fieldsAfter=after.entities.Single(e=>e.id.StartsWith("hazard:")).components.Single(c=>c.type==typeof(BossHazard).FullName).fields;
                foreach(string field in new[]{"shape","from","to","velocity","radius","age","warning","duration","orbitAngle","hit"})
                    Require(JsonUtility.ToJson(fieldsBefore.Single(f=>f.name==field))==JsonUtility.ToJson(fieldsAfter.Single(f=>f.name==field)),"Hazard checkpoint restores exact "+field);
                director=FindFirstObjectByType<EndlessBossDirector>();boss=director.ActiveBoss;hero=_round.GlobalConfig.GlobalPlayer;target=hero.GetComponentInChildren<PlayerHit>();
                var live=FindFirstObjectByType<BossHazard>();
                Require(live.IsTelegraph==windup&&live.WarningVisible==windup,"Restored hazard keeps its warning/active phase");
                Require((Transform)typeof(BossHazard).GetField("owner",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(live)==boss.transform,"Restored hazard binds the actual boss owner");
                _round.Resume();Time.timeScale=0;
            }
            foreach(BossHazard.Shape shape in Enum.GetValues(typeof(BossHazard.Shape)))
            {
                _round.PlayerStat.ModifyValue("HP",_round.PlayerStat.GetMaxValue("HP")-_round.PlayerStat.GetValue("HP"));
                Vector2 from=hero.transform.position+new Vector3(-3,1);Vector2 to=from+Vector2.right*6;
                var hazard=BossHazard.Create(boss.transform,target,shape,from,to,shape==BossHazard.Shape.Ring?3:1.1f,.8f,1.8f,Color.red,Vector2.right*4);
                int hp=_round.PlayerStat.GetValue("HP");yield return new WaitForSeconds(.12f);Time.timeScale=0;
                Require(hazard.WarningVisible&&hazard.IsTelegraph,"Visible windup footprint: "+shape);
                Require(_round.PlayerStat.GetValue("HP")==hp,"Windup never causes early damage: "+shape);
                Require(hazard.GetComponent<MeshFilter>().sharedMesh.vertexCount>20,"Warning has filled shape geometry: "+shape);
                if(shape==BossHazard.Shape.Disc){yield return RestoreHazardPhase(true);hazard=FindFirstObjectByType<BossHazard>();}
                yield return CaptureFrame("boss-warning-"+shape);Time.timeScale=1;yield return new WaitForSeconds(.8f);Time.timeScale=0;
                Require(!hazard.WarningVisible&&!hazard.IsTelegraph,"Warning gives way to live VFX: "+shape);
                if(shape==BossHazard.Shape.Line){yield return RestoreHazardPhase(false);hazard=FindFirstObjectByType<BossHazard>();}
                yield return CaptureFrame("boss-active-"+shape);BossHazard.ClearAll();
                Require(!hazard.gameObject.activeSelf&&!hazard.WarningVisible,"Cleanup removes warning and live effect: "+shape);Time.timeScale=1;
            }
            BossHazard.Create(boss.transform,target,BossHazard.Shape.Line,hero.transform.position,hero.transform.position+Vector3.right*5,1,.8f,8,Color.red);
            _round.Pause();var legacy=new RunCheckpointWorld(_round).Capture();
            var incomplete=legacy.entities.Single(e=>e.id.StartsWith("hazard:"));incomplete.components.Clear();incomplete.transforms.Clear();
            Require(RunCheckpointStore.Save(legacy),"Writes isolated legacy checkpoint with missing hazard geometry");
            int savedHp=_round.PlayerStat.GetValue("HP"),savedGold=_round.GlobalConfig.CurrentGetGold;
            _round.ExitToMainMenu();yield return WaitForMenu();var continueButton=GameObject.Find("ButtonContinueRun").GetComponent<Button>();
            yield return Wait(()=>CanClick(continueButton),"Legacy fixture Continue receives pointer input");Click(continueButton);
            yield return Wait(()=>{_round=FindFirstObjectByType<TrialController>();return _round!=null&&_round.IsPaused&&!RunCheckpointSession.HasPending;},"Legacy hazard checkpoint restores into pause");
            yield return WaitForSceneReveal();
            Require(RunCheckpointSession.LastError==null&&RunCheckpointSession.DiscardedLegacyHazards==1&&FindObjectsByType<BossHazard>(FindObjectsSortMode.None).Length==0,"Legacy geometry omission drops only the incomplete attack instead of inventing a damaging disc");
            Require(_round.PlayerStat.GetValue("HP")==savedHp&&_round.GlobalConfig.CurrentGetGold==savedGold&&FindFirstObjectByType<EndlessBossDirector>().ActiveBoss!=null,"Legacy attack cleanup preserves player HP, gold and the boss");
            legacy.entities.RemoveAll(e=>e.id==incomplete.id);CheckRunState(legacy,new RunCheckpointWorld(_round).Capture());
            yield return CaptureFrame("legacy-missing-hazard-notice");
            director=FindFirstObjectByType<EndlessBossDirector>();boss=director.ActiveBoss;hero=_round.GlobalConfig.GlobalPlayer;target=hero.GetComponentInChildren<PlayerHit>();_round.Resume();
            var lingering=BossHazard.Create(boss.transform,target,BossHazard.Shape.Disc,hero.transform.position,Vector2.zero,3,.8f,8,Color.red);
            boss.MyHit.Hit(boss.StatRuntime.GetValue("HP")+1);yield return null;yield return null;
            Require(!lingering.gameObject.activeSelf,"Boss lethal hit immediately removes its remaining effects");
        }
    }
}
