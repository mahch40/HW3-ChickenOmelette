using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChickenOmelette.Core
{
    public class GameOverScreen : MonoBehaviour
    {
        [Tooltip("Used only when there is no GameManager.")]
        [SerializeField, Min(0f)] private float fallbackDelay = 2.5f;

        private GameObject canvasRoot;
        private TMP_Text scoreText;
        private TMP_Text infoText;
        private Button retryButton;
        private Coroutine routine;
        private bool shown;

        private void Awake()
        {
            Build();
            canvasRoot.SetActive(false);
        }

        private void OnEnable()
        {
            GameEvents.PlayerDied += OnPlayerDied;
        }

        private void OnDisable()
        {
            GameEvents.PlayerDied -= OnPlayerDied;
        }

        private void OnDestroy()
        {
            if (shown)
            {
                Time.timeScale = 1f;
            }
        }

        private void OnPlayerDied()
        {
            if (routine == null)
            {
                routine = StartCoroutine(ShowRoutine());
            }
        }

        private IEnumerator ShowRoutine()
        {
            GameManager manager = GameManager.Instance;
            float delay = manager != null ? manager.GameOverDelay : fallbackDelay;
            yield return new WaitForSecondsRealtime(delay);

            int score = manager != null ? manager.Live.score : 0;
            int level = manager != null && manager.CurrentLevel != null ? manager.CurrentLevel.LevelNumber : 1;
            scoreText.text = $"SCORE {score:000000}";
            infoText.text = $"Retry restarts level {level} from round 1";

            shown = true;
            Time.timeScale = 0f;
            canvasRoot.SetActive(true);

            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(retryButton.gameObject);
            }
        }

        private void OnRetry()
        {
            Leave();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RetryLevel();
            }
        }

        private void OnMainMenu()
        {
            Leave();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadMainMenu();
            }
        }

        private void Leave()
        {
            shown = false;
            Time.timeScale = 1f;
            canvasRoot.SetActive(false);
        }

        private void Build()
        {
            canvasRoot = UIBuilder.CreateOverlayCanvas(transform, "GameOverCanvas", 110);
            RectTransform canvasRect = (RectTransform)canvasRoot.transform;

            RectTransform dim = UIBuilder.NewRect("Dim", canvasRect);
            UIBuilder.Stretch(dim, Vector2.zero, Vector2.zero);
            dim.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.75f);

            RectTransform panel = UIBuilder.CreatePanel(canvasRect, "Panel",
                new Vector2(700f, 500f), Vector2.zero, UIBuilder.Hex("#101826F0"));

            RectTransform title = UIBuilder.NewRect("Title", panel);
            UIBuilder.Place(title, new Vector2(700f, 100f), new Vector2(0f, 170f));
            UIBuilder.CreateText(title, "GAME OVER", 72f, TextAlignmentOptions.Center).color = UIBuilder.Hex("#FF5252");

            RectTransform score = UIBuilder.NewRect("Score", panel);
            UIBuilder.Place(score, new Vector2(700f, 50f), new Vector2(0f, 90f));
            scoreText = UIBuilder.CreateText(score, "", 36f, TextAlignmentOptions.Center);
            scoreText.color = UIBuilder.Hex("#FFD54F");

            RectTransform info = UIBuilder.NewRect("Info", panel);
            UIBuilder.Place(info, new Vector2(700f, 40f), new Vector2(0f, 40f));
            infoText = UIBuilder.CreateText(info, "", 26f, TextAlignmentOptions.Center);
            infoText.color = UIBuilder.Hex("#B0BEC5");

            retryButton = UIBuilder.CreateButton(panel, "RETRY", new Vector2(0f, -60f), OnRetry);
            UIBuilder.CreateButton(panel, "MAIN MENU", new Vector2(0f, -140f), OnMainMenu);
        }
    }
}