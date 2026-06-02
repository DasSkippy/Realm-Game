using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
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

    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
