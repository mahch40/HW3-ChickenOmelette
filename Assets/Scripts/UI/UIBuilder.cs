using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ChickenOmelette.Core
{
    public static class UIBuilder
    {
        public static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out Color color) ? color : Color.white;
        }

        public static RectTransform NewRect(string objectName, Transform parent)
        {
            GameObject go = new GameObject(objectName, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        public static void Place(RectTransform rect, Vector2 size, Vector2 position)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
        }

        public static void Stretch(RectTransform rect, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }

        public static TextMeshProUGUI CreateText(RectTransform parent, string text, float size,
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

        public static Button CreateButton(RectTransform parent, string label, Vector2 position, UnityAction onClick)
        {
            RectTransform rect = NewRect(label + " Button", parent);
            Place(rect, new Vector2(360f, 64f), position);

            Image image = rect.gameObject.AddComponent<Image>();
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;

            ColorBlock colors = button.colors;
            colors.normalColor = Hex("#2E3B4E");
            colors.highlightedColor = Hex("#3F5573");
            colors.selectedColor = Hex("#4F6A91");
            colors.pressedColor = Hex("#1B2430");
            colors.disabledColor = Hex("#262626");
            button.colors = colors;
            button.onClick.AddListener(onClick);

            CreateText(rect, label, 30f, TextAlignmentOptions.Center);
            return button;
        }

        public static GameObject CreateOverlayCanvas(Transform parent, string canvasName, int sortingOrder)
        {
            GameObject root = new GameObject(canvasName);
            root.transform.SetParent(parent, false);

            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;

            CanvasScaler scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            root.AddComponent<GraphicRaycaster>();
            return root;
        }
    }
}