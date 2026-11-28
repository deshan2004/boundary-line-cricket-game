using System.Collections;
using UnityEngine;

namespace MobileRacing.Cricket
{
    /// <summary>
    /// Procedural full-body animation controller for all Cricketers:
    /// - Subtle idle breathing motion + batsman crease bat-tapping + fielders walking in on bowler run-up
    /// - Multi-phase Bowler run-up, crease jump/gather, windmill delivery, and follow-through
    /// - Fluid Batsman backlift, weight transfer, and follow-through matched to Drive/Pull/Cut/Loft
    /// - Fielder sprinting, diving stop, and overarm throw animations
    /// </summary>
    public class CricketerAnimator : MonoBehaviour
    {
        private CricketerRig rig;
        private PlayerRole role;
        private bool rigInitialized;
        private Animator mixamoAnimator;
        private bool isMixamoMode;
        private bool bowlTriggeredThisDelivery;

        private Coroutine idleRoutine;
        private Coroutine actionRoutine;

        public void InitializeMixamo(Animator anim, PlayerRole playerRole)
        {
            mixamoAnimator = anim;
            role = playerRole;
            isMixamoMode = (anim != null);
            rigInitialized = false;
        }

        public void Initialize(CricketerRig newRig, PlayerRole playerRole)
        {
            rig = newRig;
            role = playerRole;
            isMixamoMode = false;
            rigInitialized = true;
            ApplyRoleDefaultPose();
        }

        private void Update()
        {
            if (!rigInitialized || rig.torso == null) return;

            // Subtle breathing chest motion during idle
            float breath = Mathf.Sin(Time.time * 2.4f) * 0.012f;
            rig.torso.localPosition = new Vector3(0f, 0.08f + breath, 0f);
        }

        public void ApplyRoleDefaultPose()
        {
            if (!rigInitialized) return;
            switch (role)
            {
                case PlayerRole.Batsman:
                    SetBattingStancePose();
                    break;
                case PlayerRole.WicketKeeper:
                    SetWicketKeeperCrouchPose();
                    break;
                case PlayerRole.Bowler:
                    SetBowlerRunUpStance();
                    break;
                default:
                    SetFielderReadyPose();
                    break;
            }
        }

        public void SetBattingStancePose()
        {
            if (isMixamoMode && mixamoAnimator != null)
            {
                mixamoAnimator.SetBool("IsRunning", false);
                return;
            }
            if (!rigInitialized || rig.root == null) return;
            rig.root.localRotation = Quaternion.Euler(0f, 90f, 0f);
            rig.pelvis.localPosition = new Vector3(0f, 0.88f, 0f);
            rig.pelvis.localRotation = Quaternion.identity;
            rig.torso.localRotation = Quaternion.Euler(14f, 0f, 0f);
            rig.head.localRotation = Quaternion.Euler(-8f, -78f, 0f);

            rig.leftHip.localRotation = Quaternion.Euler(-8f, 0f, -10f);
            rig.rightHip.localRotation = Quaternion.Euler(8f, 0f, 10f);
            rig.leftKnee.localRotation = Quaternion.Euler(15f, 0f, 0f);
            rig.rightKnee.localRotation = Quaternion.Euler(15f, 0f, 0f);

            rig.rightShoulder.localRotation = Quaternion.Euler(-38f, -18f, -12f);
            rig.leftShoulder.localRotation = Quaternion.Euler(-45f, 22f, 14f);
            rig.rightElbow.localRotation = Quaternion.Euler(-45f, 0f, 0f);
            rig.leftElbow.localRotation = Quaternion.Euler(-40f, 0f, 0f);

            if (rig.bat != null)
            {
                rig.bat.localPosition = new Vector3(0.08f, 0.42f, -0.06f);
                rig.bat.localRotation = Quaternion.Euler(18f, -10f, 8f);
            }
        }

        public void SetWicketKeeperCrouchPose()
        {
            if (!rigInitialized || rig.root == null) return;
            rig.root.localRotation = Quaternion.identity;
            rig.pelvis.localPosition = new Vector3(0f, 0.65f, 0f);
            rig.torso.localRotation = Quaternion.Euler(32f, 0f, 0f);
            rig.head.localRotation = Quaternion.Euler(-22f, 0f, 0f);

            rig.leftHip.localRotation = Quaternion.Euler(-50f, -15f, 0f);
            rig.rightHip.localRotation = Quaternion.Euler(-50f, 15f, 0f);
            rig.leftKnee.localRotation = Quaternion.Euler(85f, 0f, 0f);
            rig.rightKnee.localRotation = Quaternion.Euler(85f, 0f, 0f);

            rig.rightShoulder.localRotation = Quaternion.Euler(-55f, -15f, 0f);
            rig.leftShoulder.localRotation = Quaternion.Euler(-55f, 15f, 0f);
            rig.rightElbow.localRotation = Quaternion.Euler(-35f, 0f, 0f);
            rig.leftElbow.localRotation = Quaternion.Euler(-35f, 0f, 0f);
        }

