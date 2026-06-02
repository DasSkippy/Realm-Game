using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject optionsUI, mainUI;
<<<<<<< Updated upstream
=======
    public GameObject optionsUI, mainUI;

    private void Start()
    {
        Time.timeScale = 1.0f;
    }

>>>>>>> Stashed changes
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
