using UnityEngine;
using UnityEngine.Rendering;

namespace MobileRacing.Cricket
{
    public struct CricketerRig
    {
        public Transform root;
        public Transform pelvis;
        public Transform torso;
        public Transform head;
        public Transform rightShoulder;
        public Transform leftShoulder;
        public Transform rightElbow;
        public Transform leftElbow;
        public Transform rightHip;
        public Transform leftHip;
        public Transform rightKnee;
        public Transform leftKnee;
        public Transform bat;
    }

    /// <summary>
    /// Builds high-detail anatomical 3D cricketer rigs with URP PBR materials:
    /// - Procedural breathable fabric weave & willow wood grain textures
    /// - Glossy helmets with metallic face grilles, sculpted pads with straps, keeping gloves, sunglasses
    /// - Jersey back number & player name rendered via 3D TextMesh
    /// - Real-time shadow casting & receiving enabled on all meshes
    /// </summary>
    public static class CricketerModelBuilder
    {
        private static Texture2D cachedFabricTex;
        private static Texture2D cachedWillowTex;

        public static CricketerRig BuildRig(
            Transform parent,
            PlayerRole role,
            Color jerseyColor,
            Color trimColor,
            Color helmetColor,
            Color padsColor,
            Color skinColor,
            string playerName,
            int jerseyNumber)
        {
            EnsureProceduralTextures();

            Shader litShader = Shader.Find("Universal Render Pipeline/Lit")
                               ?? Shader.Find("Universal Render Pipeline/Simple Lit")
                               ?? Shader.Find("Standard")
                               ?? Shader.Find("Unlit/Color");

            Color activeJersey = jerseyColor;
            Color activeTrim = trimColor;
            Color activePants = jerseyColor * 0.88f;

            if (role == PlayerRole.Umpire)
            {
                activeJersey = new Color(0.95f, 0.95f, 0.96f); // Crisp White Coat
                activeTrim = new Color(0.14f, 0.16f, 0.22f);
                activePants = new Color(0.10f, 0.11f, 0.14f);  // Black Trousers
            }
            else if (role == PlayerRole.Bowler)
            {
                activePants = new Color(0.10f, 0.11f, 0.14f);  // Dark Athletic Trousers (matches concept art)
            }

            // URP PBR Materials
            Material matJersey = CreatePBRMat(litShader, "M_Jersey_Fabric", activeJersey, 0.16f, 0.0f, cachedFabricTex);
            Material matTrim = CreatePBRMat(litShader, "M_Jersey_Trim", activeTrim, 0.30f, 0.05f, null);
            Material matPants = CreatePBRMat(litShader, "M_Pants_Fabric", activePants, 0.14f, 0.0f, cachedFabricTex);
            Material matPads = CreatePBRMat(litShader, "M_Pads_Leather", padsColor, 0.42f, 0.0f, null);
            Material matStrap = CreatePBRMat(litShader, "M_Pad_Straps", new Color(0.15f, 0.16f, 0.18f), 0.25f, 0.0f, null);
            Material matHelmet = CreatePBRMat(litShader, "M_Helmet_Gloss", helmetColor, 0.78f, 0.15f, null);
            Material matVisorSteel = CreatePBRMat(litShader, "M_Grille_Titanium", new Color(0.84f, 0.88f, 0.92f), 0.92f, 0.88f, null);
            Material matSunglasses = CreatePBRMat(litShader, "M_Sunglasses", new Color(0.05f, 0.06f, 0.08f), 0.95f, 0.40f, null);
            Material matSkin = CreatePBRMat(litShader, "M_Skin", skinColor, 0.22f, 0.0f, null);
            Material matHair = CreatePBRMat(litShader, "M_Hair", new Color(0.09f, 0.07f, 0.06f), 0.18f, 0.0f, null);
            Material matEyeWhite = CreatePBRMat(litShader, "M_Eye_White", Color.white, 0.55f, 0.0f, null);
            Material matEyeDark = CreatePBRMat(litShader, "M_Eye_Dark", new Color(0.08f, 0.06f, 0.05f), 0.80f, 0.0f, null);
            Material matBatWood = CreatePBRMat(litShader, "M_Bat_Willow", Color.white, 0.46f, 0.0f, cachedWillowTex);
            Material matBatGrip = CreatePBRMat(litShader, "M_Bat_Grip", new Color(0.05f, 0.75f, 0.90f), 0.20f, 0.0f, null);
            Material matBatSticker = CreatePBRMat(litShader, "M_Bat_Sticker", new Color(0.92f, 0.14f, 0.14f), 0.65f, 0.10f, null);
            Material matShoes = CreatePBRMat(litShader, "M_Shoes",
                role == PlayerRole.Umpire ? new Color(0.10f, 0.10f, 0.12f) : new Color(0.95f, 0.96f, 0.98f),
                role == PlayerRole.Umpire ? 0.65f : 0.45f, 0.0f, null);

            CricketerRig rig = new CricketerRig();
            GameObject rootGo = new GameObject("Player_Visual_Rig");
            rootGo.transform.SetParent(parent, false);
            rig.root = rootGo.transform;

            // 1. Pelvis
            GameObject pelvisGo = new GameObject("Pelvis_Root");
            pelvisGo.transform.SetParent(rig.root, false);
            pelvisGo.transform.localPosition = new Vector3(0f, 0.92f, 0f);
            rig.pelvis = pelvisGo.transform;

            CreatePart(PrimitiveType.Capsule, "Pelvis_Mesh", rig.pelvis,
                Vector3.zero, new Vector3(0.32f, 0.12f, 0.22f), Quaternion.Euler(0f, 0f, 90f), matPants);

            // 2. Tapered Torso & Broad Shoulders
            GameObject torsoGo = new GameObject("Torso_Joint");
            torsoGo.transform.SetParent(rig.pelvis, false);
            torsoGo.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            rig.torso = torsoGo.transform;

            CreatePart(PrimitiveType.Capsule, "Waist", rig.torso,
                new Vector3(0f, 0.14f, 0f), new Vector3(0.27f, 0.18f, 0.19f), Quaternion.identity, matJersey);
            CreatePart(PrimitiveType.Sphere, "Chest_Broad", rig.torso,
                new Vector3(0f, 0.35f, 0.01f), new Vector3(0.42f, 0.33f, 0.26f), Quaternion.identity, matJersey);
            CreatePart(PrimitiveType.Cube, "Chest_Accent", rig.torso,
                new Vector3(0f, 0.36f, 0.13f), new Vector3(0.28f, 0.045f, 0.02f), Quaternion.identity, matTrim);
            CreatePart(PrimitiveType.Cylinder, "Polo_Collar", rig.torso,
                new Vector3(0f, 0.49f, 0f), new Vector3(0.16f, 0.03f, 0.16f), Quaternion.identity, matTrim);

            // Back Jersey Number & Player Name
            if (role != PlayerRole.Umpire)
            {
                AddBackNameAndNumber(rig.torso, playerName, jerseyNumber, matTrim);
            }

            // 3. Neck & Detailed Head
            CreatePart(PrimitiveType.Cylinder, "Neck", rig.torso,
                new Vector3(0f, 0.54f, 0f), new Vector3(0.11f, 0.07f, 0.11f), Quaternion.identity, matSkin);

            GameObject headGo = new GameObject("Head_Joint");
            headGo.transform.SetParent(rig.torso, false);
            headGo.transform.localPosition = new Vector3(0f, 0.66f, 0.01f);
            rig.head = headGo.transform;

            CreatePart(PrimitiveType.Sphere, "Cranium", rig.head,
                new Vector3(0f, 0.02f, 0f), new Vector3(0.20f, 0.24f, 0.22f), Quaternion.identity, matSkin);
            CreatePart(PrimitiveType.Capsule, "Jaw", rig.head,
                new Vector3(0f, -0.04f, 0.02f), new Vector3(0.14f, 0.07f, 0.15f), Quaternion.identity, matSkin);
            CreatePart(PrimitiveType.Sphere, "Ear_L", rig.head,
                new Vector3(-0.10f, 0f, -0.01f), new Vector3(0.03f, 0.055f, 0.04f), Quaternion.identity, matSkin);
            CreatePart(PrimitiveType.Sphere, "Ear_R", rig.head,
                new Vector3(0.10f, 0f, -0.01f), new Vector3(0.03f, 0.055f, 0.04f), Quaternion.identity, matSkin);

            for (int side = -1; side <= 1; side += 2)
            {
                CreatePart(PrimitiveType.Sphere, $"EyeW_{side}", rig.head,
                    new Vector3(side * 0.042f, 0.025f, 0.095f), new Vector3(0.028f, 0.018f, 0.015f), Quaternion.identity, matEyeWhite);
                CreatePart(PrimitiveType.Sphere, $"EyeD_{side}", rig.head,
                    new Vector3(side * 0.042f, 0.025f, 0.102f), new Vector3(0.014f, 0.014f, 0.01f), Quaternion.identity, matEyeDark);
                CreatePart(PrimitiveType.Cube, $"Brow_{side}", rig.head,
                    new Vector3(side * 0.042f, 0.046f, 0.098f), new Vector3(0.034f, 0.008f, 0.012f), Quaternion.Euler(0f, 0f, side * -5f), matHair);
            }
            CreatePart(PrimitiveType.Capsule, "Nose", rig.head,
                new Vector3(0f, 0.005f, 0.108f), new Vector3(0.024f, 0.026f, 0.028f), Quaternion.Euler(-15f, 0f, 0f), matSkin);
            CreatePart(PrimitiveType.Cube, "Beard", rig.head,
                new Vector3(0f, -0.045f, 0.088f), new Vector3(0.08f, 0.025f, 0.03f), Quaternion.identity, matHair);

            if (role == PlayerRole.Batsman)
            {
                BuildHelmet(rig.head, matHelmet, matVisorSteel);
            }
            else if (role == PlayerRole.Umpire)
            {
                BuildUmpireWideBrimHat(rig.head, matHair, matPads, matTrim);
            }
            else
            {
                BuildCapAndSunglasses(rig.head, role, matHair, matTrim, matSunglasses);
            }

            // 4. Legs + Pads / Spikes
            BuildLegs(ref rig, role, matPants, matPads, matStrap, matTrim, matShoes);

            // 5. Arms + Batting/Keeping Gloves
            BuildArms(ref rig, role, matJersey, matSkin, matTrim, matPads);

            // 6. English Willow Bat (for Batsman)
            if (role == PlayerRole.Batsman)
            {
                rig.bat = BuildCricketBat(rig.root, matBatWood, matBatGrip, matBatSticker);
            }

            return rig;
        }

