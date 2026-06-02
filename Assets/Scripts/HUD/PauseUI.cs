using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseUI : MonoBehaviour
{
    GameManager gameManager;
    private bool helpToggled;
    public TextMeshProUGUI helpText;

    private void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    private void Update()
    {
        if (helpToggled)
            helpText.text = "On";
        else
            helpText.text = "Off";
    }

    public void Resume()
    {
        gameManager.Resume();
    }

    public void Options()
    {
        gameManager.Options();
    }

    public void Help()
    {
        GameStatus.Instance.showHelp = !GameStatus.Instance.showHelp;
        helpToggled = !helpToggled;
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
