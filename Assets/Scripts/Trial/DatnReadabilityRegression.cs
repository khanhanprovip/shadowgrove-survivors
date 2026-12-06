using System;
using System.Collections;
using System.Globalization;
using System.Linq;
using System.Reflection;
using RGame.RoguelikeKit;
using UnityEngine;

namespace DATN.Trial
{
    public sealed partial class DatnRegression
    {
        private const float OriginalGameplayOrthographicSize = 8.5f;
        private static readonly BindingFlags ReadabilityFieldFlags =
            BindingFlags.Instance | BindingFlags.NonPublic;

        private IEnumerator CheckReadability()
        {
            foreach (string hero in Heroes)
            {
                yield return EnterRound(0, hero);
                yield return null;
                CheckRegularHeroProjection(hero);
                CheckLogicalBounceEnvelope(hero, "regular run");
                yield return CheckPresentationCheckpoint(hero, "regular run", legacyFixture: false);
                yield return CheckPresentationCheckpoint(hero, "regular run", legacyFixture: true);
                _round.ExitToMainMenu();
                yield return WaitForMenu();

                yield return EnterRound(8, hero);
                JumpClock(299.95f);
                var director = FindFirstObjectByType<EndlessBossDirector>();
                yield return Wait(() => director.ActiveBoss != null, hero + " receives the first Endless boss");
                var boss = director.ActiveBoss;
                yield return Wait(() => boss != null && !boss.Entering, hero + " finishes the boss entrance");
                yield return new WaitForSecondsRealtime(2f);

                CheckBossHeroProjection(hero, director, boss);
                CheckLogicalBounceEnvelope(hero, "boss encounter");
                yield return CheckPresentationCheckpoint(hero, "boss encounter", legacyFixture: false);
                yield return CheckPresentationCheckpoint(hero, "boss encounter", legacyFixture: true);
                _round.ExitToMainMenu();
                yield return WaitForMenu();
            }
        }

        private void CheckRegularHeroProjection(string hero)
        {
            Camera camera = Camera.main;
            SpriteRenderer renderer = HeroBodyRenderer();
            float logicalSize = CameraFollow.LogicalSize(camera);
            float projected = ProjectedHeight(camera, renderer.bounds);
            float oldProjection = ProjectedHeightAtSize(renderer.bounds, logicalSize, camera);
            float gain = oldProjection > 0f ? projected / oldProjection : 0f;

            Record("INFO", $"Readability regular {hero}: screen={Screen.width}x{Screen.height}, renderer={renderer.bounds.size.y:F3}wu, logicalOrtho={logicalSize:F3}, displayOrtho={camera.orthographicSize:F3}, height={projected:F1}px, oldView={oldProjection:F1}px, gain={gain:F3}x");
            Require(Mathf.Abs(logicalSize - OriginalGameplayOrthographicSize) < .01f,
                hero + " keeps the original logical camera size in regular play");
            Require(Mathf.Abs(gain - CameraFollow.ReadabilityScale) < .02f,
                hero + " projects 30% larger through its actual SpriteRenderer bounds");
        }

