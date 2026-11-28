using System.Collections.Generic;
using UnityEngine;

namespace MobileRacing.Cricket
{
    public enum FieldingPreset
    {
        Powerplay,
        Balanced,
        Attacking
    }

    /// <summary>
    /// Spawns and manages the complete 15-person on-field cricket setup:
    /// - 11-player Fielding Team (Team B: Yellow/Green): 1 Bowler, 1 Wicketkeeper, 9 AI Fielders
    /// - 2 Batsmen (Team A: Navy/Gold): Striker & Non-Striker
    /// - 2 Umpires (Bowler's End & Square Leg)
    /// - Dynamic Fielding Presets (Powerplay, Balanced, Attacking)
    /// </summary>
    public class CricketTeamManager : MonoBehaviour
    {
        public static CricketTeamManager Instance { get; private set; }

        [Header("Fielding Setup")]
        [SerializeField] private FieldingPreset currentPreset = FieldingPreset.Balanced;

        public FieldingPreset CurrentPreset => currentPreset;
        public List<CricketFielderAI> Fielders { get; private set; } = new List<CricketFielderAI>();
        public Transform StrikerTransform { get; private set; }
        public Transform NonStrikerTransform { get; private set; }
        public Transform BowlerTransform { get; private set; }
        public Transform KeeperTransform { get; private set; }

        // Team A (Sri Lanka: Navy Blue & Gold)
        private readonly Color teamAJersey = new Color(0.06f, 0.28f, 0.78f);
        private readonly Color teamATrim = new Color(1.0f, 0.82f, 0.12f);
        private readonly Color teamAHelmet = new Color(0.04f, 0.16f, 0.48f);

        // Team B (Australia: Canary Yellow & Bottle Green)
        private readonly Color teamBJersey = new Color(0.92f, 0.74f, 0.10f);
        private readonly Color teamBTrim = new Color(0.04f, 0.36f, 0.16f);

        private GameObject aerialLandingZone;
        private Vector3 keeperHomePos = new Vector3(0f, 0f, -4.5f);

        private void Awake()
        {
            Instance = this;
            CreateAerialLandingZone();
        }

        private void CreateAerialLandingZone()
        {
            aerialLandingZone = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            aerialLandingZone.name = "Aerial_Catch_LandingZone";
            aerialLandingZone.transform.localScale = new Vector3(1.8f, 0.005f, 1.8f);
            var col = aerialLandingZone.GetComponent<Collider>();
            if (col != null) Destroy(col);
            Shader s = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Unlit/Color");
            Material m = new Material(s);
            Color c = new Color(1f, 0.4f, 0.1f, 0.85f);
            m.color = c;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            aerialLandingZone.GetComponent<MeshRenderer>().sharedMaterial = m;
            aerialLandingZone.SetActive(false);
        }

        public void UpdateAerialLandingZone(Vector3 pos, bool active)
        {
            if (aerialLandingZone == null) return;
            aerialLandingZone.SetActive(active);
            if (active) aerialLandingZone.transform.position = new Vector3(pos.x, 0.02f, pos.z);
        }

        private void Update()
        {
            // Backing up: Keeper & Bowler move behind stumps during HitByBat / ThrownByFielder
            var ball = CricketBallPhysics.Instance;
            bool activeThrow = ball != null && (ball.CurrentState == BallState.HitByBat || ball.CurrentState == BallState.ThrownByFielder);

            if (KeeperTransform != null)
            {
                Vector3 targetKeeper = activeThrow ? new Vector3(0f, 0f, -0.75f) : keeperHomePos;
                KeeperTransform.position = Vector3.Lerp(KeeperTransform.position, targetKeeper, Time.deltaTime * 5f);
            }

            if (BowlerTransform != null && activeThrow)
            {
                Vector3 targetBowlerBackup = new Vector3(0f, 0f, 20.85f);
                BowlerTransform.position = Vector3.Lerp(BowlerTransform.position, targetBowlerBackup, Time.deltaTime * 4f);
            }
        }

        private void Start()
        {
            EnsureFullMatchPersonnel();
        }

