using UnityEngine;
using MobileRacing.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MobileRacing.Cricket
{
    /// <summary>
    /// Modern "BOUNDARY LIVE" Broadcast TV HUD matching the dark-glass & electric-lime design:
    /// - Top-Left: Team Badge, Score/Wickets, Overs, Run Rate & Target pill
    /// - Top-Right: THIS OVER circular ball badges + Camera/Day-Night/Restart buttons
    /// - Top-Center: Delivery Type badge + large Speed Radar (KM/H)
    /// - Mid-Left: LAST BALL outcome card with commentary
    /// - Mid-Right: Circular FIELD mini-radar with clickable Preset switcher
    /// - Bottom-Left: Striker & Non-Striker card | Bottom-Right: Bowler figures card
    /// - Bottom-Center: Early / PERFECT / Late timing bar + [A] Defend [X] Drive [Y] Pull [B] Loft action pills
    /// </summary>
    public class CricketMatchHUD : MonoBehaviour
    {
        private CricketMatchManager matchManager;
        private CricketBattingController batting;
        private CricketBowlingController bowling;
        private CricketCamera cam;
        private CricketTeamManager teamManager;
        private CricketLightingAndPostFX lightingFX;
        private CricketBallPhysics ball;

        private GUIStyle mutedStyle;
        private GUIStyle bigScoreStyle;
        private GUIStyle whiteBoldStyle;
        private GUIStyle rightBoldStyle;
        private GUIStyle centerBoldStyle;
        private GUIStyle speedNumStyle;
        private GUIStyle outcomeBigStyle;
        private GUIStyle darkPillTextStyle;
        private bool stylesInit;

        // Pause Menu & Celebration Banner state
        private bool isPaused;
        private bool showFullScorecardFromPause;
        private float celebrationTimer;
        private string celebrationTag = "";
        private string celebrationHeadline = "";
        private string celebrationDetail = "";
        private string celebrationStatRight = "";
        private bool celebrationIsWicket;

        private void Start()
        {
            matchManager = CricketMatchManager.Instance ?? FindAnyObjectByType<CricketMatchManager>();
            batting = CricketBattingController.Instance ?? FindAnyObjectByType<CricketBattingController>();
            bowling = CricketBowlingController.Instance ?? FindAnyObjectByType<CricketBowlingController>();
            cam = CricketCamera.Instance ?? FindAnyObjectByType<CricketCamera>();
            teamManager = CricketTeamManager.Instance ?? FindAnyObjectByType<CricketTeamManager>();
            lightingFX = CricketLightingAndPostFX.Instance ?? FindAnyObjectByType<CricketLightingAndPostFX>();
            ball = CricketBallPhysics.Instance ?? FindAnyObjectByType<CricketBallPhysics>();

            if (ball != null)
            {
                ball.OnBallOutcome += HandleCelebrationOutcome;
                ball.OnWicketBowled += () => ShowWicketBanner("BOWLED", "Timber disturbed!");
                ball.OnCaughtOut += (f) => ShowWicketBanner("CAUGHT", $"Caught by {f}");
                ball.OnLBWAppeal += () => ShowWicketBanner("LBW", "DRS: Hitting Stumps!");
            }
        }

        private void Update()
        {
            if (celebrationTimer > 0f) celebrationTimer -= Time.unscaledDeltaTime;
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                TogglePause();
            }
#endif
        }

        public void TogglePause()
        {
            isPaused = !isPaused;
            showFullScorecardFromPause = false;
            Time.timeScale = isPaused ? 0f : 1f;
        }

        private void HandleCelebrationOutcome(int runs, string comm)
        {
            if (runs == 6)
            {
                var sb = ScoreboardManager.Instance;
                celebrationIsWicket = false;
                celebrationTag = "MAXIMUM";
                celebrationHeadline = "SIX!";
                celebrationDetail = sb != null ? $"{sb.StrikerName} • Lofted maximum!" : "Maximum Six!";
                celebrationStatRight = $"{Random.Range(86, 108)} m\nDISTANCE";
                celebrationTimer = 2.6f;
            }
            else if (runs == 4)
            {
                var sb = ScoreboardManager.Instance;
                celebrationIsWicket = false;
                celebrationTag = "BOUNDARY";
                celebrationHeadline = "FOUR!";
                celebrationDetail = sb != null ? $"{sb.StrikerName} • Cracked through the gap!" : "Boundary Four!";
                celebrationStatRight = "4 RUNS";
                celebrationTimer = 2.0f;
            }
        }

        private void ShowWicketBanner(string dismissalType, string detail)
        {
            var sb = ScoreboardManager.Instance;
            celebrationIsWicket = true;
            celebrationTag = dismissalType;
            celebrationHeadline = "WICKET!";
            celebrationDetail = sb != null ? $"{sb.StrikerName} • b {sb.CurrentBowlerName} ({detail})" : detail;
            celebrationStatRight = sb != null ? $"{sb.StrikerRuns} ({sb.StrikerBalls})\nFOW {sb.Wickets}-{sb.TotalRuns}" : "OUT";
            celebrationTimer = 2.8f;
        }

        private void InitStyles()
        {
            if (stylesInit) return;

            mutedStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            mutedStyle.normal.textColor = CricketUITheme.TextMuted;

            bigScoreStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            bigScoreStyle.normal.textColor = Color.white;

            whiteBoldStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            whiteBoldStyle.normal.textColor = Color.white;

            rightBoldStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleRight };
            rightBoldStyle.normal.textColor = Color.white;

            centerBoldStyle = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            centerBoldStyle.normal.textColor = Color.white;

            speedNumStyle = new GUIStyle(GUI.skin.label) { fontSize = 34, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            speedNumStyle.normal.textColor = Color.white;

            outcomeBigStyle = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            outcomeBigStyle.normal.textColor = CricketUITheme.AccentLime;

            darkPillTextStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            darkPillTextStyle.normal.textColor = Color.black;

            stylesInit = true;
        }

        private void OnGUI()
        {
            InitStyles();

            if (matchManager == null) matchManager = CricketMatchManager.Instance;
            if (batting == null) batting = CricketBattingController.Instance;
            if (bowling == null) bowling = CricketBowlingController.Instance;
            if (cam == null) cam = CricketCamera.Instance;
            if (teamManager == null) teamManager = CricketTeamManager.Instance;
            if (lightingFX == null) lightingFX = CricketLightingAndPostFX.Instance;
            if (ball == null) ball = CricketBallPhysics.Instance;

            CricketUITheme.BeginScaledUI(out float w, out float h);
            var sb = ScoreboardManager.Instance;

            // 1. TOP-LEFT SCORE PILL
            if (sb != null)
            {
                Rect scoreCard = new Rect(18f, 16f, 430f, 62f);
                CricketUITheme.DrawCard(scoreCard);

                string shortCode = MatchConfig.Instance != null ? MatchConfig.Instance.BattingTeam.shortCode : "SL";
                Rect codeR = new Rect(scoreCard.x + 12f, scoreCard.y + 13f, 36f, 36f);
                CricketUITheme.DrawCard(codeR, true);
                GUI.Label(codeR, shortCode, centerBoldStyle);

                GUI.Label(new Rect(scoreCard.x + 56f, scoreCard.y + 8f, 110f, 16f), sb.BattingTeam, mutedStyle);
                GUI.Label(new Rect(scoreCard.x + 56f, scoreCard.y + 24f, 110f, 30f), $"{sb.TotalRuns}/{sb.Wickets}", bigScoreStyle);

                GUI.Label(new Rect(scoreCard.x + 150f, scoreCard.y + 10f, 65f, 16f), "OVERS", mutedStyle);
                GUI.Label(new Rect(scoreCard.x + 150f, scoreCard.y + 28f, 65f, 22f), $"{sb.GetOversString()}/{sb.TotalOvers}", whiteBoldStyle);

                GUI.Label(new Rect(scoreCard.x + 220f, scoreCard.y + 10f, 70f, 16f), "RUN RATE", mutedStyle);
                GUI.Label(new Rect(scoreCard.x + 220f, scoreCard.y + 28f, 70f, 22f), $"{sb.CurrentRunRate:F2}", whiteBoldStyle);

                Rect targetPill = new Rect(scoreCard.x + 298f, scoreCard.y + 16f, 120f, 30f);
                GUI.DrawTexture(targetPill, CricketUITheme.PillLimeTex, ScaleMode.StretchToFill);
                string targetTxt = sb.CurrentInnings == 2 ? $"NEED {sb.RunsNeeded} OFF {sb.BallsRemaining}" : $"1ST INN • {sb.BallsRemaining}B";
                GUI.Label(targetPill, targetTxt, darkPillTextStyle);

                // 2. TOP-RIGHT: THIS OVER + CONTROL BUTTONS
                Rect overCard = new Rect(w - 375f, 16f, 265f, 52f);
                CricketUITheme.DrawCard(overCard);
                GUI.Label(new Rect(overCard.x + 12f, overCard.y + 15f, 65f, 22f), "THIS OVER", mutedStyle);

                for (int i = 0; i < 6; i++)
                {
                    Rect bR = new Rect(overCard.x + 80f + i * 29f, overCard.y + 13f, 25f, 25f);
                    if (i < sb.CurrentOverBalls.Count)
                    {
                        string val = sb.CurrentOverBalls[i];
                        GUI.color = val == "4" || val == "6" ? CricketUITheme.AccentLime : (val == "W" ? CricketUITheme.AccentRed : CricketUITheme.BgSubtle);
                        GUI.DrawTexture(bR, CricketUITheme.CircleTex);
                        GUI.color = Color.white;
                        GUI.Label(bR, val, val == "4" || val == "6" ? darkPillTextStyle : centerBoldStyle);
                    }
                    else
                    {
                        GUI.color = new Color(1f, 1f, 1f, 0.14f);
                        GUI.DrawTexture(bR, CricketUITheme.CircleTex);
                        GUI.color = Color.white;
                    }
                }

                // Quick Utility Icons (Camera / Day-Night / Menu)
                Rect camR = new Rect(w - 102f, 16f, 40f, 52f);
                CricketUITheme.DrawCard(camR);
                GUI.Label(camR, "🎥", centerBoldStyle);
                if (GUI.Button(camR, GUIContent.none, GUIStyle.none)) cam?.CycleCameraMode();

                Rect menuR = new Rect(w - 56f, 16f, 40f, 52f);
                CricketUITheme.DrawCard(menuR);
                GUI.Label(menuR, "||", centerBoldStyle);
                if (GUI.Button(menuR, GUIContent.none, GUIStyle.none)) TogglePause();
            }

            // 3. TOP-CENTER: SPEED RADAR (KM/H) OR REPLAY BADGE
            if (ReplayManager.Instance != null && ReplayManager.Instance.IsReplaying)
            {
                Rect repR = new Rect((w - 280f) * 0.5f, 24f, 280f, 38f);
                CricketUITheme.DrawCard(repR, true);
                GUI.Label(repR, $"🔴 REPLAY (0.35x) • {ReplayManager.Instance.ReplayLabel}", centerBoldStyle);
                Rect skipR = new Rect((w - 140f) * 0.5f, 68f, 140f, 28f);
                CricketUITheme.DrawCard(skipR);
                GUI.Label(skipR, "SKIP (SPACE)", centerBoldStyle);
                if (GUI.Button(skipR, GUIContent.none, GUIStyle.none)) ReplayManager.Instance.SkipReplay();
            }
            else if (bowling != null && bowling.IsBowlingInFlight && bowling.CurrentDeliverySpeedKmh > 40f)
            {
                Rect tagR = new Rect((w - 110f) * 0.5f, 22f, 110f, 22f);
                CricketUITheme.DrawCard(tagR);
                GUI.Label(tagR, bowling.CurrentDeliveryType, centerBoldStyle);
                GUI.Label(new Rect((w - 140f) * 0.5f, 44f, 140f, 42f), $"{bowling.CurrentDeliverySpeedKmh:F0}", speedNumStyle);
                GUI.Label(new Rect((w - 80f) * 0.5f, 82f, 80f, 16f), "KM/H", mutedStyle);
            }

            // 4. MID-LEFT: LAST BALL COMMENTARY CARD
            if (matchManager != null && !string.IsNullOrEmpty(matchManager.CurrentCommentary))
            {
                Rect commCard = new Rect(18f, 92f, 260f, 96f);
                CricketUITheme.DrawCard(commCard);
                GUI.color = CricketUITheme.AccentLime;
                GUI.DrawTexture(new Rect(commCard.x, commCard.y + 12f, 3f, commCard.height - 24f), CricketUITheme.SolidTex);
                GUI.color = Color.white;

                GUI.Label(new Rect(commCard.x + 14f, commCard.y + 8f, 120f, 18f), "LAST BALL", mutedStyle);
                string headline = matchManager.CurrentCommentary.Contains("SIX") ? "SIX!"
                    : (matchManager.CurrentCommentary.Contains("FOUR") ? "FOUR!"
                    : (matchManager.CurrentCommentary.Contains("OUT") || matchManager.CurrentCommentary.Contains("BOWLED") ? "WICKET!" : "LIVE"));
                outcomeBigStyle.normal.textColor = headline == "WICKET!" ? CricketUITheme.AccentRed : CricketUITheme.AccentLime;
                GUI.Label(new Rect(commCard.x + 14f, commCard.y + 24f, 180f, 28f), headline, outcomeBigStyle);

                var wrapStyle = new GUIStyle(mutedStyle) { wordWrap = true, fontStyle = FontStyle.Normal };
                wrapStyle.normal.textColor = Color.white;
                GUI.Label(new Rect(commCard.x + 14f, commCard.y + 52f, 232f, 38f), matchManager.CurrentCommentary, wrapStyle);
            }

            // 5. MID-RIGHT: FIELD MINI-RADAR (Clickable Preset)
            DrawFieldMiniRadar(w - 196f, 84f, 178f);

            // 6. BOTTOM-LEFT: BATSMEN CARD & BOTTOM-RIGHT: BOWLER CARD
            if (sb != null)
            {
                Rect batCard = new Rect(18f, h - 122f, 280f, 104f);
                CricketUITheme.DrawCard(batCard);
                GUI.color = CricketUITheme.AccentLime;
                GUI.DrawTexture(new Rect(batCard.x + 14f, batCard.y + 20f, 7f, 7f), CricketUITheme.CircleTex);
                GUI.color = Color.white;

                GUI.Label(new Rect(batCard.x + 28f, batCard.y + 12f, 140f, 22f), sb.StrikerName, whiteBoldStyle);
                GUI.Label(new Rect(batCard.x + 170f, batCard.y + 12f, 96f, 22f), $"{sb.StrikerRuns} ({sb.StrikerBalls})", rightBoldStyle);
                float sr = sb.StrikerBalls > 0 ? sb.StrikerRuns * 100f / sb.StrikerBalls : 0f;
                GUI.Label(new Rect(batCard.x + 28f, batCard.y + 36f, 180f, 18f), $"SR {sr:F1}  •  { (batting != null ? batting.ActiveFootwork.ToString() : "") }", mutedStyle);

                GUI.Label(new Rect(batCard.x + 28f, batCard.y + 66f, 140f, 22f), sb.NonStrikerName, mutedStyle);
                GUI.Label(new Rect(batCard.x + 170f, batCard.y + 66f, 96f, 22f), $"{sb.NonStrikerRuns} ({sb.NonStrikerBalls})", rightBoldStyle);

                Rect bowlCard = new Rect(w - 298f, h - 122f, 280f, 104f);
                CricketUITheme.DrawCard(bowlCard);
                GUI.Label(new Rect(bowlCard.x + 16f, bowlCard.y + 12f, 130f, 22f), sb.CurrentBowlerName, whiteBoldStyle);
                GUI.Label(new Rect(bowlCard.x + 140f, bowlCard.y + 12f, 124f, 22f), sb.CurrentBowlerStyle.ToString().ToUpper(), mutedStyle);
                GUI.Label(new Rect(bowlCard.x + 16f, bowlCard.y + 38f, 150f, 28f), $"{sb.GetBowlerOversString()}-0-{sb.BowlerRunsConceded}-{sb.BowlerWickets}", bigScoreStyle);
                float econ = sb.BowlerBallsThisSpell > 0 ? (sb.BowlerRunsConceded * 6f / sb.BowlerBallsThisSpell) : 0f;
                GUI.Label(new Rect(bowlCard.x + 170f, bowlCard.y + 44f, 94f, 20f), $"Econ {econ:F1}", rightBoldStyle);
                CricketUITheme.DrawProgressBar(new Rect(bowlCard.x + 16f, bowlCard.y + 80f, 248f, 5f), 0.72f, CricketUITheme.AccentAmber);
            }

            // 7. BOTTOM-CENTER: TIMING BAR + SHOT PILLS (OR BOWLING METER)
            bool isPlayerBowling = MatchConfig.Instance != null && !MatchConfig.Instance.PlayerBatsFirst;
            if (isPlayerBowling && bowling != null && bowling.Phase == BowlingPhase.PlayerAimingAndPower)
            {
                DrawBowlingPowerMeter(w, h, bowling.PowerMeterValue, bowling.CurrentLineLengthLabel);
            }
            else
            {
                DrawBottomBattingBar(w, h);
            }

            // 8. DRAMATIC CELEBRATION OVERLAY OR 3RD UMPIRE DRS REVIEW
            if (DRSReviewManager.Instance != null && DRSReviewManager.Instance.State != DRSState.None && !isPaused)
            {
                DrawDRSReviewOverlay(w, h);
            }
            else if (celebrationTimer > 0f && !isPaused)
            {
                DrawCelebrationOverlay(w, h);
            }

            // 9. PAUSE MATCH MENU OR POST-MATCH SCORECARD MODAL
            if (isPaused)
            {
                DrawPauseMenuOverlay(w, h);
            }
            else if (matchManager != null && matchManager.State == MatchState.MatchFinished)
            {
                DrawMatchFinishedModal(w, h);
            }

            CricketUITheme.EndScaledUI();
        }

        private void DrawDRSReviewOverlay(float w, float h)
        {
            var drs = DRSReviewManager.Instance;
            if (drs.State == DRSState.WaitingForPlayerChoice)
            {
                Rect boxR = new Rect((w - 460f) * 0.5f, h * 0.25f, 460f, 165f);
                CricketUITheme.DrawCard(boxR, true);
                string callTxt = drs.OnFieldGivenOut ? "UMPIRE GAVE: OUT (LBW)" : "UMPIRE GAVE: NOT OUT";
                GUI.Label(new Rect(boxR.x, boxR.y + 14f, 460f, 26f), callTxt, centerBoldStyle);
                GUI.Label(new Rect(boxR.x, boxR.y + 42f, 460f, 24f), $"📺 TAKE DRS REVIEW?  ({drs.ReviewsRemaining} Left • {drs.ChoiceTimer:F1}s)", whiteBoldStyle);

                Rect revR = new Rect(boxR.x + 36f, boxR.y + 92f, 180f, 48f);
                CricketUITheme.DrawLimePill(revR);
                GUI.Label(revR, "REVIEW (T)", darkPillTextStyle);
                if (GUI.Button(revR, GUIContent.none, GUIStyle.none)) drs.RequestReview();

                Rect accR = new Rect(boxR.x + 244f, boxR.y + 92f, 180f, 48f);
                CricketUITheme.DrawCard(accR);
                GUI.Label(accR, "ACCEPT (N)", centerBoldStyle);
                if (GUI.Button(accR, GUIContent.none, GUIStyle.none)) drs.AcceptOnFieldDecision();
            }
            else
            {
                Rect tvR = new Rect((w - 440f) * 0.5f, h * 0.20f, 440f, 220f);
                CricketUITheme.DrawCard(tvR, true);
                GUI.Label(new Rect(tvR.x, tvR.y + 14f, 440f, 26f), "📺 3RD UMPIRE • BALL TRACKING", centerBoldStyle);

                GUI.Label(new Rect(tvR.x + 28f, tvR.y + 54f, 160f, 24f), "PITCHING:", mutedStyle);
                GUI.Label(new Rect(tvR.x + 190f, tvR.y + 54f, 220f, 24f), drs.PitchingText, rightBoldStyle);

                GUI.Label(new Rect(tvR.x + 28f, tvR.y + 84f, 160f, 24f), "IMPACT:", mutedStyle);
                GUI.Label(new Rect(tvR.x + 190f, tvR.y + 84f, 220f, 24f), drs.ImpactText, rightBoldStyle);

                GUI.Label(new Rect(tvR.x + 28f, tvR.y + 114f, 160f, 24f), "WICKETS:", mutedStyle);
                GUI.Label(new Rect(tvR.x + 190f, tvR.y + 114f, 220f, 24f), drs.WicketsText, rightBoldStyle);

                Rect verdR = new Rect(tvR.x + 24f, tvR.y + 156f, 392f, 44f);
                GUI.color = drs.State == DRSState.VerdictShown ? (drs.FinalIsOut ? CricketUITheme.AccentRed : CricketUITheme.AccentLime) : CricketUITheme.BgSubtle;
                GUI.DrawTexture(verdR, CricketUITheme.PillLimeTex);
                GUI.color = Color.white;
                GUI.Label(verdR, drs.FinalVerdictText, drs.State == DRSState.VerdictShown && !drs.FinalIsOut ? darkPillTextStyle : centerBoldStyle);
            }
        }

        private void DrawCelebrationOverlay(float w, float h)
        {
            // Tag Pill (BOWLED red or MAXIMUM lime)
            Rect tagR = new Rect((w - 130f) * 0.5f, h * 0.22f, 130f, 28f);
            if (celebrationIsWicket)
            {
                GUI.color = CricketUITheme.AccentRed;
                GUI.DrawTexture(tagR, CricketUITheme.PillLimeTex);
                GUI.color = Color.white;
                GUI.Label(tagR, celebrationTag, centerBoldStyle);
            }
            else
            {
                CricketUITheme.DrawLimePill(tagR);
                GUI.Label(tagR, celebrationTag, darkPillTextStyle);
            }

            var hugeStyle = new GUIStyle(centerBoldStyle) { fontSize = 68 };
            hugeStyle.normal.textColor = Color.white;
            GUI.Label(new Rect(0, h * 0.27f, w, 90f), celebrationHeadline, hugeStyle);

            // Bottom Dismissal / Shot Distance Card
            Rect cardR = new Rect((w - 560f) * 0.5f, h * 0.72f, 560f, 76f);
            CricketUITheme.DrawCard(cardR, !celebrationIsWicket);
            GUI.Label(new Rect(cardR.x + 20f, cardR.y + 14f, 380f, 48f), celebrationDetail, whiteBoldStyle);
            GUI.Label(new Rect(cardR.x + 410f, cardR.y + 14f, 130f, 48f), celebrationStatRight, rightBoldStyle);
        }

        private void DrawPauseMenuOverlay(float w, float h)
        {
            GUI.color = new Color(0.02f, 0.04f, 0.05f, 0.88f);
            GUI.DrawTexture(new Rect(0, 0, w, h), CricketUITheme.SolidTex);
            GUI.color = Color.white;

            if (showFullScorecardFromPause)
            {
                DrawMatchFinishedModal(w, h);
                Rect closeR = new Rect((w - 160f) * 0.5f, h * 0.86f, 160f, 42f);
                CricketUITheme.DrawCard(closeR, true);
                GUI.Label(closeR, "◀ BACK", centerBoldStyle);
                if (GUI.Button(closeR, GUIContent.none, GUIStyle.none)) showFullScorecardFromPause = false;
                return;
            }

            float leftX = 110f;
            float btnW = 340f;
            GUI.Label(new Rect(leftX, 115f, 200f, 22f), "PAUSED", mutedStyle);
            GUI.Label(new Rect(leftX, 138f, 340f, 44f), "MATCH MENU", new GUIStyle(bigScoreStyle) { fontSize = 36 });

            float y = 200f;
            DrawMenuPill(new Rect(leftX, y, btnW, 52f), "RESUME", true, TogglePause); y += 64f;
            DrawMenuPill(new Rect(leftX, y, btnW, 52f), "INSTANT REPLAY", false, () => { TogglePause(); ReplayManager.Instance?.TriggerReplay("HIGHLIGHT"); }); y += 64f;
            DrawMenuPill(new Rect(leftX, y, btnW, 52f), "FULL SCORECARD", false, () => showFullScorecardFromPause = true); y += 64f;
            DrawMenuPill(new Rect(leftX, y, btnW, 52f), "RESTART MATCH", false, () => { Time.timeScale = 1f; SceneNavigation.LoadScene(SceneNavigation.SceneCricketMatch); }); y += 64f;
            DrawMenuPill(new Rect(leftX, y, btnW, 52f), "QUIT TO MENU", false, () => { Time.timeScale = 1f; SceneNavigation.LoadScene(SceneNavigation.SceneMainMenu); });

            // Right SETTINGS Card
            float setX = 520f;
            float setW = 620f;
            CricketUITheme.DrawCard(new Rect(setX, 145f, setW, 420f));
            GUI.Label(new Rect(setX + 26f, 165f, 200f, 22f), "SETTINGS", mutedStyle);

            // Camera Preset Row
            GUI.Label(new Rect(setX + 26f, 198f, 200f, 22f), "Camera", whiteBoldStyle);
            string[] camNames = { "Broadcast", "Behind batter", "Stadium" };
            for (int i = 0; i < 3; i++)
            {
                Rect cr = new Rect(setX + 26f + i * 190f, 226f, 180f, 40f);
                bool active = cam != null && (int)cam.CurrentMode == i;
                CricketUITheme.DrawCard(cr, active);
                GUI.Label(cr, camNames[i], centerBoldStyle);
                if (GUI.Button(cr, GUIContent.none, GUIStyle.none) && cam != null)
                {
                    while ((int)cam.CurrentMode != i) cam.CycleCameraMode();
                }
            }

            // Difficulty Row
            var cfg = MatchConfig.Instance;
            GUI.Label(new Rect(setX + 26f, 284f, 200f, 22f), "Difficulty", whiteBoldStyle);
            string[] diffNames = { "Rookie", "Pro", "Legend" };
            for (int i = 0; i < 3; i++)
            {
                Rect dr = new Rect(setX + 26f + i * 190f, 312f, 180f, 40f);
                bool active = cfg != null && cfg.DifficultyLevel == i;
                CricketUITheme.DrawCard(dr, active);
                GUI.Label(dr, diffNames[i], centerBoldStyle);
                if (GUI.Button(dr, GUIContent.none, GUIStyle.none) && cfg != null) cfg.DifficultyLevel = i;
            }

            if (cfg != null)
            {
                DrawSettingToggle(setX + 26f, 380f, setW - 52f, "Timing assist", "Wider perfect zone on the meter", cfg.TimingAssist, () => cfg.TimingAssist = !cfg.TimingAssist);
                DrawSettingToggle(setX + 26f, 444f, setW - 52f, "Ball trail", "Show the ball path after release", cfg.ShowBallTrail, () => cfg.ShowBallTrail = !cfg.ShowBallTrail);
            }
        }

        private void DrawMenuPill(Rect r, string label, bool highlighted, System.Action onClick)
        {
            CricketUITheme.DrawCard(r, highlighted);
            GUI.Label(new Rect(r.x + 20f, r.y, r.width - 40f, r.height), label, whiteBoldStyle);
            if (GUI.Button(r, GUIContent.none, GUIStyle.none)) onClick?.Invoke();
        }

        private void DrawSettingToggle(float x, float y, float w, string title, string desc, bool value, System.Action onToggle)
        {
            GUI.Label(new Rect(x, y, w - 70f, 22f), title, whiteBoldStyle);
            GUI.Label(new Rect(x, y + 22f, w - 70f, 18f), desc, mutedStyle);
            Rect togR = new Rect(x + w - 54f, y + 8f, 52f, 26f);
            if (value) CricketUITheme.DrawLimePill(togR);
            else CricketUITheme.DrawCard(togR);
            GUI.Label(togR, value ? "ON" : "OFF", value ? darkPillTextStyle : centerBoldStyle);
            if (GUI.Button(togR, GUIContent.none, GUIStyle.none)) onToggle?.Invoke();
        }

        private void DrawBottomBattingBar(float w, float h)
        {
            // Timing Bar (Early -> PERFECT -> Late)
            float barW = 300f;
            float barX = (w - barW) * 0.5f;
            float barY = h - 98f;

            GUI.color = new Color(1f, 1f, 1f, 0.14f);
            GUI.DrawTexture(new Rect(barX, barY, barW, 8f), CricketUITheme.SolidTex);
            GUI.color = CricketUITheme.AccentAmber;
            GUI.DrawTexture(new Rect(barX + barW * 0.55f, barY, barW * 0.38f, 8f), CricketUITheme.SolidTex);
            GUI.color = CricketUITheme.AccentLime;
            GUI.DrawTexture(new Rect(barX + barW * 0.74f, barY - 1f, barW * 0.12f, 10f), CricketUITheme.SolidTex);

            if (batting != null && batting.LiveTimingProgress >= 0f)
            {
                GUI.color = Color.white;
                float mx = barX + Mathf.Clamp01(batting.LiveTimingProgress) * (barW - 6f);
                GUI.DrawTexture(new Rect(mx, barY - 4f, 6f, 16f), CricketUITheme.SolidTex);
            }
            GUI.color = Color.white;
            GUI.Label(new Rect(barX, barY + 10f, 60f, 16f), "EARLY", mutedStyle);
            GUI.Label(new Rect(barX + barW * 0.68f, barY + 10f, 70f, 16f), "PERFECT", centerBoldStyle);
            GUI.Label(new Rect(barX + barW - 45f, barY + 10f, 45f, 16f), "LATE", mutedStyle);

            // 4 Sleek Action Pills: Defend | Drive | Pull | Loft + Run
            float pillW = 92f;
            float gap = 8f;
            float totalW = pillW * 5f + gap * 4f;
            float startX = (w - totalW) * 0.5f;
            float btnY = h - 60f;

            DrawShotPill(new Rect(startX, btnY, pillW, 42f), "SPC Defend", false, () => batting?.ExecuteShot("Defend", 0f, false));
            DrawShotPill(new Rect(startX + (pillW + gap), btnY, pillW, 42f), "J Drive", true, () => batting?.ExecuteShot("Drive", 0.75f, false));
            DrawShotPill(new Rect(startX + (pillW + gap) * 2f, btnY, pillW, 42f), "A Pull", false, () => batting?.ExecuteShot("Pull", -0.75f, false));
            DrawShotPill(new Rect(startX + (pillW + gap) * 3f, btnY, pillW, 42f), "K Loft", false, () => batting?.ExecuteShot("Loft", batting.AimDirection, true));
            DrawShotPill(new Rect(startX + (pillW + gap) * 4f, btnY, pillW, 42f), "R Run", false, () => matchManager?.CallRunBetweenWickets());
        }

        private void DrawShotPill(Rect r, string label, bool highlighted, System.Action onClick)
        {
            CricketUITheme.DrawCard(r, highlighted);
            GUI.Label(r, label, centerBoldStyle);
            if (GUI.Button(r, GUIContent.none, GUIStyle.none)) onClick?.Invoke();
        }

        private void DrawFieldMiniRadar(float x, float y, float size)
        {
            Rect card = new Rect(x, y, size, size + 26f);
            CricketUITheme.DrawCard(card);
            GUI.Label(new Rect(x + 12f, y + 6f, 50f, 18f), "FIELD", mutedStyle);
            string presetStr = teamManager != null ? teamManager.CurrentPreset.ToString().ToUpper() : "BALANCED";
            GUI.Label(new Rect(x + 60f, y + 6f, size - 72f, 18f), presetStr, rightBoldStyle);
            if (GUI.Button(new Rect(x, y, size, 26f), GUIContent.none, GUIStyle.none)) teamManager?.CycleFieldingPreset();

            float radSize = size - 24f;
            Vector2 center = new Vector2(x + size * 0.5f, y + 26f + radSize * 0.5f);
            GUI.color = new Color(0.10f, 0.28f, 0.14f, 0.95f);
            GUI.DrawTexture(new Rect(center.x - radSize * 0.5f, center.y - radSize * 0.5f, radSize, radSize), CricketUITheme.CircleTex);
            GUI.color = new Color(0.82f, 0.72f, 0.52f);
            GUI.DrawTexture(new Rect(center.x - 3f, center.y - 10f, 6f, 20f), CricketUITheme.SolidTex);
            GUI.color = Color.white;

            float scale = (radSize * 0.45f) / 65f;
            if (teamManager != null)
            {
                foreach (var f in teamManager.Fielders)
                {
                    if (f == null) continue;
                    Vector2 p = WorldToRadar(f.transform.position, center, scale);
                    GUI.DrawTexture(new Rect(p.x - 2.5f, p.y - 2.5f, 5f, 5f), CricketUITheme.CircleTex);
                }
            }
            if (ball != null)
            {
                GUI.color = CricketUITheme.AccentRed;
                Vector2 bp = WorldToRadar(ball.transform.position, center, scale);
                GUI.DrawTexture(new Rect(bp.x - 3f, bp.y - 3f, 6f, 6f), CricketUITheme.CircleTex);
                GUI.color = Color.white;
            }
        }

        private Vector2 WorldToRadar(Vector3 worldPos, Vector2 center, float scale)
        {
            return new Vector2(center.x + worldPos.x * scale, center.y - (worldPos.z - 10.06f) * scale);
        }

        private void DrawBowlingPowerMeter(float w, float h, float value, string lineLength)
        {
            float barW = 320f;
            float barX = (w - barW) * 0.5f;
            float barY = h - 105f;
            GUI.Label(new Rect(barX, barY - 22f, barW, 20f), $"AIM: {lineLength}  (WASD Move | SPACE Bowl)", centerBoldStyle);

            GUI.color = new Color(1f, 1f, 1f, 0.14f);
            GUI.DrawTexture(new Rect(barX, barY, barW, 12f), CricketUITheme.SolidTex);
            GUI.color = CricketUITheme.AccentLime;
            GUI.DrawTexture(new Rect(barX + barW * 0.68f, barY, barW * 0.20f, 12f), CricketUITheme.SolidTex);
            GUI.color = CricketUITheme.AccentRed;
            GUI.DrawTexture(new Rect(barX + barW * 0.90f, barY, barW * 0.10f, 12f), CricketUITheme.SolidTex);
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(barX + Mathf.Clamp01(value) * (barW - 8f), barY - 3f, 8f, 18f), CricketUITheme.SolidTex);

            Rect bowlR = new Rect((w - 150f) * 0.5f, h - 78f, 150f, 36f);
            GUI.DrawTexture(bowlR, CricketUITheme.PillLimeTex, ScaleMode.StretchToFill);
            GUI.Label(bowlR, "BOWL (SPACE)", darkPillTextStyle);
            if (GUI.Button(bowlR, GUIContent.none, GUIStyle.none)) bowling?.LockPlayerDelivery();
        }

        private void DrawMatchFinishedModal(float screenW, float screenH)
        {
            float modalW = Mathf.Clamp(screenW * 0.72f, 460f, 760f);
            float modalH = Mathf.Clamp(screenH * 0.66f, 360f, 500f);
            Rect modalRect = new Rect((screenW - modalW) * 0.5f, (screenH - modalH) * 0.5f, modalW, modalH);
            CricketUITheme.DrawCard(modalRect, true);

            var sb = ScoreboardManager.Instance;
            string resultTitle = "MATCH COMPLETE";
            string motmText = sb != null ? $"⭐ MAN OF THE MATCH: {sb.ManOfTheMatch}" : "";

            if (sb != null && sb.CurrentInnings == 2)
            {
                if (sb.TotalRuns >= sb.TargetScore)
                    resultTitle = $"🏆 {sb.BattingTeam} WON BY {Mathf.Max(1, 10 - sb.Wickets)} WICKETS!";
                else if (sb.TotalRuns == sb.TargetScore - 1)
                    resultTitle = "🤝 MATCH TIED!";
                else
                    resultTitle = $"🏆 {sb.BowlingTeam} WON BY {Mathf.Max(1, sb.TargetScore - 1 - sb.TotalRuns)} RUNS!";
            }

            GUI.Label(new Rect(modalRect.x, modalRect.y + 18f, modalW, 38f), resultTitle, new GUIStyle(centerBoldStyle) { fontSize = 22 });
            GUI.Label(new Rect(modalRect.x, modalRect.y + 58f, modalW, 26f), motmText, centerBoldStyle);

            if (sb != null)
            {
                float cardW = (modalW - 60f) * 0.5f;
                float cardY = modalRect.y + 98f;
                float cardH = modalH - 185f;
                DrawInningsCard(modalRect.x + 22f, cardY, cardW, cardH, "1ST INNINGS", sb.FirstInningsSummary);
                DrawInningsCard(modalRect.x + 38f + cardW, cardY, cardW, cardH, "2ND INNINGS", sb.SecondInningsSummary);
            }

            Rect rematchR = new Rect(modalRect.x + modalW * 0.12f, modalRect.y + modalH - 68f, modalW * 0.34f, 46f);
            GUI.DrawTexture(rematchR, CricketUITheme.PillLimeTex, ScaleMode.StretchToFill);
            GUI.Label(rematchR, "REMATCH", darkPillTextStyle);
            if (GUI.Button(rematchR, GUIContent.none, GUIStyle.none)) SceneNavigation.LoadScene(SceneNavigation.SceneCricketMatch);

            Rect menuR = new Rect(modalRect.x + modalW * 0.54f, modalRect.y + modalH - 68f, modalW * 0.34f, 46f);
            CricketUITheme.DrawCard(menuR);
            GUI.Label(menuR, "MAIN MENU", centerBoldStyle);
            if (GUI.Button(menuR, GUIContent.none, GUIStyle.none)) SceneNavigation.LoadScene(SceneNavigation.SceneMainMenu);
        }

        private void DrawInningsCard(float x, float y, float w, float h, string title, InningsSummary inn)
        {
            CricketUITheme.DrawCard(new Rect(x, y, w, h));
            string team = string.IsNullOrEmpty(inn.teamName) ? "-" : inn.teamName;
            string body = $"{title}: {team}\nScore: {inn.runs}/{inn.wickets} ({inn.overs} ov)\n\n" +
                          $"Top Batter:\n{inn.topBatter} - {inn.topBatterRuns} ({inn.topBatterBalls}b)\n\n" +
                          $"Top Bowler:\n{inn.topBowler} - {inn.topBowlerWickets}/{inn.topBowlerRuns}";
            GUI.Label(new Rect(x + 12f, y + 12f, w - 24f, h - 24f), body, centerBoldStyle);
        }
    }
}
