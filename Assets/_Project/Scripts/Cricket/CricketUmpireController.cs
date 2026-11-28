using System.Collections;
using UnityEngine;

namespace MobileRacing.Cricket
{
    public enum UmpireSignalType
    {
        None,
        Out,
        Six,
        Four,
        Wide,
        NoBall,
        TVReview
    }

    /// <summary>
    /// Drives 3D on-field Umpire arm signals (Out finger, Six both arms up, Four wave,
    /// Wide horizontal arms, No-Ball one arm, and 3rd Umpire TV Review signal).
    /// </summary>
    public class CricketUmpireController : MonoBehaviour
    {
        public static CricketUmpireController BowlerEndUmpire { get; private set; }

        private Transform rightShoulder;
        private Transform leftShoulder;
        private Coroutine signalRoutine;

        private void Awake()
        {
            if (gameObject.name == "Umpire_BowlerEnd")
            {
                BowlerEndUmpire = this;
            }
        }

        private void Start()
        {
            CacheArmJoints();
        }

        private void CacheArmJoints()
        {
            if (rightShoulder == null)
                rightShoulder = transform.Find("Player_Visual_Rig/Pelvis_Root/Torso_Joint/Right_Shoulder_Joint");
            if (leftShoulder == null)
                leftShoulder = transform.Find("Player_Visual_Rig/Pelvis_Root/Torso_Joint/Left_Shoulder_Joint");
        }

        public void PlaySignal(UmpireSignalType signal)
        {
            CacheArmJoints();
            if (signalRoutine != null) StopCoroutine(signalRoutine);
            signalRoutine = StartCoroutine(AnimateSignalRoutine(signal));
        }

        private IEnumerator AnimateSignalRoutine(UmpireSignalType signal)
        {
            if (rightShoulder == null || leftShoulder == null) yield break;

            Quaternion rTarget = Quaternion.identity;
            Quaternion lTarget = Quaternion.identity;

            switch (signal)
            {
                case UmpireSignalType.Out:
                    rTarget = Quaternion.Euler(-168f, 0f, 5f); // Right index finger raised high
                    lTarget = Quaternion.Euler(-10f, 0f, -8f);
                    break;
                case UmpireSignalType.Six:
                    rTarget = Quaternion.Euler(-170f, 0f, 10f); // Both arms straight up
                    lTarget = Quaternion.Euler(-170f, 0f, -10f);
                    break;
                case UmpireSignalType.Wide:
                    rTarget = Quaternion.Euler(0f, 0f, 88f); // Both arms extended wide
                    lTarget = Quaternion.Euler(0f, 0f, -88f);
                    break;
                case UmpireSignalType.NoBall:
                    rTarget = Quaternion.Euler(0f, 0f, 88f); // One arm extended
                    lTarget = Quaternion.Euler(-10f, 0f, -8f);
                    break;
                case UmpireSignalType.Four:
                    rTarget = Quaternion.Euler(-75f, 25f, 45f);
                    lTarget = Quaternion.Euler(-10f, 0f, -8f);
                    break;
                case UmpireSignalType.TVReview:
                    rTarget = Quaternion.Euler(-90f, -35f, 0f); // TV box gesture
                    lTarget = Quaternion.Euler(-90f, 35f, 0f);
                    break;
            }

            float elapsed = 0f;
            while (elapsed < 0.25f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / 0.25f;
                rightShoulder.localRotation = Quaternion.Slerp(rightShoulder.localRotation, rTarget, t);
                leftShoulder.localRotation = Quaternion.Slerp(leftShoulder.localRotation, lTarget, t);
                yield return null;
            }

            yield return new WaitForSeconds(1.8f);

            // Return to neutral umpire stance
            elapsed = 0f;
            while (elapsed < 0.30f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / 0.30f;
                rightShoulder.localRotation = Quaternion.Slerp(rightShoulder.localRotation, Quaternion.identity, t);
                leftShoulder.localRotation = Quaternion.Slerp(leftShoulder.localRotation, Quaternion.identity, t);
                yield return null;
            }
        }
    }
}
