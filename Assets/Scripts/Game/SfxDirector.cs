using ChickenOmelette.Data;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChickenOmelette.Core
{
    public enum Sfx
    {
        Shot,
        MissileLaunch,
        MissileBlast,
        EggDrop,
        ChickenHit,
        ChickenDeath,
        AsteroidBreak,
        PlayerHit,
        PickupFood,
        PickupGift,
        BossAppear,
        RoundStart,
        GameOver,
        Victory,
        UiClick
    }

    /// <summary>
    /// Persistent sound-effects hub. Boots itself, loads Resources/AudioLibrary once and
    /// turns gameplay events into one-shots. Local actions (shots, eggs, pickups, UI)
    /// call SfxDirector.Play directly; everything that already has a GameEvents signal
    /// is handled here.
    /// </summary>
    public class SfxDirector : MonoBehaviour
    {
        private const string LibraryResourceName = "AudioLibrary";

        public static SfxDirector Instance { get; private set; }

        private AudioLibrarySO library;
        private bool libraryWarningLogged;
        private bool bossAlive;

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
                new GameObject("SfxDirector").AddComponent<SfxDirector>();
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

            library = Resources.Load<AudioLibrarySO>(LibraryResourceName);
            if (library == null)
            {
                Debug.LogError("SfxDirector: no library at Resources/AudioLibrary. Create one from " +
                               "Assets > Create > Chicken Omelette > Audio Library.", this);
            }
        }

        private void OnEnable()
        {
            GameEvents.EnemyKilled += OnEnemyKilled;
            GameEvents.FoodCollected += OnFoodCollected;
            GameEvents.PlayerDamaged += OnPlayerDamaged;
            GameEvents.PlayerDied += OnPlayerDied;
            GameEvents.BossAppeared += OnBossAppeared;
            GameEvents.BossDefeated += OnBossDefeated;
            GameEvents.RoundStarted += OnRoundStarted;
            GameEvents.GameWon += OnGameWon;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            GameEvents.EnemyKilled -= OnEnemyKilled;
            GameEvents.FoodCollected -= OnFoodCollected;
            GameEvents.PlayerDamaged -= OnPlayerDamaged;
            GameEvents.PlayerDied -= OnPlayerDied;
            GameEvents.BossAppeared -= OnBossAppeared;
            GameEvents.BossDefeated -= OnBossDefeated;
            GameEvents.RoundStarted -= OnRoundStarted;
            GameEvents.GameWon -= OnGameWon;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        /// <summary>Plays one shot. Safe to call when no director or clip exists.</summary>
        public static void Play(Sfx id, float volume = 1f)
        {
            if (Instance != null)
            {
                Instance.PlayLocal(id, volume);
            }
        }

        private void PlayLocal(Sfx id, float volume)
        {
            AudioClip clip = ClipFor(id);
            if (clip == null)
            {
                return;
            }

            float pitch = 1f;
            switch (id)
            {
                case Sfx.Shot:
                case Sfx.ChickenHit:
                case Sfx.EggDrop:
                case Sfx.AsteroidBreak:
                    pitch = Random.Range(0.94f, 1.06f);
                    break;
            }

            AudioManager.PlaySfx(clip, volume, pitch);
        }

        private AudioClip ClipFor(Sfx id)
        {
            if (library == null)
            {
                if (!libraryWarningLogged)
                {
                    libraryWarningLogged = true;
                    Debug.LogWarning("SfxDirector: the AudioLibrary is missing, so sounds are off.", this);
                }

                return null;
            }

            switch (id)
            {
                case Sfx.Shot: return library.Shot;
                case Sfx.MissileLaunch: return library.MissileLaunch;
                case Sfx.MissileBlast: return library.MissileBlast;
                case Sfx.EggDrop: return library.EggDrop;
                case Sfx.ChickenHit: return library.ChickenHit;
                case Sfx.ChickenDeath: return library.ChickenDeath;
                case Sfx.AsteroidBreak: return library.AsteroidBreak;
                case Sfx.PlayerHit: return library.PlayerHit;
                case Sfx.PickupFood: return library.PickupFood;
                case Sfx.PickupGift: return library.PickupGift;
                case Sfx.BossAppear: return library.BossAppear;
                case Sfx.RoundStart: return library.RoundStart;
                case Sfx.GameOver: return library.GameOver;
                case Sfx.Victory: return library.Victory;
                case Sfx.UiClick: return library.UiClick;
                default: return null;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            bossAlive = false;
        }

        private void OnEnemyKilled(Vector3 position, int score)
        {
            // The boss raises EnemyKilled just before BossDefeated, so this is the boss death.
            Play(bossAlive ? Sfx.MissileBlast : Sfx.ChickenDeath);
        }

        private void OnFoodCollected(int units)
        {
            Play(Sfx.PickupFood);
        }

        private void OnPlayerDamaged()
        {
            Play(Sfx.PlayerHit);
        }

        private void OnPlayerDied()
        {
            Play(Sfx.GameOver);
        }

        private void OnBossAppeared(string bossName, int maxHealth)
        {
            bossAlive = true;
            Play(Sfx.BossAppear);
        }

        private void OnBossDefeated()
        {
            bossAlive = false;
        }

        private void OnRoundStarted(int levelNumber, int roundNumber)
        {
            Play(Sfx.RoundStart);
        }

        private void OnGameWon()
        {
            Play(Sfx.Victory);
        }
    }
}