        private void CheckBossHeroProjection(string hero, EndlessBossDirector director, EndlessBossEnemy boss)
        {
            Camera camera = Camera.main;
            SpriteRenderer heroRenderer = HeroBodyRenderer();
            BossVisualAnimation visual = boss.GetComponent<BossVisualAnimation>();
            Bounds heroBounds = heroRenderer.bounds;
            Bounds bossBounds = visual != null ? visual.StableWorldBounds : boss.MySpriteRenderer.bounds;

            float baseDisplaySize = (float)typeof(EndlessBossDirector)
                .GetField("baseCameraSize", ReadabilityFieldFlags).GetValue(director);
            float logicalBaseSize = CameraFollow.ToLogicalOrthographicSize(baseDisplaySize, camera);
            Bounds subjects = bossBounds;
            Vector3 heroPosition = _round.GlobalConfig.GlobalPlayer.transform.position;
            subjects.Encapsulate(heroPosition + Vector3.up * 2f);
            subjects.Encapsulate(heroPosition - Vector3.up);
            Bounds padded = subjects;
            padded.Expand(new Vector3(5f, 5f, 0f));

            float logicalTarget = Mathf.Max(logicalBaseSize * 1.2f, padded.size.y * .55f,
                padded.size.x * .55f / camera.aspect);
            logicalTarget = Mathf.Min(logicalBaseSize * 2.2f, logicalTarget);
            float zoom = CameraFollow.LogicalZoomMultiplier(camera);
            float fitDisplay = Mathf.Max(subjects.extents.y + .25f + logicalTarget * .18f,
                (subjects.extents.x + .25f) / camera.aspect);
            float expectedDisplaySize = Mathf.Min(logicalTarget,
                Mathf.Max(logicalTarget / zoom, fitDisplay));
            float expectedGain = logicalTarget / expectedDisplaySize;

            float heroPixels = ProjectedHeight(camera, heroBounds);
            float bossPixels = ProjectedHeight(camera, bossBounds);
            float worldRatio = bossBounds.size.y / Mathf.Max(.001f, heroBounds.size.y);
            float pixelRatio = bossPixels / Mathf.Max(.001f, heroPixels);
            float heroGain = heroPixels /
                Mathf.Max(.001f, ProjectedHeightAtSize(heroBounds, logicalTarget, camera));

            Record("INFO", $"Readability boss {hero}: displayOrtho={camera.orthographicSize:F3}, oldFrame={logicalTarget:F3}, expectedDisplay={expectedDisplaySize:F3}, hero={heroPixels:F1}px, boss={bossPixels:F1}px, relative={pixelRatio:F2}x/{worldRatio:F2}x, gain={heroGain:F3}x");
            Require(Mathf.Abs(camera.orthographicSize - expectedDisplaySize) < .08f,
                hero + " boss camera follows the scaled original adaptive framing with a subject fit clamp");
            Require(Mathf.Abs(heroGain - expectedGain) < .02f && heroGain >= 1f,
                hero + " keeps the intended boss readability zoom unless the subject fit clamp needs more room");
            Require(Mathf.Abs(pixelRatio - worldRatio) < .03f,
                hero + " preserves the boss-to-hero visual size ratio");
            Require(IsBoundsVisible(camera, heroBounds) && IsBoundsVisible(camera, bossBounds),
                hero + " and boss remain inside the camera frame");
        }

        private void CheckLogicalBounceEnvelope(string hero, string phase)
        {
            Camera camera = Camera.main;
            float logicalSize = CameraFollow.LogicalSize(camera);
            Bounds bounce = BouncingSkill.GetLogicalBounceBounds(camera);
            float expectedHalfHeight = logicalSize * .9f;
            float expectedHalfWidth = expectedHalfHeight * camera.aspect;
            Vector3 center = camera.transform.position;

            Record("INFO", $"Bounce envelope {hero} {phase}: logicalOrtho={logicalSize:F3}, worldBounds={bounce.size.x:F3}x{bounce.size.y:F3}");
            Require(Mathf.Abs(bounce.extents.y - expectedHalfHeight) < .01f &&
                    Mathf.Abs(bounce.extents.x - expectedHalfWidth) < .01f,
                hero + " retains the original 5–95% viewport bounce envelope in world units");
            Require(Mathf.Abs(bounce.center.x - center.x) < .001f &&
                    Mathf.Abs(bounce.center.y - center.y) < .001f,
                hero + " bounce envelope stays centered on the active camera");
        }

