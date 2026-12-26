using System;
using System.Collections;
using System.Linq;
using RGame.Framework;
using RGame.RoguelikeKit;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace DATN.Trial
{
    public sealed partial class DatnRegression
    {
        StageManager creatureStage;
        PoolRuntimeSO CreaturePool=>creatureStage.RunPool;
        BaseEnemy creatureFixture;
        IEnumerator CreatureSetup(int stage=0,string hero="Rowan")
        {
            yield return EnterRound(stage,hero);yield return WaitForSceneReveal();ExpansionBot();
            creatureStage=FindFirstObjectByType<StageManager>();creatureStage.enabled=false;creatureStage.StopAllCoroutines();
            foreach(var enemy in FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None))CreaturePool.Return(enemy.gameObject);
            _round.GlobalConfig.GlobalPlayer.transform.position=Vector3.zero;ThemedEnemyCatalog.Register(CreaturePool);
            Require(Resources.FindObjectsOfTypeAll<AttributeSO>().Count(a=>a.name=="AttributeSO")==1,"Loading every creature prefab does not duplicate the live wallet asset");
        }
        IEnumerator CreatureSpawn(int kind,Vector2 position)
        {
            var go=CreaturePool.Request(ThemedEnemyCatalog.Key(kind));Require(go!=null,"Authored creature pool resolves "+ThemedEnemyCatalog.Ids[kind]);
            go.transform.position=position;creatureFixture=go.GetComponent<BaseEnemy>();creatureFixture.ConfigureContext(_round.GlobalConfig,CreaturePool);creatureFixture.ConfigureOrdinarySpawn(0,1);
            creatureStage.AttachSummonEnemy(creatureFixture);
            yield return Wait(()=>creatureFixture.StatRuntime!=null,"Creature stats initialize "+kind);yield return null;
        }
        IEnumerator CheckCreatures()
        {
            yield return CreatureSetup();
            for(int stage=0;stage<8;stage++)
            {
                Require(ThemedEnemyCatalog.SelectKey(stage,14,"old",0)=="old","Opening fourteen seconds keep the original gentle spawn roster");
                Require(ThemedEnemyCatalog.SelectKey(stage,30,"old",.1f)==ThemedEnemyCatalog.Key(stage),"Stage selects its own themed creature "+stage);
                Require(ThemedEnemyCatalog.SelectKey(stage,30,"old",.9f)=="old","New creatures replace only part of the existing budget");
            }
            Require(ThemedEnemyCatalog.SelectKey(9,1000,"old",0)=="old","Boss Rush never selects ordinary themed creatures");
            Require(ThemedEnemyCatalog.SelectKey(8,70,"old",.02f)==ThemedEnemyCatalog.Key(8),"Endless can select its Star Devourer elite after the first minute");
            using(var probe=new SpriteVisibilityProbe())
            for(int kind=0;kind<12;kind++)
            {
                var frames=Resources.LoadAll<Sprite>("SGCreatures/Sheets/"+ThemedEnemyCatalog.Ids[kind]).OrderBy(s=>s.name).ToArray();
                Require(frames.Length==12,"Exactly twelve authored poses for "+ThemedEnemyCatalog.NamesEN[kind]);
                var material=CreaturePool.GetPrefab(ThemedEnemyCatalog.Key(0)).GetComponent<SpriteRenderer>().sharedMaterial;
                foreach(var frame in frames)Require(probe.VisiblePixels(frame,material)>50,"GPU renders opaque pixels: "+frame.name);
            }
            for(int kind=0;kind<9;kind++)
            {
                _round.GlobalConfig.GlobalPlayer.transform.position=Vector3.zero;
                yield return CreatureSpawn(kind,new Vector2(4,0));var actor=creatureFixture;var brain=actor.GetComponent<ThemedEnemyBrain>();
                Require(actor.MaxHealth==(kind==8?90:30),"Themed normal/elite HP keeps the existing 30/90 base policy");
                Require(actor.MyHit.GetComponent<Collider2D>().bounds.size.y>.45f,"New creature uses a torso-sized hurtbox");
                Require(brain!=null&&!actor.enabled,"Themed brain takes over only after legacy stats initialized");
                var firstPose=actor.MySpriteRenderer.sprite;
                yield return Wait(()=>brain.CastCount>0,"Distinct attack actually executes: "+ThemedEnemyCatalog.NamesEN[kind]);
                Require(actor.MySpriteRenderer.sprite!=null&&actor.MySpriteRenderer.sprite!=firstPose,"Live animation advances from its initial pose into the actual attack");
                if(kind==5)Require(FindObjectsByType<ThemedEnemyHazard>(FindObjectsSortMode.None).Count(h=>h.Owner==actor&&h.Shape==ThemedEnemyHazard.AttackShape.Homing)<=1,"Lantern wraith maintains at most one live chasing flame");
                yield return CaptureFrame("creature-"+ThemedEnemyCatalog.Ids[kind]);
                actor.MyHit.HitFrom(10000,Vector2.zero);
                yield return Wait(()=>!actor.gameObject.activeInHierarchy,"Themed enemy completes its real lethal-hit/dissolve/pool lifecycle");
                Require(!actor.gameObject.activeInHierarchy,"Actual creature death frees its active enemy slot");
                Require(!FindObjectsByType<ThemedEnemyHazard>(FindObjectsSortMode.None).Any(h=>h.Owner==actor),"Pooling the owner removes its spell effects");
            }
            yield return CreatureSpawn(6,new Vector2(4,0));var beetle=creatureFixture;var beetleBrain=beetle.GetComponent<ThemedEnemyBrain>();beetle.SetEncounterHealth(1000);
            int before=beetle.StatRuntime.GetValue("HP");Vector2 front=beetleBrain.FacingDirection;
            beetle.MyHit.HitFrom(10,(Vector2)beetle.AimPoint+front*3);
            Require(before-beetle.StatRuntime.GetValue("HP")==3,"Closed beetle shield reduces real frontal hit damage by seventy percent");
            before=beetle.StatRuntime.GetValue("HP");beetle.MyHit.HitFrom(10,(Vector2)beetle.AimPoint-front*3);
            Require(before-beetle.StatRuntime.GetValue("HP")==10,"A real rear hit bypasses the beetle shield");
            yield return Wait(()=>beetleBrain.ShieldOpen,"Beetle visibly opens its core before firing");
            before=beetle.StatRuntime.GetValue("HP");beetle.MyHit.HitFrom(10,(Vector2)beetle.AimPoint+front*3);
            Require(before-beetle.StatRuntime.GetValue("HP")==10,"The exposed beetle takes full frontal damage");CreaturePool.Return(beetle.gameObject);
            yield return CreatureSpawn(2,new Vector2(3,0));var toad=creatureFixture;var toadBrain=toad.GetComponent<ThemedEnemyBrain>();
            yield return Wait(()=>toadBrain.Phase==1,"Toad begins its visible leap windup");
            var landing=FindObjectsByType<ThemedEnemyHazard>(FindObjectsSortMode.None).Single(h=>h.Owner==toad&&h.Shape==ThemedEnemyHazard.AttackShape.Landing);
            _round.GlobalConfig.GlobalPlayer.transform.position=toadBrain.LockedTarget;int hp=_round.PlayerStat.GetValue("HP");
            while(landing!=null&&landing.gameObject.activeInHierarchy&&landing.IsWarning)
            {Require(_round.PlayerStat.GetValue("HP")==hp,"Toad causes no premature contact/landing damage during its warning");yield return null;}
            yield return Wait(()=>_round.PlayerStat.GetValue("HP")<hp,"Toad landing causes actual damage after the warning");
            yield return Wait(()=>_round.GlobalConfig.GlobalPlayer.GetComponent<CreatureSlowReceiver>().Remaining>0,"Mud applies a recoverable movement slowdown");
            Require(_round.GlobalConfig.GlobalPlayer.GetComponent<CreatureSlowReceiver>().Multiplier==.65f,"Mud slows normal movement to sixty-five percent");
            CreaturePool.Return(toad.gameObject);_round.GlobalConfig.GlobalPlayer.transform.position=new Vector3(-8,-8,0);
            yield return new WaitForSeconds(.25f);Require(_round.GlobalConfig.GlobalPlayer.GetComponent<CreatureSlowReceiver>().Multiplier==1,"Leaving mud restores normal movement without modifying purchased stats");
        }
        IEnumerator CheckCreatureSave()
        {
            yield return CreatureSetup();yield return CreatureSpawn(8,new Vector2(4,0));var leader=creatureFixture;
            for(int i=0;i<4;i++){yield return CreatureSpawn(i,new Vector2(4+(i%2),1+i/2));}
            yield return Wait(()=>FindObjectsByType<EnemyFormationFollower>(FindObjectsSortMode.None).Count(f=>f.Leader==leader)==4,"Star Devourer recruits four existing actors without spawning extras");
            var previousFollowers=FindObjectsByType<EnemyFormationFollower>(FindObjectsSortMode.None).Where(f=>f.Leader==leader).ToArray();
            foreach(var follower in previousFollowers)
            {
                var actor=follower.GetComponent<BaseEnemy>();
                actor.transform.position=new Vector3(20,20,0);actor.MyRigidbody2D.position=new Vector2(20,20);
                actor.StatRuntime.ModifyValue("Speed",-actor.StatRuntime.GetValue("Speed"));
            }
            int firstCast=leader.GetComponent<ThemedEnemyBrain>().CastCount;
            for(int i=0;i<4;i++){yield return CreatureSpawn(i,(Vector2)leader.transform.position+new Vector2(1,i*.4f));}
            yield return Wait(()=>leader.GetComponent<ThemedEnemyBrain>().CastCount>firstCast,"Star Devourer performs a second real recruitment cast");
            Require(FindObjectsByType<EnemyFormationFollower>(FindObjectsSortMode.None).Count(f=>f.Leader==leader)==4,"Repeated recruitment keeps exactly four followers rather than accumulating old cohorts");
            Require(previousFollowers.All(f=>f.Leader==null),"A replacement cohort releases every previous out-of-range formation link");
            var caster=FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None).First(e=>e!=leader);
            ThemedEnemyHazard.Spawn(caster,ThemedEnemyKind.ThornServant,ThemedEnemyHazard.AttackShape.Line,new Vector2(1,-3),new Vector2(6,-3),.35f,.9f,1,Vector2.zero);
            ThemedEnemyHazard.Spawn(caster,ThemedEnemyKind.LanternWraith,ThemedEnemyHazard.AttackShape.Homing,new Vector2(5,4),Vector2.zero,.2f,0,6,Vector2.left);
            _round.GlobalConfig.GlobalPlayer.GetComponent<CreatureSlowReceiver>().Apply(2);
            yield return null;_round.Pause();yield return null;
            float remaining=_round.GlobalConfig.GlobalPlayer.GetComponent<CreatureSlowReceiver>().Remaining;
            yield return RoundTripCurrentRun("themed-creatures-restored");
            var restored=FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None).Single(e=>e.GetComponent<ThemedEnemyBrain>()?.Kind==ThemedEnemyKind.StarDevourer);
            Require(FindObjectsByType<EnemyFormationFollower>(FindObjectsSortMode.None).Count(f=>f.Leader==restored)==4,"All four formation links survive the real save/menu/load round trip");
            Require(Mathf.Abs(_round.GlobalConfig.GlobalPlayer.GetComponent<CreatureSlowReceiver>().Remaining-remaining)<.002f,"Mud duration is restored rather than reapplied or lost");
            Require(FindObjectsByType<ThemedEnemyHazard>(FindObjectsSortMode.None).Any(h=>h.IsWarning)&&FindObjectsByType<ThemedEnemyHazard>(FindObjectsSortMode.None).Any(h=>h.Shape==ThemedEnemyHazard.AttackShape.Homing),"Warning geometry and active creature projectiles both restore");
            _round.Resume();yield return new WaitForSeconds(.15f);
            restored.MyHit.HitFrom(10000,Vector2.zero);yield return null;
            Require(!FindObjectsByType<EnemyFormationFollower>(FindObjectsSortMode.None).Any(f=>f.Leader==restored),"Killing the leader releases the existing formation immediately");
        }
        IEnumerator CheckCreatureMinions()
        {
            yield return CreatureSetup(8);
            Require(BossSummoner.Cooldown==15,"Boss servants retain the approved fifteen-second independent cooldown");
            foreach(int kind in new[]{1,3,4})
            {
                string key="EndlessBoss_"+BossCatalog.Ids[kind];
                if(CreaturePool.GetPrefab(key)==null)CreaturePool.Register(new PoolDefinition(key,new SolePool(Resources.Load<GameObject>("SGBosses/Prefabs/"+BossCatalog.Ids[kind]),1)));
                var obj=CreaturePool.Request(key);obj.transform.position=new Vector3(6,-2,0);var boss=obj.GetComponent<EndlessBossEnemy>();
                boss.ConfigureContext(_round.GlobalConfig,CreaturePool);boss.SetEncounterHealth(600);boss.SetEncounterAttack(30);boss.Casting=true;
                yield return Wait(()=>boss.StatRuntime!=null,"Servant owner stats initialize");var brain=boss.GetComponent<BossBrain>();brain.Kind=kind;brain.enabled=false;boss.MyWeapon.enabled=false;
                var summoner=boss.GetComponent<BossSummoner>();summoner.Initialize();
                Require(summoner.TrySummon(),"The actual summoner creates its themed servant for boss "+kind);yield return null;
                var servant=FindObjectsByType<BossMinion>(FindObjectsSortMode.None).Single(m=>m.Owner==boss);var actor=servant.GetComponent<BaseEnemy>();
                yield return Wait(()=>actor.StatRuntime!=null,"Themed servant stats initialize");yield return null;
                Require(servant.SpawnHealth==60&&servant.SpawnAttack==6&&actor.MaxHealth==60&&actor.StatRuntime.GetValue("Attack")==6,"Servants retain ten-percent HP/twenty-percent attack snapshots");
                var expected=kind==1?ThemedEnemyKind.ThornServant:kind==3?ThemedEnemyKind.CrimsonServant:ThemedEnemyKind.OracleServant;
                Require(actor.GetComponent<ThemedEnemyBrain>().Kind==expected,"Servant ability matches the actual owner motif");
                Require(actor.MySpriteRenderer.sprite.texture.name==ThemedEnemyCatalog.Ids[(int)expected],"Servant uses its own full new boss-related sprite sheet");
                actor.transform.position=new Vector3(2,0,0);
                var servantBrain=actor.GetComponent<ThemedEnemyBrain>();
                yield return Wait(()=>servantBrain.Phase==1,"Servant visibly prepares its own attack");
                yield return CaptureFrame("boss-servant-windup-"+kind);
                yield return Wait(()=>servantBrain.CastCount>0,"Servant actually casts its owner-related ability");
                var expectedShape=kind==1?ThemedEnemyHazard.AttackShape.Line:kind==3?ThemedEnemyHazard.AttackShape.Cleave:ThemedEnemyHazard.AttackShape.Bolt;
                Require(FindObjectsByType<ThemedEnemyHazard>(FindObjectsSortMode.None).Any(h=>h.Owner==actor&&h.Shape==expectedShape),"Servant emits a real root line, scythe cone or eye bolt matching its boss");
                yield return CaptureFrame("boss-servant-"+kind);summoner.ClearMinions();
                Require(!FindObjectsByType<BossMinion>(FindObjectsSortMode.None).Any(m=>m.Owner==boss),"Owner cleanup removes its themed servant and effects");
                CreaturePool.Return(obj);
            }
        }
        static bool CreatureBodyPixel(SpriteRenderer body,Vector3 point,Color32[] pixels)
        {
            var sprite=body.sprite;var local=body.transform.InverseTransformPoint(point);
            if(body.flipX)local.x=-local.x;if(body.flipY)local.y=-local.y;
            int x=Mathf.RoundToInt(sprite.rect.x+sprite.pivot.x+local.x*sprite.pixelsPerUnit);
            int y=Mathf.RoundToInt(sprite.rect.y+sprite.pivot.y+local.y*sprite.pixelsPerUnit);
            for(int yy=y-2;yy<=y+2;yy++)for(int xx=x-2;xx<=x+2;xx++)
                if(xx>=sprite.rect.xMin&&xx<sprite.rect.xMax&&yy>=sprite.rect.yMin&&yy<sprite.rect.yMax&&pixels[yy*sprite.texture.width+xx].a>=64)return true;
            return false;
        }
        IEnumerator CheckCreatureHitboxes()
        {
            yield return CreatureSetup(0,"Lyra");
            var player=_round.GlobalConfig.GlobalPlayer;var playerHit=player.GetComponentInChildren<PlayerHit>();var playerHurt=playerHit.GetComponent<Collider2D>();
            var starter=FindFirstObjectByType<SkillManager>().OwnedSkills.Single(s=>s.Key=="ToNearestSkill");
            for(int kind=0;kind<12;kind++)
            {
                player.transform.position=new Vector3(-6,0,0);
                if(kind<9)yield return CreatureSpawn(kind,new Vector2(3,0));
                else
                {
                    int bossKind=kind==9?1:kind==10?3:4;BossSummoner.Register(CreaturePool,bossKind);
                    var go=CreaturePool.Request(BossSummoner.PoolKey(bossKind));go.transform.position=new Vector3(3,0,0);
                    creatureFixture=go.GetComponent<BaseEnemy>();creatureFixture.ConfigureContext(_round.GlobalConfig,CreaturePool);
                    go.GetComponent<BossMinion>().Configure(null,bossKind,1000,6);creatureStage.AttachSummonEnemy(creatureFixture);
                    yield return Wait(()=>creatureFixture.StatRuntime!=null,"Servant collision fixture initializes");yield return null;
                }
                var actor=creatureFixture;actor.GetComponent<ThemedEnemyBrain>().enabled=false;actor.enabled=false;actor.MyWeapon.enabled=false;actor.MyRigidbody2D.linearVelocity=Vector2.zero;actor.SetEncounterHealth(1000);
                var animator=actor.GetComponent<Animator>();animator.enabled=false;var body=actor.MySpriteRenderer;
                var hurt=actor.MyHit.GetComponent<Collider2D>();var solids=actor.GetComponentsInChildren<Collider2D>().Where(c=>!c.isTrigger).ToArray();
                Require(solids.Length==1,"Creature retains one separate solid footprint: "+kind);var foot=solids[0];
                var frames=Resources.LoadAll<Sprite>("SGCreatures/Sheets/"+ThemedEnemyCatalog.Ids[kind]).OrderBy(s=>s.name).ToArray();var pixels=frames[0].texture.GetPixels32();
                foreach(var frame in frames)
                {
                    body.sprite=frame;
                    for(int facing=0;facing<3;facing++)
                    {
                        actor.transform.localScale=new Vector3(facing==2?-1:1,1,1);body.flipX=facing==1;Physics2D.SyncTransforms();
                        string label=frame.name+" facing="+facing;
                        bool aligned=CreatureBodyPixel(body,hurt.bounds.center,pixels);
                        if(!aligned){var outline=HitboxOutline(hurt);yield return CaptureFrame("creature-hitbox-failure-"+label.Replace(' ','-'));Destroy(outline);}
                        Require(aligned,"Hurtbox center overlaps actual opaque pose pixels: "+label);
                        Require(hurt.enabled&&hurt.isTrigger&&hurt.OverlapPoint(hurt.bounds.center),"Real physics accepts torso center: "+label);
                        Require(!hurt.OverlapPoint((Vector2)hurt.bounds.center+Vector2.right*(hurt.bounds.extents.x+.08f))&&!hurt.OverlapPoint((Vector2)hurt.bounds.center-Vector2.right*(hurt.bounds.extents.x+.08f)),"Real physics rejects both horizontal outside edges: "+label);
                        Require(foot.enabled&&!foot.isTrigger&&foot.bounds.center.y<hurt.bounds.center.y&&foot.bounds.size.y<hurt.bounds.size.y,"Solid footprint stays below the torso: "+label);
                    }
                    yield return null;
                }
                actor.transform.localScale=Vector3.one;body.flipX=false;body.sprite=frames[0];Physics2D.SyncTransforms();
                Require(OpaqueAt(body,hurt.bounds.center),"GPU-read body alpha confirms authored collider center: "+kind);
                var torsoOutline=HitboxOutline(hurt);var footOutline=HitboxOutline(foot);var line=footOutline.GetComponent<LineRenderer>();line.startColor=line.endColor=Color.yellow;
                yield return CaptureFrame("creature-hitboxes-"+ThemedEnemyCatalog.Ids[kind]);Destroy(torsoOutline);Destroy(footOutline);
                foreach(int side in new[]{-1,1})
                {
                    actor.transform.localScale=new Vector3(side,1,1);Physics2D.SyncTransforms();
                    player.transform.position=new Vector3(hurt.bounds.center.x+side*3,hurt.bounds.center.y,0);Physics2D.SyncTransforms();
                    player.GetComponent<StarterWeaponProfile>().Range=7;int hp=actor.StatRuntime.GetValue("HP");
                    FindFirstObjectByType<ToNearestSkillCast>().Cast(starter);
                    yield return Wait(()=>actor.StatRuntime.GetValue("HP")<hp,"Real Lyra missile hits the authored torso from side "+side+" kind "+kind);
                    Require(actor.StatRuntime.GetValue("HP")<hp,"Real projectile collision reaches the mirrored creature hurtbox: "+kind+" / "+side);
                }
                if(kind!=2&&kind!=4&&kind<9)
                {
                    var contact=actor.MyWeapon.GetComponent<Collider2D>();Physics2D.SyncTransforms();
                    Vector2 offset=(Vector2)playerHurt.bounds.center-(Vector2)player.transform.position;
                    player.transform.position=(Vector2)contact.bounds.center+Vector2.right*(contact.bounds.extents.x+playerHurt.bounds.extents.x+.2f)-offset;
                    Physics2D.SyncTransforms();actor.MyWeapon.enabled=true;int hp=_round.PlayerStat.GetValue("HP");
                    yield return new WaitForSeconds(.2f);Require(_round.PlayerStat.GetValue("HP")==hp,"Contact weapon does not hit outside the collider boundary: "+kind);
                    player.transform.position=(Vector2)contact.bounds.center-offset;Physics2D.SyncTransforms();
                    yield return Wait(()=>_round.PlayerStat.GetValue("HP")<hp,"Real enemy weapon trigger damages the overlapping player: "+kind);
                    Require(_round.PlayerStat.GetValue("HP")<hp,"Actual contact hit reaches PlayerHit through physics: "+kind);actor.MyWeapon.enabled=false;
                }
                if(kind==4)yield return CheckCreatureWolfLunge(actor,player,playerHurt);
                CreaturePool.Return(actor.gameObject);yield return null;
            }
        }
        IEnumerator CheckCreatureWolfLunge(BaseEnemy wolf,Player player,Collider2D playerHurt)
        {
            var brain=wolf.GetComponent<ThemedEnemyBrain>();var hurt=wolf.MyHit.GetComponent<Collider2D>();
            player.transform.position=Vector3.zero;wolf.transform.position=new Vector3(3,0,0);Physics2D.SyncTransforms();brain.enabled=true;
            yield return Wait(()=>brain.Phase==1,"Wolf locks a real lunge before the hit probe");
            player.transform.position=(Vector2)wolf.transform.position+brain.FacingDirection*1.8f;Physics2D.SyncTransforms();int hp=_round.PlayerStat.GetValue("HP");
            yield return Wait(()=>_round.PlayerStat.GetValue("HP")<hp,"Wolf lunge physically reaches the player's hurtbox");
            int afterHit=_round.PlayerStat.GetValue("HP");
            yield return Wait(()=>brain.Phase==3,"Wolf finishes the damaging lunge");
            Require(_round.PlayerStat.GetValue("HP")==afterHit,"A single wolf lunge damages the player only once across overlapping physics frames");
            yield return Wait(()=>brain.Phase==0,"Wolf visibly recovers before the miss probe");
            yield return Wait(()=>brain.Phase==1,"Wolf locks its next real lunge before the outside-boundary probe");
            Vector2 forward=brain.FacingDirection,normal=new Vector2(-forward.y,forward.x);
            Vector2 heroOffset=(Vector2)playerHurt.bounds.center-(Vector2)player.transform.position;
            Vector2 wolfOffset=(Vector2)hurt.bounds.center-(Vector2)wolf.transform.position;
            float clearance=Mathf.Abs(normal.x)*(hurt.bounds.extents.x+playerHurt.bounds.extents.x)+Mathf.Abs(normal.y)*(hurt.bounds.extents.y+playerHurt.bounds.extents.y)+.12f;
            player.transform.position=(Vector2)wolf.transform.position+forward*1.8f+normal*clearance+wolfOffset-heroOffset;Physics2D.SyncTransforms();hp=_round.PlayerStat.GetValue("HP");
            yield return Wait(()=>brain.Phase==2,"Outside-boundary probe observes the active wolf lunge");
            while(brain.Phase==2){Require(_round.PlayerStat.GetValue("HP")==hp,"Wolf lunge misses outside the combined hurtbox boundary");yield return null;}
            Require(_round.PlayerStat.GetValue("HP")==hp,"No hidden lunge damage occurs beyond the wolf/player hitbox edge");brain.enabled=false;
        }
    }
}
