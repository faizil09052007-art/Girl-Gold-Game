using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CityAdventure
{
    public class MainMenuUI : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button instructionsButton;
        [SerializeField] private Button quitButton;

        [Header("Panels")]
        [SerializeField] private InstructionsUI instructionsPanel;

        private void Start()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (playButton != null)
                playButton.onClick.AddListener(OnPlayClicked);

            if (instructionsButton != null)
                instructionsButton.onClick.AddListener(OnInstructionsClicked);

            if (quitButton != null)
                quitButton.onClick.AddListener(OnQuitClicked);

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayMenuMusic();
            }
        }

        private void OnPlayClicked()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayButtonClick();

            SceneManager.LoadScene("GameScene");
        }

        private void OnInstructionsClicked()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayButtonClick();

            if (instructionsPanel != null)
            {
                instructionsPanel.Show();
            }
        }

        private void OnQuitClicked()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayButtonClick();

            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        public void Bind(Button play, Button instructions, Button quit, InstructionsUI instrPanel)
        {
            playButton = play;
            instructionsButton = instructions;
            quitButton = quit;
            instructionsPanel = instrPanel;
        }
    }
}
