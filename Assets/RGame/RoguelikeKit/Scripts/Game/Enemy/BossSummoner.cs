using UnityEngine;
using RGame.Framework;
namespace RGame.RoguelikeKit
{
    public sealed class BossSummoner : MonoBehaviour
    {
        public const float Cooldown=15f;
        float remaining=Cooldown;
        int spawned;
        EndlessBossEnemy boss;
        public float Remaining=>remaining;
        public int SpawnedCount=>spawned;
        public bool CanSummon {get{int kind=GetComponent<BossBrain>().Kind;return kind==1||kind==3||kind==4;}}
        public void Initialize(){boss=GetComponent<EndlessBossEnemy>();remaining=Cooldown;spawned=0;}
        void Awake(){boss=GetComponent<EndlessBossEnemy>();}
        void Update()
        {
            if(boss==null||boss.StatRuntime==null)return;
            if(boss.StatRuntime.GetValue("HP")<=0){ClearMinions();return;}
            if(!CanSummon||boss.Entering||Time.deltaTime<=0||RunCheckpointSession.Restoring)return;
            remaining-=Time.deltaTime;if(remaining>0)return;remaining=Cooldown;TrySummon();
        }
        public static string PoolKey(int kind)=>"BossMinion_"+kind;
        public static void Register(PoolRuntimeSO pool,int kind)
        {
            string key=PoolKey(kind);if(pool.GetPrefab(key)!=null)return;
            var prefab=Resources.Load<GameObject>("SGBossMinions/"+key);
            if(prefab==null)throw new System.InvalidOperationException("Missing authored boss minion: "+key);
            pool.Register(new PoolDefinition(key,new SolePool(prefab,4)));
        }
        public bool TrySummon()
        {
            var stage=FindFirstObjectByType<StageManager>();var round=FindFirstObjectByType<DATN.Trial.TrialController>();
            if(stage==null||round==null||round.IsEnded||boss==null||boss.Entering||!CanSummon||boss.StatRuntime==null||boss.StatRuntime.GetValue("HP")<=0)return false;
            if(FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None).Length>=stage.EnemyLimit)return false;
            int kind=GetComponent<BossBrain>().Kind;Register(stage.RunPool,kind);
            Vector3 position=boss.transform.position;bool found=false;
            for(int i=0;i<16;i++)
            {
                float angle=(i*22.5f+spawned*47f)*Mathf.Deg2Rad;
                var candidate=DATN.World.StageLayout.ResolvePosition(boss.transform.position+new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),0)*4.5f,.6f);
                if(Vector2.Distance(candidate,round.GlobalConfig.GlobalPlayer.transform.position)<2f||Vector2.Distance(candidate,boss.transform.position)>10f)continue;
                position=candidate;found=true;break;
            }
            if(!found)return false;
            var go=stage.RunPool.Request(PoolKey(kind));go.transform.position=position;
            var actor=go.GetComponent<BaseEnemy>();actor.ConfigureContext(round.GlobalConfig,stage.RunPool);
            var minion=go.GetComponent<BossMinion>();minion.Configure(boss,kind,Mathf.RoundToInt(boss.MaxHealth*.1f),Mathf.RoundToInt(boss.StatRuntime.GetValue("Attack")*.2f));
            stage.AttachSummonEnemy(actor);spawned++;DATN.World.JadeImpact.Show(actor.MySpriteRenderer);ShadowgroveAudio.PlayBoss(kind);return true;
        }
        public void ClearMinions()
        {
            var stage=FindFirstObjectByType<StageManager>();if(stage==null)return;
            foreach(var minion in FindObjectsByType<BossMinion>(FindObjectsSortMode.None))if(minion.Owner==boss)stage.RunPool.Return(minion.gameObject);
        }
        void OnDisable(){ClearMinions();}
    }
}
