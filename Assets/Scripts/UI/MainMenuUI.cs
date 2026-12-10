using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ChickenOmelette.Core
{
    public class MainMenuUI : MonoBehaviour
    {
        [Tooltip("Vertical offset of the whole menu from the screen centre (reference pixels).")]
        [SerializeField] private float panelOffsetY = -60f;

        private Button newGameButton;
        private Button continueButton;
        private TMP_Text continueLabel;

        private void Awake()
        {
            RectTransform panel = UIBuilder.CreatePanel(transform, "Panel",
                new Vector2(700f, 520f), new Vector2(0f, panelOffsetY), UIBuilder.Hex("#101826E6"));

            newGameButton = CreateButton(panel, "NEW GAME", new Vector2(0f, 130f), OnNewGame, out _);
            continueButton = CreateButton(panel, "CONTINUE", new Vector2(0f, 50f), OnContinue, out continueLabel);

            CreateVolumeRow(panel, "MUSIC", new Vector2(0f, -40f), VolumeSettings.Music, v => VolumeSettings.Music = v);
            CreateVolumeRow(panel, "SFX", new Vector2(0f, -100f), VolumeSettings.Sfx, v => VolumeSettings.Sfx = v);

            CreateButton(panel, "QUIT", new Vector2(0f, -190f), OnQuit, out _);

            bool canContinue = GameManager.Instance != null && GameManager.Instance.HasContinue;
            SetContinueEnabled(canContinue);
        }

        private void Start()
        {
            Button first = continueButton.interactable ? continueButton : newGameButton;
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(first.gameObject);
            }
        }

        private void OnDisable()
        {
            VolumeSettings.Save();
        }

        private void SetContinueEnabled(bool enabled)
        {
            continueButton.interactable = enabled;
            continueLabel.color = enabled ? Color.white : new Color(1f, 1f, 1f, 0.35f);
        }

        private void OnNewGame()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartGame();
            }
        }

        private void OnContinue()
        {
            if (GameManager.Instance != null && !GameManager.Instance.ContinueGame())
            {
                SetContinueEnabled(false);
            }
        }

        private void OnQuit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out Color color) ? color : Color.white;
        }

        private static RectTransform NewRect(string objectName, Transform parent)
        {
            GameObject go = new GameObject(objectName, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static void Place(RectTransform rect, Vector2 size, Vector2 position)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
        }

        private static void Stretch(RectTransform rect, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }

        private static TextMeshProUGUI CreateText(RectTransform parent, string text, float size,
                                                  TextAlignmentOptions alignment)
        {
            RectTransform rect = NewRect("Text", parent);
            Stretch(rect, Vector2.zero, Vector2.zero);
            TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = size;
            label.fontStyle = FontStyles.Bold;
            label.alignment = alignment;
            label.color = Color.white;
            label.raycastTarget = false;
            return label;
        }

        private static Button CreateButton(RectTransform parent, string label, Vector2 position,
                                           UnityAction onClick, out TMP_Text labelText)
        {
            RectTransform rect = NewRect(label + " Button", parent);
            Place(rect, new Vector2(360f, 64f), position);

            Image image = rect.gameObject.AddComponent<Image>();
            if (UIBuilder.PanelSprite != null)
            {
                image.sprite = UIBuilder.PanelSprite;
                image.type = Image.Type.Sliced;
            }

            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;

            ColorBlock colors = button.colors;
            colors.normalColor = Hex("#2E3B4E");
            colors.highlightedColor = Hex("#3E4A5A");
            colors.selectedColor = Hex("#6B5320");
            colors.pressedColor = Hex("#1B2430");
            colors.disabledColor = Hex("#262626");
            button.colors = colors;
            button.onClick.AddListener(onClick);
            button.onClick.AddListener(() => SfxDirector.Play(Sfx.UiClick, 0.8f));

            labelText = CreateText(rect, label, 30f, TextAlignmentOptions.Center);
            return button;
        }

        private static void CreateVolumeRow(RectTransform parent, string title, Vector2 position,
                                            float initial, UnityAction<float> onChanged)
        {
            RectTransform row = NewRect(title + " Row", parent);
            Place(row, new Vector2(640f, 48f), position);

            RectTransform titleRect = NewRect("Title", row);
            Place(titleRect, new Vector2(140f, 40f), new Vector2(-250f, 0f));
            CreateText(titleRect, title, 26f, TextAlignmentOptions.Left);

            RectTransform valueRect = NewRect("Value", row);
            Place(valueRect, new Vector2(90f, 40f), new Vector2(270f, 0f));
            TextMeshProUGUI valueText = CreateText(valueRect, "", 24f, TextAlignmentOptions.Right);

            RectTransform sliderRect = NewRect("Slider", row);
            Place(sliderRect, new Vector2(320f, 26f), new Vector2(20f, 0f));
            Slider slider = sliderRect.gameObject.AddComponent<Slider>();

            RectTransform back = NewRect("Background", sliderRect);
            Stretch(back, Vector2.zero, Vector2.zero);
            back.gameObject.AddComponent<Image>().color = Hex("#1A1A1A");

            RectTransform fillArea = NewRect("Fill Area", sliderRect);
            Stretch(fillArea, new Vector2(4f, 4f), new Vector2(-4f, -4f));
            RectTransform fill = NewRect("Fill", fillArea);
            Stretch(fill, Vector2.zero, Vector2.zero);
            fill.gameObject.AddComponent<Image>().color = Hex("#FF9800");

            RectTransform handleArea = NewRect("Handle Slide Area", sliderRect);
            Stretch(handleArea, new Vector2(10f, 0f), new Vector2(-10f, 0f));
            RectTransform handle = NewRect("Handle", handleArea);
            handle.sizeDelta = new Vector2(20f, 0f);
            Image handleImage = handle.gameObject.AddComponent<Image>();
            handleImage.color = Color.white;

            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = handleImage;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = initial;

            valueText.text = Mathf.RoundToInt(initial * 100f) + "%";
            slider.onValueChanged.AddListener(value =>
            {
                valueText.text = Mathf.RoundToInt(value * 100f) + "%";
                onChanged(value);
            });
        }
    }
}