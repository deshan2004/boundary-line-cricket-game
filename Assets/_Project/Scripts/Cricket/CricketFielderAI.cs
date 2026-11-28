using System.Collections;
using UnityEngine;

namespace MobileRacing.Cricket
{
    /// <summary>
    /// Coordinated Fielding AI:
    /// - Predictive interception ahead of the ball's trajectory (or predicted aerial landing spot)
    /// - Diving stops/catches within 1.5-2.5m with dust burst & realistic drop-catch chance on hard dives
    /// - Smooth rotation & smart parabolic throws to whichever end has a batsman further from crease
    /// </summary>
    public class CricketFielderAI : MonoBehaviour
    {
        public Vector3 HomePosition { get; private set; }
        public string RoleName { get; private set; } = "Fielder";

        [SerializeField] private float sprintSpeed = 9.2f;
        [SerializeField] private float diveRange = 2.35f;

        private CricketPlayerModel playerModel;
        private CricketBallPhysics ball;
        private Rigidbody ballRb;
        private bool isChasing;
        private bool isThrowing;
        private float runPhase;

        private void Awake()
        {
            playerModel = GetComponent<CricketPlayerModel>();
        }

        public void Initialize(string roleName, Vector3 homePos)
        {
            RoleName = roleName;
            HomePosition = homePos;
            transform.position = homePos;
            FaceStriker();
        }

        public void SetHomePosition(Vector3 newPos)
        {
            HomePosition = newPos;
            if (!isChasing && !isThrowing)
            {
                transform.position = newPos;
                FaceStriker();
            }
        }

        private void FaceStriker()
        {
            Vector3 lookTarget = new Vector3(0f, transform.position.y, 1.22f);
            if ((lookTarget - transform.position).sqrMagnitude > 0.01f)
            {
                transform.LookAt(lookTarget);
            }
        }

        private Vector3 PredictInterceptPoint()
        {
            Vector3 bPos = ball.transform.position;
            Vector3 bVel = ballRb != null ? ballRb.linearVelocity : Vector3.zero;

            if (ball.IsInAir && bPos.y > 0.35f)
            {
                // Solve quadratic for time until ball reaches catch height (1.2m)
                float g = -Physics.gravity.y;
                float h = Mathf.Max(0f, bPos.y - 1.1f);
                float disc = bVel.y * bVel.y + 2f * g * h;
                float tLand = Mathf.Clamp((bVel.y + Mathf.Sqrt(Mathf.Max(0f, disc))) / g, 0.05f, 3.0f);
                Vector3 landing = new Vector3(bPos.x + bVel.x * tLand, 0f, bPos.z + bVel.z * tLand);
                CricketTeamManager.Instance?.UpdateAerialLandingZone(landing, true);
                return landing;
            }

            // Ground ball predictive lookahead
            float distToBall = Vector3.Distance(transform.position, new Vector3(bPos.x, 0f, bPos.z));
            float lookahead = Mathf.Clamp(distToBall / (sprintSpeed * 1.8f), 0.10f, 0.70f);
            return new Vector3(bPos.x + bVel.x * lookahead, 0f, bPos.z + bVel.z * lookahead);
        }

