# Shadowgrove Survivors

## GitHub delivery

- The user's repository is `https://github.com/khanhanprovip/shadowgrove-survivors` (`origin`, branch `main`). The original kit remains `upstream`; retain its license and attribution.
- The user requests that completed, verified changes be committed and pushed to their repository automatically. Report the commit hash and push result after each completed batch; keep unfinished changes outside that commit. Do not ask again for an ordinary push already covered by this instruction.
- Keep build outputs, QA logs/profiles, Unity caches and downloaded tool binaries out of Git. Do not force-push or rewrite existing history.

Unity 2D project. Read `.agents/skills/using-unity/SKILL.md` and its relevant reference before Unity work. The project-local CLI and operator guide are in `Tools/UnityHarness/README.md`.

## Development loop

- Inspect Git status first; preserve existing edits. Use the exact Editor version from `ProjectSettings/ProjectVersion.txt`.
- Use the official project-local Unity CLI/Pipeline for Editor inspection and scene/prefab authoring. Keep multi-line authoring scripts outside Assets and execute with `script run`.
- Start gameplay from `Assets/RGame/RoguelikeKit/Scenes/Initialization.unity`.
- The three survivor prefabs use the built-in sprite material. Hit feedback must support shaders without `_BlendColor`/`_Alpha` and preserve sprite opacity; `hit-feedback` verifies this on the actual prefabs.
- Rowan/Lyra/Kael sheets have 4 Idle frames in the top row, 6 Run frames in the middle and 6 Attack frames in the bottom. The last two top cells are transparent. Verify rendered pixel coverage, since a non-null Sprite can still be completely invisible.
- Read a console cursor before changes; inspect errors since that cursor after verification. Do not clear the console. Confirm frames advance when verifying Play Mode.
- For existing Editor sessions, use `python Tools/UnityHarness/harness.py live -- <command>`. Always target this project; the wrapper supplies the project path.
- Close the project's Editor before cold `probe`, `build`, `verify`, or `legacy` operations. Do not terminate a user's Editor to free the project lock.

## Verification

```powershell
./Tools/UnityHarness/harness.ps1 doctor
python -m unittest discover -s Tools/UnityHarness -p test_harness.py -v
./Tools/UnityHarness/harness.ps1 probe
./Tools/UnityHarness/harness.ps1 verify --suites all
```

Choose suites relevant to the change. Available Windows suites: menus, backgrounds, skills, ui, survival, killtarget, endless, animations, hit-feedback, skill-lifetime, audio, settings-write, settings-read, art, combat-pickups, survival-boundary. Run settings-write before settings-read in the same invocation. `backgrounds` visits all ten stages and verifies terrain identity, world bounds, movement and pause. `legacy --case Smoke45|Flow65|Full100|Lose60|KillTargetLevel` wraps existing Editor tests; verify their actual reports before claiming success.

Results live under `Tools/UnityHarness/artifacts/`. Inspect summary, individual assertions, runtime logs and process exit codes. A missing report, timeout, FAIL assertion, exception or nonzero exit is a failure even when other assertions pass. Hidden-window screenshots do not prove visual quality. Report what was executed and what remains unverified.

Use isolated QA profiles; never reset real player saves to make a test pass. Keep existing gameplay/art direction unless the task calls for changing it. Use existing local tools first; obtain user approval before introducing paid services or API usage.

Current campaign rules (updated 2026-12-24): stages 1–8 require 300 ordinary-survival seconds, excluding boss encounters/entrances. One themed boss appears at minute five; defeat it to win and unlock the next stage. Campaign boss: 600 HP and 30 attack. Stage 9 remains Endless with its shuffled five-boss deck and 300/+300 encounter HP schedule; 1200 combat-excluded survival seconds unlock stage 10 Boss Rush without ending the run. Boss Rush retains ten initial choices at level 11 and infinite shuffled bosses with five-second intermissions. Purchased ranks and gold must remain intact. Campaign progress lives in its own atomic `Shadowgrove.progress.json` envelope; a legitimate resumed stage preserves access to that saved stage. Revision-one 15-minute campaigns migrate in memory to the five-minute clock, clamped at 300 seconds, preserving world/HP and existing boss/reward state. Only pre-campaign Endless files restart the combat-excluded clock; revision-one Endless progress is preserved.

Actor hitboxes (2026-12-24): `Tools/Art/ActorHitboxAuthoring.cs` fits fixed symmetric torso hurtboxes to opaque sprite pixels and separate solid footprints using Unity APIs. Keep transparency/capes/wings outside the full-canvas hit bounds. Checkpoints record actorColliderRevision=1; older actor snapshots retain the newly authored collider shape while restoring enabled state and other world data. New boss encounters move both actors to safe central positions and cancel active dash movement, preserving HP, charges and inventory. Resume never repositions an existing encounter. `actor-hitboxes` checks three heroes' mirrored Idle/Run/Attack poses, physics overlap boundaries, all five bosses and real torso-targeted missiles; `five-minute-migration` covers revision-one checkpoint compatibility.

Creature expansion (2026-12-25): `Tools/Art/EnemyExpansionAuthoring.cs` authors nine stage creatures and three boss-related servants through Unity APIs. Twelve 4x3 source sheets live in `Tools/Art/Sources/EnemyExpansion`; slice complete alpha silhouettes with transparent margins, rather than clipping art to rigid cells. `ThemedEnemyBrain` takes over movement after the original BaseEnemy initializes, preserving old checkpoint component identities. After 15 ordinary seconds, stage creatures replace part of the existing spawn budget; never add an independent wave or bypass the shared 40-actor cap. Boss Rush keeps ordinary waves off. Preserve 30/90 base HP and existing time/stage scaling. The three servants retain the 15-second, 10%-HP/20%-attack/no-reward rules. `creatures,creature-save,creature-minions` cover real attacks, pixel coverage, shield/landing/slowdown, formation links, hazard cleanup and save/menu/load. Creature hazards are functional checkpoint entities, including LineRenderer roots; restore their geometry, owner, age and hit-once state, and preload persistent effect sprites before restoring renderer references.

