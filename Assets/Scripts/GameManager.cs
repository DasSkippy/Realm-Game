using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public GameObject inGameUI, pauseMenu;
    private bool paused;

    private void Start()
    {
        QualitySettings.vSyncCount = 0; // turn off VSync
        Application.targetFrameRate = 60;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            Title("Welcome to the Game!", Color.yellow);
            Debug.Log("hello");
        }

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            paused = !paused;
        }

        if (paused)
            Pause();
        else
            Resume();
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
        pauseMenu.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
        paused = false;
    }

    private void Pause()
    {
        pauseMenu.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
        paused = true;
    }
}
