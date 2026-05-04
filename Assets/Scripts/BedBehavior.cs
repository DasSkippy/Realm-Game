using UnityEngine;
using RealmGame;
using RealmGame.Event;

public class BedBehavior : MonoBehaviour, IInteractable
{
    public QuotaMachineBehavior quotaMachine;
    public GameObject myCamera;
    public Transform sleepPos;
    public int minHungerDrain, maxHungerDrain;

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

    public void Awaken()
    {
        FindFirstObjectByType<HealthHunger>().AddHunger(-Random.Range(minHungerDrain, maxHungerDrain));
    }
}
