using UnityEngine;
using UnityEngine.UI;

// Lives, gems, score and time. Also decides when the level is won or lost.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Rules")]
    public int maxLives = 3;
    public int pointsPerGem = 100;
    public int pointsPerLife = 200;
    public int finishBonus = 500;
    public float parTime = 60f;      // seconds; finishing faster gives extra points

    [Header("UI")]
    public HUD hud;
    public GameObject levelCompletePanel;
    public GameObject gameOverPanel;
    public Text resultText;
    public GameObject levelCompleteFirstButton;
    public GameObject gameOverFirstButton;

    public int Lives { get; private set; }
    public int Gems { get; private set; }
    public int TotalGems { get; private set; }
    public int Score { get; private set; }
    public float ElapsedTime { get; private set; }
    public bool IsOver { get; private set; }

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        Lives = maxLives;
        TotalGems = Gem.InScene; // every gem registers itself in Awake
        if (levelCompletePanel != null) levelCompletePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        RefreshHUD();
    }

    void Update()
    {
        if (IsOver)
        {
            // Lets the keyboard reach the buttons of the end-of-level panels
            bool won = levelCompletePanel != null && levelCompletePanel.activeSelf;
            MenuUtils.SelectOnKeyboard(won ? levelCompleteFirstButton : gameOverFirstButton);
            return;
        }
        ElapsedTime += Time.deltaTime; // stops by itself while paused (timeScale = 0)
        if (hud != null) hud.SetTime(ElapsedTime);
    }

    public void CollectGem()
    {
        if (IsOver) return;
        Gems++;
        Score += pointsPerGem;
        AudioManager.Play(Sound.Gem);
        RefreshHUD();
    }

    // Returns false when that was the last life
    public bool LoseLife()
    {
        if (IsOver) return false;
        Lives--;
        RefreshHUD();
        if (Lives <= 0)
        {
            GameOver();
            return false;
        }
        AudioManager.Play(Sound.Hurt);
        return true;
    }

    public void CompleteLevel()
    {
        if (IsOver) return;
        IsOver = true;

        int timeBonus = Mathf.Max(0, Mathf.RoundToInt((parTime - ElapsedTime) * 10f));
        Score += finishBonus + timeBonus + Lives * pointsPerLife;
        RefreshHUD();

        if (resultText != null)
            resultText.text =
                "Gemas: " + Gems + "/" + TotalGems + "\n" +
                "Tiempo: " + HUD.FormatTime(ElapsedTime) + "\n" +
                "Vidas: " + Lives + "\n\n" +
                "Puntuación: " + Score;

        EndGame(levelCompletePanel, levelCompleteFirstButton, Sound.Victory);
    }

    void GameOver()
    {
        IsOver = true;
        EndGame(gameOverPanel, gameOverFirstButton, Sound.GameOver);
    }

    void EndGame(GameObject panel, GameObject firstButton, Sound sound)
    {
        Time.timeScale = 0f;
        if (AudioManager.Instance != null) AudioManager.Instance.StopMusic();
        AudioManager.Play(sound);
        if (panel != null) panel.SetActive(true);
        MenuUtils.ClearSelection();
    }

    void RefreshHUD()
    {
        if (hud != null) hud.Refresh(Lives, maxLives, Gems, TotalGems, Score);
    }
}
