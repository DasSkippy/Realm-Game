using UnityEngine;
using RealmGame;
using RealmGame.Event;

public class Hammer : MonoBehaviour, IInteractable
{
    public CraftingStation craftingStation;
    public void OnInteract(InteractContextParameters p)
    {
        craftingStation.Craft();
    }
}
