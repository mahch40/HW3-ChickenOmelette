using UnityEngine;

namespace ChickenOmelette.Core
{
    public class CameraShake : MonoBehaviour
    {
        private static CameraShake instance;

        [Tooltip("Offset in world units at full strength.")]
        [SerializeField, Min(0f)] private float maxOffset = 0.6f;
        [Tooltip("How fast the shake wanders. Higher is snappier.")]
        [SerializeField, Min(0.1f)] private float frequency = 9f;
        [Tooltip("Seconds to reach full strength.")]
        [SerializeField, Min(0f)] private float attackSeconds = 0.03f;
        [Tooltip("Fraction of the offset delivered as one sharp punch at the start.")]
        [SerializeField, Range(0f, 1f)] private float punchAmount = 0.65f;
        [Tooltip("How long the punch takes to fade.")]
        [SerializeField, Min(0.01f)] private float punchSeconds = 0.12f;

        private Vector3 origin;
        private float remaining;
        private float duration;
        private float strength;
        private float noiseTime;
        private float elapsed;
        private float punchElapsed;
        private Vector2 punchDirection;

        private void Awake()
        {
            instance = this;
            origin = transform.localPosition;
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }

            transform.localPosition = origin;
        }

        public static void Play(float strength01, float seconds)
        {
            if (instance == null || seconds <= 0f)
            {
                return;
            }

            instance.Begin(strength01, seconds);
        }

        private void Begin(float strength01, float seconds)
        {
            bool fromRest = remaining <= 0f;

            strength = Mathf.Max(strength, Mathf.Clamp01(strength01));
            duration = Mathf.Max(duration, seconds);
            remaining = Mathf.Max(remaining, seconds);

            float angle = Random.value * Mathf.PI * 2f;
            punchDirection = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            punchElapsed = 0f;

            if (fromRest)
            {
                elapsed = 0f;
                noiseTime = 0f;
            }
        }

        private void LateUpdate()
        {
            if (remaining <= 0f)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            remaining -= deltaTime;
            elapsed += deltaTime;
            punchElapsed += deltaTime;

            float attack = SmoothStep(0f, attackSeconds, elapsed);
            float decay = SmoothStep(0f, 1f, duration > 0f ? Mathf.Clamp01(remaining / duration) : 0f);

            noiseTime += deltaTime * frequency;
            float nx = Mathf.Clamp((Mathf.PerlinNoise(noiseTime, 0.37f) * 2f - 1f) * 1.7f, -1f, 1f);
            float ny = Mathf.Clamp((Mathf.PerlinNoise(noiseTime, 9.13f) * 2f - 1f) * 1.7f, -1f, 1f);
            Vector2 wobble = new Vector2(nx, ny) * (maxOffset * strength * attack * decay);

            float punchT = Mathf.Clamp01(punchElapsed / punchSeconds);
            float punchFall = 1f - punchT;
            punchFall *= punchFall;
            Vector2 punch = punchDirection * (maxOffset * strength * punchAmount * punchFall);

            transform.localPosition = origin + (Vector3)(wobble + punch);

            if (remaining <= 0f)
            {
                transform.localPosition = origin;
                strength = 0f;
                duration = 0f;
                elapsed = 0f;
                noiseTime = 0f;
                punchElapsed = 0f;
            }
        }

        private static float SmoothStep(float from, float to, float value)
        {
            if (to <= from)
            {
                return value >= to ? 1f : 0f;
            }

            float t = Mathf.Clamp01((value - from) / (to - from));
            return t * t * (3f - 2f * t);
        }
    }
}