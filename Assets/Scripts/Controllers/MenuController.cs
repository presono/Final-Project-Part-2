using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    // menu panels
    [SerializeField] private GameObject titlePanel;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;

    // first selected buttons for gamepad navigation
    [SerializeField] private GameObject titleFirstButton;
    [SerializeField] private GameObject pauseFirstButton;
    [SerializeField] private GameObject gameOverFirstButton;

    // audio sliders
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider musicSlider;

    // listen events
    [SerializeField] private GameEvent onGameStarted;
    [SerializeField] private GameEvent onGamePaused;
    [SerializeField] private GameEvent onGameResumed;
    [SerializeField] private GameEvent onGameOver;

    // initialize title panel and slider values
    private void Start()
    {
        if (masterSlider != null) masterSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
        if (sfxSlider != null) sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);
        if (musicSlider != null) musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);

        ShowOnly(titlePanel, titleFirstButton);
    }

    // subscribe to menu state events
    private void OnEnable()
    {
        if (onGameStarted != null) onGameStarted.Raised += HandleGameStarted;
        if (onGamePaused != null) onGamePaused.Raised += HandleGamePaused;
        if (onGameResumed != null) onGameResumed.Raised += HandleGameResumed;
        if (onGameOver != null) onGameOver.Raised += HandleGameOver;
    }

    // unsubscribe from menu state events
    private void OnDisable()
    {
        if (onGameStarted != null) onGameStarted.Raised -= HandleGameStarted;
        if (onGamePaused != null) onGamePaused.Raised -= HandleGamePaused;
        if (onGameResumed != null) onGameResumed.Raised -= HandleGameResumed;
        if (onGameOver != null) onGameOver.Raised -= HandleGameOver;
    }

    private void HandleGameStarted() => ShowOnly(hudPanel, null);
    private void HandleGamePaused() => ShowOnly(pausePanel, pauseFirstButton);
    private void HandleGameResumed() => ShowOnly(hudPanel, null);
    private void HandleGameOver() => ShowOnly(gameOverPanel, gameOverFirstButton);

    // save updated slider volume
    public void SaveAudioSettings()
    {
        if (masterSlider != null) PlayerPrefs.SetFloat("MasterVolume", masterSlider.value);
        if (sfxSlider != null) PlayerPrefs.SetFloat("SFXVolume", sfxSlider.value);
        if (musicSlider != null) PlayerPrefs.SetFloat("MusicVolume", musicSlider.value);
        PlayerPrefs.Save();
    }

    // toggle panels and set gamepad focus
    private void ShowOnly(GameObject activePanel, GameObject firstSelected)
    {
        if (titlePanel != null) titlePanel.SetActive(activePanel == titlePanel);
        if (hudPanel != null) hudPanel.SetActive(activePanel == hudPanel);
        if (pausePanel != null) pausePanel.SetActive(activePanel == pausePanel);
        if (gameOverPanel != null) gameOverPanel.SetActive(activePanel == gameOverPanel);

        if (EventSystem.current != null && firstSelected != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelected);
        }
    }
}