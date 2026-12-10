using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ChickenOmelette.Core
{
    public static class UIBuilder
    {
        private static Sprite panelSprite;
        private static bool panelLoaded;

        public static Sprite PanelSprite
        {
            get
            {
                if (!panelLoaded)
                {
                    panelLoaded = true;
                    panelSprite = Resources.Load<Sprite>("UI/ui_panel");
                }

                return panelSprite;
            }
        }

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
            if (PanelSprite != null)
            {
                image.sprite = PanelSprite;
                image.type = Image.Type.Sliced;
            }

            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;

            ColorBlock colors = button.colors;
            colors.normalColor = Hex("#22324A");
            colors.highlightedColor = Hex("#33507A");
            colors.selectedColor = Hex("#3E6291");
            colors.pressedColor = Hex("#16212F");
            colors.disabledColor = Hex("#1C1C1C");
            button.colors = colors;
            button.onClick.AddListener(onClick);
            button.onClick.AddListener(() => SfxDirector.Play(Sfx.UiClick, 0.8f));

            TextMeshProUGUI text = CreateText(rect, label, 30f, TextAlignmentOptions.Center);
            text.color = Hex("#E8F1FF");
            return button;
        }
        public static RectTransform CreatePanel(Transform parent, string objectName, Vector2 size,
                                                Vector2 position, Color color)
        {
            RectTransform rect = NewRect(objectName, parent);
            Place(rect, size, position);

            Image image = rect.gameObject.AddComponent<Image>();
            if (PanelSprite != null)
            {
                image.sprite = PanelSprite;
                image.type = Image.Type.Sliced;
            }

            image.color = color;
            return rect;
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