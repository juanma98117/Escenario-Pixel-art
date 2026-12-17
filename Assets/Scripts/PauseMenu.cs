using UnityEngine;
using UnityEngine.SceneManagement;

// Esc opens and closes the pause menu. Gameplay stops with Time.timeScale = 0.
public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject firstButton;

    public static bool IsPaused { get; private set; }

    void Start()
    {
        IsPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    void Update()
    {
        if (IsPaused) MenuUtils.SelectOnKeyboard(firstButton);
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (GameManager.Instance != null && GameManager.Instance.IsOver) return;
        if (IsPaused) Resume(); else Pause();
    }

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        AudioManager.Play(Sound.Pause);
        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicMuffled(true);
        MenuUtils.ClearSelection();
    }

    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        AudioManager.Play(Sound.Click);
        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicMuffled(false);
    }

    public void RestartLevel()
    {
        AudioManager.Play(Sound.Click);
        IsPaused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        AudioManager.Play(Sound.Click);
        IsPaused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneNames.MainMenu);
    }
}
