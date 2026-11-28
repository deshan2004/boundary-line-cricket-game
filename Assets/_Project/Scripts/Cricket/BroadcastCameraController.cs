using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MobileRacing.Cricket
{
    public enum BroadcastViewPreset
    {
        BroadcastView,
        ProBattingView,
        CloseUpActionView
    }

    public enum ContextualCamState
    {
        DefaultView,
        BowlerRunUp,
        BallInDelivery,
        BallFollowAction,
        BoundaryShowcase,
        WicketStumpCam
    }

    /// <summary>
    /// Dynamic TV-Broadcast Camera Controller for Unity 6 URP Cricket:
    /// - Contextual angles: Bowler Run-Up Cam, Main Broadcast Batting Cam (with release zoom-in),
    ///   Ball-Follow Action Cam, Boundary/Sixer Cam, and Wicket/Stump Cam.
    /// - Manual toggle (C key / HUD button) cycling BroadcastView, ProBattingView, and CloseUpActionView.
    /// - Smooth Vector3.SmoothDamp + Quaternion.Slerp transitions + subtle camera shake on heavy impacts/wickets.
    /// </summary>
    public class BroadcastCameraController : MonoBehaviour
    {
        public static BroadcastCameraController Instance { get; private set; }

        public BroadcastViewPreset ManualPreset { get; private set; } = BroadcastViewPreset.BroadcastView;
        public ContextualCamState ContextState { get; private set; } = ContextualCamState.DefaultView;

        private Camera cam;
        private CricketBallPhysics ball;
        private CricketBowlingController bowling;
        private Transform bowlerTf;

        private Vector3 smoothVelocity;
        private float targetFov = 52f;
        private float contextualOverrideTimer;
        private ContextualCamState overrideState;

        // Camera Shake
        private float shakeTimer;
        private float shakeIntensity;

        private void Awake()
        {
            Instance = this;
            cam = GetComponent<Camera>();
        }

        private void Start()
        {
            ball = CricketBallPhysics.Instance ?? FindAnyObjectByType<CricketBallPhysics>();
            bowling = CricketBowlingController.Instance ?? FindAnyObjectByType<CricketBowlingController>();
            var bowlerObj = GameObject.Find("Fast_Bowler");
            if (bowlerObj != null) bowlerTf = bowlerObj.transform;
        }

        private void Update()
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
            {
                CycleManualPreset();
            }
#endif
        }

        public void CycleManualPreset()
        {
            ManualPreset = (BroadcastViewPreset)(((int)ManualPreset + 1) % 3);
        }

        public void TriggerBoundaryCam(bool isSix)
        {
            overrideState = ContextualCamState.BoundaryShowcase;
            contextualOverrideTimer = isSix ? 2.6f : 1.8f;
            TriggerShake(isSix ? 0.14f : 0.08f, 0.25f);
        }

        public void TriggerWicketCam()
        {
            overrideState = ContextualCamState.WicketStumpCam;
            contextualOverrideTimer = 2.2f;
            TriggerShake(0.20f, 0.35f);
        }

        public void TriggerShake(float intensity, float duration)
        {
            shakeIntensity = Mathf.Max(shakeIntensity, intensity);
            shakeTimer = Mathf.Max(shakeTimer, duration);
        }

        public void ResetToActiveView()
        {
            contextualOverrideTimer = 0f;
            ContextState = ContextualCamState.DefaultView;
            GetPresetTransform(out Vector3 pos, out Vector3 lookAt, out float fov);
            transform.position = pos;
            transform.LookAt(lookAt);
            if (cam != null) cam.fieldOfView = fov;
        }

        private void LateUpdate()
        {
            if (ReplayManager.Instance != null && ReplayManager.Instance.IsReplaying) return;

            if (ball == null) ball = CricketBallPhysics.Instance;
            if (bowling == null) bowling = CricketBowlingController.Instance;
            if (bowlerTf == null)
            {
                var bowlerObj = GameObject.Find("Fast_Bowler");
                if (bowlerObj != null) bowlerTf = bowlerObj.transform;
            }

            Vector3 desiredPos;
            Vector3 desiredLookAt;
            float smoothTime = 0.22f;
            targetFov = 52f;

            if (contextualOverrideTimer > 0f)
            {
                contextualOverrideTimer -= Time.deltaTime;
                ContextState = overrideState;
            }
            else if (ball != null && (ball.CurrentState == BallState.HitByBat || ball.CurrentState == BallState.ThrownByFielder))
            {
                ContextState = ContextualCamState.BallFollowAction;
            }
            else if (ball != null && (ball.CurrentState == BallState.InDelivery || ball.CurrentState == BallState.Bounced))
            {
                ContextState = ContextualCamState.BallInDelivery;
            }
            else if (bowling != null && bowling.Phase == BowlingPhase.RunUpAndDelivery && ManualPreset == BroadcastViewPreset.BroadcastView)
            {
                ContextState = ContextualCamState.BowlerRunUp;
            }
            else
            {
                ContextState = ContextualCamState.DefaultView;
            }

            switch (ContextState)
            {
                case ContextualCamState.WicketStumpCam:
                    desiredPos = new Vector3(1.9f, 0.95f, -2.4f);
                    desiredLookAt = new Vector3(0f, 0.45f, 0.1f);
                    targetFov = 42f;
                    smoothTime = 0.14f;
                    break;

                case ContextualCamState.BoundaryShowcase:
                    Vector3 bPos = ball != null ? ball.transform.position : new Vector3(0f, 2f, 40f);
                    desiredPos = bPos + new Vector3(-6.5f, 6.5f, -10.0f);
                    desiredLookAt = bPos;
                    targetFov = 58f;
                    smoothTime = 0.16f;
                    break;

                case ContextualCamState.BallFollowAction:
                    Vector3 ballPos = ball != null ? ball.transform.position : Vector3.zero;
                    desiredPos = ballPos + new Vector3(0f, 5.5f, -10.5f);
                    desiredLookAt = ballPos + Vector3.up * 0.3f;
                    targetFov = 54f;
                    smoothTime = 0.14f;
                    break;

                case ContextualCamState.BowlerRunUp:
                    Vector3 bTf = bowlerTf != null ? bowlerTf.position : new Vector3(0.25f, 0f, 24f);
                    desiredPos = new Vector3(bTf.x - 1.1f, 2.35f, bTf.z + 3.4f);
                    desiredLookAt = new Vector3(0f, 1.0f, 1.22f);
                    targetFov = 50f;
                    smoothTime = 0.20f;
                    break;

                case ContextualCamState.BallInDelivery:
                    GetPresetTransform(out desiredPos, out desiredLookAt, out float baseFov);
                    // Slight TV zoom-in as ball is released & approaches striker
                    float ballZ = ball != null ? ball.transform.position.z : 10f;
                    float zoomT = Mathf.Clamp01(1f - (ballZ / 18.9f));
                    targetFov = Mathf.Lerp(baseFov, baseFov - 9f, zoomT);
                    smoothTime = 0.18f;
                    break;

                default:
                    GetPresetTransform(out desiredPos, out desiredLookAt, out targetFov);
                    break;
            }

            // Smooth position & rotation
            transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref smoothVelocity, smoothTime);
            Quaternion targetRot = Quaternion.LookRotation(desiredLookAt - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 7.5f);

            // Subtle camera shake
            if (shakeTimer > 0f)
            {
                shakeTimer -= Time.deltaTime;
                transform.position += Random.insideUnitSphere * shakeIntensity;
            }
            else
            {
                shakeIntensity = 0f;
            }

            if (cam != null)
            {
                cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFov, Time.deltaTime * 6f);
            }
        }

        private void GetPresetTransform(out Vector3 pos, out Vector3 lookAt, out float fov)
        {
            switch (ManualPreset)
            {
                case BroadcastViewPreset.ProBattingView:
                    pos = new Vector3(0.32f, 1.78f, -0.45f);
                    lookAt = new Vector3(0f, 1.15f, 18.9f);
                    fov = 54f;
                    break;

                case BroadcastViewPreset.CloseUpActionView:
                    pos = new Vector3(-0.85f, 1.45f, -2.6f);
                    lookAt = new Vector3(0f, 0.95f, 12.0f);
                    fov = 46f;
                    break;

                default: // BroadcastView (Classic TV behind bowler's arm)
                    pos = new Vector3(0.95f, 4.35f, 25.4f);
                    lookAt = new Vector3(0f, 0.95f, 1.22f);
                    fov = 45f;
                    break;
            }
        }
    }
}
