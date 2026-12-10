using UnityEngine;

namespace ChickenOmelette.Core
{
    public static class BossPatterns
    {
        // A boss volley can spawn a dozen eggs in one frame; this keeps it to one cluck.
        private const float EggSoundGap = 0.08f;
        private const float EggSoundVolume = 0.85f;

        private static ShipController ship;
        private static float lastEggSoundTime = float.NegativeInfinity;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            ship = null;
            lastEggSoundTime = float.NegativeInfinity;
        }

        public static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out Color color) ? color : Color.white;
        }

        public static Vector3 PlayerPosition(Vector3 fallback)
        {
            if (ship == null)
            {
                ship = Object.FindFirstObjectByType<ShipController>();
            }

            return ship != null ? ship.transform.position : fallback;
        }

        public static void FireEgg(GameObject eggPrefab, Vector3 position, Vector2 direction, float speed)
        {
            GameObject egg = PoolManager.Spawn(eggPrefab, position, Quaternion.identity);
            if (egg.TryGetComponent(out Egg component))
            {
                component.Launch(direction, speed);
            }

            PlayEggSound();
        }

        public static void PlayEggSound()
        {
            if (Time.time - lastEggSoundTime < EggSoundGap)
            {
                return;
            }

            lastEggSoundTime = Time.time;
            SfxDirector.Play(Sfx.EggDrop, EggSoundVolume);
        }

        public static void FireV(GameObject eggPrefab, Vector3 tip, Vector2 direction,
                                 int eggsPerSide, float spacing, float depth, float speed)
        {
            if (eggPrefab == null)
            {
                return;
            }

            direction.Normalize();
            Vector2 side = new Vector2(-direction.y, direction.x);

            for (int k = -eggsPerSide; k <= eggsPerSide; k++)
            {
                Vector2 offset = side * (k * spacing) - direction * (Mathf.Abs(k) * depth);
                FireEgg(eggPrefab, tip + (Vector3)offset, direction, speed);
            }
        }
    }
}