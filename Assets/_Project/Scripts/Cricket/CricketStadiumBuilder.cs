using System.Collections.Generic;
using UnityEngine;

namespace MobileRacing.Cricket
{
    /// <summary>
    /// Procedurally constructs a broadcast-quality International 3D Cricket Stadium in Unity 6 URP:
    /// - Procedural disc mesh outfield at Y = 0 with a 512x512 procedural mowed-grass stripe Texture2D
    /// - Crisp white 30-yard inner circle ring & circular boundary rope with sponsor cushions
    /// - Procedurally textured 22-yard clay turf pitch with popping, bowling & return creases
    /// - ICC-proportioned wooden stumps & glowing Zing LED bails at both ends
    /// - Multi-tier circular stadium seating with colored sections, roof canopies & spectators
    /// - Members' Pavilion, Sight Screens at both ends, Digital LED Scoreboard & 4 Floodlight Towers
    /// </summary>
    [ExecuteAlways]
    public class CricketStadiumBuilder : MonoBehaviour
    {
        public static CricketStadiumBuilder Instance { get; private set; }

        [Header("Stadium Dimensions")]
        [SerializeField] private bool autoBuildOnStart = true;
        [SerializeField] private float groundRadius = 76.0f;
        [SerializeField] private float boundaryRadius = 64.0f;
        [SerializeField] private float pitchLength = 20.12f; // 22 yards
        [SerializeField] private float pitchWidth = 3.05f;

        public float BoundaryRadius => boundaryRadius;
        public float PitchLength => pitchLength;
        public Transform StrikerStumpsRoot { get; private set; }
        public Transform NonStrikerStumpsRoot { get; private set; }
        public List<Light> FloodlightSpots { get; private set; } = new List<Light>();

        // --- Procedural Textures & Materials ---
        private Texture2D texGrassStripes;
        private Texture2D texGrassNormal;
        private Texture2D texClayPitch;
        private Texture2D texClayNormal;

        private Material matOutfield;
        private Material matPitch;
        private Material matPitchApron;
        private Material matCreaseWhite;
        private Material matStumpWood;
        private Material matBailGlow;
        private Material matStandConcrete;
        private Material matStandConcreteLight;
        private Material matStandRoof;
        private Material matRoofSupport;
        private Material matSeatsBlue;
        private Material matSeatsYellow;
        private Material matSeatsGreen;
        private Material matSeatsOrange;
        private Material matCrowd;
        private Material matCrowdAlt;
        private Material matScoreboard;
        private Material matScoreboardFrame;
        private Material matSponsorA;
        private Material matSponsorB;
        private Material matSponsorC;
        private Material matFloodlightGlow;
        private Material matFloodlightMast;
        private Material matSightScreen;
        private Material matFlagPole;
        private Material matGlass;
        private Material matBoundaryRope;
        private Material matPavilionWall;
        private Material matLEDBoard;

        private void Awake()
        {
            Instance = this;
            if (autoBuildOnStart && transform.childCount == 0)
            {
                BuildStadium();
            }
        }

        private void Start()
        {
            if (autoBuildOnStart && transform.childCount == 0)
            {
                BuildStadium();
            }

            // Guarantee main camera can see the entire stadium
            if (Camera.main != null)
            {
                Camera.main.farClipPlane = Mathf.Max(Camera.main.farClipPlane, 600f);
                Camera.main.nearClipPlane = Mathf.Min(Camera.main.nearClipPlane, 0.25f);
                Camera.main.cullingMask = ~0;
            }
        }

        [ContextMenu("Build 3D Cricket Stadium")]
        public void BuildStadium()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                if (Application.isPlaying) Destroy(transform.GetChild(i).gameObject);
                else DestroyImmediate(transform.GetChild(i).gameObject);
            }
            FloodlightSpots.Clear();

            GenerateProceduralTextures();
            InitMaterials();

            GameObject stadiumRoot = new GameObject("3D_International_Cricket_Stadium");
            stadiumRoot.transform.SetParent(transform, false);
            stadiumRoot.transform.localPosition = Vector3.zero;

            BuildOutfieldMesh(stadiumRoot.transform);
            Build30YardCircle(stadiumRoot.transform);
            BuildBoundaryAndHoardings(stadiumRoot.transform);
            BuildPitchAndCreases(stadiumRoot.transform);
            BuildStumpsAndBails(stadiumRoot.transform);
            BuildMultiTieredGrandstands(stadiumRoot.transform);
            BuildMembersPavilion(stadiumRoot.transform);
            BuildFloodlightTowers(stadiumRoot.transform);
            BuildDigitalScoreboard(stadiumRoot.transform);
            BuildSightScreens(stadiumRoot.transform);
            BuildFlagPoles(stadiumRoot.transform);

            if (Application.isPlaying)
            {
                var crowd = stadiumRoot.AddComponent<CrowdInstancer>();
                crowd.InitializeCrowd(groundRadius + 6.0f, pitchLength);
            }

