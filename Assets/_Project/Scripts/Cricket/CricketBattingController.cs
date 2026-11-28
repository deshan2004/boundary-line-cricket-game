using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MobileRacing.Cricket
{
    public enum ShotTiming
    {
        None,
        Early,
        Ideal,
        Late,
        MissedOrEdge
    }

    public enum FootworkStance
    {
        Neutral,
        FrontFoot,
        BackFoot
    }

    /// <summary>
    /// Realistic Batting Controller with Footwork, Sweet-Spot Proximity & Edge Physics:
    /// - Front-Foot (full/good length) & Back-Foot (short deliveries) weight transfer (auto or F/B keys)
    /// - Evaluates both Timing (Early/Ideal/Late) AND Ball-to-Bat lateral proximity:
    ///   Ideal = middle-of-the-bat crack; Slightly Early/Late = top-edge pop-up; Wide = thin outside edge
    /// - Ground shots stay low on grass; Lofted shots clear boundary realistically
    /// </summary>
    public class CricketBattingController : MonoBehaviour
    {
        public static CricketBattingController Instance { get; private set; }

        public ShotTiming LastTiming { get; private set; } = ShotTiming.None;
        public string LastShotName { get; private set; } = "";
        public float AimDirection { get; set; } = 0f; // -1 (Leg) to +1 (Off)
        public bool IsLoftMode { get; set; } = false;
        public float LiveTimingProgress { get; private set; } = -1f;
        public FootworkStance ActiveFootwork { get; private set; } = FootworkStance.Neutral;

        private CricketBallPhysics ball;
        private CricketPlayerModel batsmanModel;

        private const float StrikerCreaseZ = 1.22f;
        private const float NonStrikerCreaseZ = 18.9f;
        private bool hasPlayedShotThisDelivery;
        private bool manualFootworkOverride;

        // Queued shot anticipation window so slightly early clicks still connect smoothly
        private bool hasQueuedShot;
        private string queuedShotType;
        private float queuedDirectionX;
        private bool queuedIsLofted;
        private float queuedTimer;

        private void Awake()
        {
            Instance = this;
            batsmanModel = GetComponent<CricketPlayerModel>();
        }

        private void Start()
        {
            ball = CricketBallPhysics.Instance ?? FindAnyObjectByType<CricketBallPhysics>();
        }

        private void Update()
        {
            if (ball == null) ball = CricketBallPhysics.Instance;

            bool isPlayerBatting = MatchConfig.Instance == null || MatchConfig.Instance.PlayerBatsFirst;

            // Smoothly shift batsman's Z weight for Front-Foot vs Back-Foot
            float targetZ = ActiveFootwork == FootworkStance.FrontFoot ? 1.58f
                : (ActiveFootwork == FootworkStance.BackFoot ? 0.88f : StrikerCreaseZ);
            if (!CricketMatchManager.Instance || !CricketMatchManager.Instance.IsRunningBetweenWickets)
            {
                Vector3 p = transform.position;
                p.z = Mathf.Lerp(p.z, targetZ, Time.deltaTime * 10f);
                transform.position = p;
            }

            if (ball != null && (ball.CurrentState == BallState.InDelivery || ball.CurrentState == BallState.Bounced) && !hasPlayedShotThisDelivery)
            {
                float dist = ball.transform.position.z - StrikerCreaseZ;
                float totalDist = NonStrikerCreaseZ - StrikerCreaseZ;
                LiveTimingProgress = Mathf.Clamp01(1f - (dist / totalDist));

                // Automatic footwork selection based on delivery bounce height/length if not manually overridden
                if (!manualFootworkOverride && ball.CurrentState == BallState.Bounced)
                {
                    ActiveFootwork = ball.transform.position.y > 0.95f ? FootworkStance.BackFoot : FootworkStance.FrontFoot;
                }

                // AI Batsman auto-plays when Player is bowling
                if (!isPlayerBatting && dist <= 1.85f && dist >= 0.65f)
                {
                    string[] aiShots = { "Drive", "Pull", "Loft", "Defend" };
                    string chosen = aiShots[Random.Range(0, aiShots.Length)];
                    ExecuteShot(chosen, Random.Range(-0.8f, 0.8f), isLofted: chosen == "Loft");
                    return;
                }

                // Process queued early shot as soon as ball reaches the hitting zone
                if (isPlayerBatting && hasQueuedShot)
                {
                    queuedTimer -= Time.deltaTime;
                    float distFromCrease = ball.transform.position.z - transform.position.z;
                    if (distFromCrease <= 4.4f || queuedTimer <= 0f)
                    {
                        hasQueuedShot = false;
                        ExecuteShot(queuedShotType, queuedDirectionX, queuedIsLofted);
                    }
                }
            }
            else
            {
                LiveTimingProgress = -1f;
            }

            if (!isPlayerBatting) return;

#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            var mouse = Mouse.current;

            if (kb != null)
            {
                // Direction Control (WASD / Arrow Keys)
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) AimDirection = Mathf.Clamp(AimDirection - Time.deltaTime * 3.0f, -1f, 1f);
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) AimDirection = Mathf.Clamp(AimDirection + Time.deltaTime * 3.0f, -1f, 1f);
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) AimDirection = Mathf.MoveTowards(AimDirection, 0f, Time.deltaTime * 3.5f);

                // Manual Footwork Override (F = Front-Foot, B = Back-Foot)
                if (kb.fKey.wasPressedThisFrame) { ActiveFootwork = FootworkStance.FrontFoot; manualFootworkOverride = true; }
                if (kb.bKey.wasPressedThisFrame) { ActiveFootwork = FootworkStance.BackFoot; manualFootworkOverride = true; }

                // Shot Type Triggers
                if (kb.jKey.wasPressedThisFrame) ExecuteAimedShot(isLofted: false);
                else if (kb.kKey.wasPressedThisFrame) ExecuteAimedShot(isLofted: true);
                else if (kb.qKey.wasPressedThisFrame) ExecuteShot("Sweep", -0.85f, isLofted: IsLoftMode);
                else if (kb.eKey.wasPressedThisFrame) ExecuteShot("Cut", 0.95f, isLofted: IsLoftMode);
                else if (kb.hKey.wasPressedThisFrame) ExecuteShot("Helicopter", 0.25f, isLofted: true);
                else if (kb.spaceKey.wasPressedThisFrame) ExecuteShot("Defend", 0f, isLofted: false);
                else if (kb.rKey.wasPressedThisFrame) CricketMatchManager.Instance?.CallRunBetweenWickets();
            }

            if (mouse != null)
            {
                // Ignore clicks on the bottom/top HUD areas so HUD buttons (Loft, Pull, Defend, Run) work properly
                Vector2 mPos = mouse.position.ReadValue();
                bool overBottomHud = mPos.y < Screen.height * 0.22f || mPos.y > Screen.height * 0.85f;
                if (!overBottomHud)
                {
                    if (mouse.leftButton.wasPressedThisFrame) ExecuteAimedShot(isLofted: false);
                    else if (mouse.rightButton.wasPressedThisFrame) ExecuteAimedShot(isLofted: true);
                }
            }
