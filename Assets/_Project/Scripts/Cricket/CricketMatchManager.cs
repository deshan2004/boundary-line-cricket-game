using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MobileRacing.Core;

namespace MobileRacing.Cricket
{
    public enum MatchState
    {
        PreMatch,
        BowlerRunUp,
        BallInPlay,
        OverTransition,
        MatchFinished
    }

    /// <summary>
    /// Scene coordinator bridging CricketMatch.unity with ScoreboardManager & MatchManager:
    /// - Auto-bootstraps Stadium, Lighting/PostFX, TeamManager, ScoreboardManager, MatchManager, HUD
    /// - Coordinates delivery loop, Caught/Bowled/RunOut/Wide/No-Ball events, and 1st->2nd Innings transitions
    /// </summary>
    public class CricketMatchManager : MonoBehaviour
    {
        public static CricketMatchManager Instance { get; private set; }

        [Header("Match Setup")]
        [SerializeField] private int totalOvers = 2;
        [SerializeField] private int targetRuns = 24;
        [SerializeField] private string battingTeam = "SRI LANKA";
        [SerializeField] private string bowlingTeam = "AUSTRALIA";

        public MatchState State { get; private set; } = MatchState.PreMatch;

        // Delegated live properties from ScoreboardManager
        private ScoreboardManager sb => ScoreboardManager.Instance;
        public int TotalRuns => sb != null ? sb.TotalRuns : 0;
        public int Wickets => sb != null ? sb.Wickets : 0;
        public int BallsBowled => sb != null ? sb.LegalBallsBowled : 0;
        public int BatsmanScore => sb != null ? sb.StrikerRuns : 0;
        public int BatsmanBalls => sb != null ? sb.StrikerBalls : 0;
        public int NonStrikerScore => sb != null ? sb.NonStrikerRuns : 0;
        public int NonStrikerBalls => sb != null ? sb.NonStrikerBalls : 0;
        public int BowlerRunsConceded => sb != null ? sb.BowlerRunsConceded : 0;
        public int BowlerWickets => sb != null ? sb.BowlerWickets : 0;

        public int Target => sb != null ? sb.TargetScore : targetRuns;
        public int TotalOvers => sb != null ? sb.TotalOvers : totalOvers;
        public int MaxBalls => TotalOvers * 6;
        public int BallsRemaining => sb != null ? sb.BallsRemaining : MaxBalls;
        public int RunsNeeded => sb != null ? sb.RunsNeeded : 0;
        public float RequiredRunRate => sb != null ? sb.RequiredRunRate : 0f;
        public string BattingTeam => sb != null ? sb.BattingTeam : battingTeam;
        public string BowlingTeam => sb != null ? sb.BowlingTeam : bowlingTeam;
        public int BatsmanRuns => BatsmanScore;
        public bool IsRunningBetweenWickets { get; private set; }

        public string CurrentCommentary { get; private set; } = "1st Innings underway!";
        public List<string> RecentBallsHistory => sb != null ? sb.CurrentOverBalls : new List<string>();

        public event Action OnScoreUpdated;
        public event Action<bool, int> OnMatchCompleted;

        private CricketBowlingController bowler;
        private CricketBattingController batsman;
        private CricketBallPhysics ball;
        private MatchManager rulesManager;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoEnsureCricketMatch()
        {
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "CricketMatch") return;

            var master = GameObject.Find("CricketMatchMaster");
            if (master == null)
            {
                master = new GameObject("CricketMatchMaster");
                master.AddComponent<CricketStadiumBuilder>();
                master.AddComponent<CricketBowlingController>();
                master.AddComponent<CricketMatchHUD>();
                master.AddComponent<CricketMatchManager>();
            }

