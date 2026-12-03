using UnityEngine;

namespace ChickenOmelette.Core
{
    [RequireComponent(typeof(MissileLauncher))]
    public class FoodMeter : MonoBehaviour
    {
        [Tooltip("Food units that fill the bar. A full bar grants one missile.")]
        [SerializeField, Min(1)] private int capacity = 10;

        private MissileLauncher launcher;
        private bool awarding;

        public int Progress { get; private set; }
        public int Capacity => capacity;

        private void Awake()
        {
            launcher = GetComponent<MissileLauncher>();
        }

        private void OnEnable()
        {
            GameEvents.FoodCollected += OnFoodCollected;
            GameEvents.MissileCountChanged += OnMissileCountChanged;
        }

        private void OnDisable()
        {
            GameEvents.FoodCollected -= OnFoodCollected;
            GameEvents.MissileCountChanged -= OnMissileCountChanged;
        }

        private void Start()
        {
            Publish();
        }

        public void SetProgress(int value)
        {
            Progress = Mathf.Clamp(value, 0, capacity);
            TryAward();
        }

        private void OnFoodCollected(int units)
        {
            Progress += units;
            TryAward();
        }

        private void OnMissileCountChanged(int count)
        {
            TryAward();
        }

        private void TryAward()
        {
            if (awarding)
            {
                return;
            }

            awarding = true;
            while (Progress >= capacity && launcher.Count < launcher.MaxMissiles)
            {
                Progress -= capacity;
                launcher.AddMissile();
            }

            Progress = Mathf.Min(Progress, capacity);
            awarding = false;
            Publish();
        }

        private void Publish()
        {
            GameEvents.RaiseFoodProgressChanged(Progress, capacity);
        }
    }
}