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
    // Two separate Player processes share only their isolated QA profile.
    public sealed partial class DatnRegression
    {
        private const string PermanentPersistenceExpectedFile = "qa-permanent-expected.json";

        [Serializable]
        private sealed class PermanentPersistenceExpected
        {
            public string[] keys;
            public int[] levels;
            public int[] bonuses;
            public int gold;
        }

        private IEnumerator CheckPermanentWrite()
        {
            Require(!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("DATN_TEST_PROFILE_DIR")),
                "Permanent purchase writer is restricted to an isolated QA profile");
            var saveSystem = Resources.FindObjectsOfTypeAll<SaveSystemSO>().Single();
            Require(!FileManager.LoadFromFile(saveSystem.saveFilename, out _) &&
                    !FileManager.LoadFromFile(saveSystem.backupSaveFilename, out _),
                "Permanent purchase writer starts with an empty QA save profile");

            var owned = Resources.FindObjectsOfTypeAll<AttributeSO>().Single(asset => asset.name == "AttributeSO");
            // Controlled QA-only prior purchases exercise preserving old ranks.
            foreach (string key in PermanentBalance.Keys) owned.SetAttribute(key,key=="Amount"?0:1);
            owned.SetAttribute("GoldCount",10000);
            saveSystem.SaveDataToDisk();
            int startingGold = owned.GoldCount;
            var menu = FindFirstObjectByType<UIMainMenu>();
            var openButton = ButtonIn(menu, "ButtonPowerUp");
            yield return Wait(() => CanClick(openButton), "Permanent-upgrade menu button receives pointer input");
            Click(openButton);
            yield return Wait(() => FindFirstObjectByType<PowerUpPanel>() != null,
                "Permanent-upgrade panel opens");
            var panel = FindFirstObjectByType<PowerUpPanel>();
            yield return new WaitForSecondsRealtime(0.35f);
            Canvas.ForceUpdateCanvases();

            var cards = panel.GetComponentsInChildren<PowerUpAttributeUpgrade>(true);
            Require(cards.Length == PermanentBalance.Keys.Length, "All permanent-upgrade cards are present");
            var byKey = PermanentBalance.Keys.ToDictionary(
                key => key,
                key => cards.Single(card => card.name.Trim() == key));
            int needed = byKey.Sum(pair => PermanentBalance.Cost(pair.Key, pair.Value.CurrentLevel));
            Require(startingGold >= needed,
                $"Fresh QA wallet can buy one real rank in every permanent upgrade: {startingGold} >= {needed}");

            var description = panel.GetComponentInChildren<PowerUpDescription>(true);
            var buyButton = description.GetComponentInChildren<Button>(true);
            foreach (string key in PermanentBalance.Keys)
            {
                var card = byKey[key];
                int levelBefore = card.CurrentLevel;
                int goldBefore = owned.GoldCount;
                int cost = PermanentBalance.Cost(key, levelBefore);
                Require(levelBefore < card.MaximumLevel && goldBefore >= cost,
                    key + " rank is purchasable from the real QA wallet");

                Canvas.ForceUpdateCanvases();
                var pointer = PointerAt(card.transform);
                yield return Wait(() =>
                {
                    Canvas.ForceUpdateCanvases();
                    var hits = Raycast(pointer);
                    return hits.Count > 0 &&
                           ExecuteEvents.GetEventHandler<IPointerDownHandler>(hits[0].gameObject) == card.gameObject;
                }, key + " tile receives a real raycast");
                var tileHits = Raycast(pointer);
                Require(tileHits.Count > 0 &&
                        ExecuteEvents.GetEventHandler<IPointerDownHandler>(tileHits[0].gameObject) == card.gameObject,
                    key + " tile is the top pointer target");
                ExecuteEvents.ExecuteHierarchy(tileHits[0].gameObject, pointer,
                    ExecuteEvents.pointerDownHandler);

                yield return Wait(() => CanClick(buyButton), key + " purchase button receives pointer input");
                Click(buyButton);
                yield return Wait(() => card.CurrentLevel == levelBefore + 1 && owned.GoldCount == goldBefore - cost,
                    key + " purchase commits one rank and one cost");
                Require(card.CurrentLevel == levelBefore + 1 && owned.GoldCount == goldBefore - cost,
                    key + " is purchased through the displayed UI");
            }

            var expected = new PermanentPersistenceExpected
            {
                keys = PermanentBalance.Keys.ToArray(),
                levels = PermanentBalance.Keys.Select(owned.GetAttribute).ToArray(),
                bonuses = PermanentBalance.Keys.Select(key =>
                    owned.GetAttribute(key) * PermanentBalance.Step(key)).ToArray(),
                gold = owned.GoldCount
            };
            Require(FileManager.LoadFromFile(saveSystem.saveFilename, out var savedJson),
                "Permanent purchases have a product save file");
            var saved = JsonUtility.FromJson<SaveGame>(savedJson);
            Require(saved.GoldCount == expected.gold, "Product save contains the purchased wallet balance");
            foreach (string key in expected.keys)
                Require(SavedPermanentLevel(saved, key) == owned.GetAttribute(key),
                    "Product save contains purchased rank " + key);
            Require(FileManager.WriteToFile(PermanentPersistenceExpectedFile, JsonUtility.ToJson(expected)),
                "Expected permanent progress is shared with the fresh Player process");
            Click(ButtonIn(panel, "Button Close"));
        }

        private IEnumerator CheckPermanentRead()
        {
            Require(!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("DATN_TEST_PROFILE_DIR")),
                "Permanent purchase reader is restricted to an isolated QA profile");
            Require(FileManager.LoadFromFile(PermanentPersistenceExpectedFile, out var expectedJson),
                "A previous Player process wrote expected permanent progress");
            var expected = JsonUtility.FromJson<PermanentPersistenceExpected>(expectedJson);
            Require(expected != null && expected.keys != null && expected.levels != null &&
                    expected.bonuses != null && expected.keys.Length == PermanentBalance.Keys.Length &&
                    expected.levels.Length == expected.keys.Length && expected.bonuses.Length == expected.keys.Length &&
                    expected.keys.SequenceEqual(PermanentBalance.Keys),
                "Fresh-process expectation contains every permanent-upgrade field");

            var saveSystem = Resources.FindObjectsOfTypeAll<SaveSystemSO>().Single();
            Require(FileManager.LoadFromFile(saveSystem.saveFilename, out var savedJson),
                "Fresh Player process finds the product permanent save");
            var saved = JsonUtility.FromJson<SaveGame>(savedJson);
            var owned = Resources.FindObjectsOfTypeAll<AttributeSO>().Single(asset => asset.name == "AttributeSO");
            Require(owned.GoldCount == expected.gold && saved.GoldCount == expected.gold,
                "Fresh Initialization restores the purchased gold balance");
            for (int i = 0; i < expected.keys.Length; i++)
            {
                string key = expected.keys[i];
                Require(owned.GetAttribute(key) == expected.levels[i] &&
                        SavedPermanentLevel(saved, key) == expected.levels[i],
                    "Fresh Initialization restores purchased rank " + key);
                Require(expected.bonuses[i] == expected.levels[i] * PermanentBalance.Step(key),
                    key + " expectation matches its purchased permanent bonus");
            }

            var powerUpStats = Resources.FindObjectsOfTypeAll<CommonStatRuntimeSO>()
                .Single(asset => asset.name == "PowerUpStat");
            // Lyra's passive changes her projectile, not the player stat values under test.
            yield return EnterRound(0, "Lyra");
            _round.Pause();
            for (int i = 0; i < expected.keys.Length; i++)
                Require(powerUpStats.GetValue(expected.keys[i]) == expected.bonuses[i],
                    "Fresh process rebuilds permanent bonus " + expected.keys[i]);

            var baseline = UnityEngine.Object.Instantiate(_round.PlayerStat);
            baseline.ResetAllValues();
            for (int i = 0; i < expected.keys.Length; i++)
            {
                string key = expected.keys[i];
                int direction = key == "Cooldown" ? -1 : 1;
                if (key == "HPMax")
                {
                    int expectedMax = baseline.GetMaxValue("HP") + expected.bonuses[i];
                    Require(_round.PlayerStat.GetMaxValue("HP") == expectedMax,
                        "Restored HPMax rank is applied to run maximum HP");
                }
                else
                {
                    int expectedValue = baseline.GetValue(key) + direction * expected.bonuses[i];
                    Require(_round.PlayerStat.GetValue(key) == expectedValue,
                        $"Restored rank reaches the running player stat {key}: actual={_round.PlayerStat.GetValue(key)}, expected={expectedValue}");
                }
            }
            Destroy(baseline);
        }

        private static int SavedPermanentLevel(SaveGame save, string key)
        {
            var field = typeof(SaveGame).GetField(key);
            if (field == null || field.FieldType != typeof(int))
                throw new InvalidOperationException("SaveGame has no integer rank field for " + key);
            return (int)field.GetValue(save);
        }
    }
}