        private static void AddBackNameAndNumber(Transform torso, string playerName, int number, Material trimMat)
        {
            GameObject textObj = new GameObject("Jersey_Back_Text");
            textObj.transform.SetParent(torso, false);
            textObj.transform.localPosition = new Vector3(0f, 0.36f, -0.132f);
            textObj.transform.localRotation = Quaternion.identity;
            textObj.transform.localScale = new Vector3(0.022f, 0.022f, 0.022f);

            TextMesh tm = textObj.AddComponent<TextMesh>();
            tm.text = $"{playerName}\n{number}";
            tm.fontSize = 36;
            tm.alignment = TextAlignment.Center;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.fontStyle = FontStyle.Bold;
            tm.color = trimMat.color;
        }

        private static void BuildHelmet(Transform head, Material matHelmet, Material matGrille)
        {
            CreatePart(PrimitiveType.Sphere, "Helmet_Shell", head,
                new Vector3(0f, 0.045f, -0.015f), new Vector3(0.245f, 0.225f, 0.255f), Quaternion.identity, matHelmet);
            CreatePart(PrimitiveType.Cube, "Helmet_BackGuard", head,
                new Vector3(0f, -0.03f, -0.105f), new Vector3(0.18f, 0.09f, 0.05f), Quaternion.Euler(15f, 0f, 0f), matHelmet);
            for (int s = -1; s <= 1; s += 2)
            {
                CreatePart(PrimitiveType.Cube, $"Helmet_Cheek_{s}", head,
                    new Vector3(s * 0.105f, -0.03f, 0.03f), new Vector3(0.025f, 0.08f, 0.11f), Quaternion.identity, matHelmet);
            }
            CreatePart(PrimitiveType.Cube, "Helmet_Visor", head,
                new Vector3(0f, 0.055f, 0.125f), new Vector3(0.18f, 0.018f, 0.095f), Quaternion.Euler(12f, 0f, 0f), matHelmet);

            for (int g = 0; g < 3; g++)
            {
                CreatePart(PrimitiveType.Cylinder, $"Grille_H_{g}", head,
                    new Vector3(0f, 0.015f - g * 0.032f, 0.135f - g * 0.004f), new Vector3(0.008f, 0.095f, 0.008f), Quaternion.Euler(0f, 0f, 90f), matGrille);
            }
            for (int v = -1; v <= 1; v += 2)
            {
                CreatePart(PrimitiveType.Cylinder, $"Grille_V_{v}", head,
                    new Vector3(v * 0.06f, -0.018f, 0.13f), new Vector3(0.007f, 0.048f, 0.007f), Quaternion.identity, matGrille);
            }
        }