        public void SetBowlerRunUpStance()
        {
            bowlTriggeredThisDelivery = false;
            if (isMixamoMode && mixamoAnimator != null)
            {
                mixamoAnimator.SetBool("IsRunning", false);
                return;
            }
            if (!rigInitialized || rig.root == null) return;
            rig.root.localRotation = Quaternion.identity;
            rig.pelvis.localPosition = new Vector3(0f, 0.92f, 0f);
            rig.pelvis.localRotation = Quaternion.identity;
            rig.torso.localRotation = Quaternion.Euler(8f, 0f, 0f);
            rig.head.localRotation = Quaternion.identity;
            rig.leftHip.localRotation = Quaternion.identity;
            rig.rightHip.localRotation = Quaternion.identity;
            rig.leftKnee.localRotation = Quaternion.identity;
            rig.rightKnee.localRotation = Quaternion.identity;
            rig.rightShoulder.localRotation = Quaternion.Euler(-20f, 0f, 5f);
            rig.leftShoulder.localRotation = Quaternion.Euler(-20f, 0f, -5f);
            rig.rightElbow.localRotation = Quaternion.Euler(-45f, 0f, 0f);
            rig.leftElbow.localRotation = Quaternion.Euler(-45f, 0f, 0f);
        }

        public void SetFielderReadyPose()
        {
            if (isMixamoMode && mixamoAnimator != null)
            {
                mixamoAnimator.SetBool("IsRunning", false);
                return;
            }
            if (!rigInitialized || rig.root == null) return;
            rig.pelvis.localPosition = new Vector3(0f, 0.85f, 0f);
            rig.pelvis.localRotation = Quaternion.identity;
            rig.torso.localRotation = Quaternion.Euler(18f, 0f, 0f);
            rig.leftHip.localRotation = Quaternion.Euler(-15f, 0f, -8f);
            rig.rightHip.localRotation = Quaternion.Euler(-15f, 0f, 8f);
            rig.leftKnee.localRotation = Quaternion.Euler(28f, 0f, 0f);
            rig.rightKnee.localRotation = Quaternion.Euler(28f, 0f, 0f);
            rig.rightShoulder.localRotation = Quaternion.Euler(-35f, -15f, 0f);
            rig.leftShoulder.localRotation = Quaternion.Euler(-35f, 15f, 0f);
        }

        public void UpdateRunningAnimation(float phaseRadians)
        {
            if (isMixamoMode && mixamoAnimator != null)
            {
                mixamoAnimator.SetBool("IsRunning", true);
                return;
            }
            if (!rigInitialized || rig.root == null) return;
            float stride = Mathf.Sin(phaseRadians);

            rig.pelvis.localPosition = new Vector3(0f, 0.90f + Mathf.Abs(stride) * 0.05f, 0f);
            rig.torso.localRotation = Quaternion.Euler(16f, stride * 6f, 0f);
            rig.leftHip.localRotation = Quaternion.Euler(stride * 38f, 0f, 0f);
            rig.rightHip.localRotation = Quaternion.Euler(-stride * 38f, 0f, 0f);
            rig.leftKnee.localRotation = Quaternion.Euler(Mathf.Max(10f, -stride * 50f), 0f, 0f);
            rig.rightKnee.localRotation = Quaternion.Euler(Mathf.Max(10f, stride * 50f), 0f, 0f);

            rig.rightShoulder.localRotation = Quaternion.Euler(-20f + stride * 40f, 0f, 8f);
            rig.leftShoulder.localRotation = Quaternion.Euler(-20f - stride * 40f, 0f, -8f);
            rig.rightElbow.localRotation = Quaternion.Euler(-70f, 0f, 0f);
            rig.leftElbow.localRotation = Quaternion.Euler(-70f, 0f, 0f);
        }

