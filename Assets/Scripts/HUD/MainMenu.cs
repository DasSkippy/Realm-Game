using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject optionsUI, mainUI;
    public void Play()
    {
        SceneManager.LoadScene("Lab");
    }

    public void Options()
    {
        mainUI.SetActive(false);
        optionsUI.SetActive(true);
    }

    public void Back()
    {
        mainUI.SetActive(true);
        optionsUI.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
