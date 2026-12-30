using System.Linq;
using RGame.RoguelikeKit;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
namespace DATN.UI
{
    public static class ForestLobby
    {
        public static void Open(LevelSelectPanel panel, UnityAction start)
        {
            if (panel.transform.Find("Forest_Lobby") != null) return;
            var selection = Resources.FindObjectsOfTypeAll<LevelAndCharacterSO>().First(asset => asset.name == "LevelAndCharacterSO");
            var hero = selection.SelectCharacterSo; var level = selection.SelectLevelSO;
            var go = new GameObject("Forest_Lobby", typeof(RectTransform), typeof(Image)); go.transform.SetParent(panel.transform, false);
            ForestUI.Place(go.transform,0,0,1,1); go.GetComponent<Image>().color = Color.clear;
            ForestUI.Background(go.transform);
            ForestUI.Label(go.transform,"Forest_LobbyChapter","BÊN THỀM KHU RỪNG","AT THE FOREST EDGE",19,.065f,.86f,.90f,.91f,color:ForestUI.Gold);
            ForestUI.Label(go.transform,"Forest_LobbyTitle","Sẵn sàng lên đường?","Ready to depart?",46,.065f,.785f,.935f,.86f,title:true);
            ForestUI.Label(go.transform,"Forest_LobbyCopy","Người đồng hành đã chọn. Vùng đất mới đang chờ.","Your companion is ready. A new land awaits.",23,.065f,.735f,.935f,.785f,color:ForestUI.Muted);

            ForestUI.Picture(go.transform,"Forest_LobbySeal","Panel",.065f,.15f,.37f,.715f);
            var portrait=ForestUI.Picture(go.transform,"Forest_LobbyHero",null,.10f,.37f,.335f,.69f,true);portrait.sprite=ForestUI.HeroArt(hero.CharacterName);
            ForestUI.Label(go.transform,"Forest_LobbyName",hero.CharacterName,hero.CharacterName,38,.085f,.305f,.35f,.37f,TextAlignmentOptions.Center,ForestUI.Gold,true);
            var divider=ForestUI.Picture(go.transform,"Forest_LobbyDivider",null,.09f,.295f,.345f,.297f);divider.color=ForestUI.Gold;
            ForestUI.Label(go.transform,"Forest_LobbyHeroPassive",HeroLocalization.SelectionPassiveCopy(hero.CharacterName,true),HeroLocalization.SelectionPassiveCopy(hero.CharacterName,false),20,.085f,.215f,.35f,.285f,TextAlignmentOptions.Center,ForestUI.Ink);
            ForestUI.Label(go.transform,"Forest_LobbyHeroSignature",HeroLocalization.SelectionSignatureCopy(hero.CharacterName,true),HeroLocalization.SelectionSignatureCopy(hero.CharacterName,false),19,.085f,.16f,.35f,.215f,TextAlignmentOptions.Center,ForestUI.Muted);

            ForestUI.Picture(go.transform,"Forest_LobbyBriefing","Panel",.40f,.30f,.935f,.715f);
            var mode=level.GameMode!=null?level.GameMode.ModeId:DATN.Modes.GameModeId.Survival;
            ForestUI.Label(go.transform,"Forest_LobbyMode",ForestUI.ModeVi(mode),ForestUI.ModeEn(mode),20,.425f,.65f,.91f,.69f,color:ForestUI.Gold);
            var preview=ForestUI.Picture(go.transform,"Forest_LobbyPreview",null,.425f,.385f,.62f,.625f);preview.sprite=ForestUI.LevelArt(level.name);
            var levelText=ForestUI.Label(go.transform,"Forest_LobbyLevel","","",32,.645f,.535f,.91f,.63f,color:ForestUI.Ink,title:true);
            var titleBind=levelText.GetComponent<ForestText>();titleBind.LevelAsset=level.name;titleBind.LevelFallback=level.name;titleBind.IsLevelName=true;
            var objective=ForestUI.Label(go.transform,"Forest_LobbyObjective","","",24,.645f,.375f,.91f,.535f);
            var objectiveBind=objective.GetComponent<ForestText>();objectiveBind.LevelAsset=level.name;objectiveBind.LevelFallback=level.LevelDescription;objectiveBind.IsLevelObjective=true;
            ForestUI.Label(go.transform,"Forest_LobbyControls","WASD / Phím mũi tên: di chuyển · Space: lướt","WASD / Arrow keys: move · Space: dash",19,.425f,.315f,.91f,.37f,color:ForestUI.Muted);

            ForestUI.NewButton(go.transform,"StartBattleBtn","VÀO TRẬN","ENTER BATTLE",()=>{ShadowgroveAudio.Play(SoundCue.UiConfirm);start();},.62f,.15f,.935f,.255f,true);
            ForestUI.NewButton(go.transform,"LobbyBackBtn","ĐỔI VÙNG ĐẤT","CHANGE LAND",()=>{ShadowgroveAudio.Play(SoundCue.UiSelect);Object.Destroy(go);},.40f,.15f,.60f,.255f);
        }
    }
}
