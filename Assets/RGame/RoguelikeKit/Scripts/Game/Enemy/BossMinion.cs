using UnityEngine;
namespace RGame.RoguelikeKit
{
    // A marker on three separately authored melee prefabs; normal enemy targeting and physics stay shared.
    public sealed class BossMinion : MonoBehaviour
    {
        // Private runtime link is captured by RunStateFields; public Unity references
        // are treated as authored prefab references and deliberately skipped there.
        EndlessBossEnemy owner;
        public EndlessBossEnemy Owner=>owner;
        public int Kind,SpawnHealth,SpawnAttack;
        bool applied;
        BaseEnemy enemy;
        void Awake(){enemy=GetComponent<BaseEnemy>();}
        public void Configure(EndlessBossEnemy owner,int kind,int hp,int attack)
        {this.owner=owner;Kind=kind;SpawnHealth=Mathf.Max(1,hp);SpawnAttack=Mathf.Max(1,attack);applied=false;Apply();}
        void Apply()
        {
            if(applied||enemy==null||enemy.StatRuntime==null||SpawnHealth<=0)return;
            enemy.SetEncounterHealth(SpawnHealth);enemy.SetEncounterAttack(SpawnAttack);applied=true;
        }
        void Update(){Apply();}
        void OnDisable(){owner=null;applied=false;}
    }
}