        private IEnumerator CheckPresentationCheckpoint(string hero, string phase, bool legacyFixture)
        {
            _round.Pause();
            yield return null;

            Camera camera = Camera.main;
            var source = new RunCheckpointWorld(_round).Capture();
            float savedDisplaySize = source.cameraSize;
            float savedLogicalSize = source.logicalCameraSize;
            Vector3 savedCameraPosition = source.cameraPosition;
            float savedHeroPixels = ProjectedHeight(camera, HeroBodyRenderer().bounds);

            var director = FindFirstObjectByType<EndlessBossDirector>();
            var baseSizeField = typeof(EndlessBossDirector)
                .GetField("baseCameraSize", ReadabilityFieldFlags);
            float savedBaseDisplaySize = (float)baseSizeField.GetValue(director);
            float savedLogicalBaseSize = CameraFollow.ToLogicalOrthographicSize(savedBaseDisplaySize, camera);
            float expectedDisplaySize = savedDisplaySize;
            float expectedBaseDisplaySize = savedBaseDisplaySize;
            float sourceCameraSize = source.cameraSize;

            Require(source.presentationRevision == CameraFollow.PresentationRevision,
                hero + " writes the current camera presentation revision to checkpoints");

            if (legacyFixture)
            {
                source.presentationRevision = 0; source.logicalCameraSize = 0;
                source.cameraSize = savedLogicalSize;
                expectedDisplaySize = CameraFollow.ToDisplayOrthographicSize(savedLogicalSize, camera); savedHeroPixels = ProjectedHeightAtSize(HeroBodyRenderer().bounds, expectedDisplaySize, camera);
                expectedBaseDisplaySize = CameraFollow.ToDisplayOrthographicSize(savedLogicalBaseSize, camera);
                var directorState = source.systems.Single(system => system.type == typeof(EndlessBossDirector).FullName);
                var serializedBaseSize = directorState.fields.Single(field => field.name == "baseCameraSize");
                serializedBaseSize.value = savedLogicalBaseSize.ToString("R", CultureInfo.InvariantCulture);
                sourceCameraSize = source.cameraSize;
            }

            camera.orthographicSize = expectedDisplaySize + .37f;
            camera.transform.position = savedCameraPosition + Vector3.right * 3f;
            yield return new RunCheckpointWorld(_round).Restore(source);

            float restoredLogicalSize = CameraFollow.LogicalSize(camera);
            Bounds bounce = BouncingSkill.GetLogicalBounceBounds(camera);
            float restoredHeroPixels = ProjectedHeight(camera, HeroBodyRenderer().bounds);
            float restoredBaseDisplaySize = (float)baseSizeField.GetValue(director);
            float restoredLogicalBaseSize = CameraFollow.ToLogicalOrthographicSize(restoredBaseDisplaySize, camera);

            Record("INFO", $"Checkpoint camera {hero} {phase} {(legacyFixture ? "legacy" : "current")}: savedDisplay={savedDisplaySize:F3}, restoredDisplay={camera.orthographicSize:F3}, logical={restoredLogicalSize:F3}, directorBase={restoredBaseDisplaySize:F3}, bounce={bounce.size.x:F3}x{bounce.size.y:F3}");
            Require(Mathf.Abs(camera.orthographicSize - expectedDisplaySize) < .01f &&
                    Vector3.Distance(camera.transform.position, savedCameraPosition) < .01f,
                hero + " restores its exact saved display camera pose");
            Require(Mathf.Abs(restoredLogicalSize - savedLogicalSize) < .01f &&
                    Mathf.Abs(restoredLogicalBaseSize - savedLogicalBaseSize) < .01f &&
                    Mathf.Abs(restoredBaseDisplaySize - expectedBaseDisplaySize) < .01f,
                hero + " preserves logical current and boss-base camera sizes without double scaling");
            Require(Mathf.Abs(bounce.extents.y - savedLogicalSize * .9f) < .01f &&
                    Mathf.Abs(bounce.extents.x - savedLogicalSize * .9f * camera.aspect) < .01f,
                hero + " restores the same world-space bounce envelope from current and legacy checkpoints");
            Require(Mathf.Abs(restoredHeroPixels - savedHeroPixels) < .5f,
                hero + " keeps the same projected SpriteRenderer height after camera restore");
            Require(Mathf.Abs(source.cameraSize - sourceCameraSize) < .001f,
                hero + " legacy migration leaves the source checkpoint fixture unchanged");
            Require(source.presentationRevision == (legacyFixture ? 0 : CameraFollow.PresentationRevision),
                hero + " legacy migration upgrades a copy of the checkpoint state");

            _round.Resume();
            yield return null;
        }

        private SpriteRenderer HeroBodyRenderer()
        {
            return _round.GlobalConfig.GlobalPlayer.GetComponent<PlayerAnim>().MyAnimator
                .GetComponent<SpriteRenderer>();
        }

        private static float ProjectedHeight(Camera camera, Bounds bounds)
        {
            Vector3 bottom = camera.WorldToScreenPoint(new Vector3(bounds.center.x, bounds.min.y, bounds.center.z));
            Vector3 top = camera.WorldToScreenPoint(new Vector3(bounds.center.x, bounds.max.y, bounds.center.z));
            return Mathf.Abs(top.y - bottom.y);
        }

        private static float ProjectedHeightAtSize(Bounds bounds, float orthographicSize, Camera camera)
        {
            return bounds.size.y * camera.pixelRect.height / (2f * Mathf.Max(.001f, orthographicSize));
        }

        private static bool IsBoundsVisible(Camera camera, Bounds bounds)
        {
            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = new Vector3(
                    (i & 1) == 0 ? bounds.min.x : bounds.max.x,
                    (i & 2) == 0 ? bounds.min.y : bounds.max.y,
                    (i & 4) == 0 ? bounds.min.z : bounds.max.z);
                Vector3 viewport = camera.WorldToViewportPoint(corner);
                if (viewport.x < 0f || viewport.x > 1f || viewport.y < 0f || viewport.y > 1f)
                    return false;
            }
            return true;
        }
    }
}
