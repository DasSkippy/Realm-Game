using UnityEngine;
using RealmGame;
using RealmGame.Event;
using UnityEngine.SceneManagement;
using System.Collections;

public class ReturnPlatform : MonoBehaviour, IInteractable
{
    private Animator myAnimator;

    void Start()
    {
        myAnimator = GetComponent<Animator>();
        GameStatus.Instance.gameObject.GetComponent<DimensionSave>().LoadDim();
    }

    public void OnInteract(InteractContextParameters p)
    {
        myAnimator.SetTrigger("Press");
        GameStatus.Instance.Save();
        GameStatus.Instance.gameObject.GetComponent<DimensionSave>().SaveDim();
        StartCoroutine(DelayedLoad());
    }

    IEnumerator DelayedLoad()
    {
        GameStatus.Instance.PlayTransitionSound();
        yield return null; // wait 1 frame
        SceneManager.LoadScene("Lab");
    }
}
