using UnityEngine;

namespace MobileRacing.Cricket
{
    /// <summary>
    /// Compatibility wrapper attached to Cricket Broadcast Camera in CricketMatch.unity.
    /// Automatically attaches and delegates to BroadcastCameraController.
    /// </summary>
    public class CricketCamera : MonoBehaviour
    {
        public static CricketCamera Instance { get; private set; }

        private BroadcastCameraController controller;

        public BroadcastViewPreset CurrentMode => controller != null ? controller.ManualPreset : BroadcastViewPreset.BroadcastView;

        private void Awake()
        {
            Instance = this;
            controller = GetComponent<BroadcastCameraController>() ?? gameObject.AddComponent<BroadcastCameraController>();
        }

        public void CycleCameraMode() => controller?.CycleManualPreset();
        public void ResetToActiveView() => controller?.ResetToActiveView();
    }
}
