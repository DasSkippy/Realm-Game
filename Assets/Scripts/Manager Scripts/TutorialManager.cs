using UnityEngine;
using TMPro;
using System.Collections;
using System;

public class TutorialManager : MonoBehaviour
{
    public GameObject quotaMachine, craftingStation, analyzer, button, forestKey, player;
    //UI
    public GameObject tutorialUI;
    public TextMeshProUGUI myText;

    private Coroutine currentCoroutine;

    bool pauseTutorial;

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.T))
        {
            pauseTutorial = !pauseTutorial;
        }

        if(pauseTutorial)
        {
            
        }
    }

    public void StartTutorial()
    {
        SetText("Good Morning Recruit!\n\n" +
            "Here are your tasks for the day:\n" +
            "  - Please ensure all resource quotas are met before time runs out\n" +
            "  - Load keys to explore and loot parallel dimensions\n" +
            "  - You may approach highlighted objects to see tips on how they function\n" +
            "  - Don't Die! :)", 20f);
    }

    private IEnumerator DisplayText(string text, float time)
    {
        Debug.Log("prompt called");
        tutorialUI.SetActive(true);
        myText.text = text;
        yield return new WaitForSeconds(time);
        tutorialUI.SetActive(false);
    }

    public void SetText(string text, float time)
    {
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }

        currentCoroutine = StartCoroutine(DisplayText(text, time));
    }
}