        private static void BuildUmpireWideBrimHat(Transform head, Material matHair, Material matHatWhite, Material matBand)
        {
            CreatePart(PrimitiveType.Sphere, "Hair", head,
                new Vector3(0f, 0.045f, -0.015f), new Vector3(0.205f, 0.18f, 0.215f), Quaternion.identity, matHair);
            // Wide-brim sun hat
            CreatePart(PrimitiveType.Cylinder, "Umpire_Hat_Brim", head,
                new Vector3(0f, 0.075f, 0f), new Vector3(0.44f, 0.012f, 0.44f), Quaternion.identity, matHatWhite);
            CreatePart(PrimitiveType.Cylinder, "Umpire_Hat_Crown", head,
                new Vector3(0f, 0.125f, 0f), new Vector3(0.22f, 0.055f, 0.23f), Quaternion.identity, matHatWhite);
            CreatePart(PrimitiveType.Cylinder, "Umpire_Hat_Band", head,
                new Vector3(0f, 0.095f, 0f), new Vector3(0.226f, 0.015f, 0.236f), Quaternion.identity, matBand);
        }

        private static void BuildCapAndSunglasses(Transform head, PlayerRole role, Material matHair, Material matTrim, Material matSunglasses)
        {
            CreatePart(PrimitiveType.Sphere, "Hair", head,
                new Vector3(0f, 0.045f, -0.015f), new Vector3(0.21f, 0.19f, 0.22f), Quaternion.identity, matHair);
            if (role != PlayerRole.Bowler)
            {
                CreatePart(PrimitiveType.Sphere, "Cap_Crown", head,
                    new Vector3(0f, 0.065f, -0.01f), new Vector3(0.215f, 0.15f, 0.225f), Quaternion.identity, matTrim);
                CreatePart(PrimitiveType.Cube, "Cap_Brim", head,
                    new Vector3(0f, 0.055f, 0.12f), new Vector3(0.16f, 0.015f, 0.095f), Quaternion.Euler(10f, 0f, 0f), matTrim);
            }

            if (role == PlayerRole.Fielder)
            {
                // Athletic wraparound sunglasses
                CreatePart(PrimitiveType.Cube, "Sunglasses", head,
                    new Vector3(0f, 0.026f, 0.108f), new Vector3(0.145f, 0.026f, 0.025f), Quaternion.identity, matSunglasses);
            }
        }

