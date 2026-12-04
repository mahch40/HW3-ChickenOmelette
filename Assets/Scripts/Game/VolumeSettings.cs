using System;
using UnityEngine;

namespace ChickenOmelette.Core
{
    public static class VolumeSettings
    {
        private const string MusicKey = "Volume.Music";
        private const string SfxKey = "Volume.Sfx";
        public const float DefaultVolume = 0.8f;

        public static event Action Changed;

        public static float Music
        {
            get => PlayerPrefs.GetFloat(MusicKey, DefaultVolume);
            set
            {
                PlayerPrefs.SetFloat(MusicKey, Mathf.Clamp01(value));
                Changed?.Invoke();
            }
        }

        public static float Sfx
        {
            get => PlayerPrefs.GetFloat(SfxKey, DefaultVolume);
            set
            {
                PlayerPrefs.SetFloat(SfxKey, Mathf.Clamp01(value));
                Changed?.Invoke();
            }
        }

        public static void Save()
        {
            PlayerPrefs.Save();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Changed = null;
        }
    }
}