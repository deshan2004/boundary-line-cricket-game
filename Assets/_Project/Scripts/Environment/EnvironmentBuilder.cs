using UnityEngine;

namespace AdventureGame.Environment
{
    /// <summary>
    /// Generates a rich, beautiful 3D adventure environment with ancient ruins,
    /// elevated terraces, stone staircases, pillars, arches, and glowing crystal shrines.
    /// Works both in Editor and at runtime.
    /// </summary>
    public class EnvironmentBuilder : MonoBehaviour
    {
        [Header("Generation Settings")]
        [SerializeField] private bool generateOnStart = true;
        [SerializeField] private bool clearExistingOnGenerate = true;

        [Header("Visual Palette (URP Lit)")]
        [SerializeField] private Color grassColor = new Color(0.24f, 0.45f, 0.22f);
        [SerializeField] private Color stoneColor = new Color(0.55f, 0.54f, 0.52f);
        [SerializeField] private Color darkStoneColor = new Color(0.32f, 0.32f, 0.35f);
        [SerializeField] private Color pillarColor = new Color(0.78f, 0.77f, 0.74f);
        [SerializeField] private Color crystalColor = new Color(0.1f, 0.85f, 1.0f);
        [SerializeField] private Color woodAccentColor = new Color(0.42f, 0.28f, 0.16f);

        private Material grassMat;
        private Material stoneMat;
        private Material darkStoneMat;
        private Material pillarMat;
        private Material crystalMat;
        private Material woodMat;

        private void Start()
        {
            if (generateOnStart && transform.childCount == 0)
            {
                BuildEnvironment();
            }
        }

        [ContextMenu("Build Environment")]
        public void BuildEnvironment()
        {
            if (clearExistingOnGenerate)
            {
                ClearChildren();
            }

            CreateMaterials();

            GameObject envRoot = new GameObject("Generated_World");
            envRoot.transform.SetParent(transform);

            // 1. Central Courtyard & Main Grounds
            CreateMainPlaza(envRoot.transform);

            // 2. Ancient Ruins & High Terraces
            CreateRuinsAndTerraces(envRoot.transform);

            // 3. Platforming Step Stones & Elevated Bridges
            CreatePlatformingElements(envRoot.transform);

            // 4. Ancient Columns & Arches
            CreateColumnsAndArches(envRoot.transform);

            // 5. Mystical Crystal Shrines (Glowing Objectives)
            CreateCrystalShrines(envRoot.transform);

            Debug.Log("<color=green>[EnvironmentBuilder]</color> 3D Adventure environment constructed successfully!");
        }

        private void CreateMaterials()
        {
            Shader litShader = Shader.Find("Universal Render Pipeline/Lit");
            if (litShader == null) litShader = Shader.Find("Standard");

            grassMat = CreateLitMaterial(litShader, grassColor, 0.1f, 0.8f);
            stoneMat = CreateLitMaterial(litShader, stoneColor, 0.2f, 0.6f);
            darkStoneMat = CreateLitMaterial(litShader, darkStoneColor, 0.25f, 0.5f);
            pillarMat = CreateLitMaterial(litShader, pillarColor, 0.3f, 0.4f);
            woodMat = CreateLitMaterial(litShader, woodAccentColor, 0.1f, 0.7f);

            // Glowing emissive crystal material
            crystalMat = new Material(litShader);
            crystalMat.name = "M_GlowingCrystal";
            crystalMat.color = crystalColor;
            crystalMat.EnableKeyword("_EMISSION");
            crystalMat.SetColor("_EmissionColor", crystalColor * 2.5f);
        }

        private Material CreateLitMaterial(Shader shader, Color color, float metallic, float smoothness)
        {
            Material mat = new Material(shader);
            mat.color = color;
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            return mat;
        }

        private void CreateMainPlaza(Transform parent)
        {
            GameObject plazaGroup = new GameObject("Plaza_Grounds");
            plazaGroup.transform.SetParent(parent);

            // Expansive main adventure grass field
            CreatePrimitive(PrimitiveType.Cube, "Main_Ground", new Vector3(0f, -1f, 0f), new Vector3(120f, 2f, 120f), grassMat, plazaGroup.transform);

            // Raised stone central courtyard
            CreatePrimitive(PrimitiveType.Cube, "Courtyard_Center", new Vector3(0f, 0.25f, 0f), new Vector3(26f, 0.5f, 26f), stoneMat, plazaGroup.transform);

            // Low courtyard boundary borders
            CreatePrimitive(PrimitiveType.Cube, "Border_N", new Vector3(0f, 0.7f, 13f), new Vector3(26f, 0.9f, 0.8f), darkStoneMat, plazaGroup.transform);
            CreatePrimitive(PrimitiveType.Cube, "Border_S", new Vector3(0f, 0.7f, -13f), new Vector3(26f, 0.9f, 0.8f), darkStoneMat, plazaGroup.transform);
            CreatePrimitive(PrimitiveType.Cube, "Border_E", new Vector3(13f, 0.7f, 0f), new Vector3(0.8f, 0.9f, 26f), darkStoneMat, plazaGroup.transform);
            CreatePrimitive(PrimitiveType.Cube, "Border_W", new Vector3(-13f, 0.7f, 0f), new Vector3(0.8f, 0.9f, 26f), darkStoneMat, plazaGroup.transform);
        }