            if (master.GetComponent<CricketLightingAndPostFX>() == null)
                master.AddComponent<CricketLightingAndPostFX>();
            if (master.GetComponent<CricketTeamManager>() == null)
                master.AddComponent<CricketTeamManager>();
            if (master.GetComponent<ScoreboardManager>() == null)
                master.AddComponent<ScoreboardManager>();
            if (master.GetComponent<MatchManager>() == null)
                master.AddComponent<MatchManager>();
            if (master.GetComponent<AudioManager>() == null)
                master.AddComponent<AudioManager>();
            if (master.GetComponent<CricketVFXManager>() == null)
                master.AddComponent<CricketVFXManager>();
            if (master.GetComponent<ReplayManager>() == null)
                master.AddComponent<ReplayManager>();
            if (master.GetComponent<CricketAnalytics>() == null)
                master.AddComponent<CricketAnalytics>();
            if (master.GetComponent<DRSReviewManager>() == null)
                master.AddComponent<DRSReviewManager>();
        }

        private void Awake()
        {
            Instance = this;

            var scoreboard = GetComponent<ScoreboardManager>() ?? gameObject.AddComponent<ScoreboardManager>();
            rulesManager = GetComponent<MatchManager>() ?? gameObject.AddComponent<MatchManager>();

            var cfg = MatchConfig.Instance;
            if (cfg != null)
            {
                totalOvers = cfg.SelectedOvers;
                battingTeam = cfg.BattingTeam.teamName;
                bowlingTeam = cfg.BowlingTeam.teamName;
            }

            scoreboard.InitializeMatch(totalOvers, battingTeam, bowlingTeam);
            CurrentCommentary = $"1st Innings: {battingTeam} vs {bowlingTeam} ({totalOvers} Overs)!";
        }

        private void Start()
        {
            if (GetComponent<CricketLightingAndPostFX>() == null)
                gameObject.AddComponent<CricketLightingAndPostFX>();
            if (GetComponent<CricketTeamManager>() == null)
                gameObject.AddComponent<CricketTeamManager>();
            if (GetComponent<AudioManager>() == null)
                gameObject.AddComponent<AudioManager>();
            if (GetComponent<CricketVFXManager>() == null)
                gameObject.AddComponent<CricketVFXManager>();
            if (GetComponent<ReplayManager>() == null)
                gameObject.AddComponent<ReplayManager>();
            if (GetComponent<CricketAnalytics>() == null)
                gameObject.AddComponent<CricketAnalytics>();
            if (GetComponent<DRSReviewManager>() == null)
                gameObject.AddComponent<DRSReviewManager>();

            bowler = CricketBowlingController.Instance ?? FindAnyObjectByType<CricketBowlingController>();
            batsman = CricketBattingController.Instance ?? FindAnyObjectByType<CricketBattingController>();
            HookBallEvents(CricketBallPhysics.Instance ?? FindAnyObjectByType<CricketBallPhysics>());

            StartCoroutine(StartMatchLoop());
        }

        private void HookBallEvents(CricketBallPhysics targetBall)
        {
            if (targetBall == null) return;
            if (ball != null)
            {
                ball.OnBallOutcome -= HandleBallOutcome;
                ball.OnWicketBowled -= HandleWicketBowled;
                ball.OnWideBall -= HandleWideBall;
                ball.OnCaughtOut -= HandleCaughtOut;
                ball.OnRunOutAttempt -= HandleRunOutAttempt;
                ball.OnLBWAppeal -= HandleLBWAppeal;
            }
            ball = targetBall;
            ball.OnBallOutcome += HandleBallOutcome;
            ball.OnWicketBowled += HandleWicketBowled;
            ball.OnWideBall += HandleWideBall;
            ball.OnCaughtOut += HandleCaughtOut;
            ball.OnRunOutAttempt += HandleRunOutAttempt;
            ball.OnLBWAppeal += HandleLBWAppeal;
        }

