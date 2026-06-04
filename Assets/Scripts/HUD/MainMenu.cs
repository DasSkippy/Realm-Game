using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject optionsUI, mainUI, creditsUI;

    private void Start()
    {
        Time.timeScale = 1.0f;
    }
    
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
        creditsUI.SetActive(false);
        mainUI.SetActive(true);
        optionsUI.SetActive(false);
    }

    public void Credits()
    {
        mainUI.SetActive(false);
        creditsUI.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