        private void CreateRuinsAndTerraces(Transform parent)
        {
            GameObject ruinsGroup = new GameObject("Ruins_And_Terraces");
            ruinsGroup.transform.SetParent(parent);

            // Tier 1 Terrace (Height 2m)
            CreatePrimitive(PrimitiveType.Cube, "Terrace_Tier1", new Vector3(0f, 1f, 24f), new Vector3(22f, 2f, 14f), stoneMat, ruinsGroup.transform);

            // Tier 2 Terrace (Height 4.5m)
            CreatePrimitive(PrimitiveType.Cube, "Terrace_Tier2", new Vector3(0f, 2.25f, 35f), new Vector3(18f, 4.5f, 12f), darkStoneMat, ruinsGroup.transform);

            // Tier 3 Sanctuary Peak (Height 7.5m)
            CreatePrimitive(PrimitiveType.Cube, "Sanctuary_Peak", new Vector3(0f, 3.75f, 46f), new Vector3(14f, 7.5f, 12f), stoneMat, ruinsGroup.transform);

            // Connecting Staircase steps to Tier 1
            for (int i = 0; i < 5; i++)
            {
                float z = 14.5f + (i * 0.7f);
                float y = 0.2f + (i * 0.4f);
                CreatePrimitive(PrimitiveType.Cube, $"Stair_T1_{i}", new Vector3(0f, y, z), new Vector3(6f, 0.4f, 0.75f), stoneMat, ruinsGroup.transform);
            }

            // Connecting Staircase steps to Tier 2
            for (int i = 0; i < 6; i++)
            {
                float z = 29.5f + (i * 0.65f);
                float y = 2.2f + (i * 0.42f);
                CreatePrimitive(PrimitiveType.Cube, $"Stair_T2_{i}", new Vector3(0f, y, z), new Vector3(4.5f, 0.42f, 0.7f), stoneMat, ruinsGroup.transform);
            }
        }

        private void CreatePlatformingElements(Transform parent)
        {
            GameObject platformGroup = new GameObject("Platforming_Challenges");
            platformGroup.transform.SetParent(parent);

            // Elevated stepping stones on the West side
            Vector3[] steppingPositions = new Vector3[]
            {
                new Vector3(-18f, 1.0f, -5f),
                new Vector3(-24f, 1.8f, -2f),
                new Vector3(-29f, 2.7f, 3f),
                new Vector3(-33f, 3.8f, 9f),
                new Vector3(-35f, 5.0f, 16f),
                new Vector3(-30f, 6.2f, 22f),
                new Vector3(-22f, 7.0f, 28f),
            };

            for (int i = 0; i < steppingPositions.Length; i++)
            {
                CreatePrimitive(PrimitiveType.Cylinder, $"JumpPillar_{i}",
                    steppingPositions[i] - new Vector3(0f, steppingPositions[i].y * 0.5f, 0f),
                    new Vector3(3.2f, steppingPositions[i].y * 0.5f, 3.2f),
                    pillarMat, platformGroup.transform);

                // Top platform cap
                CreatePrimitive(PrimitiveType.Cylinder, $"JumpPlatform_{i}",
                    steppingPositions[i],
                    new Vector3(3.5f, 0.35f, 3.5f),
                    darkStoneMat, platformGroup.transform);
            }

            // Floating sky island on East side
            Vector3 islandPos = new Vector3(28f, 5.5f, 12f);
            CreatePrimitive(PrimitiveType.Cube, "Sky_Island_Base", islandPos - new Vector3(0f, 1.5f, 0f), new Vector3(12f, 3f, 12f), darkStoneMat, platformGroup.transform);
            CreatePrimitive(PrimitiveType.Cube, "Sky_Island_Top", islandPos, new Vector3(14f, 0.6f, 14f), grassMat, platformGroup.transform);

            // Floating approach stones to sky island
            CreatePrimitive(PrimitiveType.Cube, "Bridge_Stone_1", new Vector3(18f, 2.0f, 4f), new Vector3(2.5f, 0.6f, 2.5f), stoneMat, platformGroup.transform);
            CreatePrimitive(PrimitiveType.Cube, "Bridge_Stone_2", new Vector3(22f, 3.5f, 8f), new Vector3(2.5f, 0.6f, 2.5f), stoneMat, platformGroup.transform);
        }

