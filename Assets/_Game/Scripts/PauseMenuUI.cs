using UnityEngine;
using UnityEngine.UI;

namespace CityAdventure
{
    public class PauseMenuUI : MonoBehaviour
    {
        [Header("Panel Root")]
        [SerializeField] private GameObject panelRoot;

        [Header("Buttons")]
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;

        private void Start()
        {
            if (resumeButton != null)
                resumeButton.onClick.AddListener(OnResumeClicked);

            if (restartButton != null)
                restartButton.onClick.AddListener(OnRestartClicked);

            if (mainMenuButton != null)
                mainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }

        public void Show()
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(true);
            }
            else
            {
                gameObject.SetActive(true);
            }
        }

        public void Hide()
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        private void OnResumeClicked()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayButtonClick();

            if (GameManager.Instance != null)
                GameManager.Instance.ResumeGame();
        }

        private void OnRestartClicked()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayButtonClick();

            if (GameManager.Instance != null)
                GameManager.Instance.RestartGame();
        }

        private void OnMainMenuClicked()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayButtonClick();

            if (GameManager.Instance != null)
                GameManager.Instance.LoadMainMenu();
        }

        public void BindButtons(Button resume, Button restart, Button menu, GameObject root)
        {
            resumeButton = resume;
            restartButton = restart;
            mainMenuButton = menu;
            panelRoot = root;
        }
    }
}
