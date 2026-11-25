using UnityEngine;

namespace MobileRacing.Core
{
    /// <summary>
    /// Enforces Android mobile runtime performance standards:
    /// 60 FPS frame rate cap, disables screen timeout, and provides quality tier switching.
    /// </summary>
    public class MobileQualityManager : MonoBehaviour
    {
        public static MobileQualityManager Instance { get; private set; }

        [Header("Frame Rate & Power")]
        [SerializeField] private int targetFrameRate = 60;
        [SerializeField] private bool preventScreenDimming = true;

        [Header("Runtime Quality")]
        [SerializeField] private int defaultQualityLevel = 1; // 0 = Performance, 1 = Balanced, 2 = High

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            ApplyMobileOptimizations();
        }

        private void ApplyMobileOptimizations()
        {
            // Lock target frame rate to 60 FPS on Android
            Application.targetFrameRate = targetFrameRate;

            // Prevent mobile device screen from dimming or sleeping during race gameplay
            if (preventScreenDimming)
            {
                Screen.sleepTimeout = SleepTimeout.NeverSleep;
            }

            // Apply default quality level
            QualitySettings.SetQualityLevel(defaultQualityLevel, true);

            Debug.Log($"<color=cyan>[MobileQualityManager]</color> Target FrameRate set to {targetFrameRate} FPS. Screen sleep disabled.");
        }

        public void SetQualityLevel(int level)
        {
            int clamped = Mathf.Clamp(level, 0, QualitySettings.names.Length - 1);
            QualitySettings.SetQualityLevel(clamped, true);
            Debug.Log($"<color=cyan>[MobileQualityManager]</color> Quality level switched to: {QualitySettings.names[clamped]}");
        }
    }
}
