using UnityEditor;
using UnityEngine;

namespace ChickenOmelette.Core.EditorTools
{
    /// <summary>
    /// TEST ONLY (task 48). Synthesises tones so the mixer can be heard before
    /// real clips exist. Delete once task 50 plays real SFX.
    /// </summary>
    internal static class AudioTestMenu
    {
        private const int SampleRate = 44100;

        [MenuItem("Tools/Audio/Test SFX Tone")]
        private static void TestSfx()
        {
            if (!Ready()) return;

            AudioClip clip = BuildTone(880f, 0.4f);
            AudioManager.PlaySfx(clip, 0.8f);
            UnityEngine.Object.Destroy(clip, 0.4f + 1f);
        }

        [MenuItem("Tools/Audio/Test Music Tone")]
        private static void TestMusic()
        {
            if (!Ready()) return;

            AudioManager.PlayMusic(BuildTone(220f, 4f));
        }

        [MenuItem("Tools/Audio/Stop Music")]
        private static void StopMusic()
        {
            if (!Ready()) return;

            AudioManager.StopMusic();
        }

        private static bool Ready()
        {
            if (Application.isPlaying)
            {
                return true;
            }

            Debug.LogWarning("Audio test: enter Play Mode first.");
            return false;
        }

        private static AudioClip BuildTone(float frequency, float seconds)
        {
            int samples = Mathf.CeilToInt(SampleRate * seconds);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float fadeIn = Mathf.Clamp01(t / 0.02f);
                float fadeOut = Mathf.Clamp01((seconds - t) / 0.05f);
                data[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * 0.2f * Mathf.Min(fadeIn, fadeOut);
            }

            AudioClip clip = AudioClip.Create("TestTone", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}