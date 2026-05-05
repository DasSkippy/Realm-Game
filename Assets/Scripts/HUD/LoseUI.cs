using UnityEngine;
using UnityEngine.SceneManagement;

public class LoseUI : MonoBehaviour
{
    public void Restart()
    {
        Destroy(GameStatus.Instance.gameObject);
        SceneManager.LoadScene("Lab");
    }

    public void MainMenu()
    {
        Destroy(GameStatus.Instance.gameObject);
        SceneManager.LoadScene("Main Menu");
    }
}
