using UnityEngine;

namespace ChickenOmelette.Core
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Hazard))]
    public class Chicken : MonoBehaviour, IDamageable, IBombable, IPoolable
    {
        [SerializeField, Min(1)] private int maxHealth = 3;
        [SerializeField, Min(0)] private int scoreValue = 10;

        private int health;
        private Animator animator;

        public int PrefabHealth => maxHealth;
        public int Health => health;
        public bool IsAlive => health > 0;

        protected virtual void Awake()
        {
            health = maxHealth;
            animator = GetComponent<Animator>();
        }

        public virtual void OnSpawn()
        {
            health = maxHealth;

            if (animator != null)
            {
                animator.Play(0, 0, Random.value);
                animator.speed = Random.Range(0.9f, 1.1f);
            }
        }

        public virtual void OnDespawn()
        {
        }

        public void Configure(int startingHealth)
        {
            health = Mathf.Max(1, startingHealth);
        }

        public virtual void TakeDamage(int amount)
        {
            if (!IsAlive)
            {
                return;
            }

            health -= amount;
            HitFlash.Play(gameObject);
            SfxDirector.Play(Sfx.ChickenHit, 0.7f);

            if (health <= 0)
            {
                Die();
            }
        }

        public virtual void OnBombed(float bossDamageFraction)
        {
            if (!IsAlive)
            {
                return;
            }

            health = 0;
            Die();
        }

        protected virtual void Die()
        {
            GameEvents.RaiseEnemyKilled(transform.position, scoreValue);
            PoolManager.Despawn(gameObject);
        }
    }
}