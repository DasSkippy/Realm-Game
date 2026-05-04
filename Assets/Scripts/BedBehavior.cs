using UnityEngine;
using RealmGame;
using RealmGame.Event;

public class BedBehavior : MonoBehaviour, IInteractable
{
    public QuotaMachineBehavior quotaMachine;
    public GameObject myCamera;
    public Transform sleepPos;

    public void OnInteract(InteractContextParameters p)
    {
        if (CheckSleep())
            Sleep();
    }

    private bool CheckSleep()
    {
        if(quotaMachine.quotaMet)
            return true;
        else 
            return false;
    }

    private void Sleep()
    {
        myCamera.GetComponent<CameraHolder>().Sleep(sleepPos);
    }
}
