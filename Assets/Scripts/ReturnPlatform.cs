using UnityEngine;
using RealmGame;
using RealmGame.Event;
using UnityEngine.SceneManagement;
using UnityEditor.SearchService;
using System.Collections;

public class ReturnPlatform : MonoBehaviour, IInteractable
{
    private Animator myAnimator;

    void Start()
    {
        myAnimator = GetComponent<Animator>();

    }

    public void OnInteract(InteractContextParameters p)
    {
        myAnimator.SetTrigger("Press");
        GameStatus.Instance.Save();
        StartCoroutine(DelayedLoad());
    }

    IEnumerator DelayedLoad()
    {
        yield return null; // wait 1 frame
        SceneManager.LoadScene("Lab");
    }
}
