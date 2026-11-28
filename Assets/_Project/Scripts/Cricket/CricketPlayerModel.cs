using UnityEngine;
using UnityEngine.Rendering;

namespace MobileRacing.Cricket
{
    public enum PlayerRole
    {
        Batsman,
        Bowler,
        WicketKeeper,
        Fielder,
        Umpire
    }

    /// <summary>
    /// Facade component attached to Striker_Batsman, Fast_Bowler, Wicket_Keeper, and Fielders.
    /// Prefers the Mixamo Humanoid prefab (Assets/_Project/Resources/MixamoCricketer.prefab),
    /// applying team jersey colors to its URP materials and driving Animator states via CricketerAnimator.
    /// Falls back cleanly to CricketerModelBuilder if the Mixamo prefab hasn't been generated yet.
    /// </summary>
    [ExecuteAlways]
    public class CricketPlayerModel : MonoBehaviour
    {
        [Header("Player Configuration")]
        [SerializeField] private PlayerRole role = PlayerRole.Batsman;
        [SerializeField] private bool autoBuild = true;
        [SerializeField] private bool useMixamoPrefab = false; // Set true when using a textured human Mixamo FBX
        [SerializeField] private string playerName = "MENDIS";
        [SerializeField] private int jerseyNumber = 14;
        [SerializeField] private Color jerseyColor = new Color(0.06f, 0.32f, 0.82f);
        [SerializeField] private Color trimColor = new Color(1.0f, 0.82f, 0.12f);
        [SerializeField] private Color padsColor = new Color(0.96f, 0.96f, 0.98f);
        [SerializeField] private Color helmetColor = new Color(0.04f, 0.18f, 0.50f);
        [SerializeField] private Color skinColor = new Color(0.76f, 0.56f, 0.42f);

        public Transform BatTransform => rig.bat;
        public Transform PlayerRoot => rig.root;

        private CricketerRig rig;
        private CricketerAnimator animator;

        private void Awake()
        {
            if (autoBuild && (Application.isPlaying || transform.childCount == 0))
            {
                BuildPlayer();
            }
        }

        private void Start()
        {
            if (rig.root == null)
            {
                BuildPlayer();
            }
        }

        public void ConfigureRoleAndColors(PlayerRole newRole, Color jersey, Color trim, Color helmet, string pName = null, int pNum = 0)
        {
            role = newRole;
            jerseyColor = jersey;
            trimColor = trim;
            helmetColor = helmet;
            if (!string.IsNullOrEmpty(pName)) playerName = pName;
            if (pNum > 0) jerseyNumber = pNum;
            BuildPlayer();
        }

        [ContextMenu("Build 3D Player")]
        public void BuildPlayer()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                if (Application.isPlaying) Destroy(transform.GetChild(i).gameObject);
                else DestroyImmediate(transform.GetChild(i).gameObject);
            }

            if (role == PlayerRole.Bowler && playerName == "MENDIS") { playerName = "STARC"; jerseyNumber = 56; }
            else if (role == PlayerRole.WicketKeeper && playerName == "MENDIS") { playerName = "CAREY"; jerseyNumber = 4; }
            else if (role == PlayerRole.Fielder && playerName == "MENDIS") { playerName = "SMITH"; jerseyNumber = 49; }

            animator = GetComponent<CricketerAnimator>() ?? gameObject.AddComponent<CricketerAnimator>();

            GameObject mixamoPrefab = useMixamoPrefab ? Resources.Load<GameObject>("MixamoCricketer") : null;
            if (mixamoPrefab != null && role != PlayerRole.Umpire)
            {
                BuildFromMixamoPrefab(mixamoPrefab);
                return;
            }

            // Procedural fallback
            rig = CricketerModelBuilder.BuildRig(
                transform, role, jerseyColor, trimColor, helmetColor, padsColor, skinColor, playerName, jerseyNumber);
            animator.Initialize(rig, role);

