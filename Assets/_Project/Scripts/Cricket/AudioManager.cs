using System.Collections;
using UnityEngine;

namespace MobileRacing.Cricket
{
    /// <summary>
    /// Centralized AudioManager for RealCricket 3D:
    /// - Soft vs middle-of-the-bat crack impact
    /// - Pitch bounce thud & wooden stumps shattering
    /// - Umpire call cues (Four, Six, Out, Wide, No-Ball)
    /// - Dynamic stadium crowd ambience loop that swells on 4s, 6s, and wickets
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private AudioSource sfxSource;
        private AudioSource crowdAmbienceSource;
        private Coroutine swellRoutine;

        private const float BaseCrowdVolume = 0.16f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;

            crowdAmbienceSource = gameObject.AddComponent<AudioSource>();
            crowdAmbienceSource.clip = CricketAudioSynthesizer.GetCrowdAmbienceClip();
            crowdAmbienceSource.loop = true;
            crowdAmbienceSource.volume = BaseCrowdVolume;
            crowdAmbienceSource.Play();
        }

        public void PlayBatImpact(float powerMultiplier)
        {
            if (sfxSource == null) return;
            if (powerMultiplier >= 0.85f)
            {
                sfxSource.PlayOneShot(CricketAudioSynthesizer.GetBatCrackClip(), 1.0f);
            }
            else
            {
                sfxSource.PlayOneShot(CricketAudioSynthesizer.GetSoftBatTapClip(), 0.85f);
            }
        }

        public void PlayPitchBounce()
        {
            sfxSource?.PlayOneShot(CricketAudioSynthesizer.GetPitchBounceClip(), 0.75f);
        }

        public void PlayStumpShatter()
        {
            sfxSource?.PlayOneShot(CricketAudioSynthesizer.GetStumpClatterClip(), 1.0f);
            TriggerCrowdSwell(0.75f, 2.2f);
        }

        public void PlayUmpireCall(string callType)
        {
            if (sfxSource == null) return;
            sfxSource.pitch = callType == "OUT" ? 0.85f : (callType == "SIX" ? 1.25f : 1.05f);
            sfxSource.PlayOneShot(CricketAudioSynthesizer.GetUmpireCallClip(), 0.70f);
            sfxSource.pitch = 1.0f;
        }

        public void PlayBoundaryCelebration(bool isSix)
        {
            if (sfxSource == null) return;
            if (isSix)
            {
                sfxSource.PlayOneShot(CricketAudioSynthesizer.GetSixCheerClip(), 0.95f);
                TriggerCrowdSwell(0.85f, 2.8f);
            }
            else
            {
                sfxSource.PlayOneShot(CricketAudioSynthesizer.GetCrowdRoarClip(), 0.80f);
                TriggerCrowdSwell(0.65f, 2.0f);
            }
        }

        public void TriggerCrowdSwell(float peakVolume, float duration)
        {
            if (swellRoutine != null) StopCoroutine(swellRoutine);
            swellRoutine = StartCoroutine(CrowdSwellRoutine(peakVolume, duration));
        }

        private IEnumerator CrowdSwellRoutine(float peakVolume, float duration)
        {
            if (crowdAmbienceSource == null) yield break;
            crowdAmbienceSource.volume = Mathf.Clamp01(peakVolume);

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                crowdAmbienceSource.volume = Mathf.Lerp(peakVolume, BaseCrowdVolume, elapsed / duration);
                yield return null;
            }
            crowdAmbienceSource.volume = BaseCrowdVolume;
        }
    }
}
