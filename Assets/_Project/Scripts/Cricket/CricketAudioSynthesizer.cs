using UnityEngine;

namespace MobileRacing.Cricket
{
    /// <summary>
    /// Procedural audio synthesizer for authentic cricket sound effects:
    /// English willow bat crack, stadium crowd roar, wooden stump clatter on bowled,
    /// and ball whoosh delivery directly synthesized in memory with 0 asset dependencies.
    /// </summary>
    public static class CricketAudioSynthesizer
    {
        private static AudioClip cachedBatCrackClip;
        private static AudioClip cachedCrowdRoarClip;
        private static AudioClip cachedStumpClatterClip;
        private static AudioClip cachedBallDeliveryClip;
        private static AudioClip cachedSixCheerClip;
        private static AudioClip cachedSoftBatTapClip;
        private static AudioClip cachedPitchBounceClip;
        private static AudioClip cachedCrowdAmbienceClip;
        private static AudioClip cachedUmpireCallClip;

        public static AudioClip GetSoftBatTapClip()
        {
            if (cachedSoftBatTapClip == null) cachedSoftBatTapClip = GenerateSoftBatTap(44100);
            return cachedSoftBatTapClip;
        }

        public static AudioClip GetPitchBounceClip()
        {
            if (cachedPitchBounceClip == null) cachedPitchBounceClip = GeneratePitchBounce(44100);
            return cachedPitchBounceClip;
        }

        public static AudioClip GetCrowdAmbienceClip()
        {
            if (cachedCrowdAmbienceClip == null) cachedCrowdAmbienceClip = GenerateCrowdAmbience(44100);
            return cachedCrowdAmbienceClip;
        }

        public static AudioClip GetUmpireCallClip()
        {
            if (cachedUmpireCallClip == null) cachedUmpireCallClip = GenerateUmpireChime(44100);
            return cachedUmpireCallClip;
        }

        public static AudioClip GetBatCrackClip()
        {
            if (cachedBatCrackClip == null)
            {
                cachedBatCrackClip = GenerateBatCrack(44100);
            }
            return cachedBatCrackClip;
        }

        public static AudioClip GetCrowdRoarClip()
        {
            if (cachedCrowdRoarClip == null)
            {
                cachedCrowdRoarClip = GenerateCrowdRoar(44100, 2.2f);
            }
            return cachedCrowdRoarClip;
        }

        public static AudioClip GetStumpClatterClip()
        {
            if (cachedStumpClatterClip == null)
            {
                cachedStumpClatterClip = GenerateStumpClatter(44100);
            }
            return cachedStumpClatterClip;
        }

        public static AudioClip GetBallDeliveryClip()
        {
            if (cachedBallDeliveryClip == null)
            {
                cachedBallDeliveryClip = GenerateBallWhoosh(44100);
            }
            return cachedBallDeliveryClip;
        }

        public static AudioClip GetSixCheerClip()
        {
            if (cachedSixCheerClip == null)
            {
                cachedSixCheerClip = GenerateSixHornAndCheer(44100);
            }
            return cachedSixCheerClip;
        }

        private static AudioClip GenerateBatCrack(int sampleRate)
        {
            // Crisp, resonant wooden impact (English Willow sweet spot)
            float duration = 0.22f;
            int totalSamples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float env = Mathf.Exp(-t * 35.0f); // Fast decay transient
                float click = (Random.value * 2f - 1f) * Mathf.Exp(-t * 90.0f) * 0.8f;
                float body = Mathf.Sin(t * 1250f * Mathf.PI * 2f) * 0.6f;
                float woodResonance = Mathf.Sin(t * 440f * Mathf.PI * 2f) * 0.45f;
                float woodHarmonic = Mathf.Sin(t * 2200f * Mathf.PI * 2f) * 0.25f;

                data[i] = Mathf.Clamp((click + body + woodResonance + woodHarmonic) * env * 0.9f, -0.98f, 0.98f);
            }