            if (Application.isPlaying && role == PlayerRole.Batsman)
            {
                animator.StartBatTappingIdle();
            }
        }

        private void BuildFromMixamoPrefab(GameObject mixamoPrefab)
        {
            GameObject instance = Instantiate(mixamoPrefab, transform, false);
            instance.name = "Mixamo_Cricketer_Rig";
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = role == PlayerRole.Batsman ? Quaternion.Euler(0f, 90f, 0f) : Quaternion.identity;

            rig = new CricketerRig { root = instance.transform };

            // Apply Team Jersey Colors to URP materials on all renderers
            Shader litShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Universal Render Pipeline/Simple Lit");
            Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
            foreach (Renderer r in renderers)
            {
                r.shadowCastingMode = ShadowCastingMode.On;
                r.receiveShadows = true;

                Material[] mats = r.materials;
                for (int i = 0; i < mats.Length; i++)
                {
                    Material m = new Material(mats[i]);
                    if (litShader != null && m.shader != litShader)
                    {
                        m.shader = litShader;
                    }
                    Color tint = (i % 2 == 0) ? jerseyColor : trimColor;
                    m.color = tint;
                    if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", tint);
                    if (m.HasProperty("_Color")) m.SetColor("_Color", tint);
                    if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.25f);
                    mats[i] = m;
                }
                r.materials = mats;
            }

            Animator mixAnim = instance.GetComponent<Animator>();
            if (mixAnim != null)
            {
                if (mixAnim.runtimeAnimatorController == null)
                {
                    mixAnim.runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("CricketerAnimatorController");
                }

                // Attach English Willow Bat to Batsman's Right Hand bone
                if (role == PlayerRole.Batsman)
                {
                    Transform rightHand = mixAnim.GetBoneTransform(HumanBodyBones.RightHand);
                    if (rightHand != null)
                    {
                        rig.bat = AttachBatToHand(rightHand, litShader);
                    }
                }
            }

            animator.InitializeMixamo(mixAnim, role);
        }

        private Transform AttachBatToHand(Transform handBone, Shader litShader)
        {
            GameObject batRoot = new GameObject("English_Willow_Bat");
            batRoot.transform.SetParent(handBone, false);
            batRoot.transform.localPosition = new Vector3(0f, 0.04f, 0.04f);
            batRoot.transform.localRotation = Quaternion.Euler(75f, 0f, 0f);

            GameObject blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blade.name = "Willow_Blade";
            blade.transform.SetParent(batRoot.transform, false);
            blade.transform.localPosition = new Vector3(0f, -0.34f, 0f);
            blade.transform.localScale = new Vector3(0.11f, 0.64f, 0.045f);
            blade.AddComponent<CricketBatMarker>();

            if (litShader != null)
            {
                Material wood = new Material(litShader);
                Color c = new Color(0.92f, 0.78f, 0.54f);
                wood.color = c;
                if (wood.HasProperty("_BaseColor")) wood.SetColor("_BaseColor", c);
                blade.GetComponent<MeshRenderer>().sharedMaterial = wood;
            }

            return batRoot.transform;
        }

        public void SetBattingStancePose() => animator?.SetBattingStancePose();
        public void SetBowlerRunUpStance() => animator?.SetBowlerRunUpStance();
        public void SetFielderReadyPose() => animator?.SetFielderReadyPose();
        public void UpdateRunningAnimation(float phaseRadians) => animator?.UpdateRunningAnimation(phaseRadians);
        public void UpdateBowlerRunUpAnimation(float phaseRadians) => animator?.UpdateRunningAnimation(phaseRadians);
        public void UpdateBowlerDeliveryAction(float t) => animator?.UpdateBowlerDeliveryAction(t);
        public void PlayShotAnimation(string shotType, float shotDirection) => animator?.PlayShotAnimation(shotType, shotDirection);
        public void PlayDiveAndThrowAnimation() => animator?.PlayDiveAndThrowAnimation();
        public void PlayWicketCelebration(bool isBowler) => animator?.PlayWicketCelebration(isBowler);
    }
}