        private static void BuildLegs(ref CricketerRig rig, PlayerRole role, Material matPants, Material matPads, Material matStrap, Material matTrim, Material matShoes)
        {
            float[] xOffsets = { -0.11f, 0.11f };
            for (int l = 0; l < 2; l++)
            {
                GameObject hipGo = new GameObject(l == 0 ? "Leg_Left_Hip" : "Leg_Right_Hip");
                hipGo.transform.SetParent(rig.pelvis, false);
                hipGo.transform.localPosition = new Vector3(xOffsets[l], -0.04f, 0f);
                if (l == 0) rig.leftHip = hipGo.transform; else rig.rightHip = hipGo.transform;

                CreatePart(PrimitiveType.Sphere, "Hip_Joint", hipGo.transform, Vector3.zero, new Vector3(0.13f, 0.13f, 0.13f), Quaternion.identity, matPants);
                CreatePart(PrimitiveType.Capsule, "Thigh", hipGo.transform, new Vector3(0f, -0.21f, 0f), new Vector3(0.15f, 0.22f, 0.15f), Quaternion.identity, matPants);

                GameObject kneeGo = new GameObject("Knee_Joint");
                kneeGo.transform.SetParent(hipGo.transform, false);
                kneeGo.transform.localPosition = new Vector3(0f, -0.43f, 0f);
                if (l == 0) rig.leftKnee = kneeGo.transform; else rig.rightKnee = kneeGo.transform;

                CreatePart(PrimitiveType.Sphere, "Knee_Cap", kneeGo.transform, Vector3.zero, new Vector3(0.11f, 0.11f, 0.11f), Quaternion.identity, matPants);

                if (role == PlayerRole.Batsman || role == PlayerRole.WicketKeeper)
                {
                    CreatePart(PrimitiveType.Capsule, "Pad_Main", kneeGo.transform,
                        new Vector3(0f, -0.21f, 0.02f), new Vector3(0.155f, 0.22f, 0.14f), Quaternion.identity, matPads);
                    CreatePart(PrimitiveType.Capsule, "Pad_Bolster_L", kneeGo.transform,
                        new Vector3(-0.045f, -0.21f, 0.055f), new Vector3(0.06f, 0.21f, 0.05f), Quaternion.identity, matPads);
                    CreatePart(PrimitiveType.Capsule, "Pad_Bolster_R", kneeGo.transform,
                        new Vector3(0.045f, -0.21f, 0.055f), new Vector3(0.06f, 0.21f, 0.05f), Quaternion.identity, matPads);
                    CreatePart(PrimitiveType.Cube, "Pad_KneeRoll", kneeGo.transform,
                        new Vector3(0f, -0.02f, 0.065f), new Vector3(0.15f, 0.07f, 0.04f), Quaternion.identity, matTrim);
                    // Rear leather pad straps
                    CreatePart(PrimitiveType.Cylinder, "Pad_Strap_Top", kneeGo.transform,
                        new Vector3(0f, -0.10f, 0.0f), new Vector3(0.14f, 0.015f, 0.14f), Quaternion.identity, matStrap);
                    CreatePart(PrimitiveType.Cylinder, "Pad_Strap_Bot", kneeGo.transform,
                        new Vector3(0f, -0.32f, 0.0f), new Vector3(0.13f, 0.015f, 0.13f), Quaternion.identity, matStrap);
                }
                else
                {
                    CreatePart(PrimitiveType.Capsule, "Calf", kneeGo.transform,
                        new Vector3(0f, -0.21f, 0f), new Vector3(0.115f, 0.21f, 0.115f), Quaternion.identity, matPants);
                }

                // Spiked Cricket Shoes
                CreatePart(PrimitiveType.Capsule, "Shoe_Upper", kneeGo.transform,
                    new Vector3(0f, -0.43f, 0.045f), new Vector3(0.108f, 0.125f, 0.088f), Quaternion.Euler(90f, 0f, 0f), matShoes);
                CreatePart(PrimitiveType.Cube, "Shoe_Trim", kneeGo.transform,
                    new Vector3(0f, -0.44f, 0.045f), new Vector3(0.112f, 0.025f, 0.22f), Quaternion.identity, matTrim);
            }
        }

