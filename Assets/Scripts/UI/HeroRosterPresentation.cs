using RGame.RoguelikeKit;
using UnityEngine;

namespace DATN.UI
{
    public static class HeroRosterPresentation
    {
        private static bool Known(CharacterSelectConfigSO c)=>c!=null&&HeroLocalization.KindForHeroId(c.CharacterName)!=StarterWeaponKind.Legacy;
        private static string Local(string vi,string en,bool isVi)=>isVi?vi:en;
        public static Sprite Portrait(CharacterSelectConfigSO c)=>c==null?null:ForestUI.HeroArt(c.CharacterName)??c.CharacterImage;
        public static string Role(CharacterSelectConfigSO c,bool vi)
        {
            if(c==null)return "";
            var custom=Local(c.RoleVietnamese,c.RoleEnglish,vi);if(!string.IsNullOrWhiteSpace(custom))return custom;
            return c.CharacterName switch {"Rowan"=>vi?"Chiến binh rừng cổ":"Old-growth warden","Lyra"=>vi?"Pháp sư nhật thực":"Eclipse arcanist","Kael"=>vi?"Xạ thủ cơ động":"Mobile ranger",_=>vi?"Người lữ hành":"Wanderer"};
        }
        public static string Passive(CharacterSelectConfigSO c,bool vi)
        {
            if(c==null)return "";var custom=Local(c.PassiveVietnamese,c.PassiveEnglish,vi);
            return !string.IsNullOrWhiteSpace(custom)?custom:Known(c)?HeroLocalization.SelectionPassiveCopy(c.CharacterName,vi):c.Description;
        }
        public static string Signature(CharacterSelectConfigSO c,bool vi)
        {
            if(c==null)return "";var custom=Local(c.SignatureVietnamese,c.SignatureEnglish,vi);
            return !string.IsNullOrWhiteSpace(custom)?custom:Known(c)?HeroLocalization.SelectionSignatureCopy(c.CharacterName,vi):"";
        }
        public static string Weapon(CharacterSelectConfigSO c,bool vi)=>Known(c)?HeroLocalization.SkillName(HeroLocalization.KindForHeroId(c.CharacterName),vi):Signature(c,vi);
        public static string Range(CharacterSelectConfigSO c,bool vi)
        {
            var profile=c!=null&&c.CharacterPrefab!=null?c.CharacterPrefab.GetComponent<StarterWeaponProfile>():null;
            if(profile==null||profile.Range<=0)return "";
            string number=profile.Range.ToString("0.#",System.Globalization.CultureInfo.InvariantCulture);
            return (vi?"TẦM ĐÁNH ":"RANGE ")+(vi?number.Replace('.',','):number);
        }
    }
}
