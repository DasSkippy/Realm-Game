using UnityEngine;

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

    }

    public void MainMenu()
    {
        Application.Quit();
    }
}