        private static void BuildArms(ref CricketerRig rig, PlayerRole role, Material matJersey, Material matSkin, Material matTrim, Material matPads)
        {
            for (int a = 0; a < 2; a++)
            {
                bool isRight = (a == 1);
                float side = isRight ? 1f : -1f;

                GameObject shoulderGo = new GameObject(isRight ? "Right_Shoulder_Joint" : "Left_Shoulder_Joint");
                shoulderGo.transform.SetParent(rig.torso, false);
                shoulderGo.transform.localPosition = new Vector3(side * 0.23f, 0.42f, 0f);
                if (isRight) rig.rightShoulder = shoulderGo.transform; else rig.leftShoulder = shoulderGo.transform;

                CreatePart(PrimitiveType.Sphere, "Shoulder_Deltoid", shoulderGo.transform, Vector3.zero, new Vector3(0.125f, 0.125f, 0.125f), Quaternion.identity, matJersey);
                CreatePart(PrimitiveType.Capsule, "Upper_Sleeve", shoulderGo.transform, new Vector3(0f, -0.11f, 0f), new Vector3(0.098f, 0.12f, 0.098f), Quaternion.identity, matJersey);
                CreatePart(PrimitiveType.Capsule, "Upper_Skin", shoulderGo.transform, new Vector3(0f, -0.21f, 0f), new Vector3(0.084f, 0.09f, 0.084f), Quaternion.identity, matSkin);

                GameObject elbowGo = new GameObject(isRight ? "Right_Elbow_Joint" : "Left_Elbow_Joint");
                elbowGo.transform.SetParent(shoulderGo.transform, false);
                elbowGo.transform.localPosition = new Vector3(0f, -0.28f, 0f);
                if (isRight) rig.rightElbow = elbowGo.transform; else rig.leftElbow = elbowGo.transform;

                CreatePart(PrimitiveType.Sphere, "Elbow_Cap", elbowGo.transform, Vector3.zero, new Vector3(0.08f, 0.08f, 0.08f), Quaternion.identity, matSkin);
                CreatePart(PrimitiveType.Capsule, "Forearm", elbowGo.transform, new Vector3(0f, -0.13f, 0f), new Vector3(0.078f, 0.13f, 0.078f), Quaternion.identity, matSkin);
                CreatePart(PrimitiveType.Cylinder, "Wristband", elbowGo.transform, new Vector3(0f, -0.24f, 0f), new Vector3(0.08f, 0.025f, 0.08f), Quaternion.identity, matTrim);

                if (role == PlayerRole.Batsman)
                {
                    CreatePart(PrimitiveType.Capsule, "Batting_Glove", elbowGo.transform,
                        new Vector3(0f, -0.30f, 0.01f), new Vector3(0.098f, 0.085f, 0.092f), Quaternion.identity, matPads);
                    CreatePart(PrimitiveType.Cube, "Glove_Rolls", elbowGo.transform,
                        new Vector3(0f, -0.32f, 0.045f), new Vector3(0.088f, 0.072f, 0.032f), Quaternion.identity, matTrim);
                }
                else if (role == PlayerRole.WicketKeeper)
                {
                    // Larger webbed keeping gloves
                    CreatePart(PrimitiveType.Cube, "Keeper_Glove_Web", elbowGo.transform,
                        new Vector3(0f, -0.31f, 0.01f), new Vector3(0.13f, 0.15f, 0.06f), Quaternion.identity, matPads);
                    CreatePart(PrimitiveType.Cube, "Keeper_Glove_Trim", elbowGo.transform,
                        new Vector3(0f, -0.25f, 0.01f), new Vector3(0.11f, 0.04f, 0.065f), Quaternion.identity, matTrim);
                }
                else
                {
                    CreatePart(PrimitiveType.Sphere, "Hand", elbowGo.transform,
                        new Vector3(0f, -0.29f, 0f), new Vector3(0.075f, 0.09f, 0.06f), Quaternion.identity, matSkin);
                }
            }
        }

