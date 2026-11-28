using System.Collections;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MobileRacing.Cricket
{
    public enum BowlingPhase
    {
        Idle,
        PlayerAimingAndPower,
        RunUpAndDelivery
    }

    /// <summary>
    /// Dual-mode (Player + AI) Bowling Controller:
    /// - When Player is bowling: WASD/Arrows move the pitch landing marker (clamped to 22-yard pitch),
    ///   and Space locks the oscillating Timing/Power meter (Green = Perfect, Red = No-Ball risk).
    /// - When AI is bowling: Chooses line/length/speed automatically with animated run-up & windmill action.
    /// </summary>
    public class CricketBowlingController : MonoBehaviour
    {
        public static CricketBowlingController Instance { get; private set; }

        [Header("Bowling Attributes")]
        [SerializeField] private float baseBowlingSpeedKmh = 118.0f;
        [SerializeField] private float nonStrikerCreaseZ = 18.9f;

        public bool IsBowlingInFlight { get; private set; }
        public BowlingPhase Phase { get; private set; } = BowlingPhase.Idle;
        public float CurrentDeliverySpeedKmh { get; private set; }
        public string CurrentDeliveryType { get; private set; } = "FAST SEAM";
        public string CurrentLineLengthLabel { get; private set; } = "GOOD LENGTH • OFF";
        public float PowerMeterValue { get; private set; } = 0f; // 0..1 oscillating meter
        public bool LastDeliveryWasNoBall { get; private set; }
        public int SelectedVariationIndex { get; set; } = 0; // 0=Standard, 1=OutSwing/OffBreak, 2=InSwing/LegBreak, 3=Yorker/Googly

        private CricketBallPhysics ball;
        private GameObject pitchMarker;
        private Transform bowlerTransform;
        private CricketPlayerModel bowlerModel;
        private Animator bowlerAnimator;
        private Transform bowlerRightHand;

        private Vector3 playerTargetPoint = new Vector3(0.18f, 0.038f, 5.8f);
        private bool playerLockedPower;
        private float lockedPowerValue;
        private float meterTimer;

        private void Awake()
        {
            Instance = this;
            CreatePitchMarker();
        }

        private void Start()
        {
            ball = CricketBallPhysics.Instance ?? FindAnyObjectByType<CricketBallPhysics>();
            FindBowler();
        }

        private void FindBowler()
        {
            if (bowlerTransform == null)
            {
                var bowlerObj = GameObject.Find("Fast_Bowler");
                if (bowlerObj != null)
                {
                    bowlerTransform = bowlerObj.transform;
                    bowlerModel = bowlerObj.GetComponent<CricketPlayerModel>();
                }
            }

            if (bowlerTransform != null && bowlerRightHand == null)
            {
                bowlerAnimator = bowlerTransform.GetComponentInChildren<Animator>();
                if (bowlerAnimator != null && bowlerAnimator.isHuman)
                {
                    bowlerRightHand = bowlerAnimator.GetBoneTransform(HumanBodyBones.RightHand);
                }
                if (bowlerRightHand == null)
                {
                    // Procedural rig fallback hand/wrist
                    var hand = bowlerTransform.Find("Player_Visual_Rig/Pelvis_Root/Torso_Joint/Right_Shoulder_Joint/Right_Elbow_Joint");
                    if (hand != null) bowlerRightHand = hand;
                }
            }
        }

        private void CreatePitchMarker()
        {
            pitchMarker = new GameObject("Pitch_Landing_Marker");

            Shader litShader = Shader.Find("Universal Render Pipeline/Lit")
                               ?? Shader.Find("Universal Render Pipeline/Simple Lit")
                               ?? Shader.Find("Unlit/Color");

            GameObject outer = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            outer.transform.SetParent(pitchMarker.transform, false);
            outer.transform.localScale = new Vector3(0.62f, 0.004f, 0.62f);
            Destroy(outer.GetComponent<Collider>());

            Material outerMat = new Material(litShader) { name = "M_Pitch_Marker_Outer" };
            Color yellow = new Color(1.0f, 0.85f, 0.15f);
            if (outerMat.HasProperty("_BaseColor")) outerMat.SetColor("_BaseColor", yellow);
            if (outerMat.HasProperty("_Color")) outerMat.SetColor("_Color", yellow);
            if (outerMat.HasProperty("_EmissionColor"))
            {
                outerMat.EnableKeyword("_EMISSION");
                outerMat.SetColor("_EmissionColor", yellow * 1.5f);
            }
            outer.GetComponent<MeshRenderer>().sharedMaterial = outerMat;

            GameObject inner = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            inner.transform.SetParent(pitchMarker.transform, false);
            inner.transform.localPosition = new Vector3(0f, 0.003f, 0f);
            inner.transform.localScale = new Vector3(0.24f, 0.004f, 0.24f);
            Destroy(inner.GetComponent<Collider>());

            Material innerMat = new Material(litShader) { name = "M_Pitch_Marker_Inner" };
            Color red = new Color(1.0f, 0.22f, 0.12f);
            if (innerMat.HasProperty("_BaseColor")) innerMat.SetColor("_BaseColor", red);
            if (innerMat.HasProperty("_Color")) innerMat.SetColor("_Color", red);
            if (innerMat.HasProperty("_EmissionColor"))
            {
                innerMat.EnableKeyword("_EMISSION");
                innerMat.SetColor("_EmissionColor", red * 1.8f);
            }
            inner.GetComponent<MeshRenderer>().sharedMaterial = innerMat;

            pitchMarker.SetActive(false);
        }

        private void Update()
        {
            if (Phase != BowlingPhase.PlayerAimingAndPower) return;

            // Oscillate power/timing meter (ping-pong 0..1)
            meterTimer += Time.deltaTime * 1.75f;
            PowerMeterValue = Mathf.PingPong(meterTimer, 1.0f);

#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb != null)
            {
                float moveX = 0f;
                float moveZ = 0f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveX -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveX += 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) moveZ += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) moveZ -= 1f;

                playerTargetPoint.x = Mathf.Clamp(playerTargetPoint.x + moveX * Time.deltaTime * 2.2f, -0.85f, 0.85f);
                playerTargetPoint.z = Mathf.Clamp(playerTargetPoint.z + moveZ * Time.deltaTime * 5.5f, 1.4f, 11.5f);

                if (kb.spaceKey.wasPressedThisFrame)
                {
                    LockPlayerDelivery();
                }
                if (kb.digit1Key.wasPressedThisFrame) SelectedVariationIndex = 0;
                if (kb.digit2Key.wasPressedThisFrame) SelectedVariationIndex = 1;
                if (kb.digit3Key.wasPressedThisFrame) SelectedVariationIndex = 2;
                if (kb.digit4Key.wasPressedThisFrame) SelectedVariationIndex = 3;
            }
#endif
            if (pitchMarker != null)
            {
                pitchMarker.transform.position = playerTargetPoint;
            }
            UpdateLineLengthLabel(playerTargetPoint);
        }

        public void LockPlayerDelivery()
        {
            if (Phase != BowlingPhase.PlayerAimingAndPower) return;
            lockedPowerValue = PowerMeterValue;
            playerLockedPower = true;
        }

        private void UpdateLineLengthLabel(Vector3 pt)
        {
            string lengthStr = pt.z < 3.2f ? "YORKER" : (pt.z < 5.5f ? "FULL" : (pt.z < 8.5f ? "GOOD LENGTH" : "SHORT"));
            string lineStr = pt.x < -0.25f ? "LEG" : (pt.x > 0.25f ? "OFF" : "MIDDLE");
            CurrentLineLengthLabel = $"{lengthStr} • {lineStr}";
        }

        public void StartDeliverySequence()
        {
            if (IsBowlingInFlight) return;
            StartCoroutine(BowlDeliveryRoutine());
        }

        private IEnumerator BowlDeliveryRoutine()
        {
            IsBowlingInFlight = true;
            LastDeliveryWasNoBall = false;
            if (ball == null) ball = CricketBallPhysics.Instance ?? FindAnyObjectByType<CricketBallPhysics>();
            FindBowler();

            bool isPlayerBowling = MatchConfig.Instance != null && !MatchConfig.Instance.PlayerBatsFirst;
            BowlingStyle style = ScoreboardManager.Instance != null ? ScoreboardManager.Instance.CurrentBowlerStyle : BowlingStyle.Fast;
            bool isSpinner = (style == BowlingStyle.OffSpin || style == BowlingStyle.LegSpin);

            Vector3 targetPoint;
            float airSwingAccel = 0f;
            float spinTurn = 0f;
            bool isBouncer = false;

            if (isPlayerBowling)
            {
                // Player Aiming & Timing/Power Lock Phase
                Phase = BowlingPhase.PlayerAimingAndPower;
                playerLockedPower = false;
                meterTimer = 0f;

                if (pitchMarker != null)
                {
                    pitchMarker.transform.position = playerTargetPoint;
                    pitchMarker.SetActive(true);
                }

                float waitTimeout = 8.0f;
                float waited = 0f;
                while (!playerLockedPower && waited < waitTimeout)
                {
                    waited += Time.deltaTime;
                    yield return null;
                }
                if (!playerLockedPower) lockedPowerValue = PowerMeterValue;

                targetPoint = playerTargetPoint;
                UpdateLineLengthLabel(targetPoint);
                isBouncer = targetPoint.z > 7.5f;

                float paceBonus = MobileRacing.Core.EconomyManager.Instance != null
                    ? (MobileRacing.Core.EconomyManager.Instance.NitroLevel - 1) * 2.5f : 0f;

                float baseSpeed = isSpinner ? Random.Range(74f, 84f) : (Random.Range(112f, 126f) + paceBonus);
                if (isSpinner)
                {
                    spinTurn = SelectedVariationIndex == 1 ? -2.4f : (SelectedVariationIndex == 2 ? 2.4f : (SelectedVariationIndex == 3 ? -3.2f : 1.2f));
                }

                if (lockedPowerValue > 0.90f)
                {
                    LastDeliveryWasNoBall = true;
                    CurrentDeliverySpeedKmh = baseSpeed + 4f;
                    CurrentDeliveryType = "⚠️ NO-BALL! OVERSTEP";
                }
                else if (lockedPowerValue >= 0.68f)
                {
                    CurrentDeliverySpeedKmh = baseSpeed;
                    string varLabel = isSpinner
                        ? (SelectedVariationIndex == 1 ? "OFF-BREAK" : (SelectedVariationIndex == 2 ? "LEG-BREAK" : (SelectedVariationIndex == 3 ? "GOOGLY" : "ARM BALL")))
                        : (SelectedVariationIndex == 1 ? "OUTSWINGER" : (SelectedVariationIndex == 2 ? "INSWINGER" : (isBouncer ? "BOUNCER" : "YORKER/SEAM")));
                    CurrentDeliveryType = $"⚡ {varLabel}";
                    if (!isSpinner)
                    {
                        airSwingAccel = SelectedVariationIndex == 1 ? 3.2f : (SelectedVariationIndex == 2 ? -3.2f : 0f);
                    }
                }
                else
                {
                    CurrentDeliverySpeedKmh = baseSpeed * 0.88f;
                    CurrentDeliveryType = CurrentLineLengthLabel;
                }
            }
            else
            {
                // AI Bowler Selection (Pace vs Spin)
                float[] lengths = { 2.1f, 4.2f, 6.0f, 8.4f };
                string[] lengthNames = { "YORKER", "FULL SWING", "GOOD LENGTH", "BOUNCER" };
                int idx = Random.Range(0, lengths.Length);

                targetPoint = new Vector3(Random.Range(-0.34f, 0.34f), 0.038f, lengths[idx]);
                isBouncer = idx == 3;

                if (isSpinner)
                {
                    CurrentDeliverySpeedKmh = Random.Range(74f, 84f);
                    spinTurn = style == BowlingStyle.OffSpin ? -2.3f : 2.3f;
                    if (Random.value < 0.25f) { spinTurn = -spinTurn; CurrentDeliveryType = "GOOGLY / DOOSRA"; }
                    else CurrentDeliveryType = style == BowlingStyle.OffSpin ? "OFF-SPIN" : "LEG-SPIN";
                }
                else
                {
                    bool isSlowerBall = Random.value < 0.22f;
                    CurrentDeliverySpeedKmh = isSlowerBall ? Random.Range(94f, 104f) : baseBowlingSpeedKmh + Random.Range(-5f, 7f);
                    if (idx == 1)
                    {
                        bool outSwing = Random.value < 0.5f;
                        airSwingAccel = outSwing ? 2.8f : -2.8f;
                        CurrentDeliveryType = outSwing ? "OUTSWINGER" : "INSWINGER";
                    }
                    else
                    {
                        CurrentDeliveryType = isSlowerBall ? "SLOWER CUTTER" : lengthNames[idx];
                    }
                }

                if (pitchMarker != null)
                {
                    pitchMarker.transform.position = targetPoint;
                    pitchMarker.SetActive(true);
                }
            }

            Phase = BowlingPhase.RunUpAndDelivery;

            // 2. Smooth Animated Bowler Run-Up (ball stays in bowler's RightHand)
            Vector3 runUpStart = new Vector3(0.32f, 0f, 27.5f);
            Vector3 deliveryCrease = new Vector3(0.32f, 0f, nonStrikerCreaseZ);

            if (bowlerTransform != null)
            {
                bowlerTransform.position = runUpStart;
                bowlerTransform.LookAt(new Vector3(0f, 0f, 0f));
            }

            float runUpTime = 1.45f;
            float elapsed = 0f;
            while (elapsed < runUpTime)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / runUpTime;
                if (bowlerTransform != null)
                {
                    bowlerTransform.position = Vector3.Lerp(runUpStart, deliveryCrease, t);
                    bowlerModel?.UpdateBowlerRunUpAnimation(t * Mathf.PI * 6f);
                }
                if (ball != null && bowlerRightHand != null)
                {
                    ball.transform.position = bowlerRightHand.position;
                }
                yield return null;
            }

            // 3. Bowling Action & Release synced with RightHand bone reaching highest point (apex)
            float releaseActionTime = 0.34f;
            elapsed = 0f;
            bool released = false;
            float maxHandY = float.MinValue;
            Vector3 releasePos = new Vector3(0.25f, 2.25f, nonStrikerCreaseZ);

            while (elapsed < releaseActionTime)
            {
                elapsed += Time.deltaTime;
                float normT = elapsed / releaseActionTime;
                bowlerModel?.UpdateBowlerDeliveryAction(normT);

                if (!released && bowlerRightHand != null)
                {
                    float handY = bowlerRightHand.position.y;
                    if (handY > maxHandY) maxHandY = handY;

                    // Release when RightHand reaches apex (starts descending after normT >= 0.45) or fallback at normT >= 0.72
                    if ((normT >= 0.45f && handY < maxHandY - 0.01f) || normT >= 0.72f)
                    {
                        released = true;
                        releasePos = bowlerRightHand.position;
                        if (pitchMarker != null) pitchMarker.SetActive(false);
                        ball?.DeliverBall(releasePos, targetPoint, CurrentDeliverySpeedKmh, airSwingAccel, spinTurn, isBouncer);
                    }
                    else if (ball != null)
                    {
                        ball.transform.position = bowlerRightHand.position;
                    }
                }
                yield return null;
            }

            if (!released)
            {
                if (pitchMarker != null) pitchMarker.SetActive(false);
                if (bowlerRightHand != null) releasePos = bowlerRightHand.position;
                ball?.DeliverBall(releasePos, targetPoint, CurrentDeliverySpeedKmh, airSwingAccel, spinTurn, isBouncer);
            }

            if (LastDeliveryWasNoBall)
            {
                CricketMatchManager.Instance?.RegisterNoBall();
            }

            // 4. Follow-Through
            elapsed = 0f;
            Vector3 followThroughPos = new Vector3(0.25f, 0f, nonStrikerCreaseZ - 2.6f);
            while (elapsed < 0.45f)
            {
                elapsed += Time.deltaTime;
                if (bowlerTransform != null)
                    bowlerTransform.position = Vector3.Lerp(deliveryCrease, followThroughPos, elapsed / 0.45f);
                yield return null;
            }

            yield return new WaitForSeconds(2.2f);

            if (bowlerTransform != null)
            {
                bowlerTransform.position = runUpStart;
                bowlerModel?.SetBowlerRunUpStance();
            }

            Phase = BowlingPhase.Idle;
            IsBowlingInFlight = false;
        }
    }
}