            Debug.Log("<color=green>[CricketStadiumBuilder]</color> International 3D Cricket Stadium (URP + Procedural Grass) built successfully!");
        }

        // ============================================================
        //  PROCEDURAL TEXTURES (Mowed Grass Stripes & Clay Pitch)
        // ============================================================
        private void GenerateProceduralTextures()
        {
            // 1. Mowed Grass Stripe Texture (512x512)
            int size = 512;
            texGrassStripes = new Texture2D(size, size, TextureFormat.RGBA32, true);
            texGrassStripes.wrapMode = TextureWrapMode.Repeat;
            texGrassStripes.filterMode = FilterMode.Bilinear;
            texGrassStripes.anisoLevel = 8;

            Color lightGrass = new Color(0.16f, 0.38f, 0.13f);
            Color darkGrass = new Color(0.11f, 0.29f, 0.09f);

            int stripeCount = 16;
            for (int y = 0; y < size; y++)
            {
                int stripeIndex = (y * stripeCount) / size;
                Color baseCol = (stripeIndex % 2 == 0) ? lightGrass : darkGrass;

                for (int x = 0; x < size; x++)
                {
                    // Subtle grass blade noise
                    float noise = Mathf.PerlinNoise(x * 0.12f, y * 0.12f) * 0.08f - 0.04f;
                    Color c = new Color(
                        Mathf.Clamp01(baseCol.r + noise * 0.6f),
                        Mathf.Clamp01(baseCol.g + noise),
                        Mathf.Clamp01(baseCol.b + noise * 0.4f),
                        1f
                    );
                    texGrassStripes.SetPixel(x, y, c);
                }
            }
            texGrassStripes.Apply();

            // 2. Compacted Clay Turf Pitch Texture (256x512)
            int pw = 256, ph = 512;
            texClayPitch = new Texture2D(pw, ph, TextureFormat.RGBA32, true);
            texClayPitch.wrapMode = TextureWrapMode.Clamp;
            texClayPitch.filterMode = FilterMode.Bilinear;

            Color clayBase = new Color(0.76f, 0.66f, 0.48f);
            Color clayWorn = new Color(0.58f, 0.48f, 0.34f);

            for (int y = 0; y < ph; y++)
            {
                float v = y / (float)ph;
                for (int x = 0; x < pw; x++)
                {
                    float u = x / (float)pw;
                    float grain = Mathf.PerlinNoise(u * 28f, v * 56f) * 0.10f - 0.05f;

                    // Good-length wear patch & bowler footmarks
                    float goodLengthDist = Mathf.Abs(v - 0.28f) * 5.0f + Mathf.Abs(u - 0.5f) * 2.4f;
                    float wear = Mathf.Clamp01(1f - goodLengthDist) * 0.45f;

                    // Subtle lengthwise roller lines
                    float roller = Mathf.Sin(u * Mathf.PI * 10f) * 0.02f;

                    Color c = Color.Lerp(clayBase, clayWorn, wear);
                    c.r = Mathf.Clamp01(c.r + grain + roller);
                    c.g = Mathf.Clamp01(c.g + grain + roller);
                    c.b = Mathf.Clamp01(c.b + grain * 0.8f);
                    texClayPitch.SetPixel(x, y, c);
                }
            }
            texClayPitch.Apply();

            // 3. Procedural Tangent-Space Normal Maps for Grass & Clay Pitch
            texGrassNormal = BuildNormalMap(256, 256, 18f, 1.8f);
            texClayNormal = BuildNormalMap(128, 256, 24f, 1.2f);
        }

        private Texture2D BuildNormalMap(int w, int h, float freq, float strength)
        {
            Texture2D normalTex = new Texture2D(w, h, TextureFormat.RGBA32, true, true);
            normalTex.wrapMode = TextureWrapMode.Repeat;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w;
                    float v = y / (float)h;
                    float hL = Mathf.PerlinNoise((u - 0.01f) * freq, v * freq);
                    float hR = Mathf.PerlinNoise((u + 0.01f) * freq, v * freq);
                    float hD = Mathf.PerlinNoise(u * freq, (v - 0.01f) * freq);
                    float hU = Mathf.PerlinNoise(u * freq, (v + 0.01f) * freq);

                    Vector3 n = new Vector3((hL - hR) * strength, (hD - hU) * strength, 1.0f).normalized;
                    normalTex.SetPixel(x, y, new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f));
                }
            }
            normalTex.Apply();
            return normalTex;
        }

        // ============================================================
        //  URP MATERIALS
        // ============================================================
        private void InitMaterials()
        {
            Shader litShader = Shader.Find("Universal Render Pipeline/Lit")
                               ?? Shader.Find("Universal Render Pipeline/Simple Lit")
                               ?? Shader.Find("Standard")
                               ?? Shader.Find("Unlit/Color");

            matOutfield = CreateMat(litShader, "M_Outfield_Mowed", Color.white, 0.14f, 0f);
            if (matOutfield.HasProperty("_BaseMap")) matOutfield.SetTexture("_BaseMap", texGrassStripes);
            if (matOutfield.HasProperty("_MainTex")) matOutfield.SetTexture("_MainTex", texGrassStripes);
            if (matOutfield.HasProperty("_BumpMap") && texGrassNormal != null)
            {
                matOutfield.EnableKeyword("_NORMALMAP");
                matOutfield.SetTexture("_BumpMap", texGrassNormal);
                if (matOutfield.HasProperty("_BumpScale")) matOutfield.SetFloat("_BumpScale", 0.65f);
            }

            matPitch = CreateMat(litShader, "M_Cricket_Pitch", Color.white, 0.28f, 0f);
            if (matPitch.HasProperty("_BaseMap")) matPitch.SetTexture("_BaseMap", texClayPitch);
            if (matPitch.HasProperty("_MainTex")) matPitch.SetTexture("_MainTex", texClayPitch);
            if (matPitch.HasProperty("_BumpMap") && texClayNormal != null)
            {
                matPitch.EnableKeyword("_NORMALMAP");
                matPitch.SetTexture("_BumpMap", texClayNormal);
                if (matPitch.HasProperty("_BumpScale")) matPitch.SetFloat("_BumpScale", 0.45f);
            }

            matPitchApron = CreateMat(litShader, "M_Pitch_Apron", new Color(0.24f, 0.52f, 0.18f), 0.10f, 0f);
            matCreaseWhite = CreateMat(litShader, "M_Crease_White", new Color(0.97f, 0.97f, 0.97f), 0.22f, 0f);
            matStumpWood = CreateMat(litShader, "M_Stump_Wood", new Color(0.88f, 0.68f, 0.40f), 0.55f, 0f);

            matBailGlow = CreateMat(litShader, "M_Bail_Zing", new Color(1.0f, 0.18f, 0.08f), 0.85f, 0f);
            SetEmission(matBailGlow, new Color(1.0f, 0.18f, 0.08f) * 2.2f);

            matStandConcrete = CreateMat(litShader, "M_Stand_Concrete", new Color(0.40f, 0.42f, 0.46f), 0.18f, 0f);
            matStandConcreteLight = CreateMat(litShader, "M_Stand_Concrete_Light", new Color(0.52f, 0.54f, 0.58f), 0.16f, 0f);
            matStandRoof = CreateMat(litShader, "M_Stand_Roof", new Color(0.90f, 0.92f, 0.95f), 0.50f, 0.25f);
            matRoofSupport = CreateMat(litShader, "M_Roof_Support", new Color(0.48f, 0.50f, 0.55f), 0.45f, 0.65f);

            matSeatsBlue = CreateMat(litShader, "M_Seats_Blue", new Color(0.08f, 0.32f, 0.78f), 0.35f, 0f);
            matSeatsYellow = CreateMat(litShader, "M_Seats_Yellow", new Color(0.95f, 0.80f, 0.12f), 0.30f, 0f);
            matSeatsGreen = CreateMat(litShader, "M_Seats_Green", new Color(0.10f, 0.58f, 0.24f), 0.30f, 0f);
            matSeatsOrange = CreateMat(litShader, "M_Seats_Orange", new Color(0.95f, 0.48f, 0.10f), 0.30f, 0f);

            matCrowd = CreateMat(litShader, "M_Stadium_Crowd", new Color(0.82f, 0.36f, 0.30f), 0.10f, 0f);
            matCrowdAlt = CreateMat(litShader, "M_Stadium_Crowd_Alt", new Color(0.28f, 0.54f, 0.82f), 0.10f, 0f);

            matSponsorA = CreateMat(litShader, "M_Sponsor_A", new Color(0.06f, 0.42f, 0.92f), 0.45f, 0f);
            SetEmission(matSponsorA, new Color(0.06f, 0.42f, 0.92f) * 0.9f);
            matSponsorB = CreateMat(litShader, "M_Sponsor_B", new Color(0.92f, 0.18f, 0.12f), 0.45f, 0f);
            SetEmission(matSponsorB, new Color(0.92f, 0.18f, 0.12f) * 0.9f);
            matSponsorC = CreateMat(litShader, "M_Sponsor_C", new Color(0.12f, 0.74f, 0.30f), 0.45f, 0f);
            SetEmission(matSponsorC, new Color(0.12f, 0.74f, 0.30f) * 0.9f);

            matScoreboard = CreateMat(litShader, "M_Scoreboard_LED", new Color(0.04f, 0.08f, 0.14f), 0.82f, 0f);
            SetEmission(matScoreboard, new Color(0.10f, 0.30f, 0.55f) * 0.65f);
            matScoreboardFrame = CreateMat(litShader, "M_Scoreboard_Frame", new Color(0.32f, 0.34f, 0.40f), 0.35f, 0.5f);

            matFloodlightGlow = CreateMat(litShader, "M_Floodlight_Glow", new Color(0.98f, 1.0f, 0.96f), 0.92f, 0f);
            SetEmission(matFloodlightGlow, Color.white * 3.5f);
            matFloodlightMast = CreateMat(litShader, "M_Floodlight_Mast", new Color(0.54f, 0.56f, 0.60f), 0.38f, 0.70f);

            matSightScreen = CreateMat(litShader, "M_SightScreen", new Color(0.97f, 0.97f, 0.97f), 0.15f, 0f);
            matFlagPole = CreateMat(litShader, "M_FlagPole", new Color(0.80f, 0.82f, 0.85f), 0.60f, 0.8f);
            matGlass = CreateMat(litShader, "M_Glass", new Color(0.42f, 0.58f, 0.75f), 0.92f, 0.2f);
            matBoundaryRope = CreateMat(litShader, "M_BoundaryRope", new Color(0.96f, 0.96f, 0.94f), 0.12f, 0f);
            matPavilionWall = CreateMat(litShader, "M_Pavilion_Wall", new Color(0.84f, 0.81f, 0.74f), 0.25f, 0f);
            matLEDBoard = CreateMat(litShader, "M_LED_Board", new Color(0.05f, 0.05f, 0.08f), 0.75f, 0f);
        }

        private Material CreateMat(Shader shader, string name, Color col, float smoothness, float metallic)
        {
            Material m = new Material(shader) { name = name };
            m.color = col;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
            if (m.HasProperty("_Color")) m.SetColor("_Color", col);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
            return m;
        }

        private void SetEmission(Material m, Color emissionColor)
        {
            if (m.HasProperty("_EmissionColor"))
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", emissionColor);
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
        }

        // ============================================================
        //  1. PROCEDURAL DISC MESH OUTFIELD AT Y = 0
        // ============================================================
        private void BuildOutfieldMesh(Transform parent)
        {
            GameObject outfield = new GameObject("Outfield_Grass_Ground");
            outfield.transform.SetParent(parent, false);
            outfield.transform.position = new Vector3(0f, 0f, pitchLength * 0.5f);

            int segments = 72;
            float totalRadius = groundRadius * 1.45f; // Extends cleanly under stands

            Mesh mesh = new Mesh { name = "Procedural_Outfield_Disc" };
            Vector3[] verts = new Vector3[segments + 1];
            Vector2[] uvs = new Vector2[segments + 1];
            int[] tris = new int[segments * 3];

            verts[0] = Vector3.zero;
            uvs[0] = new Vector2(0.5f, 0.5f);

            float uvScale = 6.0f; // 6 repeats of 16-stripe texture across diameter
            for (int i = 0; i < segments; i++)
            {
                float angle = (i / (float)segments) * Mathf.PI * 2f;
                float x = Mathf.Cos(angle) * totalRadius;
                float z = Mathf.Sin(angle) * totalRadius;
                verts[i + 1] = new Vector3(x, 0f, z);
                uvs[i + 1] = new Vector2(0.5f + (x / totalRadius) * 0.5f * uvScale, 0.5f + (z / totalRadius) * 0.5f * uvScale);

                int next = (i + 1) % segments + 1;
                tris[i * 3] = 0;
                tris[i * 3 + 1] = next;
                tris[i * 3 + 2] = i + 1;
            }

            mesh.vertices = verts;
            mesh.uv = uvs;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            outfield.AddComponent<MeshFilter>().sharedMesh = mesh;
            outfield.AddComponent<MeshRenderer>().sharedMaterial = matOutfield;
            outfield.AddComponent<MeshCollider>().sharedMesh = mesh;
        }

        // ============================================================
        //  2. 30-YARD INNER CIRCLE (CRISP WHITE RING)
        // ============================================================
        private void Build30YardCircle(Transform parent)
        {
            GameObject ringObj = new GameObject("30_Yard_Inner_Circle");
            ringObj.transform.SetParent(parent, false);
            ringObj.transform.position = new Vector3(0f, 0.015f, pitchLength * 0.5f);

            int segments = 64;
            float innerR = 27.30f;
            float outerR = 27.55f;

            Mesh mesh = new Mesh { name = "30_Yard_Circle_Mesh" };
            Vector3[] verts = new Vector3[segments * 2];
            int[] tris = new int[segments * 6];

            for (int i = 0; i < segments; i++)
            {
                float angle = (i / (float)segments) * Mathf.PI * 2f;
                float cos = Mathf.Cos(angle);
                float sin = Mathf.Sin(angle);

                verts[i * 2] = new Vector3(cos * innerR, 0f, sin * innerR);
                verts[i * 2 + 1] = new Vector3(cos * outerR, 0f, sin * outerR);

                int next = (i + 1) % segments;
                int t = i * 6;
                tris[t] = i * 2;
                tris[t + 1] = next * 2 + 1;
                tris[t + 2] = i * 2 + 1;

                tris[t + 3] = i * 2;
                tris[t + 4] = next * 2;
                tris[t + 5] = next * 2 + 1;
            }

            mesh.vertices = verts;
            mesh.triangles = tris;
            mesh.RecalculateNormals();

            ringObj.AddComponent<MeshFilter>().sharedMesh = mesh;
            ringObj.AddComponent<MeshRenderer>().sharedMaterial = matCreaseWhite;
        }

        // ============================================================
        //  3. BOUNDARY ROPES + LED SPONSOR CUSHIONS
        // ============================================================
        private void BuildBoundaryAndHoardings(Transform parent)
        {
            GameObject boundaryRoot = new GameObject("Boundary_And_Hoardings");
            boundaryRoot.transform.SetParent(parent, false);
            boundaryRoot.transform.position = new Vector3(0f, 0f, pitchLength * 0.5f);

            Material[] sponsorMats = { matSponsorA, matSponsorB, matSponsorC };
            int segments = 72;

            for (int i = 0; i < segments; i++)
            {
                float angle = (i / (float)segments) * Mathf.PI * 2f;
                float x = Mathf.Cos(angle) * boundaryRadius;
                float z = Mathf.Sin(angle) * boundaryRadius;
                Quaternion rot = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f);
                float segWidth = (Mathf.PI * 2f * boundaryRadius) / segments * 0.98f;

                // White boundary rope
                GameObject rope = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                rope.name = $"Boundary_Rope_{i}";
                rope.transform.SetParent(boundaryRoot.transform, false);
                rope.transform.localPosition = new Vector3(x, 0.055f, z);
                rope.transform.localScale = new Vector3(0.11f, segWidth * 0.48f, 0.11f);
                rope.transform.localRotation = Quaternion.Euler(90f, -angle * Mathf.Rad2Deg, 0f);
                DestroyCollider(rope);
                rope.GetComponent<MeshRenderer>().sharedMaterial = matBoundaryRope;

                // Triangular/wedge sponsor cushion behind rope
                float cushionX = Mathf.Cos(angle) * (boundaryRadius + 0.55f);
                float cushionZ = Mathf.Sin(angle) * (boundaryRadius + 0.55f);

                GameObject cushion = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cushion.name = $"Boundary_Cushion_{i}";
                cushion.transform.SetParent(boundaryRoot.transform, false);
                cushion.transform.localPosition = new Vector3(cushionX, 0.22f, cushionZ);
                cushion.transform.localScale = new Vector3(0.45f, 0.44f, segWidth);
                cushion.transform.localRotation = rot;
                DestroyCollider(cushion);
                cushion.GetComponent<MeshRenderer>().sharedMaterial = sponsorMats[i % 3];

                // LED Sponsor Hoarding Board
                float hoardX = Mathf.Cos(angle) * (boundaryRadius + 2.2f);
                float hoardZ = Mathf.Sin(angle) * (boundaryRadius + 2.2f);

                GameObject hoarding = GameObject.CreatePrimitive(PrimitiveType.Cube);
                hoarding.name = $"Sponsor_Hoarding_{i}";
                hoarding.transform.SetParent(boundaryRoot.transform, false);
                hoarding.transform.localPosition = new Vector3(hoardX, 0.55f, hoardZ);
                hoarding.transform.localScale = new Vector3(0.15f, 1.1f, segWidth);
                hoarding.transform.localRotation = rot;
                DestroyCollider(hoarding);
                hoarding.GetComponent<MeshRenderer>().sharedMaterial = sponsorMats[(i + 1) % 3];

                GameObject ledBacking = GameObject.CreatePrimitive(PrimitiveType.Cube);
                ledBacking.name = $"LED_Backing_{i}";
                ledBacking.transform.SetParent(boundaryRoot.transform, false);
                ledBacking.transform.localPosition = new Vector3(Mathf.Cos(angle) * (boundaryRadius + 2.38f), 0.55f, Mathf.Sin(angle) * (boundaryRadius + 2.38f));
                ledBacking.transform.localScale = new Vector3(0.08f, 1.15f, segWidth * 1.02f);
                ledBacking.transform.localRotation = rot;
                DestroyCollider(ledBacking);
                ledBacking.GetComponent<MeshRenderer>().sharedMaterial = matLEDBoard;
            }
        }

        // ============================================================
        //  4. 22-YARD CLAY PITCH & CREASE MARKINGS
        // ============================================================
        private void BuildPitchAndCreases(Transform parent)
        {
            GameObject pitchRoot = new GameObject("22_Yard_Turf_Pitch");
            pitchRoot.transform.SetParent(parent, false);

            // Textured clay pitch strip
            GameObject pitchObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pitchObj.name = "Pitch_Turf_Strip";
            pitchObj.transform.SetParent(pitchRoot.transform, false);
            pitchObj.transform.position = new Vector3(0f, 0.010f, pitchLength * 0.5f);
            pitchObj.transform.localScale = new Vector3(pitchWidth, 0.020f, pitchLength + 3.6f);
            pitchObj.GetComponent<MeshRenderer>().sharedMaterial = matPitch;

            // Manicured pitch apron strips
            for (int side = -1; side <= 1; side += 2)
            {
                GameObject apron = GameObject.CreatePrimitive(PrimitiveType.Cube);
                apron.name = $"Pitch_Apron_{(side < 0 ? "Left" : "Right")}";
                apron.transform.SetParent(pitchRoot.transform, false);
                apron.transform.position = new Vector3(side * (pitchWidth * 0.5f + 0.45f), 0.008f, pitchLength * 0.5f);
                apron.transform.localScale = new Vector3(0.90f, 0.016f, pitchLength + 3.6f);
                DestroyCollider(apron);
                apron.GetComponent<MeshRenderer>().sharedMaterial = matPitchApron;
            }

            // Official Crease Markings – Striker End (z = 0)
            CreateCreaseLine("Striker_Popping_Crease", pitchRoot.transform, new Vector3(0f, 0.023f, 1.22f), new Vector3(3.66f, 0.006f, 0.09f));
            CreateCreaseLine("Striker_Bowling_Crease", pitchRoot.transform, new Vector3(0f, 0.023f, 0f), new Vector3(2.64f, 0.006f, 0.09f));
            CreateCreaseLine("Striker_Return_Crease_L", pitchRoot.transform, new Vector3(-1.32f, 0.023f, 0.61f), new Vector3(0.09f, 0.006f, 1.44f));
            CreateCreaseLine("Striker_Return_Crease_R", pitchRoot.transform, new Vector3(1.32f, 0.023f, 0.61f), new Vector3(0.09f, 0.006f, 1.44f));

            // Official Crease Markings – Non-Striker End (z = pitchLength)
            CreateCreaseLine("NonStriker_Popping_Crease", pitchRoot.transform, new Vector3(0f, 0.023f, pitchLength - 1.22f), new Vector3(3.66f, 0.006f, 0.09f));
            CreateCreaseLine("NonStriker_Bowling_Crease", pitchRoot.transform, new Vector3(0f, 0.023f, pitchLength), new Vector3(2.64f, 0.006f, 0.09f));
            CreateCreaseLine("NonStriker_Return_Crease_L", pitchRoot.transform, new Vector3(-1.32f, 0.023f, pitchLength - 0.61f), new Vector3(0.09f, 0.006f, 1.44f));
            CreateCreaseLine("NonStriker_Return_Crease_R", pitchRoot.transform, new Vector3(1.32f, 0.023f, pitchLength - 0.61f), new Vector3(0.09f, 0.006f, 1.44f));
        }

        private void CreateCreaseLine(string name, Transform parent, Vector3 pos, Vector3 size)
        {
            GameObject line = GameObject.CreatePrimitive(PrimitiveType.Cube);
            line.name = name;
            line.transform.SetParent(parent, false);
            line.transform.position = pos;
            line.transform.localScale = size;
            DestroyCollider(line);
            line.GetComponent<MeshRenderer>().sharedMaterial = matCreaseWhite;
        }

        // ============================================================
        //  5. STUMPS & ZING LED BAILS
        // ============================================================
        private void BuildStumpsAndBails(Transform parent)
        {
            StrikerStumpsRoot = BuildStumpSet("Striker_Stumps", parent, new Vector3(0f, 0f, 0f)).transform;
            NonStrikerStumpsRoot = BuildStumpSet("NonStriker_Stumps", parent, new Vector3(0f, 0f, pitchLength)).transform;
        }

        private GameObject BuildStumpSet(string name, Transform parent, Vector3 rootPos)
        {
            GameObject setRoot = new GameObject(name);
            setRoot.transform.SetParent(parent, false);
            setRoot.transform.position = rootPos;

            float stumpH = 0.72f;
            float stumpDiameter = 0.040f;
            float stumpSpacing = 0.114f;

            string[] stumpNames = { "Leg_Stump", "Middle_Stump", "Off_Stump" };
            for (int i = -1; i <= 1; i++)
            {
                GameObject stump = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                stump.name = stumpNames[i + 1];
                stump.transform.SetParent(setRoot.transform, false);
                stump.transform.localPosition = new Vector3(i * stumpSpacing, stumpH * 0.5f, 0f);
                stump.transform.localScale = new Vector3(stumpDiameter, stumpH * 0.5f, stumpDiameter);
                stump.GetComponent<MeshRenderer>().sharedMaterial = matStumpWood;
                stump.AddComponent<CricketStumpMarker>();

                Rigidbody srb = stump.AddComponent<Rigidbody>();
                srb.mass = 2.5f;
                srb.isKinematic = true;
            }

            for (int b = -1; b <= 1; b += 2)
            {
                GameObject bail = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                bail.name = $"Zing_Bail_{(b < 0 ? "Left" : "Right")}";
                bail.transform.SetParent(setRoot.transform, false);
                bail.transform.localPosition = new Vector3(b * stumpSpacing * 0.5f, stumpH + 0.015f, 0f);
                bail.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                bail.transform.localScale = new Vector3(0.022f, 0.058f, 0.022f);
                bail.GetComponent<MeshRenderer>().sharedMaterial = matBailGlow;
                bail.AddComponent<CricketBailMarker>();

                Rigidbody brb = bail.AddComponent<Rigidbody>();
                brb.mass = 0.2f;
                brb.isKinematic = true;
            }

            return setRoot;
        }

        // ============================================================
        //  6. MULTI-TIERED GRANDSTANDS & SPECTATORS
        // ============================================================
        private void BuildMultiTieredGrandstands(Transform parent)
        {
            GameObject standsRoot = new GameObject("Stadium_Grandstands");
            standsRoot.transform.SetParent(parent, false);
            standsRoot.transform.position = new Vector3(0f, 0f, pitchLength * 0.5f);

            float standRadius = groundRadius + 6.0f;
            int standSections = 32;
            Material[] seatColors = { matSeatsBlue, matSeatsYellow, matSeatsGreen, matSeatsOrange };

            for (int s = 0; s < standSections; s++)
            {
                // Leave gap for Members' Pavilion at Long-On
                if (s >= 7 && s <= 9) continue;

                float angle = (s / (float)standSections) * Mathf.PI * 2f;
                Quaternion rot = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f);
                float secWidth = (Mathf.PI * 2f * standRadius) / standSections * 1.02f;

                // Lower Tier (5 stepped rows)
                int lowerRows = 5;
                for (int row = 0; row < lowerRows; row++)
                {
                    float rowHeight = 1.6f + row * 2.1f;
                    float rowDepth = standRadius + row * 2.5f;

                    GameObject step = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    step.name = $"Lower_Step_{s}_{row}";
                    step.transform.SetParent(standsRoot.transform, false);
                    step.transform.localPosition = new Vector3(Mathf.Cos(angle) * rowDepth, rowHeight, Mathf.Sin(angle) * rowDepth);
                    step.transform.localScale = new Vector3(2.8f, 0.6f, secWidth);
                    step.transform.localRotation = rot;
                    DestroyCollider(step);
                    step.GetComponent<MeshRenderer>().sharedMaterial = matStandConcreteLight;

                    GameObject seat = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    seat.name = $"Seat_{s}_{row}";
                    seat.transform.SetParent(standsRoot.transform, false);
                    float seatRad = rowDepth - 0.55f;
                    seat.transform.localPosition = new Vector3(Mathf.Cos(angle) * seatRad, rowHeight + 0.45f, Mathf.Sin(angle) * seatRad);
                    seat.transform.localScale = new Vector3(1.8f, 0.75f, secWidth * 0.92f);
                    seat.transform.localRotation = rot;
                    DestroyCollider(seat);
                    seat.GetComponent<MeshRenderer>().sharedMaterial = seatColors[s % seatColors.Length];
                }

                // Concourse Walkway
                float walkwayRadius = standRadius + lowerRows * 2.5f + 1.5f;
                float walkwayHeight = 1.6f + lowerRows * 2.1f;
                GameObject walkway = GameObject.CreatePrimitive(PrimitiveType.Cube);
                walkway.name = $"Walkway_{s}";
                walkway.transform.SetParent(standsRoot.transform, false);
                walkway.transform.localPosition = new Vector3(Mathf.Cos(angle) * walkwayRadius, walkwayHeight + 0.2f, Mathf.Sin(angle) * walkwayRadius);
                walkway.transform.localScale = new Vector3(3.8f, 0.4f, secWidth);
                walkway.transform.localRotation = rot;
                DestroyCollider(walkway);
                walkway.GetComponent<MeshRenderer>().sharedMaterial = matStandConcrete;

                // Upper Tier (4 stepped rows)
                int upperRows = 4;
                for (int row = 0; row < upperRows; row++)
                {
                    float rowHeight = walkwayHeight + 2.0f + row * 2.3f;
                    float rowDepth = walkwayRadius + 2.0f + row * 2.8f;

                    GameObject step = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    step.name = $"Upper_Step_{s}_{row}";
                    step.transform.SetParent(standsRoot.transform, false);
                    step.transform.localPosition = new Vector3(Mathf.Cos(angle) * rowDepth, rowHeight, Mathf.Sin(angle) * rowDepth);
                    step.transform.localScale = new Vector3(3.2f, 0.6f, secWidth);
                    step.transform.localRotation = rot;
                    DestroyCollider(step);
                    step.GetComponent<MeshRenderer>().sharedMaterial = matStandConcrete;

                    GameObject upperSeat = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    upperSeat.name = $"Upper_Seat_{s}_{row}";
                    upperSeat.transform.SetParent(standsRoot.transform, false);
                    float seatRad = rowDepth - 0.55f;
                    upperSeat.transform.localPosition = new Vector3(Mathf.Cos(angle) * seatRad, rowHeight + 0.45f, Mathf.Sin(angle) * seatRad);
                    upperSeat.transform.localScale = new Vector3(2.0f, 0.8f, secWidth * 0.92f);
                    upperSeat.transform.localRotation = rot;
                    DestroyCollider(upperSeat);
                    upperSeat.GetComponent<MeshRenderer>().sharedMaterial = seatColors[(s + 2) % seatColors.Length];
                }

                // Crowd Spectators Ribbon
                float crowdRadius = walkwayRadius + upperRows * 2.8f - 1.0f;
                float crowdH = walkwayHeight + 2.0f + upperRows * 2.3f;
                GameObject crowd = GameObject.CreatePrimitive(PrimitiveType.Cube);
                crowd.name = $"Crowd_{s}";
                crowd.transform.SetParent(standsRoot.transform, false);
                crowd.transform.localPosition = new Vector3(Mathf.Cos(angle) * crowdRadius, crowdH - 0.5f, Mathf.Sin(angle) * crowdRadius);
                crowd.transform.localScale = new Vector3(5.0f, 1.8f, secWidth * 0.88f);
                crowd.transform.localRotation = rot;
                DestroyCollider(crowd);
                crowd.GetComponent<MeshRenderer>().sharedMaterial = (s % 2 == 0) ? matCrowd : matCrowdAlt;

                // Cantilever Roof Canopy & Pillars
                float roofRadius = walkwayRadius + 4.0f;
                float roofH = crowdH + 4.2f;
                GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
                roof.name = $"Canopy_Roof_{s}";
                roof.transform.SetParent(standsRoot.transform, false);
                roof.transform.localPosition = new Vector3(Mathf.Cos(angle) * roofRadius, roofH, Mathf.Sin(angle) * roofRadius);
                roof.transform.localScale = new Vector3(18.0f, 0.35f, secWidth * 1.06f);
                roof.transform.localRotation = rot * Quaternion.Euler(0f, 0f, -6f);
                DestroyCollider(roof);
                roof.GetComponent<MeshRenderer>().sharedMaterial = matStandRoof;

                for (int col = -1; col <= 1; col += 2)
                {
                    float colAngle = angle + col * 0.02f;
                    float colR = walkwayRadius + 1.0f;
                    GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    pillar.name = $"Roof_Pillar_{s}_{col}";
                    pillar.transform.SetParent(standsRoot.transform, false);
                    float pillarH = roofH * 0.5f;
                    pillar.transform.localPosition = new Vector3(Mathf.Cos(colAngle) * colR, pillarH, Mathf.Sin(colAngle) * colR);
                    pillar.transform.localScale = new Vector3(0.45f, pillarH, 0.45f);
                    DestroyCollider(pillar);
                    pillar.GetComponent<MeshRenderer>().sharedMaterial = matRoofSupport;
                }
            }
        }

        // ============================================================
        //  7. MEMBERS' PAVILION & MEDIA CENTER
        // ============================================================
        private void BuildMembersPavilion(Transform parent)
        {
            GameObject pavRoot = new GameObject("Members_Pavilion");
            pavRoot.transform.SetParent(parent, false);
            float standRadius = groundRadius + 6.0f;
            Vector3 center = new Vector3(0f, 0f, pitchLength * 0.5f);

            GameObject main = GameObject.CreatePrimitive(PrimitiveType.Cube);
            main.name = "Pavilion_Main_Building";
            main.transform.SetParent(pavRoot.transform, false);
            main.transform.position = center + new Vector3(0f, 15.0f, standRadius + 10.0f);
            main.transform.localScale = new Vector3(42.0f, 30.0f, 18.0f);
            DestroyCollider(main);
            main.GetComponent<MeshRenderer>().sharedMaterial = matPavilionWall;

            GameObject glass = GameObject.CreatePrimitive(PrimitiveType.Cube);
            glass.name = "Media_Center_Glass";
            glass.transform.SetParent(pavRoot.transform, false);
            glass.transform.position = center + new Vector3(0f, 22.0f, standRadius + 0.5f);
            glass.transform.localScale = new Vector3(36.0f, 8.0f, 1.0f);
            DestroyCollider(glass);
            glass.GetComponent<MeshRenderer>().sharedMaterial = matGlass;

            GameObject balcony = GameObject.CreatePrimitive(PrimitiveType.Cube);
            balcony.name = "VIP_Viewing_Balcony";
            balcony.transform.SetParent(pavRoot.transform, false);
            balcony.transform.position = center + new Vector3(0f, 16.0f, standRadius);
            balcony.transform.localScale = new Vector3(38.0f, 0.5f, 4.0f);
            DestroyCollider(balcony);
            balcony.GetComponent<MeshRenderer>().sharedMaterial = matStandConcreteLight;
        }

        // ============================================================
        //  8. FLOODLIGHT TOWERS
        // ============================================================
        private void BuildFloodlightTowers(Transform parent)
        {
            GameObject lightRoot = new GameObject("Stadium_Floodlights");
            lightRoot.transform.SetParent(parent, false);

            Vector3[] positions = {
                new Vector3(-62f, 0f, -28f),
                new Vector3(62f, 0f, -28f),
                new Vector3(-62f, 0f, pitchLength + 38f),
                new Vector3(62f, 0f, pitchLength + 38f)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                Vector3 basePos = positions[i];
                float towerH = 42.0f;

                GameObject mast = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                mast.name = $"Floodlight_Mast_{i}";
                mast.transform.SetParent(lightRoot.transform, false);
                mast.transform.position = basePos + new Vector3(0f, towerH * 0.5f, 0f);
                mast.transform.localScale = new Vector3(1.6f, towerH * 0.5f, 1.6f);
                DestroyCollider(mast);
                mast.GetComponent<MeshRenderer>().sharedMaterial = matFloodlightMast;

                for (int p = 0; p < 3; p++)
                {
                    float panelY = towerH - 1.5f + p * 2.2f;
                    GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    panel.name = $"Light_Panel_{i}_{p}";
                    panel.transform.SetParent(lightRoot.transform, false);
                    panel.transform.position = basePos + new Vector3(0f, panelY, 0f);
                    panel.transform.localScale = new Vector3(7.5f, 1.8f, 2.0f);
                    panel.transform.LookAt(new Vector3(0f, 1.0f, pitchLength * 0.5f));
                    DestroyCollider(panel);
                    panel.GetComponent<MeshRenderer>().sharedMaterial = matFloodlightGlow;
                }

                GameObject spotObj = new GameObject($"Pitch_Spotlight_{i}");
                spotObj.transform.SetParent(lightRoot.transform, false);
                spotObj.transform.position = basePos + new Vector3(0f, towerH, 0f);
                spotObj.transform.LookAt(new Vector3(0f, 0.5f, pitchLength * 0.5f));

                Light spot = spotObj.AddComponent<Light>();
                spot.type = LightType.Spot;
                spot.color = new Color(0.98f, 0.99f, 1.0f);
                spot.intensity = 4.5f;
                spot.range = 150.0f;
                spot.spotAngle = 70.0f;
                FloodlightSpots.Add(spot);
            }
        }

        // ============================================================
        //  9. DIGITAL SCOREBOARD & SIGHT SCREENS & FLAGS
        // ============================================================
        private void BuildDigitalScoreboard(Transform parent)
        {
            GameObject boardRoot = new GameObject("Giant_LED_Scoreboard");
            boardRoot.transform.SetParent(parent, false);
            boardRoot.transform.position = new Vector3(-boundaryRadius * 0.92f, 18.0f, pitchLength * 0.5f);
            boardRoot.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

            GameObject frame = GameObject.CreatePrimitive(PrimitiveType.Cube);
            frame.name = "Scoreboard_Frame";
            frame.transform.SetParent(boardRoot.transform, false);
            frame.transform.localScale = new Vector3(22.0f, 12.0f, 2.0f);
            DestroyCollider(frame);
            frame.GetComponent<MeshRenderer>().sharedMaterial = matScoreboardFrame;

            GameObject screen = GameObject.CreatePrimitive(PrimitiveType.Cube);
            screen.name = "Scoreboard_LED_Screen";
            screen.transform.SetParent(boardRoot.transform, false);
            screen.transform.localPosition = new Vector3(0f, 0f, 1.1f);
            screen.transform.localScale = new Vector3(20.5f, 10.5f, 0.15f);
            DestroyCollider(screen);
            screen.GetComponent<MeshRenderer>().sharedMaterial = matScoreboard;
        }

        private void BuildSightScreens(Transform parent)
        {
            GameObject ssRoot = new GameObject("Sight_Screens");
            ssRoot.transform.SetParent(parent, false);

            BuildSingleSightScreen("SightScreen_BowlerEnd", ssRoot.transform, new Vector3(0f, 5.0f, pitchLength + boundaryRadius * 0.55f));
            BuildSingleSightScreen("SightScreen_StrikerEnd", ssRoot.transform, new Vector3(0f, 5.0f, -boundaryRadius * 0.50f));
        }

        private void BuildSingleSightScreen(string name, Transform parent, Vector3 pos)
        {
            GameObject screen = GameObject.CreatePrimitive(PrimitiveType.Cube);
            screen.name = name;
            screen.transform.SetParent(parent, false);
            screen.transform.position = pos;
            screen.transform.localScale = new Vector3(11.0f, 10.0f, 0.35f);
            DestroyCollider(screen);
            screen.GetComponent<MeshRenderer>().sharedMaterial = matSightScreen;
        }

        private void BuildFlagPoles(Transform parent)
        {
            GameObject flagRoot = new GameObject("Stadium_Flags");
            flagRoot.transform.SetParent(parent, false);
            Vector3 center = new Vector3(0f, 0f, pitchLength * 0.5f);
            float flagPoleRadius = groundRadius + 28f;

            for (int f = 0; f < 8; f++)
            {
                float angle = (f / 8f) * Mathf.PI * 2f;
                float fx = center.x + Mathf.Cos(angle) * flagPoleRadius;
                float fz = center.z + Mathf.Sin(angle) * flagPoleRadius;

                GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pole.name = $"FlagPole_{f}";
                pole.transform.SetParent(flagRoot.transform, false);
                pole.transform.position = new Vector3(fx, 15f, fz);
                pole.transform.localScale = new Vector3(0.12f, 15f, 0.12f);
                DestroyCollider(pole);
                pole.GetComponent<MeshRenderer>().sharedMaterial = matFlagPole;
            }
        }

        private void DestroyCollider(GameObject go)
        {
            Collider c = go.GetComponent<Collider>();
            if (c != null)
            {
                if (Application.isPlaying) Destroy(c);
                else DestroyImmediate(c);
            }
        }
    }
}
