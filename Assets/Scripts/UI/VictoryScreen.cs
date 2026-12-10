using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ChickenOmelette.Core
{
    public class VictoryScreen : MonoBehaviour
    {
        private GameObject canvasRoot;
        private TMP_Text scoreText;
        private Button menuButton;
        private bool shown;

        private void Awake()
        {
            Build();
            canvasRoot.SetActive(false);
        }

        private void OnEnable() => GameEvents.GameWon += OnGameWon;
        private void OnDisable() => GameEvents.GameWon -= OnGameWon;

        private void OnDestroy()
        {
            if (shown)
            {
                Time.timeScale = 1f;
            }
        }

        private void OnGameWon()
        {
            if (shown)
            {
                return;
            }

            GameManager manager = GameManager.Instance;
            int score = manager != null ? manager.Live.score : 0;
            scoreText.text = $"FINAL SCORE {score:000000}";

            shown = true;
            Time.timeScale = 0f;
            canvasRoot.SetActive(true);

            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(menuButton.gameObject);
            }
        }

        private void OnMainMenu()
        {
            shown = false;
            Time.timeScale = 1f;
            canvasRoot.SetActive(false);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadMainMenu();
            }
            else
            {
                SceneManager.LoadScene("MainMenu");
            }
        }

        private void Build()
        {
            canvasRoot = UIBuilder.CreateOverlayCanvas(transform, "VictoryCanvas", 200);
            RectTransform canvasRect = (RectTransform)canvasRoot.transform;

            RectTransform dim = UIBuilder.NewRect("Dim", canvasRect);
            UIBuilder.Stretch(dim, Vector2.zero, Vector2.zero);
            dim.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.8f);

            RectTransform panel = UIBuilder.CreatePanel(canvasRect, "Panel",
                new Vector2(800f, 520f), Vector2.zero, UIBuilder.Hex("#101826F0"));

            RectTransform title = UIBuilder.NewRect("Title", panel);
            UIBuilder.Place(title, new Vector2(800f, 120f), new Vector2(0f, 160f));
            UIBuilder.CreateText(title, "VICTORY", 96f, TextAlignmentOptions.Center).color = UIBuilder.Hex("#FFD54F");

            RectTransform subtitle = UIBuilder.NewRect("Subtitle", panel);
            UIBuilder.Place(subtitle, new Vector2(800f, 50f), new Vector2(0f, 70f));
            UIBuilder.CreateText(subtitle, "The Emperor has fallen", 30f, TextAlignmentOptions.Center).color = UIBuilder.Hex("#B0BEC5");

            RectTransform score = UIBuilder.NewRect("Score", panel);
            UIBuilder.Place(score, new Vector2(800f, 60f), new Vector2(0f, 0f));
            scoreText = UIBuilder.CreateText(score, "", 44f, TextAlignmentOptions.Center);
            scoreText.color = Color.white;

            menuButton = UIBuilder.CreateButton(panel, "MAIN MENU", new Vector2(0f, -130f), OnMainMenu);
        }
    }
}