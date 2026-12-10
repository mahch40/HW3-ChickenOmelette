using System.Collections;
using ChickenOmelette.Data;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChickenOmelette.Core
{
    public class GameManager : MonoBehaviour
    {
        private const string ConfigResourceName = "GameConfig";

        public static GameManager Instance { get; private set; }

        [Tooltip("Mirrors the current values while playing.")]
        [SerializeField] private RunState live = new RunState();
        [Tooltip("Snapshot taken when a level completes. The next level starts from it.")]
        [SerializeField] private RunState checkpoint = new RunState();
        [SerializeField] private LevelDataSO currentLevel;

        private GameConfigSO config;
        private ScreenFader fader;
        private bool transitioning;
        private bool flowBusy;
        private int pendingStartRound = 1;
        private RunState levelStart = new RunState();
        private int maxLives = 3;
        public GameConfigSO Config => config;
        public LevelDataSO CurrentLevel => currentLevel;
        public RunState Live => live;
        public RunState Checkpoint => checkpoint;

        private float LevelEndDelay => config != null ? config.LevelEndDelay : 3.5f;
        public float GameOverDelay => config != null ? config.GameOverDelay : 2.5f;
        private float FadeSeconds => config != null ? config.FadeSeconds : 0.4f;
        private string MainMenuScene => config != null ? config.MainMenuScene : "MainMenu";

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
                new GameObject("GameManager").AddComponent<GameManager>();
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

            config = Resources.Load<GameConfigSO>(ConfigResourceName);
            if (config == null)
            {
                Debug.LogError("GameManager: create a GameConfig asset in a Resources folder (Assets/Resources/GameConfig).", this);
            }

            fader = ScreenFader.Create(transform);
            StartNewGame();
        }

        private void OnEnable()
        {
            GameEvents.ScoreChanged += OnScoreChanged;
            GameEvents.LivesChanged += OnLivesChanged;
            GameEvents.PowerLevelChanged += OnPowerLevelChanged;
            GameEvents.MissileCountChanged += OnMissileCountChanged;
            GameEvents.FoodProgressChanged += OnFoodProgressChanged;
            GameEvents.RoundStarted += OnRoundStarted;
            GameEvents.RoundCompleted += OnRoundCompleted;
            GameEvents.LevelCompleted += OnLevelCompleted;
            GameEvents.PlayerDied += OnPlayerDied;
            GameEvents.BossAppeared += OnBossAppeared;
            GameEvents.BossDefeated += OnBossDefeated;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            GameEvents.ScoreChanged -= OnScoreChanged;
            GameEvents.LivesChanged -= OnLivesChanged;
            GameEvents.PowerLevelChanged -= OnPowerLevelChanged;
            GameEvents.MissileCountChanged -= OnMissileCountChanged;
            GameEvents.FoodProgressChanged -= OnFoodProgressChanged;
            GameEvents.RoundStarted -= OnRoundStarted;
            GameEvents.RoundCompleted -= OnRoundCompleted;
            GameEvents.LevelCompleted -= OnLevelCompleted;
            GameEvents.PlayerDied -= OnPlayerDied;
            GameEvents.BossAppeared -= OnBossAppeared;
            GameEvents.BossDefeated -= OnBossDefeated;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        public void StartNewGame()
        {
            live = new RunState();
            checkpoint = new RunState();
            pendingStartRound = 1;
            currentLevel = config != null ? config.FirstLevel : null;
            levelStart = new RunState();
        }

        public void StartGame()
        {
            if (transitioning)
            {
                return;
            }

            StartNewGame();

            if (currentLevel == null)
            {
                Debug.LogError("GameManager: the GameConfig has no First Level.", this);
                return;
            }

            LoadScene(currentLevel.SceneName);
        }

        public void LoadMainMenu()
        {
            LoadScene(MainMenuScene);
        }

        public bool HasContinue => SaveSystem.TryLoad(out SaveData data) && TryResolveSave(data, out _);

        public bool ContinueGame()
        {
            if (transitioning)
            {
                return false;
            }

            if (!SaveSystem.TryLoad(out SaveData data) || !TryResolveSave(data, out LevelDataSO level))
            {
                return false;
            }

            live = data.ToRunState();
            checkpoint = data.ToRunState();
            levelStart = data.LevelStartToRunState();
            currentLevel = level;
            pendingStartRound = data.roundIndex;

            LoadScene(level.SceneName);
            return true;
        }

        public int ConsumeStartRound()
        {
            int round = pendingStartRound;
            pendingStartRound = 1;
            return round;
        }

        private bool TryResolveSave(SaveData data, out LevelDataSO level)
        {
            level = config != null ? config.FirstLevel : null;
            while (level != null && level.LevelNumber != data.levelIndex)
            {
                level = level.NextLevel;
            }

            if (level == null || data.roundIndex > level.RoundCount)
            {
                level = null;
                Debug.LogWarning("GameManager: the save does not match any level or round.");
                return false;
            }

            return true;
        }

        public void LoadScene(string sceneName)
        {
            if (transitioning)
            {
                return;
            }

            StartCoroutine(TransitionRoutine(sceneName));
        }

        public void RegisterLevel(LevelDataSO level)
        {
            if (level == null)
            {
                return;
            }

            if (level != currentLevel)
            {
                currentLevel = level;
                checkpoint = new RunState();
                levelStart = new RunState();
            }

            AudioManager.PlayMusic(level.Music);
        }

        public bool AdvanceToNextLevel()
        {
            if (currentLevel == null || currentLevel.IsLastLevel)
            {
                return false;
            }

            currentLevel = currentLevel.NextLevel;
            return true;
        }

        private void Snapshot()
        {
            checkpoint = live.Clone();
            checkpoint.hasCarry = true;
        }

        private void OnScoreChanged(int score)
        {
            live.score = score;
        }

        private void OnLivesChanged(int current, int max)
        {
            live.lives = current;
            maxLives = max;
        }

        private void OnPowerLevelChanged(int level)
        {
            live.powerLevel = level;
        }

        private void OnMissileCountChanged(int count)
        {
            live.missiles = count;
        }

        private void OnFoodProgressChanged(int current, int capacity)
        {
            live.foodProgress = current;
        }

        private void OnRoundStarted(int levelNumber, int roundNumber)
        {
            if (roundNumber == 1)
            {
                levelStart = live.Clone();
                levelStart.hasCarry = true;
            }

            AutoSave(levelNumber, roundNumber);
        }

        private void OnRoundCompleted(int levelNumber, int roundNumber)
        {
            if (currentLevel != null && roundNumber < currentLevel.RoundCount)
            {
                AutoSave(levelNumber, roundNumber + 1);
            }
        }

        private void AutoSave(int levelIndex, int roundIndex)
        {
            SaveData data = SaveData.Create(live, levelIndex, roundIndex);
            data.SetLevelStart(levelStart);

            if (SaveSystem.Save(data))
            {
                Debug.Log($"Auto-saved: level {levelIndex}, round {roundIndex}, score {live.score}");
            }
        }

        private void OnLevelCompleted(int levelNumber)
        {
            Snapshot();
            levelStart = checkpoint.Clone();

            if (currentLevel != null && !currentLevel.IsLastLevel)
            {
                AutoSave(currentLevel.NextLevel.LevelNumber, 1);
            }

            if (!flowBusy)
            {
                StartCoroutine(LevelEndRoutine());
            }
        }

        private void OnPlayerDied()
        {
            if (!flowBusy)
            {
                WriteRetrySave();
            }
        }
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (config == null)
            {
                return;
            }

            if (scene.name == MainMenuScene)
            {
                AudioManager.PlayMusic(config.MenuMusic);
                return;
            }

            if (currentLevel != null && scene.name == currentLevel.SceneName)
            {
                AudioManager.PlayMusic(currentLevel.Music);
            }
        }

        private void OnBossAppeared(string bossName, int maxHealth)
        {
            if (config != null)
            {
                AudioManager.PlayMusic(config.BossMusic);
            }
        }

        private void OnBossDefeated()
        {
            if (currentLevel != null)
            {
                AudioManager.PlayMusic(currentLevel.Music);
            }
        }

        private void WriteRetrySave()
        {
            if (currentLevel == null)
            {
                return;
            }

            SaveData data;
            if (levelStart.hasCarry)
            {
                RunState start = levelStart.Clone();
                start.lives = maxLives;
                data = SaveData.Create(start, currentLevel.LevelNumber, 1);
            }
            else
            {
                data = new SaveData { levelIndex = currentLevel.LevelNumber, roundIndex = 1, lives = maxLives };
            }

            data.SetLevelStart(levelStart);

            if (SaveSystem.Save(data))
            {
                Debug.Log($"Game over: save rewritten to level {data.levelIndex}, round 1 with {maxLives} lives");
            }
        }

        public void RetryLevel()
        {
            if (transitioning || currentLevel == null)
            {
                return;
            }

            RunState start = levelStart.hasCarry ? levelStart.Clone() : new RunState();
            start.lives = maxLives;

            live = start.Clone();
            checkpoint = start.Clone();
            pendingStartRound = 1;

            LoadScene(currentLevel.SceneName);
        }

        private IEnumerator LevelEndRoutine()
        {
            flowBusy = true;
            yield return new WaitForSeconds(LevelEndDelay);

            if (AdvanceToNextLevel())
            {
                LoadScene(currentLevel.SceneName);
            }
            else
            {
                SaveSystem.Delete();
                GameEvents.RaiseGameWon();
            }
        }

        private IEnumerator TransitionRoutine(string sceneName)
        {
            transitioning = true;
            Time.timeScale = 1f;

            yield return fader.FadeTo(1f, FadeSeconds);

            AsyncOperation load = SceneManager.LoadSceneAsync(sceneName);
            if (load == null)
            {
                Debug.LogError($"GameManager: scene '{sceneName}' could not be loaded. Is it in Build Settings?", this);
            }
            else
            {
                while (!load.isDone)
                {
                    yield return null;
                }

                yield return null;
            }

            yield return fader.FadeTo(0f, FadeSeconds);

            transitioning = false;
            flowBusy = false;
        }

        [ContextMenu("Debug: Snapshot And Reload Scene")]
        private void DebugSnapshotAndReload()
        {
            Snapshot();
            LoadScene(SceneManager.GetActiveScene().name);
        }

        [ContextMenu("Debug: Complete Level Now")]
        private void DebugCompleteLevel()
        {
            if (currentLevel != null)
            {
                GameEvents.RaiseLevelCompleted(currentLevel.LevelNumber);
            }
        }
    }
}