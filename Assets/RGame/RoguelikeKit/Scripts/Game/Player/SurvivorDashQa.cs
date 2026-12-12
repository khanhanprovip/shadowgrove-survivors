using System;
using System.Collections;
using UnityEngine;

namespace RGame.RoguelikeKit
{
    public static class SurvivorDashQa
    {
        public static IEnumerator Run(SurvivorDash dash, Action<string> report = null)
        {
            if (dash == null)
            {
                report?.Invoke("SurvivorDash QA: FAIL, no SurvivorDash component.");
                yield break;
            }

            SurvivorDashState original = dash.CaptureCheckpointState();
            Rigidbody2D body = dash.GetComponent<Rigidbody2D>();
            Vector2 originalPosition = body != null ? body.position : (Vector2)dash.transform.position;
            Vector2 originalVelocity = body != null ? body.linearVelocity : Vector2.zero;
            bool rowanMovesWithInput = SurvivorDash.ResolveDashDirection(StarterWeaponKind.ThornSlash,
                Vector2.up, Vector2.right) == Vector2.up;
            bool lyraMovesWithInput = SurvivorDash.ResolveDashDirection(StarterWeaponKind.DarkOrb,
                Vector2.left, Vector2.right) == Vector2.left;
            bool kaelRetreats = SurvivorDash.ResolveDashDirection(StarterWeaponKind.Arrow,
                Vector2.left, Vector2.right) == Vector2.right;
            bool kaelRetreatsFromFacing = SurvivorDash.ResolveDashDirection(StarterWeaponKind.Arrow,
                Vector2.zero, Vector2.down) == Vector2.up;
            bool profilesHaveDistinctTravel =
                Mathf.Abs(SurvivorDash.DurationFor(StarterWeaponKind.ThornSlash) * SurvivorDash.SpeedFor(StarterWeaponKind.ThornSlash) - 2.16f) < 0.01f &&
                Mathf.Abs(SurvivorDash.DurationFor(StarterWeaponKind.DarkOrb) * SurvivorDash.SpeedFor(StarterWeaponKind.DarkOrb) - 2.88f) < 0.01f &&
                Mathf.Abs(SurvivorDash.DurationFor(StarterWeaponKind.Arrow) * SurvivorDash.SpeedFor(StarterWeaponKind.Arrow) - 4.32f) < 0.01f;

            var probe = new SurvivorDashState
            {
                energy = 42.5f,
                rechargeDelayRemaining = 0.6f,
                dashRemaining = 0.075f,
                dashDuration = 0.12f,
                dashSpeed = 24f,
                immunityRemaining = 0.11f,
                dashDirectionX = -0.6f,
                dashDirectionY = 0.8f,
                facingDirectionX = 1f,
                facingDirectionY = 0f,
                profileKind = (int)dash.Kind
            };
            dash.RestoreCheckpointState(probe);
            SurvivorDashState roundTrip = dash.CaptureCheckpointState();
            bool snapshotRoundTrips = Approximately(roundTrip.energy, probe.energy) &&
                                      Approximately(roundTrip.rechargeDelayRemaining, probe.rechargeDelayRemaining) &&
                                      Approximately(roundTrip.dashRemaining, probe.dashRemaining) &&
                                      Approximately(roundTrip.dashDuration, probe.dashDuration) &&
                                      Approximately(roundTrip.dashSpeed, probe.dashSpeed) &&
                                      Approximately(roundTrip.immunityRemaining, probe.immunityRemaining) &&
                                      Approximately(roundTrip.dashDirectionX, -0.6f) &&
                                      Approximately(roundTrip.dashDirectionY, 0.8f);
            dash.RestoreCheckpointState(original);
            if (body != null)
            {
                body.position = originalPosition;
                body.linearVelocity = originalVelocity;
                Physics2D.SyncTransforms();
            }

            report?.Invoke("SurvivorDash QA: " + (rowanMovesWithInput ? "PASS" : "FAIL") + " Rowan input direction.");
            report?.Invoke("SurvivorDash QA: " + (lyraMovesWithInput ? "PASS" : "FAIL") + " Lyra input direction.");
            report?.Invoke("SurvivorDash QA: " + (kaelRetreats && kaelRetreatsFromFacing ? "PASS" : "FAIL") + " Kael retreat direction.");
            report?.Invoke("SurvivorDash QA: " + (profilesHaveDistinctTravel ? "PASS" : "FAIL") + " profile travel distances.");
            report?.Invoke("SurvivorDash QA: " + (snapshotRoundTrips ? "PASS" : "FAIL") + " mid-dash checkpoint state round-trip.");

            bool blockerStopsDash = false;
            if (body != null)
            {
                var wall = new GameObject("SurvivorDash_QA_Blocker", typeof(BoxCollider2D));
                wall.transform.position = body.position + new Vector2(0.88f, 0.22f);
                wall.GetComponent<BoxCollider2D>().size = new Vector2(0.2f, 0.8f);
                Physics2D.SyncTransforms();
                float safeDistance = dash.SafeTravelDistance(Vector2.right, 1.8f);
                blockerStopsDash = safeDistance > 0f && safeDistance < 1.2f;
                UnityEngine.Object.Destroy(wall);
                Physics2D.SyncTransforms();
            }
            report?.Invoke("SurvivorDash QA: " + (blockerStopsDash ? "PASS" : "FAIL") + " collider cast stops before a wall.");

            yield return null;
        }

        private static bool Approximately(float left, float right)
        {
            return Mathf.Abs(left - right) <= 0.001f;
        }
    }
}
