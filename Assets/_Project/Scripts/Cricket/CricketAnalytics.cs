using System.Collections.Generic;
using UnityEngine;

namespace MobileRacing.Cricket
{
    public struct WagonWheelShot
    {
        public Vector2 directionXZ;
        public int runs;
    }

    /// <summary>
    /// Tracks 3D Hawk-Eye ball trajectory (rendered with URP LineRenderer on replays/DRS)
    /// and Wagon Wheel shot chart data for broadcast analytics.
    /// </summary>
    public class CricketAnalytics : MonoBehaviour
    {
        public static CricketAnalytics Instance { get; private set; }

        public List<WagonWheelShot> WagonWheelShots { get; private set; } = new List<WagonWheelShot>();

        private readonly List<Vector3> currentDeliveryPath = new List<Vector3>();
        private LineRenderer hawkEyeLine;
        private bool isRecordingPath;

        private void Awake()
        {
            Instance = this;
            SetupHawkEyeLine();
        }

        private void SetupHawkEyeLine()
        {
            GameObject go = new GameObject("HawkEye_3D_Trajectory");
            go.transform.SetParent(transform, false);
            hawkEyeLine = go.AddComponent<LineRenderer>();
            hawkEyeLine.startWidth = 0.07f;
            hawkEyeLine.endWidth = 0.07f;
            hawkEyeLine.positionCount = 0;

            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit")
                            ?? Shader.Find("Sprites/Default")
                            ?? Shader.Find("Unlit/Color");
            Material mat = new Material(shader) { name = "M_HawkEye_Trail" };
            mat.color = new Color(0.85f, 0.25f, 1.0f);
            hawkEyeLine.sharedMaterial = mat;
            hawkEyeLine.startColor = new Color(0.25f, 0.85f, 1.0f);
            hawkEyeLine.endColor = new Color(0.95f, 0.25f, 0.85f);
            hawkEyeLine.enabled = false;
        }

        public void BeginDeliveryTracking()
        {
            currentDeliveryPath.Clear();
            isRecordingPath = true;
            if (hawkEyeLine != null) hawkEyeLine.enabled = false;
        }

        public void StopDeliveryTracking()
        {
            isRecordingPath = false;
        }

        public void ShowHawkEyeTrajectory(bool show)
        {
            if (hawkEyeLine == null) return;
            if (show && currentDeliveryPath.Count >= 2)
            {
                hawkEyeLine.positionCount = currentDeliveryPath.Count;
                hawkEyeLine.SetPositions(currentDeliveryPath.ToArray());
                hawkEyeLine.enabled = true;
            }
            else
            {
                hawkEyeLine.enabled = false;
            }
        }

        public void RecordWagonWheelShot(Vector3 hitDir, int runs)
        {
            Vector2 dir = new Vector2(hitDir.x, hitDir.z);
            if (dir.sqrMagnitude > 0.001f)
            {
                WagonWheelShots.Add(new WagonWheelShot { directionXZ = dir.normalized, runs = runs });
            }
        }

        public void ClearWagonWheel()
        {
            WagonWheelShots.Clear();
        }

        private void Update()
        {
            if (!isRecordingPath || CricketBallPhysics.Instance == null) return;
            var ball = CricketBallPhysics.Instance;
            if (ball.CurrentState == BallState.InDelivery || ball.CurrentState == BallState.Bounced)
            {
                Vector3 pos = ball.transform.position;
                if (currentDeliveryPath.Count == 0 || (currentDeliveryPath[currentDeliveryPath.Count - 1] - pos).sqrMagnitude > 0.04f)
                {
                    currentDeliveryPath.Add(pos);
                }
            }
            else
            {
                isRecordingPath = false;
            }
        }
    }
}
