using UnityEngine;
using UnityEngine.UI;

namespace CityAdventure
{
    public class GameOverUI : MonoBehaviour
    {
        [Header("Panel Root")]
        [SerializeField] private GameObject panelRoot;

        [Header("Buttons")]
        [SerializeField] private Button retryButton;
        [SerializeField] private Button mainMenuButton;

        private void Start()
        {
            if (retryButton != null)
                retryButton.onClick.AddListener(OnRetryClicked);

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

        private void OnRetryClicked()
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

        public void BindButtons(Button retry, Button menu, GameObject root)
        {
            retryButton = retry;
            mainMenuButton = menu;
            panelRoot = root;
        }
    }
}
