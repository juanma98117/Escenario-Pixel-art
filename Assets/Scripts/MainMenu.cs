using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject firstButton;

    void Start()
    {
        Time.timeScale = 1f;
        MenuUtils.ClearSelection();
    }

    void Update()
    {
        MenuUtils.SelectOnKeyboard(firstButton);
    }

    public void Play()
    {
        AudioManager.Play(Sound.Click);
        SceneManager.LoadScene(SceneNames.Level01);
    }

    public void Quit()
    {
        AudioManager.Play(Sound.Click);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
