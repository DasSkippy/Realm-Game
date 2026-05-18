using UnityEngine;

public class TutorialPrompt : MonoBehaviour
{
    GameObject player;
    private bool promptShown;
    [TextArea]
    public string promptText;
    private float distance;
    public float displayTime;
    TutorialManager tutorialManager;

    private void Start()
    {
        distance = 2f;
        player = GameObject.Find("Player");
        tutorialManager = FindFirstObjectByType<TutorialManager>();
    }

    private void Update()
    {
        if(!promptShown && Vector3.Distance(player.transform.position, gameObject.transform.position) < distance)
        {
            ShowPrompt();
        }
    }

    private void ShowPrompt()
    {
        promptShown = true;
        tutorialManager.SetText(promptText, displayTime);
    }
}
