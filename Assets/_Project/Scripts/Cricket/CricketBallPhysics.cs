using System;
using UnityEngine;

namespace MobileRacing.Cricket
{
    public enum BallState
    {
        Idle,
        InDelivery,
        Bounced,
        HitByBat,
        ThrownByFielder,
        DeadBall
    }

    /// <summary>
    /// Realistic cricket ball physics engine:
    /// - Accurate 3D bowling trajectory with seam movement and pitch bounce
    /// - High-octane bat collision & exit velocity calculations (Six, Four, Single, Dot)
    /// - Stumps collision detection (Bowled!) with physics bail dislodgement
    /// - Boundary tracking (Aerial SIX vs Grounded FOUR)
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(SphereCollider))]
    public class CricketBallPhysics : MonoBehaviour
    {
        public static CricketBallPhysics Instance { get; private set; }

        public BallState CurrentState { get; private set; } = BallState.Idle;
        public bool IsInAir => hitByBatInAir;

        public event Action<int, string> OnBallOutcome; // runs (0, 1, 2, 4, 6), description
        public event Action OnWicketBowled;
        public event Action OnWideBall;
        public event Action<string> OnCaughtOut;
        public event Action OnRunOutAttempt;
        public event Action OnLBWAppeal;

        private Rigidbody rb;
        private SphereCollider ballCollider;
        private AudioSource ballAudioSource;
        private TrailRenderer ballTrail;

        private float deliverySpeedKmh = 142.0f;
        private Vector3 pitchLandingPoint;
        private float airSwingAcceleration;
        private float spinTurnAmount;
        private bool isBouncerDelivery;
        private float timeSinceBatStrike;
        private Vector3 lastHitDirection;
        private bool hasBouncedOnPitch;
        private bool hitByBatInAir;
        private bool lbwCheckedThisDelivery;
        private float boundaryRadius = 60.0f;
        private float pitchZOffset = 10.06f; // Pitch center
        private float maxDistanceFromPitch;

        private void Awake()
        {
            Instance = this;
            rb = GetComponent<Rigidbody>();
            ballCollider = GetComponent<SphereCollider>();

            ballAudioSource = gameObject.AddComponent<AudioSource>();
            ballAudioSource.playOnAwake = false;
            ballAudioSource.spatialBlend = 0.4f;

            rb.mass = 0.16f; // Standard 5.5 oz cricket ball
            rb.linearDamping = 0.05f;
            rb.angularDamping = 0.1f;

            SetupBallTrail();
        }

        private void SetupBallTrail()
        {
            ballTrail = gameObject.GetComponent<TrailRenderer>() ?? gameObject.AddComponent<TrailRenderer>();
            ballTrail.time = 0.35f;
            ballTrail.startWidth = 0.09f;
            ballTrail.endWidth = 0.01f;
            ballTrail.minVertexDistance = 0.05f;

            Shader trailShader = Shader.Find("Universal Render Pipeline/Particles/Unlit")
                                 ?? Shader.Find("Sprites/Default")
                                 ?? Shader.Find("Unlit/Color");
            ballTrail.sharedMaterial = new Material(trailShader) { name = "M_Ball_Trail" };
            SetTrailColor(new Color(0.2f, 0.9f, 1.0f));
        }

        private void SetTrailColor(Color c)
        {
            if (ballTrail == null) return;
            ballTrail.enabled = MatchConfig.Instance == null || MatchConfig.Instance.ShowBallTrail;
            ballTrail.startColor = c;
            ballTrail.endColor = new Color(c.r, c.g, c.b, 0f);
        }

        public void DeliverBall(Vector3 releasePos, Vector3 targetOnPitch, float speedKmh, float swingAccel, float spinTurn = 0f, bool isBouncer = false)
        {
            transform.position = releasePos;
            pitchLandingPoint = targetOnPitch;
            deliverySpeedKmh = speedKmh;
            airSwingAcceleration = swingAccel;
            spinTurnAmount = spinTurn;
            isBouncerDelivery = isBouncer;

            hasBouncedOnPitch = false;
            hitByBatInAir = false;
            lbwCheckedThisDelivery = false;
            CurrentState = BallState.InDelivery;
            CricketAnalytics.Instance?.BeginDeliveryTracking();

            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            // Compute delivery velocity vector to hit target on pitch
            float speedMs = (deliverySpeedKmh * 1000f) / 3600f;
            Vector3 diff = pitchLandingPoint - releasePos;
            float horizontalDist = new Vector2(diff.x, diff.z).magnitude;
            float timeToLanding = Mathf.Max(0.15f, horizontalDist / speedMs);

            float vy = (diff.y - 0.5f * Physics.gravity.y * timeToLanding * timeToLanding) / timeToLanding;
            Vector3 horizontalVel = new Vector3(diff.x, 0f, diff.z).normalized * speedMs;

            rb.linearVelocity = new Vector3(horizontalVel.x, vy, horizontalVel.z);

            // Realistic seam/spin angularVelocity during flight
            if (Mathf.Abs(spinTurnAmount) > 0.1f)
            {
                rb.angularVelocity = new Vector3(18f, spinTurnAmount * 18f, 0f); // High-RPM spinner revs
            }
            else
            {
                rb.angularVelocity = new Vector3(-38f, airSwingAcceleration * 4f, 0f); // Fast bowler backspin seam
            }

            if (ballAudioSource != null)
            {
                ballAudioSource.PlayOneShot(CricketAudioSynthesizer.GetBallDeliveryClip(), 0.8f);
            }
            SetTrailColor(speedKmh >= 138f ? new Color(0.2f, 0.9f, 1.0f) : new Color(1.0f, 0.78f, 0.25f));
            if (ballTrail != null) ballTrail.Clear();
        }

        private void FixedUpdate()
        {
            // Apply lateral Magnus / swing force while ball is in the air before bounce
            if (CurrentState == BallState.InDelivery && !hasBouncedOnPitch && Mathf.Abs(airSwingAcceleration) > 0.01f)
            {
                rb.AddForce(new Vector3(airSwingAcceleration, 0f, 0f), ForceMode.Acceleration);
            }

            // Realistic grass outfield friction/drag for ground shots & rolling balls
            if (CurrentState == BallState.HitByBat && !hitByBatInAir && transform.position.y < 0.28f)
            {
                Vector3 v = rb.linearVelocity;
                float grassDrag = 0.28f;
                v.x *= Mathf.Clamp01(1f - grassDrag * Time.fixedDeltaTime);
                v.z *= Mathf.Clamp01(1f - grassDrag * Time.fixedDeltaTime);
                rb.linearVelocity = v;
            }

            if (CurrentState == BallState.HitByBat)
            {
                float distFromCenter = new Vector2(transform.position.x, transform.position.z - pitchZOffset).magnitude;
                if (distFromCenter > maxDistanceFromPitch) maxDistanceFromPitch = distFromCenter;
                if (distFromCenter >= boundaryRadius)
                {
                    ResolveBoundaryOutcome();
                }
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            // 1. Pitch Bounce
            if (!hasBouncedOnPitch && (collision.gameObject.name.Contains("Pitch") || collision.gameObject.name.Contains("Outfield") || collision.gameObject.name.Contains("Ground")))
            {
                hasBouncedOnPitch = true;
                CurrentState = BallState.Bounced;

                // Pitch surface interaction: fuller deliveries skid faster, short/bouncer deliveries rise steeper
                float bounceZ = transform.position.z;
                float restitution;
                float speedRetention;

                if (isBouncerDelivery || bounceZ > 7.5f)
                {
                    restitution = 0.84f;
                    speedRetention = 0.82f;
                }
                else if (bounceZ < 4.5f)
                {
                    restitution = 0.56f;
                    speedRetention = 0.94f; // Fuller / Yorker skids faster
                }
                else
                {
                    restitution = 0.68f;
                    speedRetention = 0.88f; // Good length
                }

                Vector3 vel = rb.linearVelocity;
                vel.y = Mathf.Abs(vel.y) * restitution;
                vel.z *= speedRetention;
                vel.x += spinTurnAmount; // Sharp lateral spin turn immediately after bounce
                rb.linearVelocity = vel;

                AudioManager.Instance?.PlayPitchBounce();
                if (collision.contactCount > 0)
                {
                    CricketVFXManager.Instance?.SpawnPitchDust(collision.contacts[0].point);
                }
            }

            // 2. Stumps Hit (Bowled or Run Out throw)
            bool isStumpHit = (collision.gameObject.GetComponent<CricketStumpMarker>() != null || collision.gameObject.GetComponent<CricketBailMarker>() != null)
                              || collision.gameObject.name.Contains("Stump") || collision.gameObject.name.Contains("Bail");
            if (isStumpHit)
            {
                if (CurrentState == BallState.InDelivery || CurrentState == BallState.Bounced)
                {
                    HandleBowledWicket(collision);
                }
                else if (CurrentState == BallState.ThrownByFielder)
                {
                    CurrentState = BallState.DeadBall;
                    OnRunOutAttempt?.Invoke();
                }
            }

            // 3. Ground contact after hit by bat (ignore bat/player colliders so Sixes aren't turned into Fours!)
            if (CurrentState == BallState.HitByBat)
            {
                if (collision.gameObject.name.Contains("Outfield") || collision.gameObject.name.Contains("Pitch") || collision.gameObject.name.Contains("Ground"))
                {
                    hitByBatInAir = false;
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            // Boundary Rope detection
            if (CurrentState == BallState.HitByBat)
            {
                if (other.gameObject.name.Contains("Boundary") || other.gameObject.name.Contains("Cushion"))
                {
                    ResolveBoundaryOutcome();
                }
            }
        }

        private void Update()
        {
            if (CurrentState == BallState.InDelivery || CurrentState == BallState.Bounced)
            {
                // LBW detection at striker's pad/crease line (inline with stumps, below stump height)
                if (!lbwCheckedThisDelivery && transform.position.z <= 1.25f && transform.position.z >= 0.85f)
                {
                    lbwCheckedThisDelivery = true;
                    if (Mathf.Abs(transform.position.x) <= 0.16f && transform.position.y <= 0.68f && UnityEngine.Random.value < 0.28f)
                    {
                        CurrentState = BallState.DeadBall;
                        rb.isKinematic = true;
                        rb.linearVelocity = Vector3.zero;
                        OnLBWAppeal?.Invoke();
                        return;
                    }
                }

                // Wide ball detection if ball passes striker stumps outside tramline without being hit
                if (transform.position.z < -0.5f)
                {
                    CurrentState = BallState.DeadBall;
                    if (Mathf.Abs(transform.position.x) > 0.78f)
                    {
                        OnWideBall?.Invoke();
                    }
                    else
                    {
                        OnBallOutcome?.Invoke(0, "Dot ball. Well left by the batsman.");
                    }
                }
            }
            else if (CurrentState == BallState.HitByBat)
            {
                timeSinceBatStrike += Time.deltaTime;

                // Wicketkeeper catch on outside edge behind stumps
                if (hitByBatInAir && transform.position.z <= -1.2f && Mathf.Abs(transform.position.x) <= 1.8f && transform.position.y <= 1.9f)
                {
                    TriggerCaughtOut("WicketKeeper");
                    return;
                }

                // Distance from pitch center
                float distFromCenter = new Vector2(transform.position.x, transform.position.z - pitchZOffset).magnitude;
                if (distFromCenter > maxDistanceFromPitch) maxDistanceFromPitch = distFromCenter;
                if (distFromCenter >= boundaryRadius)
                {
                    ResolveBoundaryOutcome();
                    return;
                }

                // Ball stopped in outfield without reaching boundary -> award realistic outfield runs
                if ((timeSinceBatStrike > 0.8f && rb.linearVelocity.magnitude < 1.3f) || timeSinceBatStrike > 4.8f)
                {
                    CurrentState = BallState.DeadBall;
                    int autoRuns = maxDistanceFromPitch >= 38f ? 2 : (maxDistanceFromPitch >= 20f ? 1 : 0);
                    string msg = autoRuns > 0 ? $"Placed into the gap for {autoRuns} run(s)!" : "Ball stopped in the outfield.";
                    OnBallOutcome?.Invoke(autoRuns, msg);
                }
            }
            else if (CurrentState == BallState.ThrownByFielder)
            {
                timeSinceBatStrike += Time.deltaTime;
                if (timeSinceBatStrike > 0.6f && (rb.linearVelocity.magnitude < 2.2f || (transform.position.z >= -1.5f && transform.position.z <= 21.5f && Mathf.Abs(transform.position.x) < 1.2f)))
                {
                    CurrentState = BallState.DeadBall;
                    int autoRuns = maxDistanceFromPitch >= 38f ? 2 : (maxDistanceFromPitch >= 20f ? 1 : 0);
                    string msg = autoRuns > 0 ? $"Good running! Fielded in the deep for {autoRuns} run(s)." : "Fielded and returned cleanly to the stumps.";
                    OnBallOutcome?.Invoke(autoRuns, msg);
                }
            }
        }

        public void TriggerCaughtOut(string fielderName)
        {
            if (CurrentState != BallState.HitByBat || !hitByBatInAir) return;
            CurrentState = BallState.DeadBall;
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            OnCaughtOut?.Invoke(fielderName);
        }

        public void StrikeBall(Vector3 hitDirection, float powerMultiplier, bool isLofted, float customLaunchAngleDeg = -1f)
        {
            if (CurrentState != BallState.InDelivery && CurrentState != BallState.Bounced) return;

            CurrentState = BallState.HitByBat;
            hitByBatInAir = isLofted;
            timeSinceBatStrike = 0f;
            maxDistanceFromPitch = 0f;

            // Play authentic willow crack (soft vs sweet-spot) & set shot trail color
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayBatImpact(powerMultiplier);
            }
            else if (ballAudioSource != null)
            {
                ballAudioSource.PlayOneShot(CricketAudioSynthesizer.GetBatCrackClip(), 1.0f);
            }
            SetTrailColor(isLofted ? new Color(1.0f, 0.75f, 0.10f) : new Color(0.15f, 0.65f, 1.0f));
            if (powerMultiplier >= 1.15f)
            {
                BroadcastCameraController.Instance?.TriggerShake(0.10f, 0.18f);
            }

            // Realistic exit speed & launch angle (ground shots ~4.5°, lofted sixes ~30°, top-edge pop-up ~46°)
            float exitSpeed = (isLofted ? 32.0f : 34.5f) * powerMultiplier;
            float verticalAngle = customLaunchAngleDeg >= 0f ? customLaunchAngleDeg : (isLofted ? 30.0f : 4.5f);

            Vector3 dir = new Vector3(hitDirection.x, 0f, hitDirection.z).normalized;
            lastHitDirection = dir;
            Vector3 flatVel = dir * (exitSpeed * Mathf.Cos(verticalAngle * Mathf.Deg2Rad));
            float vy = exitSpeed * Mathf.Sin(verticalAngle * Mathf.Deg2Rad);
            Vector3 launchVel = new Vector3(flatVel.x, vy, flatVel.z);

            rb.linearVelocity = launchVel;
            rb.AddTorque(UnityEngine.Random.insideUnitSphere * 60f, ForceMode.Impulse);

            // If defensive shot (low power)
            if (powerMultiplier < 0.45f)
            {
                OnBallOutcome?.Invoke(0, "Solid Defense. Dot ball.");
            }
        }

        private void ResolveBoundaryOutcome()
        {
            if (CurrentState == BallState.DeadBall) return;
            CurrentState = BallState.DeadBall;
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            AudioManager.Instance?.PlayBoundaryCelebration(hitByBatInAir);
            AudioManager.Instance?.PlayUmpireCall(hitByBatInAir ? "SIX" : "FOUR");
            CricketVFXManager.Instance?.TriggerCelebration(hitByBatInAir ? "SIX" : "FOUR");
            BroadcastCameraController.Instance?.TriggerBoundaryCam(hitByBatInAir);

            if (hitByBatInAir)
            {
                CricketAnalytics.Instance?.RecordWagonWheelShot(lastHitDirection, 6);
                OnBallOutcome?.Invoke(6, "🚀 THAT IS HUGE! MAXIMUM SIX OVER THE ROPES!");
            }
            else
            {
                CricketAnalytics.Instance?.RecordWagonWheelShot(lastHitDirection, 4);
                OnBallOutcome?.Invoke(4, "⚡ CRACKING SHOT! RACES AWAY FOR FOUR!");
            }
        }

        private void HandleBowledWicket(Collision col)
        {
            CurrentState = BallState.DeadBall;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayStumpShatter();
                AudioManager.Instance.PlayUmpireCall("OUT");
            }
            else if (ballAudioSource != null)
            {
                ballAudioSource.PlayOneShot(CricketAudioSynthesizer.GetStumpClatterClip(), 1.0f);
            }
            CricketVFXManager.Instance?.TriggerCelebration("WICKET");
            BroadcastCameraController.Instance?.TriggerWicketCam();

            // Unfreeze and blast all bails and stumps off
            var stumps = FindObjectsByType<Rigidbody>();
            foreach (var r in stumps)
            {
                bool isStumpOrBail = (r.GetComponent<CricketStumpMarker>() != null || r.GetComponent<CricketBailMarker>() != null)
                                     || r.gameObject.name.Contains("Stump") || r.gameObject.name.Contains("Bail");
                if (isStumpOrBail)
                {
                    r.isKinematic = false;
                    r.AddExplosionForce(350f, transform.position, 2.5f);
                }
            }

            OnWicketBowled?.Invoke();
            OnBallOutcome?.Invoke(0, "🔥 CLEAN BOWLED! Stumps shattered in spectacular fashion!");
        }

        public void DropCatchDeflect()
        {
            if (CurrentState != BallState.HitByBat) return;
            hitByBatInAir = false;
            rb.linearVelocity = new Vector3(UnityEngine.Random.Range(-3f, 3f), 1.5f, UnityEngine.Random.Range(-3f, 3f));
        }

        public void InterceptAndThrow(Vector3 throwTarget)
        {
            if (CurrentState != BallState.HitByBat) return;
            CurrentState = BallState.ThrownByFielder;
            hitByBatInAir = false;
            timeSinceBatStrike = 0f;

            Vector3 diff = throwTarget - transform.position;
            float dist = new Vector2(diff.x, diff.z).magnitude;
            // Fast flat throw from inner circle (<28m), higher parabolic arc from boundary (>=28m)
            float throwSpeed = dist < 28f ? 31.0f : 23.5f;
            float time = Mathf.Max(0.22f, dist / throwSpeed);
            float vy = (diff.y - 0.5f * Physics.gravity.y * time * time) / time;
            Vector3 horiz = new Vector3(diff.x, 0f, diff.z).normalized * throwSpeed;

            rb.linearVelocity = new Vector3(horiz.x, vy, horiz.z);
            rb.angularVelocity = Vector3.zero;
        }

        public void ResetBall(Vector3 pos)
        {
            transform.position = pos;
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            CurrentState = BallState.Idle;
            hasBouncedOnPitch = false;
            hitByBatInAir = false;
            if (ballTrail != null) ballTrail.Clear();
        }
    }
}
