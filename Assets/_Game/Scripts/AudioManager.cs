using UnityEngine;

namespace CityAdventure
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource footstepSource;

        [Header("Music Clips")]
        [SerializeField] private AudioClip bgmMenu;
        [SerializeField] private AudioClip bgmGameplay;

        [Header("SFX Clips")]
        [SerializeField] private AudioClip sfxButtonClick;
        [SerializeField] private AudioClip sfxCoinPickup;
        [SerializeField] private AudioClip sfxObstacleDamage;
        [SerializeField] private AudioClip sfxEnemyWarning;
        [SerializeField] private AudioClip sfxGameOver;
        [SerializeField] private AudioClip sfxVictory;
        [SerializeField] private AudioClip sfxJump;
        [SerializeField] private AudioClip sfxFootstep;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            EnsureAudioSources();
        }

        private void EnsureAudioSources()
        {
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.playOnAwake = false;
                musicSource.volume = 0.55f;
            }

            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
                sfxSource.volume = 0.85f;
            }

            if (footstepSource == null)
            {
                footstepSource = gameObject.AddComponent<AudioSource>();
                footstepSource.loop = false;
                footstepSource.playOnAwake = false;
                footstepSource.volume = 0.4f;
            }
        }

        public void PlayMenuMusic()
        {
            EnsureAudioSources();
            if (bgmMenu == null) return;
            if (musicSource.clip == bgmMenu && musicSource.isPlaying) return;

            musicSource.clip = bgmMenu;
            musicSource.loop = true;
            musicSource.volume = 0.55f;
            musicSource.Play();
        }

        public void PlayGameplayMusic()
        {
            EnsureAudioSources();
            if (bgmGameplay == null) return;
            if (musicSource.clip == bgmGameplay && musicSource.isPlaying) return;

            musicSource.clip = bgmGameplay;
            musicSource.loop = true;
            musicSource.volume = 0.5f;
            musicSource.Play();
        }

        public void StopMusic()
        {
            if (musicSource != null && musicSource.isPlaying)
            {
                musicSource.Stop();
            }
        }

        public void PauseMusic()
        {
            if (musicSource != null && musicSource.isPlaying)
            {
                musicSource.Pause();
            }
        }

        public void ResumeMusic()
        {
            if (musicSource != null && !musicSource.isPlaying)
            {
                musicSource.UnPause();
            }
        }

        public void PlayButtonClick()
        {
            PlaySFX(sfxButtonClick, 0.7f, 1f);
        }

        public void PlayCoinPickup()
        {
            float pitch = Random.Range(0.95f, 1.08f);
            PlaySFX(sfxCoinPickup, 0.85f, pitch);
        }

        public void PlayObstacleDamage()
        {
            PlaySFX(sfxObstacleDamage, 0.95f, 1f);
        }

        public void PlayEnemyWarning()
        {
            PlaySFX(sfxEnemyWarning, 0.8f, 1f);
        }

        public void PlayGameOver()
        {
            StopMusic();
            PlaySFX(sfxGameOver, 1.0f, 1f);
        }

        public void PlayVictory()
        {
            StopMusic();
            PlaySFX(sfxVictory, 1.0f, 1f);
        }

        public void PlayJump()
        {
            PlaySFX(sfxJump, 0.65f, Random.Range(0.95f, 1.05f));
        }

        public void PlayFootstep()
        {
            if (sfxFootstep == null) return;
            EnsureAudioSources();
            footstepSource.pitch = Random.Range(0.9f, 1.15f);
            footstepSource.PlayOneShot(sfxFootstep, 0.35f);
        }

        private void PlaySFX(AudioClip clip, float volume = 1f, float pitch = 1f)
        {
            if (clip == null) return;
            EnsureAudioSources();
            sfxSource.pitch = pitch;
            sfxSource.PlayOneShot(clip, volume);
        }

        public void SetAudioClips(
            AudioClip menuMusic, AudioClip gameMusic,
            AudioClip btnClick, AudioClip coinPick,
            AudioClip obsDmg, AudioClip enemyWarn,
            AudioClip gameOver, AudioClip victory,
            AudioClip jump, AudioClip step)
        {
            bgmMenu = menuMusic;
            bgmGameplay = gameMusic;
            sfxButtonClick = btnClick;
            sfxCoinPickup = coinPick;
            sfxObstacleDamage = obsDmg;
            sfxEnemyWarning = enemyWarn;
            sfxGameOver = gameOver;
            sfxVictory = victory;
            sfxJump = jump;
            sfxFootstep = step;
        }
    }
}