        public void UpdateBowlerDeliveryAction(float t)
        {
            if (isMixamoMode && mixamoAnimator != null)
            {
                mixamoAnimator.SetBool("IsRunning", false);
                if (!bowlTriggeredThisDelivery)
                {
                    bowlTriggeredThisDelivery = true;
                    mixamoAnimator.SetTrigger("BowlPitch");
                }
                return;
            }
            if (!rigInitialized || rig.root == null) return;

            // Crease Jump / Gather peak at t = 0.25, then Windmill Release
            float jumpArc = Mathf.Sin(Mathf.Clamp01(t * 2.2f) * Mathf.PI) * 0.22f;
            rig.pelvis.localPosition = new Vector3(0f, 0.92f + jumpArc, 0f);

            rig.rightShoulder.localRotation = Quaternion.Euler(Mathf.Lerp(-30f, -350f, t), 0f, 10f);
            rig.rightElbow.localRotation = Quaternion.Euler(-10f, 0f, 0f);

            rig.leftShoulder.localRotation = Quaternion.Euler(Mathf.Lerp(-120f, 35f, t), 0f, -15f);
            rig.leftElbow.localRotation = Quaternion.Euler(-40f, 0f, 0f);

            rig.torso.localRotation = Quaternion.Euler(Mathf.Lerp(10f, 34f, t), Mathf.Lerp(-35f, 15f, t), 0f);
            rig.leftHip.localRotation = Quaternion.Euler(-25f, 0f, 0f);
            rig.rightHip.localRotation = Quaternion.Euler(28f, 0f, 0f);
        }

        public void StartBatTappingIdle()
        {
            if (idleRoutine != null) StopCoroutine(idleRoutine);
            idleRoutine = StartCoroutine(BatTappingRoutine());
        }

        private IEnumerator BatTappingRoutine()
        {
            Vector3 baseBatPos = new Vector3(0.08f, 0.42f, -0.06f);
            while (true)
            {
                if (rig.bat != null)
                {
                    rig.bat.localPosition = baseBatPos + new Vector3(0f, 0.05f, 0f);
                    yield return new WaitForSeconds(0.18f);
                    rig.bat.localPosition = baseBatPos;
                    yield return new WaitForSeconds(0.14f);
                    rig.bat.localPosition = baseBatPos + new Vector3(0f, 0.04f, 0f);
                    yield return new WaitForSeconds(0.18f);
                    rig.bat.localPosition = baseBatPos;
                }
                yield return new WaitForSeconds(1.4f);
            }
        }

        public void PlayShotAnimation(string shotType, float shotDirection)
        {
            if (isMixamoMode && mixamoAnimator != null)
            {
                mixamoAnimator.SetBool("IsRunning", false);
                mixamoAnimator.SetTrigger("BatHit");
                return;
            }
            if (idleRoutine != null) { StopCoroutine(idleRoutine); idleRoutine = null; }
            if (actionRoutine != null) StopCoroutine(actionRoutine);
            actionRoutine = StartCoroutine(AnimateBatStroke(shotType, shotDirection));
        }

        private IEnumerator AnimateBatStroke(string shotType, float shotDirection)
        {
            if (rig.bat == null) yield break;

            Quaternion startRot = rig.bat.localRotation;
            Vector3 startPos = rig.bat.localPosition;

            float elapsed = 0f;
            while (elapsed < 0.09f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / 0.09f;
                rig.bat.localRotation = Quaternion.Slerp(startRot, Quaternion.Euler(-55f, 0f, 35f), t);
                rig.bat.localPosition = Vector3.Lerp(startPos, new Vector3(0.16f, 0.88f, -0.26f), t);
                rig.torso.localRotation = Quaternion.Slerp(Quaternion.Euler(14f, 0f, 0f), Quaternion.Euler(8f, -15f, 0f), t);
                rig.rightShoulder.localRotation = Quaternion.Slerp(Quaternion.Euler(-38f, -18f, -12f), Quaternion.Euler(-95f, -10f, -15f), t);
                rig.leftShoulder.localRotation = Quaternion.Slerp(Quaternion.Euler(-45f, 22f, 14f), Quaternion.Euler(-90f, 15f, 15f), t);
                yield return null;
            }

            Quaternion strokeRot = shotType == "Loft" ? Quaternion.Euler(78f, shotDirection * 40f, 0f)
                : (shotType == "Pull" ? Quaternion.Euler(15f, 88f, 52f)
                : (shotType == "Drive" ? Quaternion.Euler(46f, shotDirection * 38f, 0f) : Quaternion.Euler(18f, 0f, 6f)));

            Vector3 strokePos = shotType == "Loft" ? new Vector3(0.06f, 0.84f, 0.52f)
                : (shotType == "Pull" ? new Vector3(-0.28f, 0.62f, 0.36f)
                : (shotType == "Drive" ? new Vector3(0.10f, 0.40f, 0.58f) : new Vector3(0.05f, 0.36f, 0.28f)));

            elapsed = 0f;
            while (elapsed < 0.12f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / 0.12f;
                rig.bat.localRotation = Quaternion.Slerp(Quaternion.Euler(-55f, 0f, 35f), strokeRot, t);
                rig.bat.localPosition = Vector3.Lerp(new Vector3(0.16f, 0.88f, -0.26f), strokePos, t);
                rig.torso.localRotation = Quaternion.Slerp(Quaternion.Euler(8f, -15f, 0f), Quaternion.Euler(24f, shotDirection * 22f, 0f), t);
                rig.leftHip.localRotation = Quaternion.Slerp(Quaternion.Euler(-8f, 0f, -10f), Quaternion.Euler(-30f, 0f, -16f), t);
                rig.rightShoulder.localRotation = Quaternion.Slerp(Quaternion.Euler(-95f, -10f, -15f), Quaternion.Euler(-25f, 15f, -10f), t);
                rig.leftShoulder.localRotation = Quaternion.Slerp(Quaternion.Euler(-90f, 15f, 15f), Quaternion.Euler(-30f, -15f, 10f), t);
                yield return null;
            }

            yield return new WaitForSeconds(0.42f);
            SetBattingStancePose();
            StartBatTappingIdle();
        }

