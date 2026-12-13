# Lyra rear-leg repair — 2026-12-13

All six run poses obscured the rear leg. Sprite rectangles and animation references were intact; the problem was in the painted silhouettes.

`LyraRunOriginal/` preserves the original six PNGs. `LyraRunRepair.png` is a transparent 3×2 repair sheet generated with the built-in imagegen editor from a montage of those originals. The request was to show distinct legs/boots through the six running poses while retaining the design and palette.

Execute `Tools/Art/LyraRunRepair.cs` with entry `LyraRunRepair.Run` through the project Unity CLI. It point-samples the correction sheet and inserts only missing rear-leg pixels into transparent space behind the existing art. Every originally painted pixel is retained. Canvas 160×160, sole y=16, PPU 60 and pivot (0.5,0.34) are unchanged; clip/controller/timing and gameplay are unchanged.

Native `lyra-gait` drives movement left/right and captures all six live run frames with visibility/opacity/pivot checks. `animations` and `hit-feedback` cover regressions on all three characters. The generated art and original source frames are kept here for an idempotent repair and rollback.
