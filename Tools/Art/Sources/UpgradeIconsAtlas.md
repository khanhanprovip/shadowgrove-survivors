# Permanent upgrade icon repair — 2026-12-13

The Jade atlas has uneven row boundaries. The original `JadeArt.Icons` equal-grid crop split the lower frames and included fragments of neighbouring borders (notably Duration, MoveSpeed and Magnet).

`UpgradeIconsAtlas.png` preserves the original source. Run `Tools/Art/UpgradeIconRepair.cs`, entry `UpgradeIconRepair.Run`, through the project Unity CLI. It extracts all 14 complete attribute frames using inspected coordinates and fits them within a 90-pixel area on a transparent 96×96 canvas. Point sampling, existing asset paths/GUIDs, single-sprite imports and zero slice borders are retained. Attack icons and gameplay data are unchanged.

`Temp/UpgradeIcons/repaired.png` is the generated overview. Pre-repair icons are available in Git history and the local `Temp/restore/UpgradeIcons` restore point. Native `ui` checks every permanent tile through the EventSystem in VI/EN; `permanent-write,permanent-read` cover purchasing and restart persistence. Review the native shop captures for visual completeness.
