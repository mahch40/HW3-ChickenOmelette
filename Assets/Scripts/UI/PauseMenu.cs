using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChickenOmelette.Core
{
    public class PauseMenu : MonoBehaviour
    {
        [Tooltip("Found automatically when left empty.")]
        [SerializeField] private InputReader input;

        private GameObject canvasRoot;
        private Button resumeButton;
        private bool paused;

        public bool IsPaused => paused;

        private void Awake()
        {
            Build();
            canvasRoot.SetActive(false);
        }

        private void Start()
        {
            if (input == null)
            {
                input = FindFirstObjectByType<InputReader>();
            }

            if (input != null)
            {
                input.PausePerformed += Toggle;
            }
        }

        private void OnDestroy()
        {
            if (input != null)
            {
                input.PausePerformed -= Toggle;
            }

            if (paused)
            {
                Time.timeScale = 1f;
            }
        }

        private void Toggle()
        {
            if (Time.timeScale <= 0f && !paused) return;

            if (paused)
                Resume();
            else
                Pause();
        }


        private void Pause()
        {
            paused = true;
            Time.timeScale = 0f;
            canvasRoot.SetActive(true);

            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
            }
        }

        private void Resume()
        {
            paused = false;
            Time.timeScale = 1f;
            canvasRoot.SetActive(false);

            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
        }

        private void OnQuitToMenu()
        {
            paused = false;
            Time.timeScale = 1f;
            canvasRoot.SetActive(false);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadMainMenu();
            }
        }

        private void Build()
        {
            canvasRoot = new GameObject("PauseCanvas");
            canvasRoot.transform.SetParent(transform, false);

            Canvas canvas = canvasRoot.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasRoot.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            canvasRoot.AddComponent<GraphicRaycaster>();

            RectTransform canvasRect = (RectTransform)canvasRoot.transform;

            RectTransform dim = UIBuilder.NewRect("Dim", canvasRect);
            UIBuilder.Stretch(dim, Vector2.zero, Vector2.zero);
            dim.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);

            RectTransform panel = UIBuilder.CreatePanel(canvasRect, "Panel",
                new Vector2(500f, 360f), Vector2.zero, UIBuilder.Hex("#101826E6"));

            RectTransform title = UIBuilder.NewRect("Title", panel);
            UIBuilder.Place(title, new Vector2(500f, 90f), new Vector2(0f, 110f));
            UIBuilder.CreateText(title, "PAUSED", 60f, TMPro.TextAlignmentOptions.Center);

            resumeButton = UIBuilder.CreateButton(panel, "RESUME", new Vector2(0f, 10f), Resume);
            UIBuilder.CreateButton(panel, "QUIT TO MENU", new Vector2(0f, -70f), OnQuitToMenu);
        }
    }
}