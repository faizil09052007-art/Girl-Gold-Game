using UnityEngine;
using UnityEngine.UI;

namespace CityAdventure
{
    public class WinScreenUI : MonoBehaviour
    {
        [Header("Panel Root")]
        [SerializeField] private GameObject panelRoot;

        [Header("Buttons")]
        [SerializeField] private Button playAgainButton;
        [SerializeField] private Button mainMenuButton;

        private void Start()
        {
            if (playAgainButton != null)
                playAgainButton.onClick.AddListener(OnPlayAgainClicked);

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

        private void OnPlayAgainClicked()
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

        public void BindButtons(Button playAgain, Button menu, GameObject root)
        {
            playAgainButton = playAgain;
            mainMenuButton = menu;
            panelRoot = root;
        }
    }
}
