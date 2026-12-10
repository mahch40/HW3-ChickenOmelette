using ChickenOmelette.Data;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace ChickenOmelette.Core
{
    public class AudioManager : MonoBehaviour
    {
        private const string ConfigResourceName = "GameConfig";

        private const string MusicParameter = "MusicVolume";
        private const string SfxParameter = "SfxVolume";
        private const string MusicGroupName = "Music";
        private const string SfxGroupName = "Sfx";

        private const float SilenceDecibels = -80f;
        private const int SfxVoiceCount = 8;

        public static AudioManager Instance { get; private set; }

        private AudioMixer mixer;
        private AudioSource musicSource;
        private AudioSource[] sfxSources;
        private int nextSfxVoice;
        private bool parameterErrorLogged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Instance = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (Instance == null)
            {
                new GameObject("AudioManager").AddComponent<AudioManager>();
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                gameObject.SetActive(false);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            GameConfigSO config = Resources.Load<GameConfigSO>(ConfigResourceName);
            mixer = config != null ? config.Mixer : null;
            if (mixer == null)
            {
                Debug.LogError("AudioManager: no mixer on Assets/Resources/GameConfig. " +
                               "Create GameMixer.mixer and assign it there.", this);
            }

            ApplyVolumes();
        }

        private void Start()
        {
            ApplyVolumes();
        }

        private void OnEnable()
        {
            VolumeSettings.Changed += ApplyVolumes;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            VolumeSettings.Changed -= ApplyVolumes;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplyVolumes();
        }

        private void ApplyVolumes()
        {
            if (mixer == null)
            {
                return;
            }

            bool musicOk = mixer.SetFloat(MusicParameter, ToDecibels(VolumeSettings.Music));
            bool sfxOk = mixer.SetFloat(SfxParameter, ToDecibels(VolumeSettings.Sfx));

            if ((!musicOk || !sfxOk) && !parameterErrorLogged)
            {
                parameterErrorLogged = true;
                Debug.LogError($"AudioManager: expose the mixer parameters '{MusicParameter}' and '{SfxParameter}' " +
                               "(Audio Mixer window > Exposed Parameters).", this);
            }
        }

        private static float ToDecibels(float linear)
        {
            return linear <= 0.0001f ? SilenceDecibels : Mathf.Log10(linear) * 20f;
        }

        private void EnsureSources()
        {
            if (musicSource == null)
            {
                musicSource = CreateSource("Music", MusicGroupName, true);
            }

            if (sfxSources == null)
            {
                sfxSources = new AudioSource[SfxVoiceCount];
                for (int i = 0; i < sfxSources.Length; i++)
                {
                    sfxSources[i] = CreateSource("Sfx " + (i + 1), SfxGroupName, false);
                }
            }
        }

        private AudioSource CreateSource(string sourceName, string groupName, bool loop)
        {
            GameObject child = new GameObject(sourceName);
            child.transform.SetParent(transform, false);

            AudioSource source = child.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            source.volume = 1f;

            AudioMixerGroup group = FindGroup(groupName);
            if (group != null)
            {
                source.outputAudioMixerGroup = group;
            }

            return source;
        }

        private AudioMixerGroup FindGroup(string groupName)
        {
            if (mixer == null)
            {
                return null;
            }

            AudioMixerGroup[] groups = mixer.FindMatchingGroups(groupName);
            if (groups.Length > 0)
            {
                return groups[0];
            }

            Debug.LogError($"AudioManager: the mixer has no group named '{groupName}'. Groups must be named exactly Music and Sfx.", this);
            return null;
        }

        public static void PlayMusic(AudioClip clip)
        {
            if (Instance == null || clip == null)
            {
                return;
            }

            Instance.EnsureSources();
            if (Instance.musicSource.clip == clip && Instance.musicSource.isPlaying)
            {
                return;
            }

            Instance.musicSource.clip = clip;
            Instance.musicSource.loop = true;
            Instance.musicSource.Play();
        }

        public static void StopMusic()
        {
            if (Instance == null)
            {
                return;
            }

            Instance.EnsureSources();
            Instance.musicSource.Stop();
            Instance.musicSource.clip = null;
        }

        public static void PlaySfx(AudioClip clip, float volume = 1f, float pitch = 1f)
        {
            if (Instance == null || clip == null)
            {
                return;
            }

            Instance.EnsureSources();
            AudioSource source = Instance.sfxSources[Instance.nextSfxVoice];
            Instance.nextSfxVoice = (Instance.nextSfxVoice + 1) % Instance.sfxSources.Length;

            source.Stop();
            source.clip = clip;
            source.volume = Mathf.Clamp01(volume);
            source.pitch = pitch;
            source.Play();
        }
    }
}