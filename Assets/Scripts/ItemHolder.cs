using RealmGame;
using UnityEngine;

public class ItemHolder : MonoBehaviour, IInteractable
{
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public virtual void OnInteract()
    {
        print("hi");
    }
}
