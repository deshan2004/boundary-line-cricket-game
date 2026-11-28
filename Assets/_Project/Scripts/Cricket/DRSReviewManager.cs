using System.Collections;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MobileRacing.Cricket
{
    public enum DRSState
    {
        None,
        WaitingForPlayerChoice,
        ThirdUmpireChecking,
        VerdictShown
    }

    /// <summary>
    /// Manages LBW Appeals, Interactive DRS Review Requests, and 3rd Umpire Ball-Tracking Verdicts.
    /// </summary>
    public class DRSReviewManager : MonoBehaviour
    {
        public static DRSReviewManager Instance { get; private set; }

        public DRSState State { get; private set; } = DRSState.None;
        public bool OnFieldGivenOut { get; private set; }
        public int ReviewsRemaining { get; private set; } = 2;
        public float ChoiceTimer { get; private set; }

        // 3rd Umpire Ball Tracking Steps
        public string PitchingText { get; private set; } = "";
        public string ImpactText { get; private set; } = "";
        public string WicketsText { get; private set; } = "";
        public string FinalVerdictText { get; private set; } = "";
        public bool FinalIsOut { get; private set; }

        private bool playerChoseReview;
        private bool playerAccepted;

        private void Awake()
        {
            Instance = this;
        }

        public void ResetReviewsForInnings()
        {
            ReviewsRemaining = 2;
            State = DRSState.None;
        }

        public void RequestReview()
        {
            if (State == DRSState.WaitingForPlayerChoice && ReviewsRemaining > 0)
            {
                playerChoseReview = true;
            }
        }

        public void AcceptOnFieldDecision()
        {
            if (State == DRSState.WaitingForPlayerChoice)
            {
                playerAccepted = true;
            }
        }

        private void Update()
        {
            if (State != DRSState.WaitingForPlayerChoice) return;
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null)
            {
                if (Keyboard.current.tKey.wasPressedThisFrame) RequestReview();
                else if (Keyboard.current.nKey.wasPressedThisFrame) AcceptOnFieldDecision();
            }
#endif
        }

        public IEnumerator HandleLBWAppealRoutine(bool onFieldOut, System.Action<bool, string> onResolved)
        {
            OnFieldGivenOut = onFieldOut;
            playerChoseReview = false;
            playerAccepted = false;

            // 1. On-field Umpire initial signal
            if (onFieldOut)
            {
                CricketUmpireController.BowlerEndUmpire?.PlaySignal(UmpireSignalType.Out);
                AudioManager.Instance?.PlayUmpireCall("OUT");
            }

            bool isPlayerBatting = MatchConfig.Instance == null || MatchConfig.Instance.PlayerBatsFirst;
            bool playerCanReview = ReviewsRemaining > 0 && ((isPlayerBatting && onFieldOut) || (!isPlayerBatting && !onFieldOut));

            if (playerCanReview)
            {
                State = DRSState.WaitingForPlayerChoice;
                ChoiceTimer = 5.0f;
                while (ChoiceTimer > 0f && !playerChoseReview && !playerAccepted)
                {
                    ChoiceTimer -= Time.deltaTime;
                    yield return null;
                }
            }
            else if (ReviewsRemaining > 0 && Random.value < 0.35f)
            {
                // AI occasionally reviews
                playerChoseReview = true;
            }

            if (!playerChoseReview)
            {
                State = DRSState.None;
                onResolved?.Invoke(onFieldOut, onFieldOut
                    ? "☝️ UMPIRE RAISES THE FINGER! OUT LBW!"
                    : "LBW Appeal turned down! Not Out.");
                yield break;
            }

            // 2. 3rd Umpire Review Triggered!
            State = DRSState.ThirdUmpireChecking;
            CricketUmpireController.BowlerEndUmpire?.PlaySignal(UmpireSignalType.TVReview);
            CricketAnalytics.Instance?.ShowHawkEyeTrajectory(true);
            BroadcastCameraController.Instance?.TriggerWicketCam();

            PitchingText = "CHECKING...";
            ImpactText = "...";
            WicketsText = "...";
            FinalVerdictText = "3RD UMPIRE REVIEWING";

            yield return new WaitForSeconds(0.9f);
            bool pitchingInLine = Random.value < 0.85f;
            PitchingText = pitchingInLine ? "IN LINE" : "OUTSIDE LEG";

            yield return new WaitForSeconds(0.8f);
            bool impactInLine = pitchingInLine && Random.value < 0.82f;
            ImpactText = impactInLine ? "IN LINE" : "OUTSIDE OFF";

            yield return new WaitForSeconds(0.9f);
            bool hittingStumps = impactInLine && Random.value < 0.65f;
            WicketsText = hittingStumps ? "HITTING STUMPS" : "MISSING STUMPS";

            FinalIsOut = pitchingInLine && impactInLine && hittingStumps;
            if (FinalIsOut != onFieldOut)
            {
                // Successful review -> retain review!
                FinalVerdictText = FinalIsOut ? "🔴 DECISION OVERTURNED: OUT!" : "🟢 DECISION OVERTURNED: NOT OUT!";
            }
            else
            {
                ReviewsRemaining = Mathf.Max(0, ReviewsRemaining - 1);
                FinalVerdictText = FinalIsOut ? "🔴 ORIGINAL DECISION STANDS: OUT!" : "🟢 ORIGINAL DECISION STANDS: NOT OUT!";
            }

            State = DRSState.VerdictShown;
            if (FinalIsOut)
            {
                CricketUmpireController.BowlerEndUmpire?.PlaySignal(UmpireSignalType.Out);
                AudioManager.Instance?.PlayUmpireCall("OUT");
            }

            yield return new WaitForSeconds(2.4f);
            CricketAnalytics.Instance?.ShowHawkEyeTrajectory(false);
            State = DRSState.None;

            onResolved?.Invoke(FinalIsOut, $"📺 3RD UMPIRE: {FinalVerdictText}");
        }
    }
}
