using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CityAdventure
{
    public class InstructionsUI : MonoBehaviour
    {
        [Header("Panel Root")]
        [SerializeField] private GameObject panelRoot;

        [Header("Buttons")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button backButton;

        private void Start()
        {
            if (playButton != null)
                playButton.onClick.AddListener(OnPlayClicked);

            if (backButton != null)
                backButton.onClick.AddListener(OnBackClicked);
        }

        public void Show()
        {
            if (panelRoot != null)
                panelRoot.SetActive(true);
            else
                gameObject.SetActive(true);
        }

        public void Hide()
        {
            if (panelRoot != null)
                panelRoot.SetActive(false);
            else
                gameObject.SetActive(false);
        }

        private void OnPlayClicked()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayButtonClick();

            // If in MainMenu, load GameScene
            if (SceneManager.GetActiveScene().name == "MainMenu")
            {
                SceneManager.LoadScene("GameScene");
            }
            else
            {
                Hide();
            }
        }

        private void OnBackClicked()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayButtonClick();

            Hide();
        }

        public void BindButtons(Button play, Button back, GameObject root)
        {
            playButton = play;
            backButton = back;
            panelRoot = root;
        }
    }
}
