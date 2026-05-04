using UnityEngine;
using TMPro;
using System.Collections;

public class TimerBehavior : MonoBehaviour
{
    int startingMinute = 20;
    int startingSecond = 0;
    public int currentMinute;
    public int currentSecond;
    private GameManager gameManager;

    TextMeshProUGUI myText;
    bool stop;

    private void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        currentMinute = startingMinute;
        currentSecond = startingSecond;
        myText = GetComponent<TextMeshProUGUI>();
        StartCoroutine(Tick());

    }

    private void Update()
    {
        myText.text = currentMinute.ToString("D2") + ":" + currentSecond.ToString("D2");  
    }

    IEnumerator Tick()
    {
        if(currentSecond < 0 && currentMinute > 0)
        {
            currentSecond = 59;
            currentMinute--;
        } else if (currentSecond == 0 && currentMinute == 0)
        {
            TimesUp();
        }
        yield return new WaitForSeconds(1f);

        if (!stop)
        {
            currentSecond--;
            StartCoroutine(Tick());
        }
    }

    private void TimesUp()
    {
        Debug.Log("Times up");
        gameManager.Lose("You Ran Out Of Time!");
        stop = true;
    }

    public void ResetTimer()
    {
        currentMinute = startingMinute;
        currentSecond = startingSecond;
    }
}