        private static Transform BuildCricketBat(Transform root, Material matWood, Material matGrip, Material matSticker)
        {
            GameObject batRoot = new GameObject("English_Willow_Bat");
            batRoot.transform.SetParent(root, false);

            GameObject blade = CreatePart(PrimitiveType.Cube, "Willow_Blade", batRoot.transform,
                new Vector3(0f, -0.34f, 0f), new Vector3(0.115f, 0.64f, 0.048f), Quaternion.identity, matWood);
            blade.AddComponent<CricketBatMarker>();

            BoxCollider bc = blade.AddComponent<BoxCollider>();
            bc.isTrigger = false;

            // Raised V-Spine on back of bat
            CreatePart(PrimitiveType.Cube, "Willow_Spine", blade.transform,
                new Vector3(0f, -0.04f, -0.40f), new Vector3(0.55f, 0.86f, 0.45f), Quaternion.identity, matWood);
            // Splice
            CreatePart(PrimitiveType.Cube, "Willow_Splice", blade.transform,
                new Vector3(0f, 0.42f, 0f), new Vector3(0.45f, 0.16f, 0.90f), Quaternion.identity, matGrip);
            // Brand Sticker
            CreatePart(PrimitiveType.Cube, "Brand_Decal", blade.transform,
                new Vector3(0f, 0.14f, 0.52f), new Vector3(0.84f, 0.36f, 0.08f), Quaternion.identity, matSticker);
            // Rubber Grip Handle
            CreatePart(PrimitiveType.Cylinder, "Cane_Handle", batRoot.transform,
                new Vector3(0f, 0.14f, 0f), new Vector3(0.032f, 0.16f, 0.032f), Quaternion.identity, matGrip);

            return batRoot.transform;
        }