        public void PlayDiveAndThrowAnimation()
        {
            if (isMixamoMode && mixamoAnimator != null)
            {
                mixamoAnimator.SetBool("IsRunning", false);
                mixamoAnimator.SetTrigger("Dive");
                return;
            }
            if (actionRoutine != null) StopCoroutine(actionRoutine);
            actionRoutine = StartCoroutine(DiveAndThrowRoutine());
        }

        private IEnumerator DiveAndThrowRoutine()
        {
            if (!rigInitialized) yield break;

            // Bend/dive stop
            rig.pelvis.localPosition = new Vector3(0f, 0.48f, 0f);
            rig.torso.localRotation = Quaternion.Euler(45f, 0f, 0f);
            yield return new WaitForSeconds(0.22f);

            // Stand up & Overarm Throw
            rig.pelvis.localPosition = new Vector3(0f, 0.90f, 0f);
            float elapsed = 0f;
            while (elapsed < 0.24f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / 0.24f;
                rig.rightShoulder.localRotation = Quaternion.Euler(Mathf.Lerp(-160f, 35f, t), 0f, 12f);
                rig.torso.localRotation = Quaternion.Euler(Mathf.Lerp(-10f, 25f, t), 0f, 0f);
                yield return null;
            }

            SetFielderReadyPose();
        }

        public void PlayWicketCelebration(bool isBowler)
        {
            if (isMixamoMode && mixamoAnimator != null)
            {
                mixamoAnimator.SetBool("IsRunning", false);
                return;
            }
            if (idleRoutine != null) { StopCoroutine(idleRoutine); idleRoutine = null; }
            if (actionRoutine != null) StopCoroutine(actionRoutine);
            actionRoutine = StartCoroutine(WicketCelebrationRoutine(isBowler));
        }

        private IEnumerator WicketCelebrationRoutine(bool isBowler)
        {
            if (!rigInitialized || rig.root == null) yield break;

            float duration = isBowler ? 2.2f : 1.8f;
            float elapsed = 0f;
            Vector3 startPos = transform.position;
            Vector3 runDir = isBowler ? new Vector3(0f, 0f, -2.2f) : Vector3.zero;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;

                if (isBowler && elapsed < 0.75f)
                {
                    float runT = elapsed / 0.75f;
                    transform.position = Vector3.Lerp(startPos, startPos + runDir, runT);
                }

                // Joyful leap & fist-pump wave
                float jump = Mathf.Abs(Mathf.Sin(elapsed * 7.5f)) * (isBowler ? 0.26f : 0.16f);
                float pump = Mathf.Sin(elapsed * 11f) * 18f;
                rig.pelvis.localPosition = new Vector3(0f, 0.90f + jump, 0f);
                rig.torso.localRotation = Quaternion.Euler(-10f, Mathf.Sin(elapsed * 5f) * 14f, 0f);
                rig.rightShoulder.localRotation = Quaternion.Euler(-162f + pump, 0f, 22f);
                rig.leftShoulder.localRotation = Quaternion.Euler(-158f - pump, 0f, -22f);
                rig.rightElbow.localRotation = Quaternion.Euler(-25f, 0f, 0f);
                rig.leftElbow.localRotation = Quaternion.Euler(-25f, 0f, 0f);

                yield return null;
            }

            if (isBowler)
            {
                SetBowlerRunUpStance();
            }
            else
            {
                ApplyRoleDefaultPose();
            }
        }
    }
}
