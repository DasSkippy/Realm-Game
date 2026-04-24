using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI titleText;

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
}
