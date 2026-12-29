using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using RGame.RoguelikeKit;
using RGame.RoguelikeKit.RGame.RoguelikeKit;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DATN.Trial
{
    public sealed partial class DatnRegression
    {
        IEnumerator CheckOrdinaryScaling()
        {
            int[] expected={30,47,66,89};
            for(int i=0;i<4;i++)Require(OrdinaryEnemyScaling.Health(i*300,1,false)==expected[i],$"Approved forest HP at minute {i*5}: {expected[i]}");
            for(int map=1;map<=8;map++)
            {
                int prior=0;
                for(int minute=0;minute<=30;minute++)
                {
                    int hp=OrdinaryEnemyScaling.Health(minute*60,map,false);
                    Require(hp>=prior&&OrdinaryEnemyScaling.Health(minute*60,map,true)==hp*3,$"Stage {map}, minute {minute}: monotonic HP and exact triple elite HP");prior=hp;
                }
            }
            Require(OrdinaryEnemyScaling.Attack(2,0)==2&&OrdinaryEnemyScaling.Attack(2,900)==4,"Base 2 attack rises to rounded 4 at minute 15");
            Require(OrdinaryEnemyScaling.Speed(100,1200)==120&&OrdinaryEnemyScaling.Speed(100,3600)==120,"Speed increase caps at 20 percent");
            yield return EnterRound(0,"Rowan");_round.Pause();yield return null;
            var stage=FindFirstObjectByType<StageManager>();stage.enabled=false;stage.StopAllCoroutines();
            var sets=(List<SpawnSet>)typeof(StageManager).GetField("_spawnSets",Private).GetValue(stage);
            var key=sets.SelectMany(s=>s.Entries).Select(e=>e.PoolKey).Distinct().First(k=>stage.RunPool.GetPrefab(k)?.GetComponent<EnemyRank>()?.Tier==EnemyTier.Normal);
            var fixture=ScriptableObject.CreateInstance<SpawnSet>();fixture.Entries.Add(new EnemySpawnInfo{PoolKey=key});
            foreach(int seconds in new[]{0,300,600,900})
            {
                typeof(StageManager).GetField("runSeconds",Private).SetValue(stage,(float)seconds);
                typeof(StageManager).GetField("spawnTokens",Private).SetValue(stage,2f);
                var previous=FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None).ToHashSet();
                typeof(StageManager).GetMethod("SpawnEnemy",Private).Invoke(stage,new object[]{fixture,_round.GlobalConfig.GlobalPlayer.transform.position+Vector3.right*14});
                yield return null;
                var enemy=FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None).Single(e=>!previous.Contains(e));
                int hp=OrdinaryEnemyScaling.Health(seconds,1,false);
                Require(enemy.MaxHealth==hp&&enemy.StatRuntime.GetValue("HP")==hp,$"Actual StageManager pool spawn at {seconds}s receives {hp} HP");
                int attack=enemy.StatRuntime.GetValue("Attack"),speed=enemy.StatRuntime.GetValue("Speed");
                Require(attack==OrdinaryEnemyScaling.Attack(2,seconds),"Live ordinary attack matches the approved curve from its authored base 2");
                enemy.ConfigureOrdinarySpawn(seconds,1);
                Require(enemy.MaxHealth==hp&&enemy.StatRuntime.GetValue("Attack")==attack&&enemy.StatRuntime.GetValue("Speed")==speed,"Reapplying spawn scaling cannot compound pooled values");
                enemy.MyHit.Hit(3);yield return null;
                Require(enemy.StatRuntime.GetValue("HP")==hp-3,"Scaled ordinary enemy takes real hit damage");
                typeof(StageManager).GetField("runSeconds",Private).SetValue(stage,seconds+120f);yield return null;
                Require(enemy.MaxHealth==hp&&enemy.StatRuntime.GetValue("HP")==hp-3,"Clock progression does not heal or rescale an existing enemy");
                if(seconds==900)
                {
                    yield return RoundTripCurrentRun("ordinary-scaled-enemy-restored");
                    stage=FindFirstObjectByType<StageManager>();
                    Require(Mathf.Approximately(stage.OrdinarySeconds,1020),"Combat-excluded scaling clock survives checkpoint restore");
                    Require(FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None).Any(e=>e.Key==key&&e.MaxHealth==hp&&e.StatRuntime.GetValue("HP")==hp-3&&e.StatRuntime.GetValue("Attack")==attack&&e.StatRuntime.GetValue("Speed")==speed),"Scaled HP, damage taken, attack and speed survive the full world restore");
                }
                else stage.RunPool.Return(enemy.gameObject);
            }
            Destroy(fixture);
            float frozen=stage.OrdinarySeconds;yield return new WaitForSecondsRealtime(.3f);
            Require(stage.OrdinarySeconds==frozen,"Pause does not advance ordinary difficulty clock");
            Require(stage.EnemyLimit==40,"Scaling preserves the 40-actor performance budget");
            foreach(int index in new[]{7,8})
            {
                _round.ExitToMainMenu();yield return WaitForMenu();yield return EnterRound(index,"Kael");_round.Pause();yield return null;
                stage=FindFirstObjectByType<StageManager>();stage.enabled=false;stage.StopAllCoroutines();
                Require((int)typeof(StageManager).GetField("ordinaryStage",Private).GetValue(stage)==8,index==7?"Campaign stage 8 selects its map multiplier":"Endless selects the stage 8 multiplier");
                sets=(List<SpawnSet>)typeof(StageManager).GetField("_spawnSets",Private).GetValue(stage);
                key=sets.SelectMany(s=>s.Entries).Select(e=>e.PoolKey).Distinct().First(k=>stage.RunPool.GetPrefab(k)?.GetComponent<EnemyRank>()?.Tier==EnemyTier.Normal);
                var mapFixture=ScriptableObject.CreateInstance<SpawnSet>();mapFixture.Entries.Add(new EnemySpawnInfo{PoolKey=key});
                var oldActors=FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None).ToHashSet();
                typeof(StageManager).GetField("runSeconds",Private).SetValue(stage,0f);typeof(StageManager).GetField("spawnTokens",Private).SetValue(stage,2f);
                typeof(StageManager).GetMethod("SpawnEnemy",Private).Invoke(stage,new object[]{mapFixture,_round.GlobalConfig.GlobalPlayer.transform.position+Vector3.right*14});yield return null;
                Require(FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None).Single(e=>!oldActors.Contains(e)).MaxHealth==41,"Actual map spawn applies the 1.35 map HP multiplier");
                Destroy(mapFixture);
            }
        }

        IEnumerator CheckExpHud()
        {
            yield return EnterRound(0,"Lyra");_round.Pause();
            yield return Wait(()=>FindFirstObjectByType<MainPanel>()?.transform.Find("Level")!=null,"Experience HUD is ready");
            yield return new WaitForSecondsRealtime(.25f);
            var manager=FindFirstObjectByType<LevelManager>();
            var xp=(ExpConfig)typeof(LevelManager).GetField("expConfig",Private).GetValue(manager);
            var stats=_round.PlayerStat;
            int level=stats.GetValue("Level"),cost=xp.GetExperienceForLevel(level);
            foreach(float fraction in new[]{0f,.5f,.99f})
            {
                int current=Mathf.FloorToInt(cost*fraction);stats.ModifyValue("Exp",current-stats.GetValue("Exp"));yield return null;yield return null;
                var hud=FindFirstObjectByType<MainPanel>().transform.Find("Level");
                var fill=hud.GetComponentsInChildren<Image>().Single(i=>i.name=="LevelValue");
                var label=hud.GetComponentInChildren<TMP_Text>();
                Require(Mathf.Abs(fill.fillAmount-(float)current/cost)<.001f&&label.text.Contains($"{current} / {cost}"),$"EXP {current}/{cost}: correct rendered fraction and numeric readout");
                Require(((RectTransform)hud).rect.height>=30,"EXP bar has a readable height in reference pixels");
                Require(((RectTransform)hud).anchorMin.y>=.78f&&((RectTransform)hud).anchorMax.y<=.85f,"EXP is inside the upper-left status area instead of the bottom screen edge");
                Require(!label.isTextOverflowing,"EXP label stays inside its bar");
                yield return CaptureExpGameplay("exp-"+Mathf.RoundToInt(fraction*100));
            }
            stats.ModifyValue("Exp",cost-stats.GetValue("Exp"));yield return null;yield return null;
            Require(stats.GetValue("Level")==level+1,"Crossing the EXP threshold advances the level");
            var panel=FindFirstObjectByType<MainPanel>();
            Require(panel.transform.Find("Level").GetComponentInChildren<TMP_Text>().text.Contains($"0 / {xp.GetExperienceForLevel(level+1)}"),"EXP rolls over to the new threshold instead of staying full");
            yield return Wait(()=>
            {
                var choices=FindFirstObjectByType<UpgradeSkillPanel>();
                if(choices==null||!choices.IsVisible)return true;
                PickUpgradeOrTreasure();return !choices.IsVisible;
            },"Visible upgrade choices finish before the EXP checkpoint");
            if(!_round.IsPaused)_round.Pause();yield return null;
            stats.ModifyValue("Exp",27-stats.GetValue("Exp"));yield return null;
            yield return RoundTripCurrentRun("exp-checkpoint-restored");yield return null;yield return null;
            Require(_round.PlayerStat.GetValue("Exp")==27&&FindFirstObjectByType<MainPanel>().transform.Find("Level").GetComponentInChildren<TMP_Text>().text.Contains("27 /"),"Checkpoint restores remaining EXP and its visible readout");
            yield return CaptureExpGameplay("exp-checkpoint-hud-restored");
        }

        private IEnumerator CaptureExpGameplay(string name)
        {
            bool paused=_round.IsPaused;
            if(paused)_round.Resume();
            yield return CaptureFrame(name);
            if(paused&&!_round.IsPaused)_round.Pause();
            yield return null;
        }
    }
}
