using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MobileRacing.Cricket
{
    public enum MatchLightingPreset
    {
        DayGoldenHour,
        NightFloodlit
    }

    /// <summary>
    /// Configures broadcast-quality Unity 6 URP Day/Night lighting, atmospheric skybox,
    /// and a global URP Post-Processing Volume (Bloom, ACES Tonemapping, Color Grading, Vignette).
    /// Also ensures Main Camera has UniversalAdditionalCameraData with post-processing enabled.
    /// </summary>
    public class CricketLightingAndPostFX : MonoBehaviour
    {
        public static CricketLightingAndPostFX Instance { get; private set; }

        [Header("Lighting Preset")]
        [SerializeField] private MatchLightingPreset preset = MatchLightingPreset.DayGoldenHour;

        public MatchLightingPreset CurrentPreset => preset;

        private Volume globalVolume;
        private Light sunLight;
        private Material proceduralSkyMat;
        private ReflectionProbe pitchReflectionProbe;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            if (MatchConfig.Instance != null)
            {
                preset = MatchConfig.Instance.IsNightMatch
                    ? MatchLightingPreset.NightFloodlit
                    : MatchLightingPreset.DayGoldenHour;
            }
            ConfigureURPHighQuality();
            SetupCameraURPData();
            SetupPostProcessingVolume();
            SetupSkyboxAndReflectionProbe();
            ApplyLightingPreset(preset);
        }

        private void ConfigureURPHighQuality()
        {
            var urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (urpAsset != null)
            {
                urpAsset.msaaSampleCount = 4;
                urpAsset.supportsHDR = true;
                urpAsset.renderScale = 1.0f;
                urpAsset.shadowCascadeCount = 4;
            }
        }

        private void SetupSkyboxAndReflectionProbe()
        {
            Shader skyShader = Shader.Find("Skybox/Procedural");
            if (skyShader != null)
            {
                proceduralSkyMat = new Material(skyShader) { name = "M_Cricket_Procedural_Sky" };
                RenderSettings.skybox = proceduralSkyMat;
            }

            GameObject probeGo = new GameObject("Pitch_ReflectionProbe");
            probeGo.transform.SetParent(transform, false);
            probeGo.transform.position = new Vector3(0f, 6.0f, 10.06f);
            pitchReflectionProbe = probeGo.AddComponent<ReflectionProbe>();
            pitchReflectionProbe.mode = ReflectionProbeMode.Realtime;
            pitchReflectionProbe.refreshMode = ReflectionProbeRefreshMode.ViaScripting;
            pitchReflectionProbe.size = new Vector3(140f, 50f, 140f);
            pitchReflectionProbe.resolution = 256;
        }

        public void ToggleDayNight()
        {
            preset = (preset == MatchLightingPreset.DayGoldenHour)
                ? MatchLightingPreset.NightFloodlit
                : MatchLightingPreset.DayGoldenHour;
            ApplyLightingPreset(preset);
        }

        public void ApplyLightingPreset(MatchLightingPreset mode)
        {
            preset = mode;
            FindSunLight();

            bool isNight = (mode == MatchLightingPreset.NightFloodlit);

            if (sunLight != null)
            {
                if (isNight)
                {
                    sunLight.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
                    sunLight.color = new Color(0.65f, 0.74f, 0.95f); // Cool moonlight + stadium fill
                    sunLight.intensity = 0.65f;
                }
                else
                {
                    sunLight.transform.rotation = Quaternion.Euler(36f, -55f, 0f);
                    sunLight.color = new Color(1.0f, 0.95f, 0.86f); // Warm afternoon sun
                    sunLight.intensity = 1.65f;
                }
                sunLight.shadows = LightShadows.Soft;
                sunLight.shadowStrength = 0.72f;
            }

            // Floodlight tower intensity boost at night
            if (CricketStadiumBuilder.Instance != null)
            {
                foreach (var spot in CricketStadiumBuilder.Instance.FloodlightSpots)
                {
                    if (spot != null)
                    {
                        spot.intensity = isNight ? 18.0f : 3.5f;
                    }
                }
            }

            // Ambient & Atmospheric Fog
            RenderSettings.ambientMode = AmbientMode.Trilight;
            if (isNight)
            {
                RenderSettings.ambientSkyColor = new Color(0.12f, 0.16f, 0.28f);
                RenderSettings.ambientEquatorColor = new Color(0.20f, 0.24f, 0.34f);
                RenderSettings.ambientGroundColor = new Color(0.08f, 0.12f, 0.10f);
                RenderSettings.fog = true;
                RenderSettings.fogMode = FogMode.Linear;
                RenderSettings.fogColor = new Color(0.07f, 0.10f, 0.18f);
                RenderSettings.fogStartDistance = 95f;
                RenderSettings.fogEndDistance = 280f;
            }
            else
            {
                RenderSettings.ambientSkyColor = new Color(0.55f, 0.72f, 0.94f);
                RenderSettings.ambientEquatorColor = new Color(0.75f, 0.74f, 0.68f);
                RenderSettings.ambientGroundColor = new Color(0.24f, 0.34f, 0.18f);
                RenderSettings.fog = true;
                RenderSettings.fogMode = FogMode.Linear;
                RenderSettings.fogColor = new Color(0.72f, 0.82f, 0.92f);
                RenderSettings.fogStartDistance = 110f;
                RenderSettings.fogEndDistance = 320f;
            }

            if (proceduralSkyMat != null)
            {
                if (proceduralSkyMat.HasProperty("_AtmosphereThickness"))
                    proceduralSkyMat.SetFloat("_AtmosphereThickness", isNight ? 0.25f : 1.05f);
                if (proceduralSkyMat.HasProperty("_SkyTint"))
                    proceduralSkyMat.SetColor("_SkyTint", isNight ? new Color(0.06f, 0.09f, 0.20f) : new Color(0.45f, 0.65f, 0.92f));
                if (proceduralSkyMat.HasProperty("_GroundColor"))
                    proceduralSkyMat.SetColor("_GroundColor", isNight ? new Color(0.05f, 0.08f, 0.06f) : new Color(0.22f, 0.36f, 0.16f));
                if (proceduralSkyMat.HasProperty("_Exposure"))
                    proceduralSkyMat.SetFloat("_Exposure", isNight ? 0.35f : 1.25f);
            }

            DynamicGI.UpdateEnvironment();
            if (pitchReflectionProbe != null)
            {
                pitchReflectionProbe.RenderProbe();
            }
        }

        private void FindSunLight()
        {
            if (sunLight != null) return;
            var lights = FindObjectsByType<Light>();
            foreach (var l in lights)
            {
                if (l.type == LightType.Directional)
                {
                    sunLight = l;
                    break;
                }
            }
        }

        private void SetupCameraURPData()
        {
            Camera mainCam = Camera.main;
            if (mainCam == null) return;

            var urpCamData = mainCam.GetComponent<UniversalAdditionalCameraData>();
            if (urpCamData == null)
            {
                urpCamData = mainCam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            }
            urpCamData.renderPostProcessing = true;
            urpCamData.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
        }

        private void SetupPostProcessingVolume()
        {
            var existing = FindAnyObjectByType<Volume>();
            if (existing != null)
            {
                globalVolume = existing;
            }
            else
            {
                GameObject volObj = new GameObject("URP_Broadcast_PostProcessVolume");
                volObj.transform.SetParent(transform, false);
                globalVolume = volObj.AddComponent<Volume>();
                globalVolume.isGlobal = true;
                globalVolume.priority = 10f;
            }

            VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();

            // 1. Bloom (for floodlights, Zing bails, LED boards)
            Bloom bloom = profile.Add<Bloom>(true);
            bloom.threshold.value = 0.95f;
            bloom.intensity.value = 0.65f;
            bloom.scatter.value = 0.65f;

            // 2. ACES Tonemapping
            Tonemapping tonemap = profile.Add<Tonemapping>(true);
            tonemap.mode.value = TonemappingMode.ACES;

            // 3. Color Adjustments (Broadcast vibrancy)
            ColorAdjustments colorAdj = profile.Add<ColorAdjustments>(true);
            colorAdj.postExposure.value = 0.15f;
            colorAdj.contrast.value = 12f;
            colorAdj.saturation.value = 14f;

            // 4. Subtle Broadcast Lens Vignette
            Vignette vignette = profile.Add<Vignette>(true);
            vignette.intensity.value = 0.18f;
            vignette.smoothness.value = 0.35f;

            globalVolume.profile = profile;
        }
    }
}
