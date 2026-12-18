# Survivor dodge and levitation art — 2026-12-14

`SurvivorMotion.png` is the original transparent 4×4 sheet generated with the built-in imagegen editor from the project's Kael_04, Rowan_10 and Lyra_00 PNGs. Rows: Kael's backward hop, Rowan's grounded thorn lunge, Lyra hover loop, Lyra magical glide. The file is 1254×1254, so authoring divides at integer quarter boundaries and pads the one-pixel cell-size differences instead of assuming 256-pixel cells.

Run `Tools/Art/SurvivorMotionAuthoring.cs`, entry `SurvivorMotionAuthoring.Run`, through the project Unity CLI. It removes disconnected tiny alpha specks, point-samples the poses at each original hero's visible height, checks complete silhouettes away from crop edges, and saves 16 sprites under `Assets/Resources/SGMotion`. Each canvas is 192×192, PPU 60, pivot (96,54.4) pixels. Grounded feet stay near y=16; Lyra feet stay near y=36; Kael's hop rises through approximately y=16/27/48/16. The collision/rigidbody ground position stays unchanged.

Three Dash clips use the existing dash durations. Lyra Idle/Run/Attack use hover/glide art, replacing the walking appearance. Runtime prefabs use Jade Animator Override Controllers: the authoring rebuilds their clip lookup while retaining their GUIDs, preserves Rowan/Kael's ordinary Jade animations and clears Lyra's old gait overrides. Updating only the base controller does not prove the live rig uses new art.

`MotionOriginal` preserves the pre-change Lyra clips. All old frame PNGs and the unused original Jade clips remain available in the project/Git history. The generated sheet stays here for reproducibility; no runtime asset depends on the generator's external cache path.

Native `survivor-motion` samples all four authored dash sprites through GPU rendering, observes live Space-driven pose changes and verifies ground-collider position and recovery. `lyra-gait` now covers four levitation poses while moving both directions. Paused pose screenshots freeze time while PNGs are written; the separate real-time HUD screenshots verify the dash-charge display.

Follow-up: run `LyraFlightAuthoring.Run` after the base authoring to keep the dedicated moving side-flight poses. See [LyraFlight.md](LyraFlight.md) for the source, final prompt and verification; Idle retains the original hover loop.