            AudioClip clip = AudioClip.Create("Synthesized_Bat_Crack", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip GenerateCrowdRoar(int sampleRate, float duration)
        {
            int totalSamples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float env = Mathf.Sin((t / duration) * Mathf.PI); // Swell envelope
                float noise = (Random.value * 2f - 1f);
                float lowRumble = Mathf.Sin(t * 180f * Mathf.PI * 2f) * 0.35f;
                float midChant = Mathf.Sin(t * 380f * Mathf.PI * 2f) * 0.25f;

                data[i] = Mathf.Clamp((noise * 0.55f + lowRumble + midChant) * env * 0.75f, -0.95f, 0.95f);
            }

            AudioClip clip = AudioClip.Create("Synthesized_Crowd_Roar", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip GenerateStumpClatter(int sampleRate)
        {
            float duration = 0.45f;
            int totalSamples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float env = Mathf.Exp(-t * 18.0f);
                float crack1 = Mathf.Sin(t * 920f * Mathf.PI * 2f) * Mathf.Exp(-t * 40.0f) * 0.6f;
                float crack2 = Mathf.Sin(t * 680f * Mathf.PI * 2f) * Mathf.Exp(-t * 25.0f) * 0.5f;
                float rattle = (Random.value * 2f - 1f) * Mathf.Exp(-t * 15.0f) * 0.3f;

                data[i] = Mathf.Clamp((crack1 + crack2 + rattle) * env * 0.85f, -0.95f, 0.95f);
            }

            AudioClip clip = AudioClip.Create("Synthesized_Stump_Clatter", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip GenerateBallWhoosh(int sampleRate)
        {
            float duration = 0.35f;
            int totalSamples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float env = Mathf.Sin((t / duration) * Mathf.PI);
                float whiteNoise = (Random.value * 2f - 1f);
                float whoosh = Mathf.Sin(t * (300f + t * 400f) * Mathf.PI * 2f) * 0.4f;

                data[i] = Mathf.Clamp((whiteNoise * 0.6f + whoosh) * env * 0.6f, -0.9f, 0.9f);
            }

            AudioClip clip = AudioClip.Create("Synthesized_Ball_Whoosh", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip GenerateSixHornAndCheer(int sampleRate)
        {
            float duration = 1.4f;
            int totalSamples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                // Stadium horn fanfare
                float hornEnv = Mathf.Clamp01(1.0f - (t / duration));
                float hornTone = (Mathf.Sin(t * 587.33f * Mathf.PI * 2f) + Mathf.Sin(t * 880f * Mathf.PI * 2f) * 0.6f) * 0.45f;
                float cheer = (Random.value * 2f - 1f) * 0.35f * hornEnv;

                data[i] = Mathf.Clamp((hornTone + cheer) * hornEnv * 0.85f, -0.95f, 0.95f);
            }

            AudioClip clip = AudioClip.Create("Synthesized_Six_Horn", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip GenerateSoftBatTap(int sampleRate)
        {
            int n = Mathf.RoundToInt(sampleRate * 0.12f);
            float[] data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sampleRate;
                float env = Mathf.Exp(-t * 48f);
                data[i] = Mathf.Clamp((Mathf.Sin(t * 620f * Mathf.PI * 2f) * 0.5f + (Random.value * 2f - 1f) * 0.25f) * env, -0.9f, 0.9f);
            }
            AudioClip clip = AudioClip.Create("Synthesized_Soft_Bat", n, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip GeneratePitchBounce(int sampleRate)
        {
            int n = Mathf.RoundToInt(sampleRate * 0.14f);
            float[] data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sampleRate;
                float env = Mathf.Exp(-t * 40f);
                float thud = Mathf.Sin(t * 165f * Mathf.PI * 2f) * 0.65f;
                float grit = (Random.value * 2f - 1f) * 0.35f;
                data[i] = Mathf.Clamp((thud + grit) * env, -0.9f, 0.9f);
            }
            AudioClip clip = AudioClip.Create("Synthesized_Pitch_Bounce", n, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip GenerateCrowdAmbience(int sampleRate)
        {
            int n = sampleRate * 3;
            float[] data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sampleRate;
                float mod = 0.7f + 0.3f * Mathf.Sin(t * 2.1f * Mathf.PI);
                float noise = (Random.value * 2f - 1f) * 0.25f;
                float hum = Mathf.Sin(t * 140f * Mathf.PI * 2f) * 0.08f;
                data[i] = Mathf.Clamp((noise + hum) * mod, -0.6f, 0.6f);
            }
            AudioClip clip = AudioClip.Create("Synthesized_Crowd_Ambience", n, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip GenerateUmpireChime(int sampleRate)
        {
            int n = Mathf.RoundToInt(sampleRate * 0.28f);
            float[] data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sampleRate;
                float env = Mathf.Exp(-t * 10f);
                float tone = Mathf.Sin(t * 784f * Mathf.PI * 2f) * 0.45f + Mathf.Sin(t * 1046.5f * Mathf.PI * 2f) * 0.3f;
                data[i] = Mathf.Clamp(tone * env, -0.9f, 0.9f);
            }
            AudioClip clip = AudioClip.Create("Synthesized_Umpire_Call", n, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