        private IEnumerator StartMatchLoop()
        {
            yield return new WaitForSeconds(1.2f);

            while (State != MatchState.MatchFinished)
            {
                if (bowler == null) bowler = CricketBowlingController.Instance ?? FindAnyObjectByType<CricketBowlingController>();
                if (batsman == null) batsman = CricketBattingController.Instance ?? FindAnyObjectByType<CricketBattingController>();
                if (ball == null) HookBallEvents(CricketBallPhysics.Instance ?? FindAnyObjectByType<CricketBallPhysics>());

                State = MatchState.BowlerRunUp;
                runsByRunningThisBall = 0;
                batsman?.ResetBattingState();
                ball?.ResetBall(new Vector3(0.32f, 2.25f, 18.9f));

                yield return new WaitForSeconds(1.1f);

                State = MatchState.BallInPlay;
                bowler?.StartDeliverySequence();

                // Wait smoothly for delivery, fielding/running, replay, or 3rd Umpire DRS Review
                yield return new WaitForSeconds(4.2f);
                float extraWait = 0f;
                while (extraWait < 5.0f && (IsRunningBetweenWickets
                    || (ball != null && (ball.CurrentState == BallState.HitByBat || ball.CurrentState == BallState.ThrownByFielder))
                    || (ReplayManager.Instance != null && ReplayManager.Instance.IsReplaying)
                    || (DRSReviewManager.Instance != null && DRSReviewManager.Instance.State != DRSState.None)))
                {
                    extraWait += Time.deltaTime;
                    yield return null;
                }
                CricketAnalytics.Instance?.ShowHawkEyeTrajectory(false);

                // Check Over completion (6 legal deliveries -> swap strike & rotate bowler)
                if (rulesManager != null && rulesManager.CheckOverCompleted())
                {
                    CurrentCommentary = $"End of Over! {sb?.CurrentBowlerName} into the attack.";
                    OnScoreUpdated?.Invoke();
                }

                // Check Innings or Match End
                if (rulesManager != null && rulesManager.CheckInningsOrMatchEnd(out bool matchEnded, out bool battingTeamWon))
                {
                    if (matchEnded)
                    {
                        EndMatch(battingTeamWon);
                        yield break;
                    }
                    else
                    {
                        CurrentCommentary = $"INNINGS BREAK! {sb?.BattingTeam} scored {sb?.TotalRuns}/{sb?.Wickets}. Target: {(sb != null ? sb.TotalRuns + 1 : 0)}!";
                        OnScoreUpdated?.Invoke();
                        yield return StartCoroutine(rulesManager.TransitionToSecondInningsRoutine());
                        CurrentCommentary = $"2nd Innings: {sb?.BattingTeam} need {sb?.TargetScore} runs in {sb?.TotalOvers} overs!";
                        OnScoreUpdated?.Invoke();
                    }
                }

                yield return new WaitForSeconds(1.2f);
            }
        }

        public void RegisterNoBall()
        {
            if (State == MatchState.MatchFinished) return;
            sb?.RecordNoBall();
            AudioManager.Instance?.PlayUmpireCall("NOBALL");
            CricketUmpireController.BowlerEndUmpire?.PlaySignal(UmpireSignalType.NoBall);
            CurrentCommentary = "⚠️ NO-BALL! Overstepped the crease! +1 Run & Free Hit!";
            OnScoreUpdated?.Invoke();
        }

        private bool batsmenSwappedEnds;
        private int runsByRunningThisBall;

        public void CallRunBetweenWickets()
        {
            if (IsRunningBetweenWickets || State == MatchState.MatchFinished) return;
            if (ball == null || ball.CurrentState == BallState.Idle || ball.CurrentState == BallState.InDelivery) return;
            StartCoroutine(RunBetweenWicketsRoutine());
        }

