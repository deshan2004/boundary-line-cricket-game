using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MobileRacing.Cricket
{
    /// <summary>
    /// Records a rolling 5-second transform snapshot buffer (ball, batsman, bowler, stumps & bails)
    /// and plays back a 0.35x slow-motion dramatic side/stump-cam replay on a Wicket or 6.
    /// </summary>
    public class ReplayManager : MonoBehaviour
    {
        public static ReplayManager Instance { get; private set; }

        public bool IsReplaying { get; private set; }
        public string ReplayLabel { get; private set; } = "REPLAY";

        private struct TransformPose
        {
            public Vector3 pos;
            public Quaternion rot;
        }

        private struct ReplayFrame
        {
            public float dt;
            public TransformPose ball;
            public TransformPose batsman;
            public TransformPose bowler;
            public TransformPose[] stumps;
        }

        private readonly List<ReplayFrame> buffer = new List<ReplayFrame>();
        private const float MaxBufferSeconds = 5.0f;

        private Transform ballTf;
        private Transform batsmanTf;
        private Transform bowlerTf;
        private Transform[] stumpTfs;
        private Rigidbody[] stumpRbs;

        private bool skipRequested;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            CacheTargets();
        }

        private void CacheTargets()
        {
            if (ballTf == null && CricketBallPhysics.Instance != null)
                ballTf = CricketBallPhysics.Instance.transform;
            if (batsmanTf == null)
            {
                var go = GameObject.Find("Striker_Batsman");
                if (go != null) batsmanTf = go.transform;
            }
            if (bowlerTf == null)
            {
                var go = GameObject.Find("Fast_Bowler");
                if (go != null) bowlerTf = go.transform;
            }
            if (stumpTfs == null || stumpTfs.Length == 0)
            {
                var markers = FindObjectsByType<CricketStumpMarker>();
                var bailMarkers = FindObjectsByType<CricketBailMarker>();
                var tfList = new List<Transform>();
                var rbList = new List<Rigidbody>();

                foreach (var m in markers)
                {
                    if (m.transform.position.z < 5f)
                    {
                        tfList.Add(m.transform);
                        rbList.Add(m.GetComponent<Rigidbody>());
                    }
                }
                foreach (var b in bailMarkers)
                {
                    if (b.transform.position.z < 5f)
                    {
                        tfList.Add(b.transform);
                        rbList.Add(b.GetComponent<Rigidbody>());
                    }
                }
                stumpTfs = tfList.ToArray();
                stumpRbs = rbList.ToArray();
            }
        }

        private void LateUpdate()
        {
            if (IsReplaying)
            {
#if ENABLE_INPUT_SYSTEM
                if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
                {
                    skipRequested = true;
                }
#endif
                return;
            }

            CacheTargets();
            if (ballTf == null) return;

            var frame = new ReplayFrame
            {
                dt = Mathf.Clamp(Time.deltaTime, 0.005f, 0.05f),
                ball = new TransformPose { pos = ballTf.position, rot = ballTf.rotation },
                batsman = batsmanTf != null ? new TransformPose { pos = batsmanTf.position, rot = batsmanTf.rotation } : default,
                bowler = bowlerTf != null ? new TransformPose { pos = bowlerTf.position, rot = bowlerTf.rotation } : default,
                stumps = stumpTfs != null ? new TransformPose[stumpTfs.Length] : new TransformPose[0]
            };

            for (int i = 0; i < frame.stumps.Length; i++)
            {
                if (stumpTfs[i] != null)
                    frame.stumps[i] = new TransformPose { pos = stumpTfs[i].position, rot = stumpTfs[i].rotation };
            }

            buffer.Add(frame);

            // Trim buffer to last 5 seconds
            float total = 0f;
            for (int i = buffer.Count - 1; i >= 0; i--)
            {
                total += buffer[i].dt;
                if (total > MaxBufferSeconds && i > 0)
                {
                    buffer.RemoveRange(0, i);
                    break;
                }
            }
        }

        public void TriggerReplay(string label)
        {
            if (IsReplaying || buffer.Count < 15) return;
            ReplayLabel = label;
            StartCoroutine(PlayReplayRoutine());
        }

        public void SkipReplay()
        {
            skipRequested = true;
        }

        private IEnumerator PlayReplayRoutine()
        {
            IsReplaying = true;
            skipRequested = false;

            var snapshot = new List<ReplayFrame>(buffer);
            Rigidbody ballRb = ballTf != null ? ballTf.GetComponent<Rigidbody>() : null;
            bool prevBallKin = ballRb != null && ballRb.isKinematic;
            if (ballRb != null) ballRb.isKinematic = true;

            // Temporarily freeze stump physics during playback
            bool[] prevStumpKin = new bool[stumpRbs != null ? stumpRbs.Length : 0];
            for (int i = 0; i < prevStumpKin.Length; i++)
            {
                if (stumpRbs[i] != null)
                {
                    prevStumpKin[i] = stumpRbs[i].isKinematic;
                    stumpRbs[i].isKinematic = true;
                }
            }

            // Start from last ~3.2 seconds of action for punchy highlight
            int startIdx = Mathf.Max(0, snapshot.Count - Mathf.RoundToInt(snapshot.Count * 0.72f));
            Camera mainCam = Camera.main;

            for (int i = startIdx; i < snapshot.Count; i++)
            {
                if (skipRequested) break;
                var f = snapshot[i];

                if (ballTf != null) { ballTf.position = f.ball.pos; ballTf.rotation = f.ball.rot; }
                if (batsmanTf != null) { batsmanTf.position = f.batsman.pos; batsmanTf.rotation = f.batsman.rot; }
                if (bowlerTf != null) { bowlerTf.position = f.bowler.pos; bowlerTf.rotation = f.bowler.rot; }
                for (int s = 0; s < f.stumps.Length && stumpTfs != null && s < stumpTfs.Length; s++)
                {
                    if (stumpTfs[s] != null) { stumpTfs[s].position = f.stumps[s].pos; stumpTfs[s].rotation = f.stumps[s].rot; }
                }

                // Dramatic Side / Stump-Cam Angle tracking the ball
                if (mainCam != null && ballTf != null)
                {
                    Vector3 sideCamPos = new Vector3(4.8f, 1.35f, 1.8f);
                    mainCam.transform.position = Vector3.Lerp(mainCam.transform.position, sideCamPos, Time.deltaTime * 8f);
                    mainCam.transform.LookAt(Vector3.Lerp(new Vector3(0f, 0.7f, 1.0f), ballTf.position, 0.65f));
                }

                // 0.35x Slow-Motion playback
                yield return new WaitForSeconds(f.dt / 0.35f);
            }

            if (ballRb != null) ballRb.isKinematic = prevBallKin;
            for (int i = 0; i < prevStumpKin.Length; i++)
            {
                if (stumpRbs[i] != null) stumpRbs[i].isKinematic = prevStumpKin[i];
            }

            CricketCamera.Instance?.ResetToActiveView();
            IsReplaying = false;
        }
    }
}
