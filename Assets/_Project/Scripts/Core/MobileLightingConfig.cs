using UnityEngine;
using UnityEngine.Rendering;

namespace MobileRacing.Core
{
    /// <summary>
    /// Configures optimized URP lighting and shadows specifically balanced for Android mobile GPUs.
    /// Manages directional sunlight, mobile-friendly soft shadows, and trilight ambient.
    /// </summary>
    [ExecuteAlways]
    public class MobileLightingConfig : MonoBehaviour
    {
        [Header("Sun Light (Directional)")]
        [SerializeField] private Light sunLight;
        [SerializeField] private Color sunColor = new Color(1.0f, 0.96f, 0.88f);
        [SerializeField] private float sunIntensity = 1.25f;
        [SerializeField] private Vector3 sunEulerAngles = new Vector3(45f, -35f, 0f);

        [Header("Mobile Shadow Tuning")]
        [SerializeField] private bool enableShadows = true;
        [SerializeField] private float shadowStrength = 0.80f;
        [SerializeField] private float shadowNormalBias = 0.4f;
        [SerializeField] private float shadowBias = 0.05f;

        [Header("Ambient Lighting (Mobile Trilight)")]
        [SerializeField] private Color skyColor = new Color(0.70f, 0.82f, 1.0f);
        [SerializeField] private Color equatorColor = new Color(0.65f, 0.70f, 0.78f);
        [SerializeField] private Color groundColor = new Color(0.28f, 0.28f, 0.28f);

        [Header("Atmospheric Distance Fog")]
        [SerializeField] private bool enableFog = true;
        [SerializeField] private Color fogColor = new Color(0.75f, 0.85f, 0.95f);
        [SerializeField] private float fogDensity = 0.005f;

        private void OnEnable() => ApplyMobileLighting();
        private void Start() => ApplyMobileLighting();

#if UNITY_EDITOR
        private void OnValidate() => ApplyMobileLighting();
#endif

        [ContextMenu("Apply Mobile Lighting")]
        public void ApplyMobileLighting()
        {
            if (sunLight == null)
            {
                sunLight = GetComponentInChildren<Light>();
            }

            if (sunLight != null)
            {
                sunLight.type = LightType.Directional;
                sunLight.color = sunColor;
                sunLight.intensity = sunIntensity;
                sunLight.transform.rotation = Quaternion.Euler(sunEulerAngles);

                if (enableShadows)
                {
                    sunLight.shadows = LightShadows.Soft;
                    sunLight.shadowStrength = shadowStrength;
                    sunLight.shadowBias = shadowBias;
                    sunLight.shadowNormalBias = shadowNormalBias;
                }
                else
                {
                    sunLight.shadows = LightShadows.None;
                }
            }

            // Mobile-optimized trilight ambient
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = skyColor;
            RenderSettings.ambientEquatorColor = equatorColor;
            RenderSettings.ambientGroundColor = groundColor;

            // Mobile distance fog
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