        private void Update()
        {
            if (ball == null)
            {
                ball = CricketBallPhysics.Instance;
                if (ball != null) ballRb = ball.GetComponent<Rigidbody>();
            }
            if (ball == null || isThrowing) return;

            if (ball.CurrentState == BallState.HitByBat)
            {
                if (ShouldChaseBall())
                {
                    isChasing = true;
                    Vector3 intercept = PredictInterceptPoint();
                    Vector3 ballFlat = new Vector3(ball.transform.position.x, 0f, ball.transform.position.z);
                    float distToBall = Vector3.Distance(transform.position, ballFlat);

                    // Diving stop / catch if ball passes within diveRange (1.5-2.5m) and is still inside boundary
                    float distFromCenter = new Vector2(ball.transform.position.x, ball.transform.position.z - 10.06f).magnitude;
                    if (distToBall <= diveRange && ball.transform.position.y < 2.2f && distFromCenter < 58.0f)
                    {
                        bool wasDiving = distToBall > 1.35f;
                        StartCoroutine(InterceptAndThrowRoutine(wasDiving, ballFlat));
                        return;
                    }

                    Vector3 dir = intercept - transform.position;
                    dir.y = 0f;
                    if (dir.magnitude > 0.15f)
                    {
                        Vector3 moveDir = dir.normalized;
                        transform.position += moveDir * sprintSpeed * Time.deltaTime;
                        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(moveDir), Time.deltaTime * 10f);
                        runPhase += Time.deltaTime * 15f;
                        playerModel?.UpdateRunningAnimation(runPhase);
                    }
                    else
                    {
                        // Settled under aerial ball waiting for catch
                        FaceStriker();
                        playerModel?.SetFielderReadyPose();
                    }
                }
            }
            else if (isChasing || (transform.position - HomePosition).sqrMagnitude > 0.08f)
            {
                isChasing = false;
                CricketTeamManager.Instance?.UpdateAerialLandingZone(Vector3.zero, false);
                Vector3 toHome = HomePosition - transform.position;
                toHome.y = 0f;
                if (toHome.magnitude > 0.15f)
                {
                    Vector3 dir = toHome.normalized;
                    transform.position += dir * (sprintSpeed * 0.72f) * Time.deltaTime;
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 8f);
                    runPhase += Time.deltaTime * 10f;
                    playerModel?.UpdateRunningAnimation(runPhase);
                }
                else
                {
                    transform.position = HomePosition;
                    FaceStriker();
                    playerModel?.SetFielderReadyPose();
                }
            }
        }

        private bool ShouldChaseBall()
        {
            if (CricketTeamManager.Instance == null) return false;
            Vector3 ballPos = ball.transform.position;
            float myDistSq = (transform.position - ballPos).sqrMagnitude;

            int closerCount = 0;
            foreach (var other in CricketTeamManager.Instance.Fielders)
            {
                if (other == null || other == this) continue;
                if ((other.transform.position - ballPos).sqrMagnitude < myDistSq)
                {
                    closerCount++;
                    if (closerCount >= 2) return false;
                }
            }
            return true;
        }

        private IEnumerator InterceptAndThrowRoutine(bool wasDiving, Vector3 contactPos)
        {
            isThrowing = true;
            isChasing = false;
            CricketTeamManager.Instance?.UpdateAerialLandingZone(Vector3.zero, false);

            if (wasDiving)
            {
                CricketVFXManager.Instance?.SpawnPitchDust(contactPos);
            }
            playerModel?.PlayDiveAndThrowAnimation();

            // Caught Out if ball is intercepted in the air (small drop chance on hard/diving catches)
            if (ball.IsInAir)
            {
                float dropChance = wasDiving ? 0.15f : 0.04f;
                if (Random.value < dropChance)
                {
                    ball.DropCatchDeflect();
                    yield return new WaitForSeconds(0.45f);
                }
                else
                {
                    ball.TriggerCaughtOut(RoleName);
                    yield return new WaitForSeconds(0.65f);
                    playerModel?.SetFielderReadyPose();
                    isThrowing = false;
                    yield break;
                }
            }

            // Smart Throw: pick whichever end has a batsman further from their popping crease!
            Vector3 keeperTarget = new Vector3(0f, 0.65f, 0.0f);
            Vector3 bowlerTarget = new Vector3(0f, 0.65f, 20.12f);

            var tm = CricketTeamManager.Instance;
            bool throwToBowlerEnd = false;
            if (tm != null && tm.StrikerTransform != null && tm.NonStrikerTransform != null)
            {
                float strikerDist = Mathf.Abs(tm.StrikerTransform.position.z - 1.22f);
                float nonStrikerDist = Mathf.Abs(tm.NonStrikerTransform.position.z - 18.9f);
                throwToBowlerEnd = nonStrikerDist > strikerDist;
            }
            else
            {
                throwToBowlerEnd = Vector3.Distance(transform.position, bowlerTarget) < Vector3.Distance(transform.position, keeperTarget);
            }

            Vector3 throwTarget = throwToBowlerEnd ? bowlerTarget : keeperTarget;

            // Smoothly rotate toward target end before throwing
            Quaternion targetRot = Quaternion.LookRotation(new Vector3(throwTarget.x - transform.position.x, 0f, throwTarget.z - transform.position.z));
            float rotT = 0f;
            while (rotT < 0.16f)
            {
                rotT += Time.deltaTime;
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 18f);
                yield return null;
            }

            ball.InterceptAndThrow(throwTarget);

            yield return new WaitForSeconds(0.55f);
            playerModel?.SetFielderReadyPose();
            isThrowing = false;
        }
    }
}
