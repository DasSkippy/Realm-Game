using UnityEngine;
using System.Collections;

public class TutorialPrompt : MonoBehaviour
{
    GameObject player;
    private bool promptShown;
    [TextArea]
    public string promptText;
    private float distance;
    public float displayTime;
    TutorialManager tutorialManager;

    private bool showPrompt;

    private void Start()
    {
        distance = 2f;
        player = GameObject.Find("Player");
        tutorialManager = FindFirstObjectByType<TutorialManager>();
    }

    private void Update()
    {
        showPrompt = GameStatus.Instance.showHelp;

        if (showPrompt)
        {
            GetComponent<Outline>().enabled = true;
        }
        else
        {
            GetComponent<Outline>().enabled = false;
        }

        if (!promptShown && Vector3.Distance(player.transform.position, gameObject.transform.position) < distance && showPrompt)
        {
            ShowPrompt();
        }
    }

    private void ShowPrompt()
    {
        promptShown = true;
        tutorialManager.SetText(promptText, displayTime);
        StartCoroutine(ShowingText());
    }

    private IEnumerator ShowingText()
    {
        yield return new WaitForSeconds(displayTime);
        promptShown = false;
    }
}
