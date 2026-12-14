              #region

using RGame.Framework;
using UnityEngine;

#endregion

namespace RGame.RoguelikeKit
{
    [CreateAssetMenu(fileName = "SaveSystem", menuName = "RGame/RoguelikeKit/Settings/SaveSystem")]
    public class SaveSystemSO : ScriptableObject
    {
        [SerializeField] private VoidEventChannelSO _saveData;
        [SerializeField] private SettingsSO _currentSettings;
        [SerializeField] private AttributeSO _attribute;
        [SerializeField] private CharacterSaveSO _characterSave;
        
        public string saveFilename = "RoguelikeKit.RGame";
        public string backupSaveFilename = "RoguelikeKit.RGame.bak";
        [HideInInspector] public SaveGame Save = new();

        private void OnEnable()
        {
            _saveData.RegisterListener(SaveDataToDisk);
        }

        private void OnDisable()
        {
            _saveData.UnregisterListener(SaveDataToDisk);
        }

        public void LoadSaveDataFromDisk()
        {
            if (!TryLoad(saveFilename) && !TryLoad(backupSaveFilename))
            {
                _currentSettings.ApplyRecommendedDefaults();
                return;
            }
            LoadSettings();
            LoadPowerUp();
            LoadCharacter();
        }

        private bool TryLoad(string fileName)
        {
            if (!FileManager.LoadFromFile(fileName, out var json) || string.IsNullOrWhiteSpace(json))
                return false;
            try
            {
                var saved = new SaveGame();
                saved.LoadFromJson(json);
                Save = saved;
                return true;
            }
            catch (System.ArgumentException e)
            {
                Debug.LogWarning($"Could not read save {fileName}: {e.Message}");
                return false;
            }
        }

        public void SaveDataToDisk()
        {TrySaveDataToDisk();}
        private bool TrySaveDataToDisk()
        {
            SaveSettings();
            SavePowerUp();
            SaveCharacter();
            
            return FileManager.WriteToFile(saveFilename, Save.ToJson(), backupSaveFilename);
        }
        public void BankEarnings(int amount)
        {TryBankEarnings(amount);}
        public static bool TryPurchaseUpgrade(VoidEventChannelSO channel, AttributeSO owned, string key, int nextLevel, int cost)
        {
            foreach (var system in Resources.FindObjectsOfTypeAll<SaveSystemSO>())
            {
                if (system._saveData != channel || system._attribute != owned) continue;
                int previousLevel = owned.GetAttribute(key), previousGold = owned.GoldCount;
                if (cost <= 0 || previousGold < cost || nextLevel != previousLevel + 1) return false;
                owned.SetAttribute(key, nextLevel);
                owned.SetAttribute("GoldCount", previousGold - cost);
                if (system.TrySaveDataToDisk()) return true;
                owned.SetAttribute(key, previousLevel);
                owned.SetAttribute("GoldCount", previousGold);
                system.Save.SaveAttributes(owned);
                return false;
            }
            return false;
        }
        public bool TryBankEarnings(int amount)
        {
            if(amount<=0)return true;
            int previous=_attribute.GoldCount;
            _attribute.SetAttribute("GoldCount",previous+amount);
            if(TrySaveDataToDisk())return true;
            _attribute.SetAttribute("GoldCount",previous);Save.SaveAttributes(_attribute);return false;
        }

        public void WriteEmptySaveFile()
        {
            FileManager.WriteToFile(saveFilename, "");
        }

        private void SaveSettings()
        {
            Save.SaveSettings(_currentSettings);
        }
        
        private void SavePowerUp()
        {
            Save.SaveAttributes(_attribute);
        }

        private void SaveCharacter()
        {
            Save.SaveCharacter(_characterSave);
        }
        
        private void LoadSettings()
        {
            _currentSettings.LoadSavedSettings(Save);
        }
        
        private void LoadPowerUp()
        {
            _attribute.LoadSavedAttributes(Save);
        }

        private void LoadCharacter()
        {
            _characterSave.LoadCharacter(Save);
        }
    }
}
