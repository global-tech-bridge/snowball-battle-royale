using System;
using UnityEngine;

namespace SnowballBattleRoyale.Audio
{
    /// <summary>
    /// Placeholder sound effects synthesised at runtime, so combat is audible before Phase 9 brings
    /// recorded SFX. (Audio files would go through Git LFS, which is not set up yet.)
    /// </summary>
    public static class ProceduralSfx
    {
        private const int SampleRate = 44100;

        private static AudioClip _throw;
        private static AudioClip _impact;
        private static AudioClip _hit;
        private static AudioClip _defeat;
        private static AudioClip _wall;
        private static AudioClip _hurt;

        /// <summary>Short airy whoosh.</summary>
        public static AudioClip Throw => _throw ??= Make("sfx_throw", 0.16f, 11, (t, n, noise) =>
            noise.LowPass(0.35f) * Envelope(t, 0.35f, 0.65f) * 0.5f);

        /// <summary>Soft packed-snow thud.</summary>
        public static AudioClip Impact => _impact ??= Make("sfx_impact", 0.14f, 12, (t, n, noise) =>
            noise.LowPass(0.12f) * Decay(t, 22f) * 0.9f);

        /// <summary>Thump on a body.</summary>
        public static AudioClip Hit => _hit ??= Make("sfx_hit", 0.18f, 13, (t, n, noise) =>
            ((Mathf.Sin(2f * Mathf.PI * 130f * t) * 0.8f) + (noise.LowPass(0.2f) * 0.4f)) * Decay(t, 18f));

        /// <summary>Falling pop for a defeat.</summary>
        public static AudioClip Defeat => _defeat ??= Make("sfx_defeat", 0.32f, 14, (t, n, noise) =>
            Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(620f, 180f, t / 0.32f) * t) * Decay(t, 8f) * 0.7f);

        /// <summary>Crunchy rising snow for a wall.</summary>
        public static AudioClip Wall => _wall ??= Make("sfx_wall", 0.3f, 15, (t, n, noise) =>
            noise.LowPass(0.25f) * Envelope(t, 0.2f, 0.8f) * (0.6f + (0.4f * Mathf.Sin(2f * Mathf.PI * 30f * t))));

        /// <summary>Muffled thump when the player is hit.</summary>
        public static AudioClip Hurt => _hurt ??= Make("sfx_hurt", 0.22f, 16, (t, n, noise) =>
            ((Mathf.Sin(2f * Mathf.PI * 80f * t) * 0.9f) + (noise.LowPass(0.08f) * 0.5f)) * Decay(t, 12f));

        private static AudioClip Make(string name, float seconds, int seed, Func<float, int, NoiseSource, float> sample)
        {
            int length = Mathf.CeilToInt(seconds * SampleRate);
            var data = new float[length];
            var noise = new NoiseSource(seed);

            for (int i = 0; i < length; i++)
            {
                noise.Next();
                data[i] = Mathf.Clamp(sample(i / (float)SampleRate, i, noise), -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(name, length, 1, SampleRate, stream: false);
            clip.SetData(data, 0);
            return clip;
        }

        private static float Decay(float t, float rate) => Mathf.Exp(-rate * t);

        /// <summary>Linear attack to the peak at <paramref name="peak01"/> of the clip, then release.</summary>
        private static float Envelope(float t, float duration, float peak01)
        {
            float x = Mathf.Clamp01(t / duration);
            return x < peak01 ? x / peak01 : 1f - ((x - peak01) / (1f - peak01));
        }

        /// <summary>Deterministic white noise with a one-pole low-pass tap.</summary>
        private sealed class NoiseSource
        {
            private readonly System.Random _random;
            private float _white;
            private float _filtered;

            public NoiseSource(int seed) => _random = new System.Random(seed);

            public void Next()
            {
                _white = ((float)_random.NextDouble() * 2f) - 1f;
            }

            /// <summary>Smoothed noise; lower <paramref name="amount"/> sounds duller.</summary>
            public float LowPass(float amount)
            {
                _filtered += (_white - _filtered) * amount;
                return _filtered;
            }
        }
    }
}