        private IEnumerator RunBetweenWicketsRoutine()
        {
            IsRunningBetweenWickets = true;
            var teamMgr = CricketTeamManager.Instance;
            Transform striker = teamMgr != null ? teamMgr.StrikerTransform : null;
            Transform nonStriker = teamMgr != null ? teamMgr.NonStrikerTransform : null;

            if (striker == null || nonStriker == null)
            {
                IsRunningBetweenWickets = false;
                yield break;
            }

            Vector3 sStart = striker.position;
            Vector3 nsStart = nonStriker.position;
            Vector3 sTarget = batsmenSwappedEnds ? new Vector3(0f, 0f, 1.22f) : new Vector3(-0.95f, 0f, 18.9f);
            Vector3 nsTarget = batsmenSwappedEnds ? new Vector3(-0.95f, 0f, 18.9f) : new Vector3(0f, 0f, 1.22f);

            var sModel = striker.GetComponent<CricketPlayerModel>();
            var nsModel = nonStriker.GetComponent<CricketPlayerModel>();

            float runDuration = 1.55f;
            float elapsed = 0f;
            while (elapsed < runDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / runDuration;
                striker.position = Vector3.Lerp(sStart, sTarget, t);
                nonStriker.position = Vector3.Lerp(nsStart, nsTarget, t);
                sModel?.UpdateRunningAnimation(t * Mathf.PI * 8f);
                nsModel?.UpdateRunningAnimation(t * Mathf.PI * 8f);
                yield return null;
            }

            batsmenSwappedEnds = !batsmenSwappedEnds;
            runsByRunningThisBall++;
            sb?.RecordRunningRuns(1);
            CurrentCommentary = $"Quick run! Good calling between the wickets! (+{runsByRunningThisBall})";
            OnScoreUpdated?.Invoke();

            sModel?.SetBattingStancePose();
            nsModel?.SetBattingStancePose();
            IsRunningBetweenWickets = false;
        }

        private void HandleBallOutcome(int runs, string commentary)
        {
            if (State == MatchState.MatchFinished) return;
            sb?.RecordLegalDelivery(runs);
            if (runs == 0 && runsByRunningThisBall > 0 && sb != null && sb.CurrentOverBalls.Count > 0)
            {
                sb.CurrentOverBalls[sb.CurrentOverBalls.Count - 1] = runsByRunningThisBall.ToString();
            }
            CurrentCommentary = runsByRunningThisBall > 0 && runs == 0
                ? $"Completed {runsByRunningThisBall} run(s) between the wickets!"
                : commentary;
            OnScoreUpdated?.Invoke();

            if (runs == 6)
            {
                CricketUmpireController.BowlerEndUmpire?.PlaySignal(UmpireSignalType.Six);
                ReplayManager.Instance?.TriggerReplay("MAXIMUM SIX!");
            }
            else if (runs == 4)
            {
                CricketUmpireController.BowlerEndUmpire?.PlaySignal(UmpireSignalType.Four);
            }

            if (rulesManager != null && rulesManager.CheckInningsOrMatchEnd(out bool matchEnded, out bool won) && matchEnded)
            {
                EndMatch(won);
            }
        }

        private void HandleWideBall()
        {
            if (State == MatchState.MatchFinished) return;
            sb?.RecordWide();
            AudioManager.Instance?.PlayUmpireCall("WIDE");
            CricketUmpireController.BowlerEndUmpire?.PlaySignal(UmpireSignalType.Wide);
            CurrentCommentary = "WIDE BALL! Stray down the leg/off side! +1 Extra run.";
            OnScoreUpdated?.Invoke();
        }

        private void HandleWicketBowled()
        {
            if (State == MatchState.MatchFinished) return;
            if (sb != null && sb.IsFreeHit)
            {
                CurrentCommentary = "Saved by the FREE HIT! Clean bowled doesn't count!";
                sb.RecordLegalDelivery(0);
                OnScoreUpdated?.Invoke();
                return;
            }
            sb?.RecordWicket(countsAsLegalBall: true);
            AudioManager.Instance?.PlayUmpireCall("OUT");
            AudioManager.Instance?.TriggerCrowdSwell(0.85f, 2.6f);
            CricketVFXManager.Instance?.TriggerCelebration("WICKET");
            CricketTeamManager.Instance?.TriggerTeamWicketCelebration("BOWLED");
            CricketUmpireController.BowlerEndUmpire?.PlaySignal(UmpireSignalType.Out);
            CurrentCommentary = "🔥 CLEAN BOWLED! Timber disturbed!";
            ReplayManager.Instance?.TriggerReplay("CLEAN BOWLED!");
            OnScoreUpdated?.Invoke();
        }