        private void CreateColumnsAndArches(Transform parent)
        {
            GameObject archGroup = new GameObject("Ancient_Colonnade");
            archGroup.transform.SetParent(parent);

            float[] xOffsets = new float[] { -9f, 9f };
            float[] zOffsets = new float[] { -10f, -4f, 2f, 8f };

            foreach (float x in xOffsets)
            {
                foreach (float z in zOffsets)
                {
                    // Pillar base
                    CreatePrimitive(PrimitiveType.Cube, $"Col_Base_{x}_{z}", new Vector3(x, 0.5f, z), new Vector3(1.6f, 0.6f, 1.6f), darkStoneMat, archGroup.transform);
                    // Pillar shaft
                    CreatePrimitive(PrimitiveType.Cylinder, $"Col_Shaft_{x}_{z}", new Vector3(x, 3.0f, z), new Vector3(1.1f, 2.2f, 1.1f), pillarMat, archGroup.transform);
                    // Pillar capital
                    CreatePrimitive(PrimitiveType.Cube, $"Col_Cap_{x}_{z}", new Vector3(x, 5.4f, z), new Vector3(1.7f, 0.6f, 1.7f), darkStoneMat, archGroup.transform);
                }

                // Arch beam connecting the row of pillars
                CreatePrimitive(PrimitiveType.Cube, $"Arch_Beam_{x}", new Vector3(x, 5.9f, -1f), new Vector3(1.8f, 0.5f, 22f), stoneMat, archGroup.transform);
            }
        }

        private void CreateCrystalShrines(Transform parent)
        {
            GameObject shrineGroup = new GameObject("Mystic_Shrines");
            shrineGroup.transform.SetParent(parent);

            // High sanctuary shrine beacon
            Vector3 peakPos = new Vector3(0f, 7.5f, 46f);
            CreatePrimitive(PrimitiveType.Cube, "Altar_Pedestal", peakPos + new Vector3(0f, 0.5f, 0f), new Vector3(2.4f, 1.0f, 2.4f), darkStoneMat, shrineGroup.transform);
            GameObject crystal = CreatePrimitive(PrimitiveType.OctahedronSphere(), "Grand_Crystal", peakPos + new Vector3(0f, 2.0f, 0f), new Vector3(1.2f, 2.2f, 1.2f), crystalMat, shrineGroup.transform);

            // Add glowing point light on crystal
            Light crystalLight = crystal.AddComponent<Light>();
            crystalLight.type = LightType.Point;
            crystalLight.color = crystalColor;
            crystalLight.intensity = 3.5f;
            crystalLight.range = 14.0f;
            crystalLight.shadows = LightShadows.Soft;

            // Secondary crystal on floating sky island
            Vector3 islandPeak = new Vector3(28f, 5.8f, 12f);
            CreatePrimitive(PrimitiveType.Cube, "Sky_Pedestal", islandPeak + new Vector3(0f, 0.4f, 0f), new Vector3(1.8f, 0.8f, 1.8f), darkStoneMat, shrineGroup.transform);
            GameObject skyCrystal = CreatePrimitive(PrimitiveType.OctahedronSphere(), "Sky_Crystal", islandPeak + new Vector3(0f, 1.6f, 0f), new Vector3(0.9f, 1.6f, 0.9f), crystalMat, shrineGroup.transform);

            Light skyLight = skyCrystal.AddComponent<Light>();
            skyLight.type = LightType.Point;
            skyLight.color = crystalColor;
            skyLight.intensity = 2.5f;
            skyLight.range = 10.0f;
        }

        private GameObject CreatePrimitive(PrimitiveType type, string name, Vector3 pos, Vector3 scale, Material mat, Transform parent)
        {
            GameObject obj = GameObject.CreatePrimitive(type);
            obj.name = name;
            obj.transform.SetParent(parent);
            obj.transform.position = pos;
            obj.transform.localScale = scale;
            if (mat != null)
            {
                obj.GetComponent<Renderer>().sharedMaterial = mat;
            }
            return obj;
        }

        private void ClearChildren()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                if (Application.isPlaying)
                {
                    Destroy(transform.GetChild(i).gameObject);
                }
                else
                {
                    DestroyImmediate(transform.GetChild(i).gameObject);
                }
            }
        }
    }

    /// <summary>
    /// Helper extension for primitive diamond/crystal shape fallback.
    /// </summary>
    public static class PrimitiveTypeExtensions
    {
        public static PrimitiveType OctahedronSphere() => PrimitiveType.Sphere;
    }
}
