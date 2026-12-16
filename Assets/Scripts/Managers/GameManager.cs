using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private InputReader inputReader;
    [SerializeField] private AudioMixerController mixerController;

    // broadcast events
    [SerializeField] private IntEvent onHealthChanged;
    [SerializeField] private GameEvent onGameStarted;
    [SerializeField] private GameEvent onGamePaused;
    [SerializeField] private GameEvent onGameResumed;
    [SerializeField] private GameEvent onGameOver;

    // listen events
    [SerializeField] private GameEvent onPlayerDamaged;

    [SerializeField] private int startingHealth = 100;

    public GameState CurrentState { get; private set; }

    private int currentHealth;

    // reset time scale and menu state
    private void Awake()
    {
        Time.timeScale = 1f;
        CurrentState = GameState.MainMenu;
    }

    // apply saved audio volume settings
    private void Start()
    {
        if (inputReader != null) inputReader.EnableUI();

        if (mixerController != null)
        {
            mixerController.SetMasterVolume(PlayerPrefs.GetFloat("MasterVolume", 1f));
            mixerController.SetSFXVolume(PlayerPrefs.GetFloat("SFXVolume", 1f));
            mixerController.SetMusicVolume(PlayerPrefs.GetFloat("MusicVolume", 1f));
        }
    }

    // subscribe to game events
    private void OnEnable()
    {
        if (inputReader != null) inputReader.PauseEvent += TogglePause;
        if (onPlayerDamaged != null) onPlayerDamaged.Raised += HandlePlayerDamaged;
    }

    // unsubscribe from game events
    private void OnDisable()
    {
        if (inputReader != null) inputReader.PauseEvent -= TogglePause;
        if (onPlayerDamaged != null) onPlayerDamaged.Raised -= HandlePlayerDamaged;
    }

    // begin active gameplay session
    public void StartGame()
    {
        currentHealth = startingHealth;
        CurrentState = GameState.Playing;
        Time.timeScale = 1f;

        if (inputReader != null) inputReader.EnableGameplay();

        onHealthChanged?.Raise(currentHealth);
        onGameStarted?.Raise();
    }

    // toggle between playing and paused states
    public void TogglePause()
    {
        if (CurrentState == GameState.Playing)
        {
            CurrentState = GameState.Paused;
            Time.timeScale = 0f;
            if (inputReader != null) inputReader.EnableUI();
            onGamePaused?.Raise();
        }
        else if (CurrentState == GameState.Paused)
        {
            ResumeGame();
        }
    }

    // resume gameplay from pause
    public void ResumeGame()
    {
        CurrentState = GameState.Playing;
        Time.timeScale = 1f;
        if (inputReader != null) inputReader.EnableGameplay();
        onGameResumed?.Raise();
    }

    // reduce player health or end game
    private void HandlePlayerDamaged()
    {
        if (CurrentState != GameState.Playing) return;

        currentHealth -= 10;
        onHealthChanged?.Raise(Mathf.Max(0, currentHealth));

        if (currentHealth <= 0)
            TriggerGameOver();
    }

    // enter game over state
    public void TriggerGameOver()
    {
        CurrentState = GameState.GameOver;
        Time.timeScale = 0f;
        if (inputReader != null) inputReader.EnableUI();
        onGameOver?.Raise();
    }

    // reload active scene cleanly
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // exit standalone build
    public void QuitGame()
    {
        Application.Quit();
    }
}