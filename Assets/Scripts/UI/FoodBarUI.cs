using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChickenOmelette.Core
{
    public class FoodBarUI : MonoBehaviour
    {
        [SerializeField] private Vector2 size = new Vector2(420f, 28f);
        [Tooltip("Distance from the bottom of the screen (reference pixels).")]
        [SerializeField] private float bottomOffset = 30f;
        [Tooltip("Distance from the left edge of the screen (reference pixels).")]
        [SerializeField] private float leftOffset = 40f;
        [SerializeField, Min(0.1f)] private float smoothing = 10f;

        private RectTransform fill;
        private Image fillImage;
        private TMP_Text label;
        private Color normalColor;
        private Color fullColor;
        private float target;
        private float shown;
        private bool full;

        private void Awake()
        {
            normalColor = Hex("#FF9800");
            fullColor = Hex("#FFD54F");

            GameObject root = new GameObject("FoodBar", typeof(RectTransform));
            root.transform.SetParent(transform, false);
            RectTransform rootRect = (RectTransform)root.transform;
            rootRect.anchorMin = rootRect.anchorMax = Vector2.zero;
            rootRect.pivot = Vector2.zero;
            rootRect.anchoredPosition = new Vector2(leftOffset, bottomOffset);
            rootRect.sizeDelta = size;

            CreateImage("Back", rootRect, "#1A1A1A", 0f);
            fill = CreateImage("Fill", rootRect, "#FF9800", 4f);
            fill.pivot = new Vector2(0f, 0.5f);
            fillImage = fill.GetComponent<Image>();

            GameObject labelObject = new GameObject("Label", typeof(RectTransform));
            labelObject.transform.SetParent(rootRect, false);
            RectTransform labelRect = (RectTransform)labelObject.transform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = labelRect.offsetMax = Vector2.zero;
            TextMeshProUGUI text = labelObject.AddComponent<TextMeshProUGUI>();
            text.fontSize = 20f;
            text.fontStyle = FontStyles.Bold;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            text.color = Color.white;
            text.text = "FOOD";
            label = text;
        }

        private void OnEnable()
        {
            GameEvents.FoodProgressChanged += OnProgress;
        }

        private void OnDisable()
        {
            GameEvents.FoodProgressChanged -= OnProgress;
        }

        private void Update()
        {
            shown = Mathf.Lerp(shown, target, 1f - Mathf.Exp(-smoothing * Time.unscaledDeltaTime));
            fill.localScale = new Vector3(shown, 1f, 1f);
            fillImage.color = full
                ? Color.Lerp(normalColor, fullColor, Mathf.PingPong(Time.unscaledTime * 3f, 1f))
                : normalColor;
        }

        private void OnProgress(int current, int capacity)
        {
            target = capacity <= 0 ? 0f : Mathf.Clamp01((float)current / capacity);
            full = capacity > 0 && current >= capacity;
            label.text = full ? "FOOD FULL" : "FOOD";
        }

        private static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out Color color) ? color : Color.white;
        }

        private static RectTransform CreateImage(string objectName, RectTransform parent, string hex, float inset)
        {
            GameObject go = new GameObject(objectName, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(inset, inset);
            rect.offsetMax = new Vector2(-inset, -inset);

            Image image = go.AddComponent<Image>();
            image.raycastTarget = false;
            image.color = Hex(hex);
            return rect;
        }
    }
}