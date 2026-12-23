using System;
using UnityEngine;

namespace CityAdventure
{
    public class PlayerHealth : MonoBehaviour
    {
        [Header("Health Settings")]
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private int currentHealth = 100;
        [SerializeField] private float invulnerabilityDuration = 1.2f;

        [Header("Visual Feedback")]
        [SerializeField] private Renderer[] characterRenderers;
        [SerializeField] private float blinkInterval = 0.12f;

        public event Action<int, int> OnHealthChanged;
        public event Action<DamageSource> OnPlayerDied;

        private float invulnerabilityTimer;
        private bool isInvulnerable;
        private bool isDead;

        public int CurrentHealth => currentHealth;
        public int MaxHealth => maxHealth;
        public bool IsDead => isDead;
        public bool IsInvulnerable => isInvulnerable;

        private void Start()
        {
            currentHealth = maxHealth;
            if (characterRenderers == null || characterRenderers.Length == 0)
            {
                characterRenderers = GetComponentsInChildren<Renderer>();
            }
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        private void Update()
        {
            if (isInvulnerable)
            {
                invulnerabilityTimer -= Time.deltaTime;
                HandleBlinkVisual();

                if (invulnerabilityTimer <= 0f)
                {
                    isInvulnerable = false;
                    SetRenderersVisible(true);
                }
            }
        }

        public bool TakeDamage(int amount, DamageSource source)
        {
            if (isDead) return false;
            if (isInvulnerable && source == DamageSource.Obstacle) return false;

            currentHealth = Mathf.Clamp(currentHealth - amount, 0, maxHealth);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            if (currentHealth <= 0)
            {
                Die(source);
                return true;
            }

            // Apply invulnerability for non-lethal hits
            isInvulnerable = true;
            invulnerabilityTimer = invulnerabilityDuration;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayObstacleDamage();
            }

            return true;
        }

        public void InstantKill(DamageSource source = DamageSource.Enemy)
        {
            if (isDead) return;

            currentHealth = 0;
            OnHealthChanged?.Invoke(0, maxHealth);
            Die(source);
        }

        private void Die(DamageSource source)
        {
            if (isDead) return;
            isDead = true;
            isInvulnerable = false;
            SetRenderersVisible(true);

            // Play death animation
            PlayerAnimationController animCtrl = GetComponentInChildren<PlayerAnimationController>();
            if (animCtrl != null)
            {
                animCtrl.TriggerDeath();
            }

            // Disable player control
            PlayerController playerCtrl = GetComponent<PlayerController>();
            if (playerCtrl != null)
            {
                playerCtrl.CanMove = false;
            }

            // Audio & Game state
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayGameOver();
            }

            OnPlayerDied?.Invoke(source);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.TriggerGameOver();
            }
        }

        public void ResetHealth()
        {
            currentHealth = maxHealth;
            isDead = false;
            isInvulnerable = false;
            invulnerabilityTimer = 0f;
            SetRenderersVisible(true);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        private void HandleBlinkVisual()
        {
            if (characterRenderers == null || characterRenderers.Length == 0) return;
            bool visible = Mathf.Repeat(invulnerabilityTimer, blinkInterval * 2f) > blinkInterval;
            SetRenderersVisible(visible);
        }

        private void SetRenderersVisible(bool visible)
        {
            if (characterRenderers == null) return;
            for (int i = 0; i < characterRenderers.Length; i++)
            {
                if (characterRenderers[i] != null)
                {
                    characterRenderers[i].enabled = visible;
                }
            }
        }

        public void SetRenderers(Renderer[] renderers)
        {
            characterRenderers = renderers;
        }
    }
}
