using System;
using System.Collections.Generic;
using UnityEngine;

namespace MobileRacing.Cricket
{
    public struct InningsSummary
    {
        public string teamName;
        public string bowlingTeam;
        public int runs;
        public int wickets;
        public string overs;
        public string topBatter;
        public int topBatterRuns;
        public int topBatterBalls;
        public string topBowler;
        public int topBowlerWickets;
        public int topBowlerRuns;
    }

    /// <summary>
    /// Tracks all live cricket match statistics across 1st and 2nd innings:
    /// - Runs, Wickets, Legal Balls, Overs, CRR, RRR, Target
    /// - Striker & Non-Striker individual scores, balls faced, and strike swapping
    /// - Bowler rotation and figures (Overs-Maidens-Runs-Wickets)
    /// - Extras (Wides, No-Balls)
    /// </summary>
    public class ScoreboardManager : MonoBehaviour
    {
        public static ScoreboardManager Instance { get; private set; }

        public int CurrentInnings { get; private set; } = 1;
        public int TotalOvers { get; private set; } = 2;
        public int MaxWickets { get; private set; } = 10;

        public string BattingTeam { get; private set; } = "SRI LANKA";
        public string BowlingTeam { get; private set; } = "AUSTRALIA";

        public int TotalRuns { get; private set; }
        public int Wickets { get; private set; }
        public int LegalBallsBowled { get; private set; }
        public int TargetScore { get; private set; } // 0 during 1st innings
        public int FirstInningsScore { get; private set; }

        public int Wides { get; private set; }
        public int NoBalls { get; private set; }

        // Batsmen
        public string StrikerName { get; private set; } = "K. Mendis";
        public int StrikerRuns { get; private set; }
        public int StrikerBalls { get; private set; }

        public string NonStrikerName { get; private set; } = "P. Nissanka";
        public int NonStrikerRuns { get; private set; }
        public int NonStrikerBalls { get; private set; }

        // 11-Player Squads & Bowler Rotation
        private CricketerProfile[] battingSquad;
        private CricketerProfile[] bowlingSquad;
        private int nextBatterIndex = 2;
        private int bowlerSlotIndex = 0; // Rotates through bowlers (slots 7..10)
        private readonly int[] bowlerSlots = { 8, 7, 9, 10, 6 };

        public CricketerProfile CurrentBowlerProfile =>
            bowlingSquad != null && bowlingSquad.Length > 0
                ? bowlingSquad[bowlerSlots[bowlerSlotIndex % bowlerSlots.Length] % bowlingSquad.Length]
                : new CricketerProfile { name = "M. Starc", bowlingStyle = BowlingStyle.Fast };

        public string CurrentBowlerName => CurrentBowlerProfile.name;
        public BowlingStyle CurrentBowlerStyle => CurrentBowlerProfile.bowlingStyle;
        public bool StrikerIsLeftHanded { get; private set; }
        public int BowlerBallsThisSpell { get; private set; }
        public int BowlerRunsConceded { get; private set; }
        public int BowlerWickets { get; private set; }

        public List<string> CurrentOverBalls { get; private set; } = new List<string>();
        public bool IsFreeHit { get; set; }

        public InningsSummary FirstInningsSummary { get; private set; }
        public InningsSummary SecondInningsSummary { get; private set; }
        public string ManOfTheMatch { get; private set; } = "K. Mendis";

        public int MaxLegalBalls => TotalOvers * 6;
        public int BallsRemaining => Mathf.Max(0, MaxLegalBalls - LegalBallsBowled);
        public int RunsNeeded => CurrentInnings == 2 ? Mathf.Max(0, TargetScore - TotalRuns) : 0;

        public float CurrentRunRate => LegalBallsBowled > 0 ? (TotalRuns * 6.0f / LegalBallsBowled) : 0f;
        public float RequiredRunRate => (CurrentInnings == 2 && BallsRemaining > 0) ? (RunsNeeded * 6.0f / BallsRemaining) : 0f;

        public event Action OnScoreboardChanged;

        private void Awake()
        {
            Instance = this;
        }

        public void InitializeMatch(int overs, string batTeam, string bowlTeam)
        {
            CurrentInnings = 1;
            TotalOvers = Mathf.Max(1, overs);
            MaxWickets = 10;
            BattingTeam = batTeam;
            BowlingTeam = bowlTeam;
            TargetScore = 0;
            FirstInningsScore = 0;
            ResetInningsCounters();
            OnScoreboardChanged?.Invoke();
        }

        public void StartSecondInnings(string newBatTeam, string newBowlTeam)
        {
            FirstInningsSummary = BuildCurrentInningsSummary();
            FirstInningsScore = TotalRuns;
            TargetScore = FirstInningsScore + 1;
            CurrentInnings = 2;
            BattingTeam = newBatTeam;
            BowlingTeam = newBowlTeam;
            ResetInningsCounters();
            OnScoreboardChanged?.Invoke();
        }

        public void FinalizeMatchSummaries()
        {
            if (CurrentInnings == 1)
                FirstInningsSummary = BuildCurrentInningsSummary();
            else
                SecondInningsSummary = BuildCurrentInningsSummary();

            // Pick Man of the Match based on highest runs or wickets
            var top1 = FirstInningsSummary;
            var top2 = SecondInningsSummary;
            if (top2.topBatterRuns >= top1.topBatterRuns && top2.topBatterRuns >= 15)
                ManOfTheMatch = $"{top2.topBatter} ({top2.topBatterRuns} runs)";
            else if (top1.topBatterRuns >= 15)
                ManOfTheMatch = $"{top1.topBatter} ({top1.topBatterRuns} runs)";
            else
                ManOfTheMatch = $"{CurrentBowlerName} ({BowlerWickets}/{BowlerRunsConceded})";
        }