#endif
        }

        private void ExecuteAimedShot(bool isLofted)
        {
            string shotType;
            if (isLofted)
            {
                shotType = "Loft";
            }
            else if (ActiveFootwork == FootworkStance.BackFoot)
            {
                shotType = AimDirection < -0.15f ? "Pull" : "Cut";
            }
            else
            {
                shotType = AimDirection < -0.25f ? "Pull" : "Drive";
            }
            ExecuteShot(shotType, AimDirection, isLofted);
        }

        public void ExecuteShot(string shotType, float directionX, bool isLofted)
        {
            if (ball == null || (ball.CurrentState != BallState.InDelivery && ball.CurrentState != BallState.Bounced))
                return;

            if (hasPlayedShotThisDelivery) return;

            float ballZ = ball.transform.position.z;
            float distFromCrease = ballZ - transform.position.z;

            // If pressed slightly early while ball is approaching, queue the swing for up to 0.24s
            // so the bat meets the ball smoothly in the hitting zone instead of whiffing!
            if (distFromCrease > 4.6f && distFromCrease <= 10.5f && !hasQueuedShot)
            {
                hasQueuedShot = true;
                queuedShotType = shotType;
                queuedDirectionX = directionX;
                queuedIsLofted = isLofted;
                queuedTimer = 0.24f;
                batsmanModel?.PlayShotAnimation(shotType, directionX);
                return;
            }

            hasPlayedShotThisDelivery = true;
            hasQueuedShot = false;

            // Subtle lateral crease adjustment toward the ball's line for realistic footwork
            Vector3 batPos = transform.position;
            batPos.x = Mathf.Lerp(batPos.x, Mathf.Clamp(ball.transform.position.x, -0.45f, 0.45f), 0.55f);
            transform.position = batPos;

            float lateralDist = Mathf.Abs(ball.transform.position.x - transform.position.x);

            var econ = MobileRacing.Core.EconomyManager.Instance;
            float powerUpgrade = econ != null ? 1f + (econ.EngineLevel - 1) * 0.04f : 1f;
            float timingBonus = econ != null ? (econ.HandlingLevel - 1) * 0.18f : 0f;
            if (MatchConfig.Instance != null)
            {
                if (MatchConfig.Instance.TimingAssist) timingBonus += 0.45f;
                if (MatchConfig.Instance.DifficultyLevel == 0) timingBonus += 0.40f; // Rookie
                else if (MatchConfig.Instance.DifficultyLevel == 2) timingBonus -= 0.20f; // Legend
            }

            float powerMult;
            ShotTiming timing;
            bool isTopEdge = false;
            bool isOutsideEdge = false;
            float customAngle = -1f;

            // Evaluate Timing + Ball-to-Bat Lateral Proximity (aligned with HUD green PERFECT bar)
            if (distFromCrease > 7.5f + timingBonus || distFromCrease < -1.45f)
            {
                timing = ShotTiming.MissedOrEdge;
                LastTiming = timing;
                LastShotName = $"{shotType} (SWING & MISS)";
                batsmanModel?.PlayShotAnimation(shotType, directionX);
                return;
            }
            else if (lateralDist > 1.50f)
            {
                // Thin Outside Edge toward Keeper / Slips
                timing = ShotTiming.MissedOrEdge;
                isOutsideEdge = true;
                powerMult = 0.58f;
                customAngle = 14f;
            }
            else if (distFromCrease >= -0.75f - timingBonus * 0.35f && distFromCrease <= 4.60f + timingBonus && lateralDist <= 1.35f)
            {
                // Sweet-Spot Middle-of-the-Bat!
                timing = ShotTiming.Ideal;
                powerMult = (isLofted ? 1.50f : 1.35f) * powerUpgrade;
            }
            else
            {
                // Slightly Early/Late -> Reduced power + occasional top-edge
                timing = distFromCrease > 4.60f ? ShotTiming.Early : ShotTiming.Late;
                powerMult = 0.84f * powerUpgrade;
                if (Random.value < 0.15f)
                {
                    isTopEdge = true;
                    isLofted = true;
                    customAngle = 44f;
                }
            }

            LastTiming = timing;
            LastShotName = isOutsideEdge ? "OUTSIDE EDGE!" : (isTopEdge ? "TOP EDGE!" : $"{shotType} ({timing})");

            batsmanModel?.PlayShotAnimation(shotType, directionX);

            Vector3 hitDir;
            if (isOutsideEdge)
            {
                hitDir = new Vector3(ball.transform.position.x >= 0 ? 0.9f : -0.9f, 0f, -0.85f);
                isLofted = true;
            }
            else if (isTopEdge)
            {
                hitDir = new Vector3(Random.Range(-0.6f, 0.6f), 0f, 0.7f);
            }
            else if (shotType == "Pull" || shotType == "Sweep")
            {
                hitDir = new Vector3(-1.25f, 0f, shotType == "Sweep" ? 0.45f : 0.75f);
            }
            else if (shotType == "Cut")
            {
                hitDir = new Vector3(1.35f, 0f, 0.35f);
            }
            else if (shotType == "Drive")
            {
                hitDir = new Vector3(Mathf.Clamp(directionX, -1f, 1f) * 1.15f, 0f, 1.0f);
            }
            else if (shotType == "Loft" || shotType == "Helicopter")
            {
                hitDir = new Vector3(Mathf.Clamp(directionX, -1f, 1f) * 0.85f, 0f, 1.4f);
                if (customAngle < 0f) customAngle = shotType == "Helicopter" ? 34f : 30f;
            }
            else // Defend
            {
                hitDir = new Vector3(0f, 0f, 0.25f);
                powerMult = 0.24f;
                customAngle = 2f;
            }

            ball.StrikeBall(hitDir, powerMult, isLofted, customAngle);
        }

        public void ResetBattingState()
        {
            hasPlayedShotThisDelivery = false;
            hasQueuedShot = false;
            manualFootworkOverride = false;
            ActiveFootwork = FootworkStance.Neutral;
            LastTiming = ShotTiming.None;
            LastShotName = "";
            batsmanModel?.SetBattingStancePose();
        }
    }
}
