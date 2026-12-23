using UnityEngine;
using UnityEngine.SceneManagement;

namespace CityAdventure
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("State")]
        [SerializeField] private GameState currentState = GameState.Playing;

        [Header("Scene References")]
        [SerializeField] private PlayerController playerController;
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private ThirdPersonCameraController cameraController;
        [SerializeField] private EnemyAI enemyAI;

        [Header("UI Managers")]
        [SerializeField] private GameplayUI gameplayUI;
        [SerializeField] private PauseMenuUI pauseMenuUI;
        [SerializeField] private WinScreenUI winScreenUI;
        [SerializeField] private GameOverUI gameOverUI;

        [Header("Spawn Points")]
        [SerializeField] private Transform playerSpawnPoint;
        [SerializeField] private Transform enemySpawnPoint;

        private Vector3 defaultPlayerSpawn = new Vector3(0f, 1f, 0f);
        private Quaternion defaultPlayerRot = Quaternion.identity;

        public GameState State => currentState;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            Time.timeScale = 1.0f;
        }

        private void Start()
        {
            FindSceneReferences();

            if (playerSpawnPoint != null)
            {
                defaultPlayerSpawn = playerSpawnPoint.position;
                defaultPlayerRot = playerSpawnPoint.rotation;
            }
            else if (playerController != null)
            {
                defaultPlayerSpawn = playerController.transform.position;
                defaultPlayerRot = playerController.transform.rotation;
            }

            StartGame();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (currentState == GameState.Playing)
                {
                    PauseGame();
                }
                else if (currentState == GameState.Paused)
                {
                    ResumeGame();
                }
            }
        }

        public void FindSceneReferences()
        {
            if (playerController == null) playerController = FindFirstObjectByType<PlayerController>();
            if (playerHealth == null) playerHealth = FindFirstObjectByType<PlayerHealth>();
            if (cameraController == null) cameraController = FindFirstObjectByType<ThirdPersonCameraController>();
            if (enemyAI == null) enemyAI = FindFirstObjectByType<EnemyAI>();

            if (gameplayUI == null) gameplayUI = FindFirstObjectByType<GameplayUI>();
            if (pauseMenuUI == null) pauseMenuUI = FindFirstObjectByType<PauseMenuUI>();
            if (winScreenUI == null) winScreenUI = FindFirstObjectByType<WinScreenUI>();
            if (gameOverUI == null) gameOverUI = FindFirstObjectByType<GameOverUI>();
        }

        public void StartGame()
        {
            currentState = GameState.Playing;
            Time.timeScale = 1.0f;

            if (cameraController != null)
            {
                cameraController.ControlEnabled = true;
                cameraController.SetCursorLock(true);
            }

            if (playerController != null)
            {
                playerController.CanMove = true;
            }

            if (enemyAI != null)
            {
                enemyAI.ResumeAI();
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayGameplayMusic();
            }

            // Close overlay menus
            if (pauseMenuUI != null) pauseMenuUI.Hide();
            if (winScreenUI != null) winScreenUI.Hide();
            if (gameOverUI != null) gameOverUI.Hide();
        }

        public void PauseGame()
        {
            if (currentState != GameState.Playing) return;

            currentState = GameState.Paused;
            Time.timeScale = 0.0f;

            if (cameraController != null)
            {
                cameraController.ControlEnabled = false;
                cameraController.SetCursorLock(false);
            }

            if (pauseMenuUI != null)
            {
                pauseMenuUI.Show();
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PauseMusic();
            }
        }

        public void ResumeGame()
        {
            if (currentState != GameState.Paused) return;

            currentState = GameState.Playing;
            Time.timeScale = 1.0f;

            if (cameraController != null)
            {
                cameraController.ControlEnabled = true;
                cameraController.SetCursorLock(true);
            }

            if (pauseMenuUI != null)
            {
                pauseMenuUI.Hide();
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.ResumeMusic();
            }
        }

        public void TriggerVictory()
        {
            if (currentState == GameState.Victory || currentState == GameState.GameOver) return;

            currentState = GameState.Victory;

            if (playerController != null)
            {
                playerController.CanMove = false;
            }

            PlayerAnimationController animCtrl = playerController != null ? playerController.GetComponentInChildren<PlayerAnimationController>() : null;
            if (animCtrl != null)
            {
                animCtrl.TriggerVictory();
            }

            if (enemyAI != null)
            {
                enemyAI.StopAI();
            }

            if (cameraController != null)
            {
                cameraController.ControlEnabled = false;
                cameraController.SetCursorLock(false);
            }

            if (winScreenUI != null)
            {
                winScreenUI.Show();
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayVictory();
            }
        }

        public void TriggerGameOver()
        {
            if (currentState == GameState.Victory || currentState == GameState.GameOver) return;

            currentState = GameState.GameOver;

            if (playerController != null)
            {
                playerController.CanMove = false;
            }

            if (enemyAI != null)
            {
                enemyAI.StopAI();
            }

            if (cameraController != null)
            {
                cameraController.ControlEnabled = false;
                cameraController.SetCursorLock(false);
            }

            if (gameOverUI != null)
            {
                gameOverUI.Show();
            }
        }

        public void RestartGame()
        {
            Time.timeScale = 1.0f;

            // Reset health
            if (playerHealth != null)
            {
                playerHealth.ResetHealth();
            }

            // Reset animation
            if (playerController != null)
            {
                PlayerAnimationController animCtrl = playerController.GetComponentInChildren<PlayerAnimationController>();
                if (animCtrl != null)
                {
                    animCtrl.ResetAnimation();
                }

                // Respawn player
                playerController.ResetToSpawn(defaultPlayerSpawn, defaultPlayerRot);
            }

            // Reset enemy
            if (enemyAI != null)
            {
                enemyAI.ResetToSpawn();
            }

            // Reset coins
            if (CoinManager.Instance != null)
            {
                CoinManager.Instance.ResetAllCoins();
            }

            // Reset obstacles
            ObstacleDamage[] obstacles = FindObjectsByType<ObstacleDamage>(FindObjectsSortMode.None);
            for (int i = 0; i < obstacles.Length; i++)
            {
                obstacles[i].ResetObstacle();
            }

            // Hide panels
            if (pauseMenuUI != null) pauseMenuUI.Hide();
            if (winScreenUI != null) winScreenUI.Hide();
            if (gameOverUI != null) gameOverUI.Hide();

            // Resume gameplay state
            currentState = GameState.Playing;

            if (cameraController != null)
            {
                cameraController.ControlEnabled = true;
                cameraController.SetCursorLock(true);
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayGameplayMusic();
            }
        }

        public void LoadMainMenu()
        {
            Time.timeScale = 1.0f;
            if (cameraController != null)
            {
                cameraController.SetCursorLock(false);
            }
            SceneManager.LoadScene("MainMenu");
        }

        public void LoadGameScene()
        {
            Time.timeScale = 1.0f;
            SceneManager.LoadScene("GameScene");
        }

        public void QuitGame()
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        public void SetReferences(
            PlayerController pCtrl, PlayerHealth pHealth,
            ThirdPersonCameraController camCtrl, EnemyAI eAI,
            GameplayUI gpUI, PauseMenuUI pmUI, WinScreenUI wsUI, GameOverUI goUI)
        {
            playerController = pCtrl;
            playerHealth = pHealth;
            cameraController = camCtrl;
            enemyAI = eAI;
            gameplayUI = gpUI;
            pauseMenuUI = pmUI;
            winScreenUI = wsUI;
            gameOverUI = goUI;
        }
    }
}
