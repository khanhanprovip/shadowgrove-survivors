# Stage-one tutorial

Current rules: [CURRENT_STATE.md](../../CURRENT_STATE.md). Versioned acceptance results and limits: [QA_CURRENT.md](QA_CURRENT.md). This design document does not imply every harness suite was rerun after Tutorial.

Approved: stage one (TrialLevel / Elderroot Path) is now a tutorial, replacing its ordinary campaign. It has no scheduled waves, time-based victory or boss. Stages 2–8 remain five-minute campaigns with a final boss, followed by Endless and Boss Rush.

The seven lessons are movement (three world units through movement input), one real dash, defeating one ordinary enemy with normal auto-attacks, collecting EXP and selecting an actual level upgrade, touching the marked 50-gold chest, pause/resume, and pressing Finish Tutorial. Only victory opens stage two. Existing purchased ranks, gold and unlock progress remain untouched.

TutorialMode owns progress through the existing IGameMode interface. TrialController handles results and unlocks. StageManager suppresses its ordinary scheduler for this mode and supplies one ordinary practice actor through the existing pool/context/hitboxes. Guided EXP and the gold chest use the existing functional pickup components. Ambient map chests are omitted from Tutorial so they do not compete with its marked reward target. The ordinary maps retain their props.

TutorialGuideView displays localized VI/EN instructions and a target marker without an input-blocking full-screen image. It hides while skills/pause/settings/results are open. The authored name and terrain of Elderroot Path are retained; selector/briefing objective text and its mode label identify Tutorial.

Progress, lesson baselines and the current target are serialized using the existing mode/world checkpoint paths. The guided EXP amount is an instance override reset on pool request; it never changes the normal EXP prefab. Resume preserves the saved lesson and its existing pickup rather than creating duplicates. An existing pre-tutorial stage-one Survival checkpoint resolves to the legacy five-minute campaign for that saved run; new starts and restarts use Tutorial.

Authoring: execute Tools/Art/TutorialAuthoring.cs with the project Unity CLI `script run`. Do not edit scene/prefab/asset YAML manually. GameModeId.Tutorial is appended as value 4 so the existing serialized IDs remain unchanged.

Regression: `harness.py verify --suites tutorial,tutorial-progress-read --width 1280 --height 720 --timeout 420`. The pair shares one isolated QA profile; tutorial plays all three actual survivors with Input System keyboard/mouse, uses the real save confirmation and Continue button for Rowan, verifies nearby chest position, actual gold delta, no timer/boss win and stage-two-only unlock. tutorial-progress-read checks persistence in a new native Player. Repeat Tutorial at 1280×800 and 1920×1080 for text/input coverage.

Generic combat/motion regressions that formerly entered stage one now enter stage two. Map enumeration still visits all ten stages, including Tutorial. Legacy cases asserting a 90-second first-stage victory remain retired acceptance criteria.
