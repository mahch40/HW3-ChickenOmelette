using UnityEngine;

namespace ChickenOmelette.Core
{
    [RequireComponent(typeof(ParticleSystem))]
    public class PooledParticles : MonoBehaviour, IPoolable
    {
        [SerializeField] private ParticleSystem system;

        private void Awake()
        {
            if (system == null)
            {
                system = GetComponent<ParticleSystem>();
            }
        }

        public void OnSpawn()
        {
            system.Clear(true);
            system.Play(true);
        }

        public void OnDespawn()
        {
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}