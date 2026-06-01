using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;
using System.Globalization;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public GameObject inGameUI, pauseMenu, loseMenu, optionsMenu;
    public bool paused, stopGame, inOptions;

    private void Start()
    {
        QualitySettings.vSyncCount = 0; // turn off VSync
        Application.targetFrameRate = 60;
        StartCoroutine(DelayedLoad());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            Title("Welcome to the Game!", Color.yellow);
        }

        if(Input.GetKeyDown(KeyCode.Escape) && !stopGame)
        {
            paused = !paused;
        }

        if (paused && !stopGame && !inOptions)
        {
            Pause();
        }
        else if (!paused && !stopGame)
        {
            Resume();
        }
    }

    IEnumerator DelayedLoad()
    {
        yield return null; // wait 1 frame

        GameStatus.Instance.Load();
        if(SceneManager.GetActiveScene().name == "Lab")
        {
            GameStatus.Instance.LoadLab();
        }
    }

    public void Title(string title, Color color, float size = 36f, float time = 3f)
    {
        titleText.text = title;
        titleText.color = color;
        titleText.fontSize = size;
        titleText.gameObject.SetActive(true);
        StartCoroutine(HideTitleAfterDelay(time));
    }

    private IEnumerator HideTitleAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        titleText.gameObject.SetActive(false);
    }

    public void Resume()
    {
        GameStatus.Instance.stopControl = false;
        pauseMenu.SetActive(false);
        optionsMenu.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
        paused = false;
        inOptions = false;
    }

    public void Options()
    {
        inOptions = true;
        optionsMenu.SetActive(true);
        pauseMenu.SetActive(false);
    }

    public void ExitOptions()
    {
        inOptions = false;
        optionsMenu.SetActive(false);
        pauseMenu.SetActive(true);
    }

    private void Pause()
    {
        GameStatus.Instance.stopControl = true;
        pauseMenu.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
        paused = true;
    }

    public void Lose(string text)
    {
        stopGame = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
        loseMenu.transform.Find("Lose Text").GetComponent<TextMeshProUGUI>().text = text;
        loseMenu.SetActive(true);
    }

    public void NextDay()
    {
        GameStatus.Instance.NextDay();
    }

    public string FormalizeText(string text)
    {
        if (text == null)
            return "";
        string[] words = text.Split('_');

        for (int i = 0; i < words.Length; i++)
        {
            words[i] = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(words[i]);
        }

        string finalName = string.Join(" ", words);
        return finalName;
    }
}
