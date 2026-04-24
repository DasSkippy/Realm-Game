using RealmGame;
using RealmGame.Event;
using UnityEngine;

public class Button : MonoBehaviour, IInteractable
{
    private Animator myAnimator;

    private void Start()
    {
        myAnimator = GetComponent<Animator>();
    }
    
    public virtual void OnInteract(InteractContextParameters p)
    {
        myAnimator.SetTrigger("Press");
    }
}
