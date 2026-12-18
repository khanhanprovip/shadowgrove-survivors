using System.Collections;
using System.Collections.Generic;
using System.Linq;
using RGame.RoguelikeKit;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace DATN.Trial
{
    public sealed partial class DatnRegression
    {
        static int MotionSole(Sprite sprite)
        {
            var p=sprite.texture.GetPixels32();int width=sprite.texture.width;
            for(int y=0;y<sprite.texture.height;y++)for(int x=0;x<width;x++)if(p[y*width+x].a>=64)return y;
            return -1;
        }
        IEnumerator CheckSurvivorMotion()
        {
            foreach(string hero in Heroes)
            {
                yield return EnterRound(0,hero);yield return WaitForSceneReveal();
                var player=_round.GlobalConfig.GlobalPlayer;var dash=player.GetComponent<SurvivorDash>();
                var anim=player.GetComponent<PlayerAnim>();var renderer=player.GetComponent<SpriteRenderer>();
                player.GetComponent<StarterWeaponProfile>().Range=0;
                var stage=FindFirstObjectByType<StageManager>();stage.enabled=false;stage.StopAllCoroutines();
                var frames=Resources.LoadAll<Sprite>("SGMotion/"+hero+"Dash").OrderBy(s=>s.name).ToArray();
                Require(frames.Length==4,hero+" has four dedicated dash poses");
                Require(frames.All(s=>s.texture.width==192&&s.texture.height==192&&Mathf.Abs(s.pixelsPerUnit-60)<.001f&&Vector2.Distance(s.pivot,new Vector2(96,54.4f))<.01f),"Motion frames share scale and ground pivot: "+hero);
                if(hero=="Kael")Require(frames.Max(MotionSole)-frames.Min(MotionSole)>=20,"Kael's jump apex is visibly above his landing pose");
                if(hero=="Lyra")Require(Resources.LoadAll<Sprite>("SGMotion/LyraHover").All(s=>MotionSole(s)>=30),"Lyra hover frames keep feet above the ground instead of walking");
                using var probe=new SpriteVisibilityProbe();
                Time.timeScale=0;anim.enabled=false;
                foreach(var frame in frames)
                {
                    renderer.sprite=frame;
                    Require(probe.VisiblePixels(renderer)>200,"New motion sprite has real rendered pixels: "+frame.name);
                }
                // Slow only the visual sampling fixture: 0.12s dashes have 30ms poses,
                // shorter than some GPU readback/PNG stalls. Mechanics are covered at
                // normal timeScale by expansion-dash; never relax the pose requirement.
                anim.enabled=true;Time.timeScale=.35f;
                var seen=new HashSet<string>();float initialY=player.transform.position.y;Vector3 start=player.transform.position;
                InputSystem.QueueStateEvent(_keyboard,new KeyboardState(Key.D,Key.Space));yield return null;
                InputSystem.QueueStateEvent(_keyboard,new KeyboardState());
                float until=Time.realtimeSinceStartup+12;bool started=false;
                while(Time.realtimeSinceStartup<until)
                {
                    yield return null;if(dash.IsDashing)started=true;
                    if(started&&!dash.IsDashing)break;
                    var sprite=renderer.sprite;if(!dash.IsDashing||sprite==null||!sprite.name.StartsWith(hero+"Dash_"))continue;
                    Require(renderer.color.a>.95f&&renderer.enabled,"Dash never hides the character: "+hero);
                    if(!seen.Add(sprite.name))continue;
                    Time.timeScale=0;anim.enabled=false;anim.MyAnimator.speed=0;
                    Require(probe.VisiblePixels(renderer)>200&&AnimationPoseVisible(renderer,probe),"Live dash is visibly rendered: "+sprite.name);
                    yield return CaptureFrame("motion-"+hero+"-"+sprite.name);
                    // PNG encoding can consume longer than a short dash pose. Flush that frame
                    // while still paused, so screenshot overhead is not charged to gameplay.
                    yield return null;
                    anim.MyAnimator.speed=1;anim.enabled=true;Time.timeScale=.35f;
                }
                Time.timeScale=1;
                Require(started&&seen.Count>=3,"Real SPACE dash advances at least three authored poses: "+hero);
                Require(Mathf.Abs(player.transform.position.y-initialY)<.08f,"Visual hop/flight does not move the ground collider vertically: "+hero);
                float dx=player.transform.position.x-start.x;
                Require(hero=="Kael"?dx<-.5f:dx>.5f,"Physical dodge preserves the character's intended direction: "+hero);
                yield return new WaitForSeconds(.12f);
                Require(!anim.MyAnimator.GetCurrentAnimatorStateInfo(0).IsName("Dash"),"Dash returns to ordinary hover/run without getting stuck: "+hero);
                _round.Pause();yield return CaptureFrame("motion-finished-"+hero);
                _round.ExitToMainMenu();yield return WaitForMenu();
            }
        }
    }
}
