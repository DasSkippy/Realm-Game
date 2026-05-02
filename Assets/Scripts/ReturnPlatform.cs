using UnityEngine;
using RealmGame;
using RealmGame.Event;
using UnityEngine.SceneManagement;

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
        SceneManager.LoadScene("Lab");
    }
}
