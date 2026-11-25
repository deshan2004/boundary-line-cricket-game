using UnityEngine;
using UnityEngine.Rendering;

namespace AdventureGame.Environment
{
    /// <summary>
    /// Professional lighting controller for third-person adventure atmosphere.
    /// Manages directional sun rotation, soft shadow tuning, ambient trilight gradient,
    /// and atmospheric distance fog.
    /// </summary>
    [ExecuteAlways]
    public class DayNightLighting : MonoBehaviour
    {
        [Header("Sun / Moon Light")]
        [SerializeField] private Light sunLight;
        [SerializeField] private Color sunColor = new Color(1.0f, 0.94f, 0.84f);
        [SerializeField] private float sunIntensity = 1.3f;
        [SerializeField] private Vector3 sunRotation = new Vector3(50f, -30f, 0f);

        [Header("Ambient Colors (Trilight)")]
        [SerializeField] private Color skyColor = new Color(0.68f, 0.82f, 1.0f);
        [SerializeField] private Color equatorColor = new Color(0.75f, 0.77f, 0.82f);
        [SerializeField] private Color groundColor = new Color(0.35f, 0.32f, 0.28f);

        [Header("Atmospheric Fog")]
        [SerializeField] private bool enableFog = true;
        [SerializeField] private Color fogColor = new Color(0.72f, 0.83f, 0.95f);
        [SerializeField] private float fogDensity = 0.008f;

        private void OnEnable()
        {
            ApplyLightingSettings();
        }

        private void Start()
        {
            ApplyLightingSettings();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            ApplyLightingSettings();
        }
#endif

        [ContextMenu("Apply Lighting Settings")]
        public void ApplyLightingSettings()
        {
            // Configure Directional Light
            if (sunLight == null)
            {
                sunLight = GetComponentInChildren<Light>();
            }

            if (sunLight != null)
            {
                sunLight.type = LightType.Directional;
                sunLight.color = sunColor;
                sunLight.intensity = sunIntensity;
                sunLight.transform.rotation = Quaternion.Euler(sunRotation);

                // High quality soft shadows
                sunLight.shadows = LightShadows.Soft;
                sunLight.shadowStrength = 0.85f;
                sunLight.shadowBias = 0.04f;
                sunLight.shadowNormalBias = 0.4f;
            }

            // Set ambient environment lighting to Trilight gradient for natural depth
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = skyColor;
            RenderSettings.ambientEquatorColor = equatorColor;
            RenderSettings.ambientGroundColor = groundColor;

            // Configure atmospheric distance fog
            RenderSettings.fog = enableFog;
            if (enableFog)
            {
                RenderSettings.fogColor = fogColor;
                RenderSettings.fogMode = FogMode.ExponentialSquared;
                RenderSettings.fogDensity = fogDensity;
            }
        }
    }
}
