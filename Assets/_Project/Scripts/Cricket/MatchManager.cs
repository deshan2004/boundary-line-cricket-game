using System.Collections;
using UnityEngine;

namespace MobileRacing.Cricket
{
    /// <summary>
    /// Handles full Cricket rules & 2-innings progression:
    /// - Tracks 6 legal deliveries per over, swaps strike & rotates bowlers at end of over
    /// - Handles Extras (Wides, No-Balls) without incrementing legal ball count
    /// - Handles Bowled, Caught, and Run Out dismissals
    /// - Transitions cleanly from 1st Innings to 2nd Innings with Target Score & side swap
    /// </summary>
    public class MatchManager : MonoBehaviour
    {
        public static MatchManager Instance { get; private set; }

        public bool IsInningsBreak { get; private set; }

        private ScoreboardManager scoreboard;
        private CricketMatchManager matchCoordinator;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            scoreboard = ScoreboardManager.Instance ?? gameObject.AddComponent<ScoreboardManager>();
            matchCoordinator = CricketMatchManager.Instance;
        }

        public bool CheckOverCompleted()
        {
            if (scoreboard == null) return false;
            if (scoreboard.LegalBallsBowled > 0 && scoreboard.LegalBallsBowled % 6 == 0)
            {
                scoreboard.CompleteOver();
                return true;
            }
            return false;
        }

        public bool CheckInningsOrMatchEnd(out bool matchEnded, out bool battingTeamWon)
        {
            matchEnded = false;
            battingTeamWon = false;
            if (scoreboard == null) return false;

            // 2nd innings chase achieved!
            if (scoreboard.CurrentInnings == 2 && scoreboard.TotalRuns >= scoreboard.TargetScore)
            {
                matchEnded = true;
                battingTeamWon = true;
                return true;
            }

            bool oversFinished = scoreboard.LegalBallsBowled >= scoreboard.MaxLegalBalls;
            bool allOut = scoreboard.Wickets >= scoreboard.MaxWickets;

            if (oversFinished || allOut)
            {
                if (scoreboard.CurrentInnings == 1)
                {
                    return true; // End of 1st innings -> transition to 2nd innings
                }
                else
                {
                    matchEnded = true;
                    battingTeamWon = false; // Defending team won!
                    return true;
                }
            }

            return false;
        }

        public IEnumerator TransitionToSecondInningsRoutine()
        {
            if (scoreboard == null) yield break;
            IsInningsBreak = true;

            string prevBat = scoreboard.BattingTeam;
            string prevBowl = scoreboard.BowlingTeam;

            yield return new WaitForSeconds(3.0f);

            // Swap batting/bowling roles in MatchConfig and refresh team kits
            if (MatchConfig.Instance != null)
            {
                MatchConfig.Instance.PlayerBatsFirst = !MatchConfig.Instance.PlayerBatsFirst;
            }

            scoreboard.StartSecondInnings(prevBowl, prevBat);

            if (CricketTeamManager.Instance != null)
            {
                CricketTeamManager.Instance.RefreshAllTeamKits();
            }

            IsInningsBreak = false;
        }
    }
}
