using UnityEngine;
using UnityEngine.UI;

// Draws lives, gems, score and time on screen
public class HUD : MonoBehaviour
{
    public Image[] hearts;
    public Sprite heartFull;
    public Sprite heartEmpty;
    public Text gemsText;
    public Text scoreText;
    public Text timeText;

    public void Refresh(int lives, int maxLives, int gems, int totalGems, int score)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].gameObject.SetActive(i < maxLives);
            hearts[i].sprite = i < lives ? heartFull : heartEmpty;
        }
        if (gemsText != null) gemsText.text = gems + "/" + totalGems;
        if (scoreText != null) scoreText.text = score.ToString("000000");
    }

    public void SetTime(float seconds)
    {
        if (timeText != null) timeText.text = FormatTime(seconds);
    }

    public static string FormatTime(float seconds)
    {
        int s = Mathf.FloorToInt(seconds);
        return (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
    }
}
