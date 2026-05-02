using UnityEngine;
using RealmGame;
using RealmGame.Event;
using UnityEngine.SceneManagement;
using UnityEditor.SearchService;
using System.Collections;

public class ReturnPlatform : MonoBehaviour, IInteractable
{
    private Animator myAnimator;
    private GameStatus gameStatus;

    void Start()
    {
        myAnimator = GetComponent<Animator>();
        gameStatus = FindFirstObjectByType<GameStatus>();

    }

    public void OnInteract(InteractContextParameters p)
    {
        myAnimator.SetTrigger("Press");
        gameStatus.Save();
        StartCoroutine(DelayedLoad());
    }

    IEnumerator DelayedLoad()
    {
        yield return null; // wait 1 frame
        SceneManager.LoadScene("Lab");
    }
}