        public void EnsureFullMatchPersonnel()
        {
            // Read kits from MatchConfig (falls back to Sri Lanka vs Australia defaults)
            var cfg = MatchConfig.Instance;
            TeamKitPreset batKit = cfg != null ? cfg.BattingTeam : MatchConfig.GetPreset(CricketTeamId.SriLanka);
            TeamKitPreset bowlKit = cfg != null ? cfg.BowlingTeam : MatchConfig.GetPreset(CricketTeamId.Australia);

            // 1. Locate & apply kit colors to existing Striker, Bowler, Keeper
            var strikerObj = GameObject.Find("Striker_Batsman");
            if (strikerObj != null)
            {
                StrikerTransform = strikerObj.transform;
                strikerObj.GetComponent<CricketPlayerModel>()?.ConfigureRoleAndColors(
                    PlayerRole.Batsman, batKit.jerseyColor, batKit.trimColor, batKit.helmetColor);
            }

            var bowlerObj = GameObject.Find("Fast_Bowler");
            if (bowlerObj != null)
            {
                BowlerTransform = bowlerObj.transform;
                bowlerObj.GetComponent<CricketPlayerModel>()?.ConfigureRoleAndColors(
                    PlayerRole.Bowler, bowlKit.jerseyColor, bowlKit.trimColor, bowlKit.helmetColor);
            }

            var keeperObj = GameObject.Find("Wicket_Keeper");
            if (keeperObj != null)
            {
                KeeperTransform = keeperObj.transform;
                keeperObj.GetComponent<CricketPlayerModel>()?.ConfigureRoleAndColors(
                    PlayerRole.WicketKeeper, bowlKit.jerseyColor, bowlKit.trimColor, bowlKit.helmetColor);
            }

            // 2. Spawn Non-Striker Batsman at z = 18.9m, x = -0.9m
            if (GameObject.Find("NonStriker_Batsman") == null)
            {
                GameObject nonStriker = new GameObject("NonStriker_Batsman");
                nonStriker.transform.position = new Vector3(-0.95f, 0f, 18.9f);
                var model = nonStriker.AddComponent<CricketPlayerModel>();
                model.ConfigureRoleAndColors(PlayerRole.Batsman, batKit.jerseyColor, batKit.trimColor, batKit.helmetColor);
                NonStrikerTransform = nonStriker.transform;
            }
            else
            {
                NonStrikerTransform = GameObject.Find("NonStriker_Batsman").transform;
            }

            // 3. Spawn 2 Umpires (Bowler's End straight behind stumps at x = 0 & Square Leg)
            SpawnUmpire("Umpire_BowlerEnd", new Vector3(0.0f, 0f, 21.8f), new Vector3(0f, 0f, 0f));
            SpawnUmpire("Umpire_SquareLeg", new Vector3(-19.0f, 0f, 1.22f), new Vector3(0f, 0f, 1.22f));

            // 4. Spawn 9 AI Fielders with bowling team kit
            if (Fielders.Count == 0)
            {
                GameObject fieldersRoot = new GameObject("Fielding_Team_9_Fielders");
                fieldersRoot.transform.SetParent(transform, false);

                Vector3[] positions = GetPositionsForPreset(currentPreset);
                string[] names = GetRoleNamesForPreset(currentPreset);

                for (int i = 0; i < 9; i++)
                {
                    GameObject fObj = new GameObject($"Fielder_{i + 1}_{names[i]}");
                    fObj.transform.SetParent(fieldersRoot.transform, false);
                    var model = fObj.AddComponent<CricketPlayerModel>();
                    model.ConfigureRoleAndColors(PlayerRole.Fielder, bowlKit.jerseyColor, bowlKit.trimColor, bowlKit.helmetColor);

                    var ai = fObj.AddComponent<CricketFielderAI>();
                    ai.Initialize(names[i], positions[i]);
                    Fielders.Add(ai);
                }
            }
        }

        private void SpawnUmpire(string name, Vector3 pos, Vector3 lookAt)
        {
            if (GameObject.Find(name) != null) return;
            GameObject ump = new GameObject(name);
            ump.transform.position = pos;
            var model = ump.AddComponent<CricketPlayerModel>();
            model.ConfigureRoleAndColors(PlayerRole.Umpire, Color.white, Color.black, Color.white);
            ump.AddComponent<CricketUmpireController>();
            ump.transform.LookAt(lookAt);
        }

        public void TriggerTeamWicketCelebration(string wicketType)
        {
            if (BowlerTransform != null)
            {
                BowlerTransform.GetComponent<CricketPlayerModel>()?.PlayWicketCelebration(isBowler: true);
            }
            if (KeeperTransform != null)
            {
                KeeperTransform.GetComponent<CricketPlayerModel>()?.PlayWicketCelebration(isBowler: false);
            }
            for (int i = 0; i < Fielders.Count; i++)
            {
                if (Fielders[i] != null)
                {
                    Fielders[i].GetComponent<CricketPlayerModel>()?.PlayWicketCelebration(isBowler: false);
                }
            }
        }

