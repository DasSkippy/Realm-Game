using UnityEngine;

public class ButtonBehavior : MonoBehaviour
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
