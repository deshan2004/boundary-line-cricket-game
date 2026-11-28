using System.Collections;
using UnityEngine;

namespace MobileRacing.Cricket
{
    /// <summary>
    /// Manages URP visual polish effects for RealCricket 3D:
    /// - Pitch dust particle burst where the ball bounces
    /// - Stadium LED boundary hoarding flash & celebration fireworks on 4s, 6s, and Wickets
    /// </summary>
    public class CricketVFXManager : MonoBehaviour
    {
        public static CricketVFXManager Instance { get; private set; }

        private ParticleSystem pitchDustPS;
        private ParticleSystem celebrationPS;
        private Material[] cachedSponsorMats;
        private Coroutine flashRoutine;

        private void Awake()
        {
            Instance = this;
            CreatePitchDustSystem();
            CreateCelebrationSystem();
        }

        private Shader GetParticleShader()
        {
            return Shader.Find("Universal Render Pipeline/Particles/Unlit")
                   ?? Shader.Find("Particles/Standard Unlit")
                   ?? Shader.Find("Unlit/Color");
        }

        private void CreatePitchDustSystem()
        {
            GameObject go = new GameObject("VFX_Pitch_Dust");
            go.transform.SetParent(transform, false);
            pitchDustPS = go.AddComponent<ParticleSystem>();

            var main = pitchDustPS.main;
            main.playOnAwake = false;
            main.duration = 0.4f;
            main.startLifetime = 0.45f;
            main.startSpeed = 2.4f;
            main.startSize = 0.18f;
            main.startColor = new Color(0.82f, 0.72f, 0.55f, 0.75f);
            main.gravityModifier = 0.5f;

            var emission = pitchDustPS.emission;
            emission.enabled = false;

            var shape = pitchDustPS.shape;
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.radius = 0.15f;

            var rend = go.GetComponent<ParticleSystemRenderer>();
            Material mat = new Material(GetParticleShader());
            mat.color = new Color(0.82f, 0.72f, 0.55f, 0.75f);
            rend.sharedMaterial = mat;
        }

        private void CreateCelebrationSystem()
        {
            GameObject go = new GameObject("VFX_Stadium_Celebration");
            go.transform.SetParent(transform, false);
            go.transform.position = new Vector3(0f, 12f, 65f);
            celebrationPS = go.AddComponent<ParticleSystem>();

            var main = celebrationPS.main;
            main.playOnAwake = false;
            main.duration = 1.2f;
            main.startLifetime = 1.6f;
            main.startSpeed = 14.0f;
            main.startSize = 0.65f;
            main.gravityModifier = 0.8f;

            var emission = celebrationPS.emission;
            emission.enabled = false;

            var shape = celebrationPS.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 35f;
            shape.radius = 8f;

            var rend = go.GetComponent<ParticleSystemRenderer>();
            Material mat = new Material(GetParticleShader());
            mat.color = Color.white;
            rend.sharedMaterial = mat;
        }

        public void SpawnPitchDust(Vector3 position)
        {
            if (pitchDustPS == null) return;
            pitchDustPS.transform.position = position + Vector3.up * 0.03f;
            pitchDustPS.Emit(14);
        }

        public void TriggerCelebration(string eventType)
        {
            Color flashColor = eventType == "SIX"
                ? new Color(1.0f, 0.80f, 0.12f)
                : (eventType == "FOUR" ? new Color(0.10f, 0.65f, 1.0f) : new Color(1.0f, 0.18f, 0.12f));

            if (celebrationPS != null)
            {
                var main = celebrationPS.main;
                main.startColor = flashColor;
                celebrationPS.Emit(eventType == "SIX" ? 45 : 28);
            }

            var crowd = FindAnyObjectByType<CrowdInstancer>();
            crowd?.TriggerCheerWave(eventType == "SIX" ? 3.2f : 2.2f);

            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(FlashBoundaryLEDsRoutine(flashColor));
        }

        private IEnumerator FlashBoundaryLEDsRoutine(Color flashColor)
        {
            if (cachedSponsorMats == null)
            {
                var hoardings = GameObject.Find("Boundary_And_Hoardings");
                if (hoardings != null)
                {
                    var renderers = hoardings.GetComponentsInChildren<MeshRenderer>();
                    var list = new System.Collections.Generic.List<Material>();
                    foreach (var r in renderers)
                    {
                        if (r.gameObject.name.StartsWith("Sponsor_Hoarding_") && !list.Contains(r.sharedMaterial))
                        {
                            list.Add(r.sharedMaterial);
                        }
                    }
                    cachedSponsorMats = list.ToArray();
                }
            }

            if (cachedSponsorMats == null || cachedSponsorMats.Length == 0) yield break;

            for (int pulse = 0; pulse < 3; pulse++)
            {
                foreach (var m in cachedSponsorMats)
                {
                    if (m != null && m.HasProperty("_EmissionColor"))
                        m.SetColor("_EmissionColor", flashColor * 3.2f);
                }
                yield return new WaitForSeconds(0.18f);

                foreach (var m in cachedSponsorMats)
                {
                    if (m != null && m.HasProperty("_EmissionColor"))
                        m.SetColor("_EmissionColor", m.color * 0.85f);
                }
                yield return new WaitForSeconds(0.15f);
            }
        }
    }
}
