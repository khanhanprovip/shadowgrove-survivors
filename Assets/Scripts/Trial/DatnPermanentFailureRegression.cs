using System;
using System.Collections;
using System.Linq;
using RGame.CommonStat;
using RGame.RoguelikeKit;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DATN.Trial
{
    public sealed partial class DatnRegression
    {
        IEnumerator CheckPermanentSaveFailure()
        {
            Require(!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DATN_TEST_PROFILE_DIR")),"Save fault probe is restricted to a QA profile");
            foreach (string language in new[]{"vi","en"})
            {
            yield return SelectLanguage(language);
            Click(ButtonIn(FindFirstObjectByType<UIMainMenu>(),"ButtonPowerUp"));
            yield return Wait(()=>FindFirstObjectByType<PowerUpPanel>()?.GetComponentsInChildren<PowerUpAttributeUpgrade>().Length==14,"Permanent panel is ready for save-failure probe");
            yield return new WaitForSecondsRealtime(.4f);
            var panel=FindFirstObjectByType<PowerUpPanel>();
            var tile=panel.GetComponentsInChildren<PowerUpAttributeUpgrade>().First(x=>x.CurrentLevel<x.MaximumLevel);
            var owned=(AttributeSO)typeof(PowerUpAttributeUpgrade).GetField("mAttributeSo",Private).GetValue(tile);
            var save=Resources.FindObjectsOfTypeAll<SaveSystemSO>().Single();
            owned.SetAttribute("GoldCount",10000);save.SaveDataToDisk();
            ((RGame.Framework.VoidEventChannelSO)typeof(PowerUpAttributeUpgrade).GetField("mUpdateGoldUI",Private).GetValue(tile)).RaiseEvent();
            Require(FileManager.LoadFromFile(save.saveFilename,out var priorFile),"Baseline permanent save exists before the induced failure");
            var pointer=PointerAt(tile.transform);var hits=Raycast(pointer);
            Require(hits.Count>0,"Permanent tile is reachable through the live raycast");
            ExecuteEvents.ExecuteHierarchy(hits[0].gameObject,pointer,ExecuteEvents.pointerDownHandler);
            int level=tile.CurrentLevel,gold=owned.GoldCount;
            string attribute=(string)typeof(PowerUpAttributeUpgrade).GetField("mAttributeName",Private).GetValue(tile);
            var stats=(CommonStatRuntimeSO)typeof(PowerUpAttributeUpgrade).GetField("mStatSO",Private).GetValue(tile);
            float bonus=stats.GetValue(attribute);
            string filename=save.saveFilename;
            try
            {
                // A directory cannot be atomically replaced by a save file.
                save.saveFilename=".";
                Click(panel.GetComponentInChildren<PowerUpDescription>().GetComponentInChildren<Button>());
            }
            finally{save.saveFilename=filename;}
            yield return null;yield return null;
            Require(tile.CurrentLevel==level&&owned.GetAttribute(attribute)==level&&owned.GoldCount==gold,
                "Failed permanent save preserves rank and gold instead of reporting a completed purchase");
            Require(stats.GetValue(attribute)==bonus,"Failed purchase cannot apply a permanent stat bonus");
            Require(save.Save.GoldCount==gold&&(int)typeof(SaveGame).GetField(attribute).GetValue(save.Save)==level,"Failed purchase rolls back the in-memory save snapshot");
            Require(FileManager.LoadFromFile(filename,out var afterFile)&&afterFile==priorFile,"Failed purchase preserves the previous disk save");
            var notice=panel.transform.Find("Eclipse_InsufficientGold");
            Require(notice!=null&&notice.gameObject.activeInHierarchy,"Save failure has a visible notice");
            Require(notice.GetComponentInChildren<TMPro.TMP_Text>().text==(language=="vi"?"Không thể lưu nâng cấp.\nChưa trừ vàng. Vui lòng thử lại.":"Could not save this upgrade.\nNo gold spent. Please try again."),"Save failure notice is localized and explains that no gold was spent");
            yield return CaptureFrame("permanent-save-failed-"+language);
            Click(panel.GetComponentInChildren<PowerUpDescription>().GetComponentInChildren<Button>());
            yield return null;yield return null;
            Require(tile.CurrentLevel==level+1&&owned.GoldCount==gold-PermanentBalance.Cost(attribute,level),"Retry after fixing the save destination commits exactly one purchase");
            Require(!notice.gameObject.activeSelf,"Successful retry clears the failure notice");
            save.LoadSaveDataFromDisk();
            Require(owned.GetAttribute(attribute)==level+1&&owned.GoldCount==gold-PermanentBalance.Cost(attribute,level),"Committed retry survives loading from disk");
            Click(ButtonIn(panel,"Button Close"));yield return null;
            }
        }
    }
}
