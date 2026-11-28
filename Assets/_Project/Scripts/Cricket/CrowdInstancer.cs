using System.Collections.Generic;
using UnityEngine;

namespace MobileRacing.Cricket
{
    /// <summary>
    /// Renders ~900 3D stadium spectators around the circular grandstands using GPU instancing
    /// (Graphics.DrawMeshInstanced) for ultra-low draw call overhead and cheering wave motion.
    /// </summary>
    public class CrowdInstancer : MonoBehaviour
    {
        private Mesh spectatorMesh;
        private Material spectatorMat;
        private readonly List<Matrix4x4[]> batches = new List<Matrix4x4[]>();
        private readonly List<Vector3[]> basePositions = new List<Vector3[]>();
        private float cheerBoostTimer;

        public void InitializeCrowd(float standRadius, float pitchLength)
        {
            // Build lightweight capsule mesh for spectator
            GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            spectatorMesh = temp.GetComponent<MeshFilter>().sharedMesh;
            Destroy(temp);

            Shader litShader = Shader.Find("Universal Render Pipeline/Lit")
                               ?? Shader.Find("Universal Render Pipeline/Simple Lit")
                               ?? Shader.Find("Standard");

            spectatorMat = new Material(litShader) { name = "M_Instanced_Crowd" };
            spectatorMat.enableInstancing = true;
            Color col = new Color(0.22f, 0.55f, 0.88f);
            spectatorMat.color = col;
            if (spectatorMat.HasProperty("_BaseColor")) spectatorMat.SetColor("_BaseColor", col);
            if (spectatorMat.HasProperty("_Smoothness")) spectatorMat.SetFloat("_Smoothness", 0.15f);

            Vector3 center = new Vector3(0f, 0f, pitchLength * 0.5f);
            var matrices = new List<Matrix4x4>();
            var positions = new List<Vector3>();

            int sections = 32;
            for (int s = 0; s < sections; s++)
            {
                if (s >= 7 && s <= 9) continue; // Pavilion gap
                float baseAngle = (s / (float)sections) * Mathf.PI * 2f;

                for (int row = 0; row < 4; row++)
                {
                    float rowH = 2.5f + row * 2.1f;
                    float rowR = standRadius + row * 2.5f - 0.5f;

                    for (int seat = -3; seat <= 3; seat++)
                    {
                        if (Random.value < 0.18f) continue; // Natural empty seats
                        float angle = baseAngle + seat * 0.025f;
                        Vector3 pos = center + new Vector3(Mathf.Cos(angle) * rowR, rowH, Mathf.Sin(angle) * rowR);
                        Quaternion rot = Quaternion.LookRotation(center - pos, Vector3.up);
                        Vector3 scale = new Vector3(0.45f, 0.55f + Random.Range(-0.06f, 0.08f), 0.45f);

                        positions.Add(pos);
                        matrices.Add(Matrix4x4.TRS(pos, rot, scale));

                        if (matrices.Count == 500)
                        {
                            batches.Add(matrices.ToArray());
                            basePositions.Add(positions.ToArray());
                            matrices.Clear();
                            positions.Clear();
                        }
                    }
                }
            }

            if (matrices.Count > 0)
            {
                batches.Add(matrices.ToArray());
                basePositions.Add(positions.ToArray());
            }
        }

        public void TriggerCheerWave(float duration = 2.5f)
        {
            cheerBoostTimer = Mathf.Max(cheerBoostTimer, duration);
        }

        private void Update()
        {
            if (spectatorMesh == null || spectatorMat == null || batches.Count == 0) return;

            bool cheering = cheerBoostTimer > 0f;
            if (cheering) cheerBoostTimer -= Time.deltaTime;

            float amp = cheering ? 0.28f : 0.04f;
            float speed = cheering ? 10.0f : 2.2f;

            for (int b = 0; b < batches.Count; b++)
            {
                var mats = batches[b];
                var basePos = basePositions[b];
                for (int i = 0; i < mats.Length; i++)
                {
                    float bob = Mathf.Abs(Mathf.Sin(Time.time * speed + i * 0.7f)) * amp;
                    mats[i].m13 = basePos[i].y + bob;
                }
                Graphics.DrawMeshInstanced(spectatorMesh, 0, spectatorMat, mats);
            }
        }
    }
}
