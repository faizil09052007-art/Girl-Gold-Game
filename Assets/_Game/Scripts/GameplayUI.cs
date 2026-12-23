using UnityEngine;
using UnityEngine.UI;

namespace CityAdventure
{
    public class GameplayUI : MonoBehaviour
    {
        [Header("Coin UI")]
        [SerializeField] private Text coinText;

        [Header("Health UI")]
        [SerializeField] private Slider healthSlider;
        [SerializeField] private Text healthPercentageText;
        [SerializeField] private Image healthFillImage;
        [SerializeField] private Color healthHighColor = new Color(0.2f, 0.85f, 0.3f);
        [SerializeField] private Color healthMidColor = new Color(0.95f, 0.75f, 0.1f);
        [SerializeField] private Color healthLowColor = new Color(0.9f, 0.2f, 0.2f);

        [Header("Objective")]
        [SerializeField] private Text objectiveText;

        [Header("Enemy Proximity Alert")]
        [SerializeField] private GameObject enemyWarningPanel;
        [SerializeField] private Text enemyWarningText;
        [SerializeField] private float warningDistanceThreshold = 18f;

        [Header("Damage Screen Flash")]
        [SerializeField] private Image damageFlashOverlay;
        [SerializeField] private float flashDuration = 0.35f;

        [Header("Pause Button")]
        [SerializeField] private Button pauseButton;

        private EnemyAI enemyAI;
        private float flashTimer;

        private void Start()
        {
            if (pauseButton != null)
            {
                pauseButton.onClick.AddListener(OnPauseClicked);
            }

            if (CoinManager.Instance != null)
            {
                CoinManager.Instance.OnCoinsUpdated += UpdateCoinDisplay;
                UpdateCoinDisplay(CoinManager.Instance.CollectedCoins, CoinManager.Instance.TargetCoins);
            }

            PlayerHealth playerHealth = FindFirstObjectByType<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.OnHealthChanged += UpdateHealthDisplay;
                UpdateHealthDisplay(playerHealth.CurrentHealth, playerHealth.MaxHealth);
            }

            if (enemyAI == null)
            {
                enemyAI = FindFirstObjectByType<EnemyAI>();
            }

            if (damageFlashOverlay != null)
            {
                Color c = damageFlashOverlay.color;
                c.a = 0f;
                damageFlashOverlay.color = c;
            }

            if (objectiveText != null)
            {
                objectiveText.text = "OBJECTIVE: Collect 25 Gold Coins & Evade Enemy!";
            }
        }

        private void OnDestroy()
        {
            if (CoinManager.Instance != null)
            {
                CoinManager.Instance.OnCoinsUpdated -= UpdateCoinDisplay;
            }

            PlayerHealth playerHealth = FindFirstObjectByType<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.OnHealthChanged -= UpdateHealthDisplay;
            }
        }

        private void Update()
        {
            UpdateEnemyWarning();
            UpdateDamageFlash();
        }

        public void UpdateCoinDisplay(int current, int target)
        {
            if (coinText != null)
            {
                coinText.text = $"COINS: {current} / {target}";
            }
        }

        public void UpdateHealthDisplay(int current, int max)
        {
            float ratio = max > 0 ? (float)current / max : 0f;

            if (healthSlider != null)
            {
                healthSlider.value = ratio;
            }

            if (healthPercentageText != null)
            {
                healthPercentageText.text = $"HEALTH: {current}%";
            }

            if (healthFillImage != null)
            {
                if (ratio > 0.5f)
                    healthFillImage.color = Color.Lerp(healthMidColor, healthHighColor, (ratio - 0.5f) * 2f);
                else
                    healthFillImage.color = Color.Lerp(healthLowColor, healthMidColor, ratio * 2f);
            }

            if (current < max)
            {
                TriggerDamageFlash();
            }
        }

        private void UpdateEnemyWarning()
        {
            if (enemyWarningPanel == null) return;

            if (enemyAI == null)
            {
                enemyAI = FindFirstObjectByType<EnemyAI>();
                if (enemyAI == null) return;
            }

            float dist = enemyAI.DistanceToPlayer;
            bool shouldWarn = dist <= warningDistanceThreshold && enemyAI.IsChasing;

            if (enemyWarningPanel.activeSelf != shouldWarn)
            {
                enemyWarningPanel.SetActive(shouldWarn);
            }

            if (shouldWarn && enemyWarningText != null)
            {
                float pulse = 0.6f + Mathf.PingPong(Time.time * 4f, 0.4f);
                enemyWarningText.color = new Color(1f, 0.2f, 0.2f, pulse);
                enemyWarningText.text = $"[!] WARNING: ENEMY CLOSE ({Mathf.RoundToInt(dist)}m)!";
            }
        }

        private void TriggerDamageFlash()
        {
            flashTimer = flashDuration;
        }

        private void UpdateDamageFlash()
        {
            if (damageFlashOverlay == null) return;

            if (flashTimer > 0f)
            {
                flashTimer -= Time.deltaTime;
                float alpha = (flashTimer / flashDuration) * 0.45f;
                Color c = damageFlashOverlay.color;
                c.a = alpha;
                damageFlashOverlay.color = c;
            }
        }

        private void OnPauseClicked()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayButtonClick();
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.PauseGame();
            }
        }

        public void BindUI(
            Text cText, Slider hSlider, Text hPercentText, Image hFill,
            Text objText, GameObject warnPanel, Text warnText,
            Image flashImg, Button pBtn)
        {
            coinText = cText;
            healthSlider = hSlider;
            healthPercentageText = hPercentText;
            healthFillImage = hFill;
            objectiveText = objText;
            enemyWarningPanel = warnPanel;
            enemyWarningText = warnText;
            damageFlashOverlay = flashImg;
            pauseButton = pBtn;
        }
    }
}
