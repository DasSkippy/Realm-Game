using UnityEngine;
using TMPro;
using System.Collections;

public class TimerBehavior : MonoBehaviour
{
    int startingMinute = 20;
    int startingSecond = 0;
    int currentMinute;
    int currentSecond;

    TextMeshProUGUI myText;
    bool stop;

    private void Start()
    {
        myText = GetComponent<TextMeshProUGUI>();
        StartCoroutine(Tick());
    }

    private void Update()
    {
        myText.text = startingMinute.ToString("D2") + ":" + startingSecond.ToString("D2");  
    }

    IEnumerator Tick()
    {
        if(startingSecond < 0 && startingMinute > 0)
        {
            startingSecond = 59;
            startingMinute--;
        } else if (startingSecond == 0 && startingMinute == 0)
        {
            TimesUp();
        }
        yield return new WaitForSeconds(1f);

        if (!stop)
        {
            startingSecond--;
            StartCoroutine(Tick());
        }
    }

    private void TimesUp()
    {
        Debug.Log("Times up");
        stop = true;
    }
}
