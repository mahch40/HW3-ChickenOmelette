using UnityEngine;

namespace ChickenOmelette.Core
{
    public class VfxDirector : MonoBehaviour
    {
        public static VfxDirector Instance { get; private set; }

        [SerializeField] private GameObject featherBurst;
        [SerializeField] private GameObject eggBurst;
        [SerializeField] private GameObject missileBurst;

        private void Awake()
        {
            Instance = this;

            if (featherBurst != null) PoolManager.Prewarm(featherBurst, 8);
            if (eggBurst != null) PoolManager.Prewarm(eggBurst, 6);
            if (missileBurst != null) PoolManager.Prewarm(missileBurst, 3);
        }

        private void OnEnable()
        {
            GameEvents.EnemyKilled += OnEnemyKilled;
        }

        private void OnDisable()
        {
            GameEvents.EnemyKilled -= OnEnemyKilled;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void OnEnemyKilled(Vector3 position, int scoreValue)
        {
            Feathers(position);
        }

        public static void Feathers(Vector3 position)
        {
            Play(Instance != null ? Instance.featherBurst : null, position);
        }

        public static void EggBreak(Vector3 position)
        {
            Play(Instance != null ? Instance.eggBurst : null, position);
        }

        public static void MissileBurst(Vector3 position)
        {
            Play(Instance != null ? Instance.missileBurst : null, position);
        }

        private static void Play(GameObject prefab, Vector3 position)
        {
            if (prefab == null)
            {
                return;
            }

            PoolManager.Spawn(prefab, position, Quaternion.identity);
        }
    }
}