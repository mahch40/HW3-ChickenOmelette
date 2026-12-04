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
        public GameConfigSO Config => config;
        public LevelDataSO CurrentLevel => currentLevel;
        public RunState Live => live;
        public RunState Checkpoint => checkpoint;

        private float LevelEndDelay => config != null ? config.LevelEndDelay : 3.5f;
        private float GameOverDelay => config != null ? config.GameOverDelay : 2.5f;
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
        }

        public void StartNewGame()
        {
            live = new RunState();
            checkpoint = new RunState();
            pendingStartRound = 1;
            currentLevel = config != null ? config.FirstLevel : null;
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
            if (level == null || level == currentLevel)
            {
                return;
            }

            currentLevel = level;
            checkpoint = new RunState();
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
            if (SaveSystem.Save(SaveData.Create(live, levelIndex, roundIndex)))
            {
                Debug.Log($"Auto-saved: level {levelIndex}, round {roundIndex}, score {live.score}");
            }
        }

        private void OnLevelCompleted(int levelNumber)
        {
            Snapshot();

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
                StartCoroutine(GameOverRoutine());
            }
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
                GameEvents.RaiseGameWon();
                Debug.Log("Game won! Returning to the main menu until the victory screen exists (task 42).");
                LoadMainMenu();
            }
        }

        private IEnumerator GameOverRoutine()
        {
            flowBusy = true;
            yield return new WaitForSeconds(GameOverDelay);

            Debug.Log("Game over. Returning to the main menu.");
            LoadMainMenu();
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