        public void RefreshAllTeamKits()
        {
            var cfg = MatchConfig.Instance;
            TeamKitPreset batKit = cfg != null ? cfg.BattingTeam : MatchConfig.GetPreset(CricketTeamId.SriLanka);
            TeamKitPreset bowlKit = cfg != null ? cfg.BowlingTeam : MatchConfig.GetPreset(CricketTeamId.Australia);

            if (StrikerTransform != null)
                StrikerTransform.GetComponent<CricketPlayerModel>()?.ConfigureRoleAndColors(
                    PlayerRole.Batsman, batKit.jerseyColor, batKit.trimColor, batKit.helmetColor);

            if (NonStrikerTransform != null)
                NonStrikerTransform.GetComponent<CricketPlayerModel>()?.ConfigureRoleAndColors(
                    PlayerRole.Batsman, batKit.jerseyColor, batKit.trimColor, batKit.helmetColor);

            if (BowlerTransform != null)
                BowlerTransform.GetComponent<CricketPlayerModel>()?.ConfigureRoleAndColors(
                    PlayerRole.Bowler, bowlKit.jerseyColor, bowlKit.trimColor, bowlKit.helmetColor);

            if (KeeperTransform != null)
                KeeperTransform.GetComponent<CricketPlayerModel>()?.ConfigureRoleAndColors(
                    PlayerRole.WicketKeeper, bowlKit.jerseyColor, bowlKit.trimColor, bowlKit.helmetColor);

            foreach (var f in Fielders)
            {
                if (f != null)
                    f.GetComponent<CricketPlayerModel>()?.ConfigureRoleAndColors(
                        PlayerRole.Fielder, bowlKit.jerseyColor, bowlKit.trimColor, bowlKit.helmetColor);
            }
        }

        public void CycleFieldingPreset()
        {
            int next = ((int)currentPreset + 1) % 3;
            SetFieldingPreset((FieldingPreset)next);
        }

        public void SetFieldingPreset(FieldingPreset preset)
        {
            currentPreset = preset;
            Vector3[] positions = GetPositionsForPreset(preset);
            for (int i = 0; i < Fielders.Count && i < positions.Length; i++)
            {
                if (Fielders[i] != null)
                {
                    Fielders[i].SetHomePosition(positions[i]);
                }
            }
        }

        private string[] GetRoleNamesForPreset(FieldingPreset preset)
        {
            return new string[]
            {
                "Slip", "Point", "Cover", "MidOff", "MidOn", "MidWicket", "SquareLeg", "FineLeg", "ThirdMan"
            };
        }

        private Vector3[] GetPositionsForPreset(FieldingPreset preset)
        {
            switch (preset)
            {
                case FieldingPreset.Powerplay:
                    // Aggressive inner-ring catching + 2 outside 30-yard circle
                    return new Vector3[]
                    {
                        new Vector3(1.9f, 0f, -2.6f),     // 1st Slip
                        new Vector3(18.0f, 0f, 1.5f),     // Point
                        new Vector3(16.5f, 0f, 12.0f),    // Cover
                        new Vector3(8.5f, 0f, 21.0f),     // Mid-Off
                        new Vector3(-8.5f, 0f, 21.0f),    // Mid-On
                        new Vector3(-16.0f, 0f, 11.5f),   // Mid-Wicket
                        new Vector3(-18.5f, 0f, 1.5f),    // Square Leg
                        new Vector3(-34.0f, 0f, -28.0f),  // Deep Fine Leg
                        new Vector3(34.0f, 0f, -26.0f)    // Deep Third Man
                    };

                case FieldingPreset.Attacking:
                    // Close catching cordon + aggressive ring
                    return new Vector3[]
                    {
                        new Vector3(1.8f, 0f, -2.5f),     // 1st Slip
                        new Vector3(3.0f, 0f, -3.1f),     // 2nd Slip
                        new Vector3(14.5f, 0f, 6.5f),     // Point/Gully
                        new Vector3(13.5f, 0f, 15.0f),    // Short Cover
                        new Vector3(7.0f, 0f, 19.5f),     // Mid-Off
                        new Vector3(-7.0f, 0f, 19.5f),    // Mid-On
                        new Vector3(-13.5f, 0f, 12.0f),   // Short Mid-Wicket
                        new Vector3(-15.0f, 0f, 2.0f),    // Square Leg
                        new Vector3(24.0f, 0f, -18.0f)    // Third Man
                    };

                default: // Balanced
                    return new Vector3[]
                    {
                        new Vector3(2.2f, 0f, -2.8f),     // Slip
                        new Vector3(24.0f, 0f, 3.0f),     // Point
                        new Vector3(38.0f, 0f, 24.0f),    // Deep Cover
                        new Vector3(11.0f, 0f, 28.0f),    // Mid-Off
                        new Vector3(-12.0f, 0f, 44.0f),   // Long-On
                        new Vector3(-38.0f, 0f, 22.0f),   // Deep Mid-Wicket
                        new Vector3(-22.0f, 0f, 2.0f),    // Square Leg
                        new Vector3(-36.0f, 0f, -26.0f),  // Fine Leg
                        new Vector3(36.0f, 0f, -24.0f)    // Third Man
                    };
            }
        }
    }
}