        private InningsSummary BuildCurrentInningsSummary()
        {
            bool strikerBest = StrikerRuns >= NonStrikerRuns;
            return new InningsSummary
            {
                teamName = BattingTeam,
                bowlingTeam = BowlingTeam,
                runs = TotalRuns,
                wickets = Wickets,
                overs = GetOversString(),
                topBatter = strikerBest ? StrikerName : NonStrikerName,
                topBatterRuns = strikerBest ? StrikerRuns : NonStrikerRuns,
                topBatterBalls = strikerBest ? StrikerBalls : NonStrikerBalls,
                topBowler = CurrentBowlerName,
                topBowlerWickets = BowlerWickets,
                topBowlerRuns = BowlerRunsConceded
            };
        }

        private void ResetInningsCounters()
        {
            var cfg = MatchConfig.Instance;
            CricketTeamId batId = cfg != null ? cfg.BattingTeam.id : CricketTeamId.SriLanka;
            CricketTeamId bowlId = cfg != null ? cfg.BowlingTeam.id : CricketTeamId.Australia;
            bool playerIsBatting = cfg != null && cfg.PlayerBatsFirst;
            battingSquad = playerIsBatting ? cfg.GetActivePlayerXI() : CricketSquadDatabase.GetSquad(batId);
            bowlingSquad = (!playerIsBatting && cfg != null) ? cfg.GetActivePlayerXI() : CricketSquadDatabase.GetSquad(bowlId);

            TotalRuns = 0;
            Wickets = 0;
            LegalBallsBowled = 0;
            Wides = 0;
            NoBalls = 0;
            StrikerName = battingSquad[0].name;
            StrikerIsLeftHanded = battingSquad[0].isLeftHanded;
            StrikerRuns = 0;
            StrikerBalls = 0;
            NonStrikerName = battingSquad[1].name;
            NonStrikerRuns = 0;
            NonStrikerBalls = 0;
            nextBatterIndex = 2;
            bowlerSlotIndex = 0;
            BowlerBallsThisSpell = 0;
            BowlerRunsConceded = 0;
            BowlerWickets = 0;
            IsFreeHit = false;
            CurrentOverBalls.Clear();
        }

        public void RecordLegalDelivery(int runs)
        {
            TotalRuns += runs;
            StrikerRuns += runs;
            StrikerBalls++;
            LegalBallsBowled++;
            BowlerBallsThisSpell++;
            BowlerRunsConceded += runs;
            IsFreeHit = false;

            string badge = runs == 6 ? "6" : (runs == 4 ? "4" : (runs == 0 ? "•" : runs.ToString()));
            CurrentOverBalls.Add(badge);

            if (runs % 2 == 1) SwapStrike();
            OnScoreboardChanged?.Invoke();
        }

        public void RecordRunningRuns(int runs)
        {
            if (runs <= 0) return;
            TotalRuns += runs;
            StrikerRuns += runs;
            BowlerRunsConceded += runs;
            if (runs % 2 == 1) SwapStrike();
            OnScoreboardChanged?.Invoke();
        }

        public void RecordWide()
        {
            Wides++;
            TotalRuns += 1;
            BowlerRunsConceded += 1;
            CurrentOverBalls.Add("WD");
            OnScoreboardChanged?.Invoke();
        }

        public void RecordNoBall()
        {
            NoBalls++;
            TotalRuns += 1;
            BowlerRunsConceded += 1;
            IsFreeHit = true;
            CurrentOverBalls.Add("NB");
            OnScoreboardChanged?.Invoke();
        }

        public void RecordWicket(bool countsAsLegalBall)
        {
            Wickets++;
            if (countsAsLegalBall)
            {
                StrikerBalls++;
                LegalBallsBowled++;
                BowlerBallsThisSpell++;
            }
            BowlerWickets++;
            IsFreeHit = false;
            CurrentOverBalls.Add("W");

            // Bring in next batsman from 11-player batting order
            if (battingSquad != null && nextBatterIndex < battingSquad.Length)
            {
                StrikerName = battingSquad[nextBatterIndex].name;
                StrikerIsLeftHanded = battingSquad[nextBatterIndex].isLeftHanded;
                nextBatterIndex++;
            }
            else
            {
                StrikerName = $"Batter #{Wickets + 2}";
            }
            StrikerRuns = 0;
            StrikerBalls = 0;
            OnScoreboardChanged?.Invoke();
        }

        public void SwapStrike()
        {
            (StrikerName, NonStrikerName) = (NonStrikerName, StrikerName);
            (StrikerRuns, NonStrikerRuns) = (NonStrikerRuns, StrikerRuns);
            (StrikerBalls, NonStrikerBalls) = (NonStrikerBalls, StrikerBalls);
        }

        public void CompleteOver()
        {
            SwapStrike();
            bowlerSlotIndex++;
            BowlerBallsThisSpell = 0;
            BowlerRunsConceded = 0;
            BowlerWickets = 0;
            CurrentOverBalls.Clear();
            OnScoreboardChanged?.Invoke();
        }

        public string GetOversString() => $"{LegalBallsBowled / 6}.{LegalBallsBowled % 6}";
        public string GetBowlerOversString() => $"{BowlerBallsThisSpell / 6}.{BowlerBallsThisSpell % 6}";
    }
}
