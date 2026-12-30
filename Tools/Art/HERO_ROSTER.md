# Camp background and expandable character roster

The character selector now uses a two-column, vertically scrolling roster and a separate detail panel. Cards keep their height as more entries are added. The shipped roster remains Rowan, Lyra and Kael; the twelve-entry fixture exists only in the opt-in `roster-expansion` QA suite.

To add a character later:

1. Create a `CharacterSelectConfigSO` using the existing Create menu and give it a unique `CharacterName`.
2. Assign its actual character prefab, portrait (`CharacterImage`) and starter icon (`BeginSkillImage`). These must be real assets; the roster does not generate gameplay or art for a new character.
3. Fill the optional VI/EN role, passive and signature copy fields. Existing Rowan/Lyra/Kael entries retain their current localized fallback text. New entries use their own configured portrait and copy instead of being presented as Kael. Displayed range is read from the prefab's `StarterWeaponProfile.Range`.
4. Add the config to `CharacterSelectPanel`'s serialized `mCharacterSos` list through the Unity Inspector/API. The UI lays out further rows automatically. `AddCharacter(config)` provides the same event wiring for future runtime additions and prevents duplicate configs.
5. Verify both languages, selection/confirmation, native wheel/content/scrollbar input and the new character's actual combat separately. Adding an entry alone does not implement its weapon, passive or save compatibility.

`HeroRosterPresentation` resolves presentation data without changing combat stats. `HeroRosterLayout` owns the scroll viewport, grid and detail panel. `OathHeroGrid` sizes cards using the viewport width, two columns and fixed row height.

The new opaque background is `Assets/Resources/SGOath/Camp.png`, imported with Point filtering, Clamp wrapping, no mipmaps and no texture compression by `OathCampAuthoring.cs`. Source: `Tools/Art/Sources/CampBackground_2026-12-30.png`. It is generated pixel-style art with a restrained palette and a quiet campsite composition. `Sanctuary.png` is retained. World/map textures are unchanged.

All styled buttons use one neutral idle surface. Hover, pointer press and keyboard focus provide emphasis; persistent selected-card frames remain separate. Styled legacy `UIHoverTrigger` components are disabled so their square decorations cannot reappear. Confirmation actions have the same idle styling as Cancel.

Regression suites: `roster-expansion`, `hover-feedback`, `oath-ui`, `panel-layout`, `ui-interactions`, `confirmations`. Run at 1280×720, 1280×800 and 1920×1080 before delivering a new build.