`creature-hitboxes` (2026-12-26) samples all 12 poses of all nine creatures/three servants in renderer-flip and root-mirror modes against actual alpha and Collider2D points, then checks real Lyra missile hits from both sides and contact-trigger hit/miss boundaries. Keep ground footprints separate from torso hurtboxes; ground area hazards intentionally use the player root, while projectiles intersect the torso collider. The sprite alpha baseline and footprint bottom are both at the actor pivot. Do not treat an Idle-only rectangle-height check as full animation/facing collision verification.

Thorn Regent, Crimson Harvester and Abyss Oracle summon one distinct servant every 15 active combat seconds independently of their five attacks. They may continue beyond three servants, while respecting the shared 40-actor enemy cap. Servants snapshot 10% boss maximum HP and 20% boss Attack, drop no EXP/gold, and disappear on boss death. Rowan/Lyra/Kael dash with Space using three charges (approved 2026-12-14). Internally retain the 0–100 energy save scale, cost 100/3 per dash and recharge 15/sec after a one-second delay; first 0.2s is damage-immune. Kael retreats and shoots forward. Preserve collision/stage constraints, dash energy, active dash and its functional missiles/orbs in checkpoints.

Expansion suites: `expansion-campaign,expansion-progress-read` share a QA profile for restart unlock validation; `expansion-endless`, `expansion-ui`, `expansion-dash`, `expansion-migration` cover the new rules. Old cases explicitly asserting 90/120-second wins or KillTarget map assignments describe retired scenarios and must be migrated before being used as current acceptance criteria. Use fresh isolated profiles for progression checks, and explicit unlocked-stage fixtures for unrelated map/UI inspection; never bypass locks in product code.

All level gains fully heal living players; checkpoint restoration must preserve saved HP. Resource boss/minion prefabs receive the live GlobalConfigSO/PoolRuntimeSO context at runtime, rather than embedding duplicate mutable singleton assets. Keep giant bosses behind the survivor. Boss casts use visible windup/body motion plus translucent footprint previews at least 0.8 seconds before damage (approved 2026-12-13); previews match the line, disc, ring, projectile path or orbit sweep. Keep cast-name warnings off. Active damage effects remain visible. Boss arrival banners must be localized, nonblocking, and pause with gameplay. Author prefab/animation/asset changes with Unity APIs through the project CLI; never edit YAML by hand.

The user prefers game audio muted during automated playtests. Use `Tools/UnityHarness/game-audio.ps1` to mute Shadowgrove sessions only; keep Windows output and other apps unchanged. A bounded `-WatchSeconds` can cover new Player launches. Keep Unity's audio engine running so audio regression tests can measure its output. Stop any mute watcher created for the run when the work finishes.

For checkpoints predating functional-root capture, discard only boss hazards whose serialized component lacks shape geometry, retain other recorded state, and display a localized pause notice (user approved 2026-12-13). New hazards must round-trip their windup/active age, geometry, owner/target and hit-once state; do not exclude an entity root merely because it has a LineRenderer. `boss-readability` covers current warning/active saves and the incomplete legacy fixture.

Defaults approved 2026-12-14: first-run settings and Restore Defaults use RecommendedSettings, based on the current game-window display plus rendering GPU/RAM. Keep manually selected settings; saved UseRecommendedDisplay=true recomputes display on startup. Windows Player 6000.3 does not implement DisplayInfo.resolutions: use Screen.resolutions and add the current monitor's native mode when missing. Never hardcode the lowest resolution as the recommended setting. --native-display on the harness omits launch resolution overrides for startup verification.

Survivor art approved 2026-12-14: Resources/SGMotion has four dash poses per hero and four Lyra hover poses. Lyra's active Idle/Run/Attack use hover/glide art, with the same collision/movement rules. The old 160px frames remain as source/reference. New motion sprites use 192px canvases, 60 PPU and pivot (96,54.4) pixels; Kael's hop and Lyra's elevation are painted visual offsets. Prefabs use Jade AnimatorOverrideControllers: rebuild/update those mappings as well as the base graph when adding states, preserving their GUIDs and Rowan/Kael's ordinary clips. Tools/Art/SurvivorMotionAuthoring.cs reproduces the imports and clip wiring; survivor-motion and lyra-gait verify live rendered poses.

Lyra side-flight follow-up: Run now uses four separate SGMotion/LyraFlight poses (leaned torso, trailing hair/cape), mirrored by existing movement facing for A/D. Idle keeps LyraHover. Run Tools/Art/LyraFlightAuthoring.cs after SurvivorMotionAuthoring.cs when rebuilding art, so the dedicated moving loop is retained. Keep collider, speeds, attacks and dash mechanics unchanged.

Restart confirmation approved 2026-12-14: Pause and victory/defeat Restart buttons call RequestRestart and show the localized modal before invoking Restart. Cancel/Escape leave the current run/result and checkpoint untouched; keep existing gold banking semantics. confirmations covers pause VI/EN/cancel/accept; result-navigation covers real mouse cancel/accept on victory, campaign/Endless defeat and Boss Rush defeat.

Use Tools/UnityHarness/package_release.py for Windows runtime delivery. Extended-length paths must cover enumeration/stat as well as copying/hashing: a 261-character builtin-assets bundle path can make an unprefixed Path.is_file() return false and silently drop the bundle. Verify the copied game starts from Initialization and run relevant suites from the delivered exe; do not treat a hash inventory of an incomplete copy as sufficient verification.
