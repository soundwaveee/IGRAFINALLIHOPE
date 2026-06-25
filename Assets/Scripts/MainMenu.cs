using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
   
    public void PlayGame()
    {
        SceneManager.LoadScene("BrightDay");

    }

   
    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

   
    public void QuitGame()
    {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void Start()
    {
        GameObject playBtn = GameObject.Find("PlayButton");
        if (playBtn != null)
            playBtn.GetComponent<Button>().onClick.AddListener(PlayGame);

        GameObject exitBtn = GameObject.Find("ExitButton");
        if (exitBtn != null)
            exitBtn.GetComponent<Button>().onClick.AddListener(QuitGame);

        GameObject menuBtn = GameObject.Find("MenuButton");
        if (menuBtn != null)
            menuBtn.GetComponent<Button>().onClick.AddListener(GoToMainMenu);
    }
}