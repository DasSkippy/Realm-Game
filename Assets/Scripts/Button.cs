using UnityEngine;

public class Button : MonoBehaviour
{
    private Animator myAnimator;

    private void Start()
    {
        myAnimator = GetComponent<Animator>();
    }

    public void PressButton()
    {
        myAnimator.SetTrigger("Press");
    }
}
