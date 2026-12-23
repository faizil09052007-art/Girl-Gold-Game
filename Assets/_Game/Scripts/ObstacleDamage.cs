using UnityEngine;

namespace CityAdventure
{
    public class ObstacleDamage : MonoBehaviour
    {
        [Header("Damage Settings")]
        [SerializeField] private int damageAmount = 20;
        [SerializeField] private float retriggerDelay = 1.3f;

        [Header("Feedback")]
        [SerializeField] private ParticleSystem hitSparks;

        private float lastDamageTime = -10f;

        private void OnTriggerStay(Collider other)
        {
            TryDamage(other);
        }

        private void OnTriggerEnter(Collider other)
        {
            TryDamage(other);
        }

        private void OnCollisionEnter(Collision collision)
        {
            TryDamage(collision.collider);
        }

        private void TryDamage(Collider col)
        {
            if (Time.time - lastDamageTime < retriggerDelay) return;

            PlayerHealth health = col.GetComponent<PlayerHealth>();
            if (health == null)
            {
                health = col.GetComponentInParent<PlayerHealth>();
            }

            if (health != null && !health.IsDead)
            {
                bool damaged = health.TakeDamage(damageAmount, DamageSource.Obstacle);
                if (damaged)
                {
                    lastDamageTime = Time.time;
                    if (hitSparks != null)
                    {
                        hitSparks.Play();
                    }
                }
            }
        }

        public void ResetObstacle()
        {
            lastDamageTime = -10f;
        }
    }
}