        private static GameObject CreatePart(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale, Quaternion rot, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.transform.localRotation = rot;

            Collider c = go.GetComponent<Collider>();
            if (c != null)
            {
                if (Application.isPlaying) Object.Destroy(c);
                else Object.DestroyImmediate(c);
            }

            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.On;
            mr.receiveShadows = true;
            return go;
        }

        private static Material CreatePBRMat(Shader shader, string name, Color col, float smoothness, float metallic, Texture2D tex)
        {
            Material m = new Material(shader) { name = name };
            m.color = col;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
            if (m.HasProperty("_Color")) m.SetColor("_Color", col);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
            if (tex != null)
            {
                if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
                if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", tex);
            }
            return m;
        }

        private static void EnsureProceduralTextures()
        {
            if (cachedFabricTex == null)
            {
                cachedFabricTex = new Texture2D(64, 64, TextureFormat.RGBA32, true);
                for (int y = 0; y < 64; y++)
                {
                    for (int x = 0; x < 64; x++)
                    {
                        float weave = ((x + y) % 2 == 0) ? 0.96f : 1.0f;
                        cachedFabricTex.SetPixel(x, y, new Color(weave, weave, weave, 1f));
                    }
                }
                cachedFabricTex.Apply();
            }

            if (cachedWillowTex == null)
            {
                cachedWillowTex = new Texture2D(64, 128, TextureFormat.RGBA32, true);
                Color baseWood = new Color(0.92f, 0.78f, 0.54f);
                for (int y = 0; y < 128; y++)
                {
                    for (int x = 0; x < 64; x++)
                    {
                        float grain = Mathf.Sin(x * 0.75f) * 0.04f + Mathf.PerlinNoise(x * 0.25f, y * 0.05f) * 0.06f;
                        cachedWillowTex.SetPixel(x, y, new Color(baseWood.r + grain, baseWood.g + grain * 0.8f, baseWood.b + grain * 0.5f, 1f));
                    }
                }
                cachedWillowTex.Apply();
            }
        }
    }
}
