using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using RGame.RoguelikeKit;

namespace DATN.Trial
{
    public sealed partial class DatnRegression
    {
        IEnumerator CheckLyraGait()
        {
            yield return EnterRound(0,"Lyra");yield return WaitForSceneReveal();
            var player=_round.GlobalConfig.GlobalPlayer;var anim=player.GetComponentInChildren<PlayerAnim>();
            var renderer=anim.MyAnimator.GetComponent<SpriteRenderer>();
            player.GetComponent<StarterWeaponProfile>().Range=0; // Isolate gait from auto-attack poses in this QA profile.
            var stage=FindFirstObjectByType<StageManager>();stage.enabled=false;stage.StopAllCoroutines();
            var colliders=player.GetComponentsInChildren<Collider2D>();var states=new bool[colliders.Length];
            for(int i=0;i<colliders.Length;i++){states[i]=colliders[i].enabled;colliders[i].enabled=false;}
            using var probe=new SpriteVisibilityProbe();
            foreach(var key in new[]{Key.D,Key.A})
            {
                Vector3 start=player.transform.position;var seen=new HashSet<string>();float deadline=Time.realtimeSinceStartup+12;
                InputSystem.QueueStateEvent(_keyboard,new KeyboardState(key));
                // Queued input is processed on the next input update; facing is applied in FixedUpdate.
                // Do not sample the previous direction's pose before the new movement has taken effect.
                float inputDeadline=Time.realtimeSinceStartup+2;
                while(Time.realtimeSinceStartup<inputDeadline&&(key==Key.D?anim.MyRigidbody.linearVelocity.x<=.1f:anim.MyRigidbody.linearVelocity.x>=-.1f))
                    yield return null;
                Require(key==Key.D?anim.MyRigidbody.linearVelocity.x>.1f:anim.MyRigidbody.linearVelocity.x<-.1f,"Queued flight input reaches physics before pose sampling: "+key);
                while(seen.Count<4&&Time.realtimeSinceStartup<deadline)
                {
                    yield return null;var sprite=renderer.sprite;if(sprite==null)continue;
                    string name=sprite.name;int separator=name.LastIndexOf('_');
                    if(!name.StartsWith("LyraFlight_")||separator<0||!int.TryParse(name.Substring(separator+1),out int frame)||frame<0||frame>3)continue;
                    Require(renderer.enabled&&renderer.color.a>.95f&&probe.VisiblePixels(renderer)>200&&AnimationPoseVisible(renderer,probe),"Lyra floating pose remains opaque and rendered: "+key+"/"+name);
                    if(!seen.Add(name))continue;
                    Require(key==Key.D?renderer.transform.lossyScale.x>0:renderer.transform.lossyScale.x<0,"Flight faces the actual input direction: "+key+"/"+name);
                    Require(MotionSole(sprite)>=30,"Moving Lyra's visible silhouette stays above the ground reference: "+name);
                    Require(sprite.texture.width==192&&sprite.texture.height==192&&Mathf.Abs(sprite.pixelsPerUnit-60)<.001f,"Run frame keeps its hover canvas and PPU: "+name);
                    Require(Vector2.Distance(sprite.pivot,new Vector2(96,54.4f))<.01f,"Run frame retains its ground-reference pivot: "+name);
                    Time.timeScale=0;anim.enabled=false;anim.MyAnimator.speed=0;
                    yield return CaptureFrame("lyra-run-"+key+"-"+name);
                    Require(renderer.sprite==sprite,"Captured frame matches the observed run pose");
                    yield return null; // Flush PNG encoding time before resuming simulation.
                    anim.MyAnimator.speed=1;anim.enabled=true;Time.timeScale=1;
                }
                Require(seen.Count==4,"Real movement cycles through all four floating frames: "+key);
                float dx=player.transform.position.x-start.x;
                Require(key==Key.D?dx>1:dx< -1,"Lyra physically moves in the requested direction: "+key);
                Require(Mathf.Abs(player.transform.position.y-start.y)<.08f,"Horizontal flight does not lift the physics body: "+key);
            }
            InputSystem.QueueStateEvent(_keyboard,new KeyboardState());
            yield return new WaitForSeconds(.15f);
            Require(renderer.sprite!=null&&renderer.sprite.name.StartsWith("LyraHover_"),"Releasing movement returns to the distinct idle hover");
            yield return CaptureFrame("lyra-flight-return-idle");
            _round.Pause();yield return null;
            var pausedSprite=renderer.sprite;var pausedPosition=player.transform.position;
            yield return new WaitForSecondsRealtime(.2f);
            Require(renderer.sprite==pausedSprite&&Vector3.Distance(player.transform.position,pausedPosition)<.001f,"Pause freezes flight/hover and the player body");
            for(int i=0;i<colliders.Length;i++)colliders[i].enabled=states[i];
            _round.ExitToMainMenu();yield return WaitForMenu();
        }
    }
}
