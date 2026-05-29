using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseUI : MonoBehaviour
{
    GameManager gameManager;

    private void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    public void Resume()
    {
        gameManager.Resume();
    }

    public void Options()
    {
        gameManager.Options();
    }

    public void OptionsBack()
    {
        gameManager.ExitOptions();
    }

    public void MainMenu()
    {
        Destroy(GameStatus.Instance.gameObject);
        SceneManager.LoadScene("Main Menu");
    }
}
