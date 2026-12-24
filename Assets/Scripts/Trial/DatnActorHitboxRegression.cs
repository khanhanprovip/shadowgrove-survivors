using System.Collections;
using System.Linq;
using DATN.Modes;
using DATN.World;
using RGame.RoguelikeKit;
using UnityEngine;

namespace DATN.Trial
{
    public sealed partial class DatnRegression
    {
        static bool OpaqueAt(SpriteRenderer renderer,Vector3 world)
        {
            var s=renderer.sprite;var texture=s.texture;
            var rt=RenderTexture.GetTemporary(texture.width,texture.height,0,RenderTextureFormat.ARGB32);
            var previous=RenderTexture.active;Graphics.Blit(texture,rt);RenderTexture.active=rt;
            var read=new Texture2D(texture.width,texture.height,TextureFormat.RGBA32,false);
            read.ReadPixels(new Rect(0,0,texture.width,texture.height),0,0);read.Apply();
            RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);
            var local=renderer.transform.InverseTransformPoint(world);
            if(renderer.flipX)local.x=-local.x;if(renderer.flipY)local.y=-local.y;
            int x=Mathf.RoundToInt(s.rect.x+s.pivot.x+local.x*s.pixelsPerUnit);
            int y=Mathf.RoundToInt(s.rect.y+s.pivot.y+local.y*s.pixelsPerUnit);
            bool opaque=false;
            for(int yy=y-2;yy<=y+2;yy++)for(int xx=x-2;xx<=x+2;xx++)
                if(xx>=s.rect.xMin&&xx<s.rect.xMax&&yy>=s.rect.yMin&&yy<s.rect.yMax&&read.GetPixel(xx,yy).a>.25f)opaque=true;
            Destroy(read);return opaque;
        }
        void CheckActorCollider(SpriteRenderer body,Collider2D hurt,string label)
        {
            Physics2D.SyncTransforms();
            Require(hurt!=null&&hurt.enabled&&hurt.isTrigger,label+" retains its enabled trigger hurtbox");
            Require(body.bounds.Contains(new Vector3(hurt.bounds.center.x,hurt.bounds.center.y,body.bounds.center.z)),label+" hurtbox center is inside the visible sprite canvas");
            Require(OpaqueAt(body,hurt.bounds.center),label+" hurtbox center overlaps actual opaque body pixels");
            Require(hurt.OverlapPoint(hurt.bounds.center),label+" physics accepts a hit at body center");
            Require(!hurt.OverlapPoint(hurt.bounds.max+Vector3.one*.3f),label+" physics rejects a point outside the body");
        }
        GameObject HitboxOutline(Collider2D collider)
        {
            var go=new GameObject("QA Hurtbox outline");var line=go.AddComponent<LineRenderer>();
            line.sharedMaterial=new Material(Shader.Find("Sprites/Default"));line.startColor=line.endColor=Color.green;
            line.widthMultiplier=.045f;line.sortingOrder=30000;line.loop=true;line.positionCount=4;
            var b=collider.bounds;line.SetPositions(new[]{new Vector3(b.min.x,b.min.y),new Vector3(b.max.x,b.min.y),new Vector3(b.max.x,b.max.y),new Vector3(b.min.x,b.max.y)});
            return go;
        }
        IEnumerator CheckActorHitboxes()
        {
            foreach(string hero in Heroes)
            {
                yield return EnterRound(0,hero);yield return WaitForSceneReveal();
                var player=_round.GlobalConfig.GlobalPlayer;var body=player.GetComponent<SpriteRenderer>();
                var stage=FindFirstObjectByType<StageManager>();stage.enabled=false;stage.StopAllCoroutines();
                var animator=player.GetComponent<PlayerAnim>().MyAnimator;animator.enabled=false;
                var hurt=player.GetComponentInChildren<PlayerHit>().GetComponent<Collider2D>();
                foreach(string clip in new[]{"Idle","Run","Attack"})foreach(float sample in new[]{0f,.3f,.6f})
                {
                    animator.Play(clip,0,sample);animator.Update(0);
                    CheckActorCollider(body,hurt,hero+" "+clip+" "+sample);
                    body.flipX=true;CheckActorCollider(body,hurt,hero+" mirrored "+clip+" "+sample);body.flipX=false;
                }
                var outline=HitboxOutline(hurt);yield return CaptureFrame("hurtbox-"+hero);Destroy(outline);
                animator.enabled=true;_round.ExitToMainMenu();yield return WaitForMenu();
            }
            yield return EnterRound(8,"Lyra");ExpansionBot();
            var director=FindFirstObjectByType<EndlessBossDirector>();
            for(int i=0;i<5;i++)
            {
                var levels=FindFirstObjectByType<LevelManager>();float choiceDeadline=Time.realtimeSinceStartup+20;
                while((levels.PendingChoices>0||levels.HasOpenChoice)&&Time.realtimeSinceStartup<choiceDeadline)
                {if(Time.timeScale<=0)PickUpgradeOrTreasure();yield return null;}
                Require(levels.PendingChoices==0&&!levels.HasOpenChoice,"All real boss reward choices close before requesting the next encounter");
                Time.timeScale=1;Time.fixedDeltaTime=.02f;
                var player=_round.GlobalConfig.GlobalPlayer;player.transform.position=new Vector3(50,50,0);
                JumpClock((i+1)*300+.01f);
                yield return Wait(()=>director.ActiveBoss!=null,"Boss arrival starts from a remote player position");
                var boss=director.ActiveBoss;
                Require(((Vector2)player.transform.position-new Vector2(-5,-2)).magnitude<.3f,"Boss arrival relocates the player to the central safe start");
                Require(StageLayout.IsOpen(player.transform.position,.65f),"Central player start is walkable");
                Require(boss.Entering&&boss.GetComponentInChildren<EnemyHit>().GetComponent<Collider2D>().enabled==false,"Entrance keeps boss hitboxes disabled during its ceremony");
                yield return Wait(()=>!boss.Entering,"Boss arrival finishes before collider checks");
                var brain=boss.GetComponent<BossBrain>();brain.enabled=false;boss.MyWeapon.enabled=false;boss.MyRigidbody2D.linearVelocity=Vector2.zero;
                var hurt=boss.MyHit.GetComponent<Collider2D>();CheckActorCollider(boss.MySpriteRenderer,hurt,boss.name);
                Require(Vector2.Distance(boss.transform.position,new Vector2(0,-4))<.3f,"Boss arrives at its separate central start");
                Require(!hurt.OverlapPoint(player.GetComponentInChildren<PlayerHit>().GetComponent<Collider2D>().bounds.center),"The encounter never begins with overlapping body hurtboxes");
                var outline=HitboxOutline(hurt);yield return CaptureFrame("boss-hurtbox-"+i);Destroy(outline);
                // A real signature missile must hit the torso, rather than aiming below it at the root.
                player.transform.position=new Vector3(hurt.bounds.min.x-3,hurt.bounds.center.y,0);Physics2D.SyncTransforms();
                var profile=player.GetComponent<StarterWeaponProfile>();profile.Range=7;
                var manager=FindFirstObjectByType<SkillManager>();var starter=manager.OwnedSkills.Single(s=>s.Key=="ToNearestSkill");
                int hp=boss.StatRuntime.GetValue("HP");
                FindFirstObjectByType<ToNearestSkillCast>().Cast(starter);
                float until=Time.realtimeSinceStartup+4;
                while(boss.StatRuntime.GetValue("HP")==hp&&Time.realtimeSinceStartup<until)yield return null;
                Require(boss.StatRuntime.GetValue("HP")<hp,"Lyra projectile physically intersects the corrected boss torso");
                yield return KillExpansionBoss();
            }
        }
    }
}
