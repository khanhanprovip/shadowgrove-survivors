# Eclipse Seal presentation

Historical presentation direction, retained for asset/name provenance. Current UI uses Khế Ước Nhật Thực with the Camp background and expandable two-column roster: see [OATH_THEME.md](OATH_THEME.md), [HERO_ROSTER.md](HERO_ROSTER.md) and [CURRENT_STATE.md](../../CURRENT_STATE.md). The ten approved display names below remain valid. Current boss skills do have matching translucent footprint warnings; the old no-floor-telegraph description does not override current rules.

Approved direction: **Ấn Nhật Thực**, with all ten stage names approved. This presentation preserves internal stage IDs, save identities, purchased upgrades, hero kits, encounter rules and combat stats.

## Assets and typography

- `Assets/Resources/SGJade/EclipseEmblem.png`: approved original emblem, also imported as the Windows application icon. Previous art is retained.
- `Assets/Resources/SGEclipse/Fonts`: Be Vietnam Pro Regular and SemiBold, original TTFs, SIL Open Font License and generated TMP font assets. Vietnamese glyphs are populated before building.
- `Tools/Art/EclipseThemeAuthoring.cs`: Unity API authoring entry `EclipseThemeAuthoring.Run`. Run through the pinned project Unity CLI/Pipeline, using Unity 6000.3.21f1. It imports the emblem, authors font assets, updates localized stage labels and preserves internal IDs and mode references.

Palette: background `#071115`, surface `#0B1A1D`, text `#EDF3E9`, secondary text `#B4C5BF`, jade accent `#9BD9C6`. Existing pixel portraits, skill icons and terrain remain consistent with the game's art.

`ForestUI` applies the shared layout to the existing menu, character rows and large selected portrait, three-column stage atlas, preparation, permanent upgrades, settings, HUD, skill choices, pause and results. Serialized game callbacks remain in the existing controllers. `EclipseTypography` keeps outlined TMP material instances synchronized with the selected font atlas.

Boss arrivals retain their existing duration and scaled-time pause behavior. All five use their actual sprite portrait and catalog name/color, without intercepting input or adding floor telegraphs.

## Stage display names

| Internal ID | Vietnamese | English |
|---|---|---|
| TrialLevel | Lối Rễ Cổ | Elderroot Path |
| LV2_MoonlitRuins | Phế Tích Nguyệt Ảnh | Moonshade Ruins |
| LV3_SunkenMarsh | Đầm Rễ Chìm | Drownedroot Marsh |
| LV4_AshenQuarry | Mỏ Tàn Hỏa | Cinderfall Quarry |
| LV5_FrostHollow | Khe Băng Vĩnh Dạ | Nightfrost Hollow |
| LV6_CursedVillage | Làng Giếng Đen | Blackwell Hamlet |
| LV7_ClockworkCitadel | Thành Lõi Đồng | Brassheart Citadel |
| LV8_CrimsonCathedral | Thánh Đường Huyết Nguyệt | Bloodmoon Cathedral |
| LV9_EndlessAbyss | Vực Sao Tắt | Starless Abyss |
| LV10_EclipseThrone | Điện Nhật Thực | Eclipse Sanctum |

## Character readability and checkpoints

Normal gameplay projects the hero 1.3 times larger by dividing the authored orthographic size by 1.3. Actor roots, colliders, sprite PPU, attacks and spawn distances retain their existing values. Boss framing retains the previous logical interpolation, with a display-fit floor so both participants can remain in view. The exact boss zoom can therefore be less than 30% when fitting the subjects requires it.

`CameraFollow.LogicalSize` is separate from the displayed orthographic size. Camera edge constraints and bouncing projectile limits use the original logical geometry. Display-fit relaxation must never feed back into projectile bounds or the logical interpolation.

New checkpoints store presentation revision 1 and both camera sizes. `RunPresentationMigration` upgrades a copy of revision-0 data, converts the old display size and boss baseline once, and retains its old camera size as the logical size. World state, HP, time, rewards and the original checkpoint file are preserved.

Opt-in Windows QA suites `eclipse-ui` and `readability` exercise native UI, localized names, all five banners, actual renderer projections, logical bounce bounds and current/legacy checkpoint roundtrips. Use the existing suites for UI interactions, skill choices, animation pixel coverage and cross-process saves. Execution results belong in the dated QA report; this document does not claim that a suite has run.
