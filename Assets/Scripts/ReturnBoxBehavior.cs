using UnityEngine;
using RealmGame;
using RealmGame.Event;

public class ReturnBoxBehavior : MonoBehaviour, IInteractable
{
    private NewInventory inventory;

    private void Start()
    {
        inventory = FindFirstObjectByType<NewInventory>();
    }

    public void OnInteract(InteractContextParameters p)
    {
        if(inventory.activeItem?.itemName != "backpack")
        {
            foreach (PickupItem item in inventory.pItems)
            {
                if(inventory.activeItem?.itemName == item.itemName)
                {
                    GameStatus.Instance.returnItems.Add(item);
                    Debug.Log("added " + item.itemName);
                    inventory.RemoveItem();
                    break;
                }
            }

        }
    }
}