        private void HandleCaughtOut(string fielderName)
        {
            if (State == MatchState.MatchFinished) return;
            if (sb != null && sb.IsFreeHit)
            {
                CurrentCommentary = $"Caught by {fielderName}, but it's a FREE HIT! Not out!";
                sb.RecordLegalDelivery(0);
                OnScoreUpdated?.Invoke();
                return;
            }
            sb?.RecordWicket(countsAsLegalBall: true);
            AudioManager.Instance?.PlayUmpireCall("OUT");
            AudioManager.Instance?.TriggerCrowdSwell(0.80f, 2.4f);
            CricketVFXManager.Instance?.TriggerCelebration("WICKET");
            CricketTeamManager.Instance?.TriggerTeamWicketCelebration("CAUGHT");
            CricketUmpireController.BowlerEndUmpire?.PlaySignal(UmpireSignalType.Out);
            CurrentCommentary = $"🧤 CAUGHT OUT! Sharp catch by {fielderName}!";
            ReplayManager.Instance?.TriggerReplay("CAUGHT OUT!");
            OnScoreUpdated?.Invoke();
        }

        private void HandleRunOutAttempt()
        {
            if (State == MatchState.MatchFinished || !IsRunningBetweenWickets) return;
            sb?.RecordWicket(countsAsLegalBall: false);
            AudioManager.Instance?.PlayStumpShatter();
            AudioManager.Instance?.PlayUmpireCall("OUT");
            AudioManager.Instance?.TriggerCrowdSwell(0.80f, 2.4f);
            CricketVFXManager.Instance?.TriggerCelebration("WICKET");
            CricketTeamManager.Instance?.TriggerTeamWicketCelebration("RUN OUT");
            CricketUmpireController.BowlerEndUmpire?.PlaySignal(UmpireSignalType.Out);
            CurrentCommentary = "🎯 DIRECT HIT! RUN OUT! Batsman short of the popping crease!";
            ReplayManager.Instance?.TriggerReplay("RUN OUT!");
            OnScoreUpdated?.Invoke();
        }

        private void HandleLBWAppeal()
        {
            if (State == MatchState.MatchFinished) return;
            if (sb != null && sb.IsFreeHit)
            {
                CurrentCommentary = "LBW appeal, but it's a FREE HIT! Not out!";
                sb.RecordLegalDelivery(0);
                OnScoreUpdated?.Invoke();
                return;
            }

            bool onFieldOut = UnityEngine.Random.value < 0.60f;
            if (DRSReviewManager.Instance != null)
            {
                StartCoroutine(DRSReviewManager.Instance.HandleLBWAppealRoutine(onFieldOut, (isOut, verdictMsg) =>
                {
                    if (isOut)
                    {
                        sb?.RecordWicket(countsAsLegalBall: true);
                        AudioManager.Instance?.TriggerCrowdSwell(0.82f, 2.5f);
                        CricketVFXManager.Instance?.TriggerCelebration("WICKET");
                        CricketTeamManager.Instance?.TriggerTeamWicketCelebration("LBW");
                    }
                    else
                    {
                        sb?.RecordLegalDelivery(0);
                    }
                    CurrentCommentary = verdictMsg;
                    OnScoreUpdated?.Invoke();
                }));
            }
        }

        private void EndMatch(bool battingTeamWon)
        {
            State = MatchState.MatchFinished;
            sb?.FinalizeMatchSummaries();
            int reward = battingTeamWon ? 2500 : 800;

            var cfg = MatchConfig.Instance;
            if (cfg != null && cfg.IsWorldCupMode && battingTeamWon)
            {
                if (cfg.WorldCupRound >= 3) reward += 5000;
                cfg.AdvanceWorldCupOnWin();
            }

            var econ = EconomyManager.Instance ?? FindAnyObjectByType<EconomyManager>();
            econ?.AddCoins(reward);

            string winnerName = battingTeamWon ? BattingTeam : BowlingTeam;
            CurrentCommentary = $"🏆 MATCH OVER! {winnerName} WIN THE MATCH!";
            OnMatchCompleted?.Invoke(battingTeamWon, reward);
        }

        public string GetOversString() => sb != null ? sb.GetOversString() : "0.0";
    }
}
