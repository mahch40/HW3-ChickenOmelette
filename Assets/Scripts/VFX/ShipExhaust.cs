using UnityEngine;

namespace ChickenOmelette.Core
{
    /// <summary>
    /// Ship engine exhaust (PDF: "particle system for the ship's exhaust fire").
    /// Builds the emitter in Awake so the Player prefab needs no authored particle
    /// object, and no two scenes can drift apart. The plume stretches and thickens
    /// with the ship's speed, sits one sorting order behind the hull, and pauses
    /// with the game because it runs on scaled time.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class ShipExhaust : MonoBehaviour
    {
        [Header("Particle")]
        [Tooltip("Usually Art/Materials/ParticleSpark.")]
        [SerializeField] private Material exhaustMaterial;
        [Tooltip("Where the nozzle sits, relative to the hull centre.")]
        [SerializeField] private Vector2 nozzleOffset = new Vector2(0f, -0.74f);
        [Tooltip("Width and height of the nozzle strip in world units.")]
        [SerializeField] private Vector2 nozzleSize = new Vector2(0.17f, 0.02f);
        [SerializeField] private Color hotColor = new Color(1f, 0.88f, 0.52f, 1f);
        [SerializeField] private Color coolColor = new Color(1f, 0.36f, 0.10f, 1f);
        [SerializeField] private Vector2 lifetimeRange = new Vector2(0.16f, 0.32f);
        [SerializeField] private Vector2 sizeRange = new Vector2(0.10f, 0.20f);
        [SerializeField, Min(1)] private int maxParticles = 240;

        [Header("Motion")]
        [SerializeField, Min(0f)] private float idleRate = 38f;
        [Tooltip("Extra emission at full speed, as a fraction of the idle rate.")]
        [SerializeField, Range(0f, 3f)] private float speedRateBoost = 0.9f;
        [SerializeField, Min(0.1f)] private float speedForFullBoost = 9f;
        [SerializeField, Min(0f)] private float idlePlumeSpeed = 1.9f;
        [Tooltip("Extra downward plume velocity per unit of ship speed.")]
        [SerializeField, Min(0f)] private float speedPlumeBoost = 0.45f;
        [SerializeField, Range(0f, 1f)] private float speedSmoothing = 0.25f;

        private ParticleSystem system;
        private ParticleSystem.EmissionModule emission;
        private ParticleSystem.MainModule main;
        private ParticleSystem.VelocityOverLifetimeModule velocity;
        private Vector3 lastPosition;
        private float smoothedSpeed;

        private void Awake()
        {
            Build();
        }

        private void OnDestroy()
        {
            if (system != null)
            {
                Destroy(system.gameObject);
            }
        }

        private void Update()
        {
            if (system == null)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f)
            {
                // Paused: leave the plume frozen where it is.
                return;
            }

            float instantSpeed = (transform.position - lastPosition).magnitude / deltaTime;
            lastPosition = transform.position;
            smoothedSpeed = Mathf.Lerp(smoothedSpeed, instantSpeed, speedSmoothing);

            float t = Mathf.Clamp01(smoothedSpeed / speedForFullBoost);
            emission.rateOverTime = idleRate * (1f + speedRateBoost * t);
            velocity.y = -(idlePlumeSpeed + smoothedSpeed * speedPlumeBoost);
        }

        private void Build()
        {
            GameObject nozzle = new GameObject("Exhaust");
            nozzle.transform.SetParent(transform, false);
            nozzle.transform.localPosition = nozzleOffset;
            nozzle.transform.localRotation = Quaternion.identity;

            system = nozzle.gameObject.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            main = system.main;
            main.duration = 1f;
            main.loop = true;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetimeRange.x, lifetimeRange.y);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.35f);
            main.startSize = new ParticleSystem.MinMaxCurve(sizeRange.x, sizeRange.y);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = new ParticleSystem.MinMaxGradient(hotColor, coolColor);
            main.gravityModifier = 0f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = maxParticles;

            emission = system.emission;
            emission.enabled = true;
            emission.rateOverTime = idleRate;

            ParticleSystem.ShapeModule shape = system.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Rectangle;
            shape.scale = new Vector3(nozzleSize.x, nozzleSize.y, 0.01f);

            velocity = system.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.Local;
            velocity.x = 0f;
            velocity.y = -idlePlumeSpeed;

            ParticleSystem.SizeOverLifetimeModule size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.85f, 1f, 0.05f));

            Gradient fade = new Gradient();
            fade.SetKeys(
                new[]
                {
                    new GradientColorKey(Color.white, 0f),
                    new GradientColorKey(coolColor, 0.55f)
                },
                new[]
                {
                    new GradientAlphaKey(0.95f, 0f),
                    new GradientAlphaKey(0.7f, 0.4f),
                    new GradientAlphaKey(0f, 1f)
                });

            ParticleSystem.ColorOverLifetimeModule color = system.colorOverLifetime;
            color.enabled = true;
            color.color = new ParticleSystem.MinMaxGradient(fade);

            ParticleSystemRenderer renderer = nozzle.GetComponent<ParticleSystemRenderer>();
            if (exhaustMaterial != null)
            {
                renderer.material = exhaustMaterial;
            }

            SpriteRenderer hull = GetComponent<SpriteRenderer>();
            if (hull != null)
            {
                renderer.sortingLayerID = hull.sortingLayerID;
                renderer.sortingOrder = hull.sortingOrder - 1;
            }

            lastPosition = transform.position;
            system.Play();
        }
    }
}