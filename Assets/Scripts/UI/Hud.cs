using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChickenOmelette.Core
{
    public class Hud : MonoBehaviour
    {
        [SerializeField, Min(10f)] private float fontSize = 40f;
        [Tooltip("Distance of the labels from the screen corners (reference pixels).")]
        [SerializeField] private Vector2 margin = new Vector2(40f, 30f);

        [Header("Icons")]
        [SerializeField] private Sprite lifeIcon;
        [SerializeField] private Sprite missileIcon;
        [SerializeField, Min(8f)] private float iconSize = 56f;
        [SerializeField, Min(0f)] private float iconGap = 8f;
        [Tooltip("Number of missile slots shown. Match the launcher's Max Missiles.")]
        [SerializeField, Min(1)] private int missileSlots = 5;
        [Tooltip("Height of the missile icons above the bottom edge. Leaves room for the food bar below.")]
        [SerializeField] private float missileRowY = 78f;

        private TMP_Text scoreLabel;
        private IconRow lifeRow;
        private IconRow missileRow;
        private TMP_Text powerLabel;
        private TMP_Text roundLabel;

        private int level = 1;
        private int round;

        private void Awake()
        {
            scoreLabel = CreateLabel("Score", new Vector2(0f, 1f), TextAlignmentOptions.TopLeft, "#FFD54F");
            lifeRow = new IconRow(transform, "Lives", new Vector2(1f, 1f), new Vector2(-margin.x, -margin.y), lifeIcon, iconSize, iconGap);
            roundLabel = CreateLabel("Round", new Vector2(0.5f, 1f), TextAlignmentOptions.Top, "#FFFFFF");
            missileRow = new IconRow(transform, "Missiles", new Vector2(0f, 0f), new Vector2(margin.x, missileRowY), missileIcon, iconSize, iconGap);
            powerLabel = CreateLabel("Power", new Vector2(1f, 0f), TextAlignmentOptions.BottomRight, "#B9F6CA");

            ShowScore(0);
            ShowLives(0, 0);
            ShowMissiles(0);
            ShowPower(1);
            ShowRound();
        }

        private void OnEnable()
        {
            GameEvents.ScoreChanged += ShowScore;
            GameEvents.LivesChanged += ShowLives;
            GameEvents.MissileCountChanged += ShowMissiles;
            GameEvents.PowerLevelChanged += ShowPower;
            GameEvents.LevelStarted += OnLevelStarted;
            GameEvents.RoundStarted += OnRoundStarted;
        }

        private void OnDisable()
        {
            GameEvents.ScoreChanged -= ShowScore;
            GameEvents.LivesChanged -= ShowLives;
            GameEvents.MissileCountChanged -= ShowMissiles;
            GameEvents.PowerLevelChanged -= ShowPower;
            GameEvents.LevelStarted -= OnLevelStarted;
            GameEvents.RoundStarted -= OnRoundStarted;
        }

        private void ShowScore(int score)
        {
            scoreLabel.text = $"SCORE {score:000000}";
        }

        private void ShowLives(int current, int max)
        {
            lifeRow.Set(current, max);
        }

        private void ShowMissiles(int count)
        {
            missileRow.Set(count, missileSlots);
        }

        private void ShowPower(int powerLevel)
        {
            powerLabel.text = $"POWER {powerLevel}";
        }

        private void OnLevelStarted(int levelNumber)
        {
            level = levelNumber;
            round = 0;
            ShowRound();
        }

        private void OnRoundStarted(int levelNumber, int roundNumber)
        {
            level = levelNumber;
            round = roundNumber;
            ShowRound();
        }

        private void ShowRound()
        {
            int total = 0;
            GameManager manager = GameManager.Instance;
            if (manager != null && manager.CurrentLevel != null)
            {
                total = manager.CurrentLevel.RoundCount;
            }

            if (round <= 0 || total <= 0)
            {
                roundLabel.text = $"LEVEL {level}";
            }
            else
            {
                roundLabel.text = $"LEVEL {level}   ROUND {round}/{total}";
            }
        }

        private TMP_Text CreateLabel(string labelName, Vector2 anchor, TextAlignmentOptions alignment, string hexColor)
        {
            GameObject labelObject = new GameObject(labelName, typeof(RectTransform));
            labelObject.transform.SetParent(transform, false);

            RectTransform rect = (RectTransform)labelObject.transform;
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.sizeDelta = new Vector2(700f, 70f);

            float x = anchor.x == 0f ? margin.x : (anchor.x == 1f ? -margin.x : 0f);
            float y = anchor.y == 0f ? margin.y : -margin.y;
            rect.anchoredPosition = new Vector2(x, y);

            TextMeshProUGUI text = labelObject.AddComponent<TextMeshProUGUI>();
            text.fontSize = fontSize;
            text.fontStyle = FontStyles.Bold;
            text.alignment = alignment;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.raycastTarget = false;

            if (ColorUtility.TryParseHtmlString(hexColor, out Color color))
            {
                text.color = color;
            }

            return text;
        }

        private sealed class IconRow
        {
            private readonly RectTransform root;
            private readonly Vector2 corner;
            private readonly Sprite sprite;
            private readonly float size;
            private readonly float gap;
            private readonly List<Image> icons = new List<Image>();

            public IconRow(Transform parent, string rowName, Vector2 corner, Vector2 position,
                           Sprite sprite, float size, float gap)
            {
                this.corner = corner;
                this.sprite = sprite;
                this.size = size;
                this.gap = gap;

                GameObject go = new GameObject(rowName, typeof(RectTransform));
                go.transform.SetParent(parent, false);
                root = (RectTransform)go.transform;
                root.anchorMin = root.anchorMax = root.pivot = corner;
                root.sizeDelta = new Vector2(size, size);
                root.anchoredPosition = position;
            }

            public void Set(int filled, int total)
            {
                while (icons.Count < total)
                {
                    icons.Add(CreateIcon());
                }

                float step = size + gap;
                bool alignRight = corner.x >= 1f;

                for (int i = 0; i < icons.Count; i++)
                {
                    Image icon = icons[i];
                    bool visible = i < total;
                    icon.gameObject.SetActive(visible);
                    if (!visible)
                    {
                        continue;
                    }

                    icon.color = i < filled ? Color.white : new Color(1f, 1f, 1f, 0.2f);
                    float x = alignRight ? -(total - 1 - i) * step : i * step;
                    icon.rectTransform.anchoredPosition = new Vector2(x, 0f);
                }
            }

            private Image CreateIcon()
            {
                GameObject go = new GameObject("Icon", typeof(RectTransform));
                go.transform.SetParent(root, false);

                RectTransform rect = (RectTransform)go.transform;
                rect.anchorMin = rect.anchorMax = rect.pivot = corner;
                rect.sizeDelta = new Vector2(size, size);

                Image image = go.AddComponent<Image>();
                image.sprite = sprite;
                image.preserveAspect = true;
                image.raycastTarget = false;
                return image;
            }
        }
    }
}