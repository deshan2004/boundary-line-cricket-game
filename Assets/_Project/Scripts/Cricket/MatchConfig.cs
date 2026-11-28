using UnityEngine;

namespace MobileRacing.Cricket
{
    public enum CricketTeamId
    {
        SriLanka,
        India,
        Australia,
        England
    }

    [System.Serializable]
    public struct TeamKitPreset
    {
        public CricketTeamId id;
        public string teamName;
        public string shortCode;
        public Color jerseyColor;
        public Color trimColor;
        public Color helmetColor;
    }

    /// <summary>
    /// Persistent DontDestroyOnLoad match configuration carrying selected teams,
    /// jersey color presets, overs count, and coin toss decision into CricketMatch.
    /// </summary>
    public class MatchConfig : MonoBehaviour
    {
        private static MatchConfig instance;
        public static MatchConfig Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindAnyObjectByType<MatchConfig>();
                    if (instance == null)
                    {
                        var go = new GameObject("MatchConfig_Persistent");
                        instance = go.AddComponent<MatchConfig>();
                    }
                }
                return instance;
            }
        }

        public static readonly TeamKitPreset[] AllTeams = new TeamKitPreset[]
        {
            new TeamKitPreset
            {
                id = CricketTeamId.SriLanka,
                teamName = "SRI LANKA",
                shortCode = "SL",
                jerseyColor = new Color(0.06f, 0.28f, 0.78f), // Lion Navy Blue
                trimColor = new Color(1.0f, 0.82f, 0.12f),    // Gold
                helmetColor = new Color(0.04f, 0.16f, 0.48f)
            },
            new TeamKitPreset
            {
                id = CricketTeamId.India,
                teamName = "INDIA",
                shortCode = "IND",
                jerseyColor = new Color(0.08f, 0.46f, 0.92f), // Sky/Royal Blue
                trimColor = new Color(1.0f, 0.48f, 0.08f),    // Saffron Orange
                helmetColor = new Color(0.05f, 0.28f, 0.65f)
            },
            new TeamKitPreset
            {
                id = CricketTeamId.Australia,
                teamName = "AUSTRALIA",
                shortCode = "AUS",
                jerseyColor = new Color(0.92f, 0.74f, 0.10f), // Canary Yellow
                trimColor = new Color(0.04f, 0.36f, 0.16f),   // Bottle Green
                helmetColor = new Color(0.04f, 0.30f, 0.14f)
            },
            new TeamKitPreset
            {
                id = CricketTeamId.England,
                teamName = "ENGLAND",
                shortCode = "ENG",
                jerseyColor = new Color(0.84f, 0.12f, 0.18f), // Crimson Red
                trimColor = new Color(0.08f, 0.16f, 0.38f),   // Royal Navy
                helmetColor = new Color(0.08f, 0.14f, 0.34f)
            }
        };

        public CricketTeamId PlayerTeamId { get; set; } = CricketTeamId.SriLanka;
        public CricketTeamId OpponentTeamId { get; set; } = CricketTeamId.Australia;
        public int SelectedOvers { get; set; } = 2;
        public bool PlayerBatsFirst { get; set; } = true;
        public bool HasCompletedToss { get; set; } = false;
        public bool IsNightMatch { get; set; } = false;
        public bool IsWorldCupMode { get; set; } = false;
        public int WorldCupRound { get; set; } = 1; // 1=QF, 2=SF, 3=FINAL
        public int DifficultyLevel { get; set; } = 1; // 0=Rookie, 1=Pro, 2=Legend
        public bool TimingAssist { get; set; } = true;
        public bool ShowBallTrail { get; set; } = true;
        public CricketerProfile[] CustomPlayerXI { get; set; }

        public CricketerProfile[] GetActivePlayerXI()
        {
            if (CustomPlayerXI == null || CustomPlayerXI.Length != 11)
            {
                CustomPlayerXI = CricketSquadDatabase.GetSquad(PlayerTeamId);
            }
            return CustomPlayerXI;
        }

        public void ResetPlayerXI()
        {
            CustomPlayerXI = CricketSquadDatabase.GetSquad(PlayerTeamId);
        }

        public string WorldCupRoundLabel => WorldCupRound == 1 ? "QUARTER-FINAL" : (WorldCupRound == 2 ? "SEMI-FINAL" : "WORLD CUP FINAL");

        public void AdvanceWorldCupOnWin()
        {
            if (!IsWorldCupMode) return;
            WorldCupRound++;
            if (WorldCupRound > 3)
            {
                IsWorldCupMode = false;
                WorldCupRound = 1;
            }
        }

        public TeamKitPreset PlayerTeam => GetPreset(PlayerTeamId);
        public TeamKitPreset OpponentTeam => GetPreset(OpponentTeamId);

        public TeamKitPreset BattingTeam => PlayerBatsFirst ? PlayerTeam : OpponentTeam;
        public TeamKitPreset BowlingTeam => PlayerBatsFirst ? OpponentTeam : PlayerTeam;

        public int TargetRuns
        {
            get
            {
                if (SelectedOvers <= 2) return 24;
                if (SelectedOvers <= 5) return 54;
                return 178; // 20 Overs
            }
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public static TeamKitPreset GetPreset(CricketTeamId id)
        {
            for (int i = 0; i < AllTeams.Length; i++)
            {
                if (AllTeams[i].id == id) return AllTeams[i];
            }
            return AllTeams[0];
        }
    }
}
