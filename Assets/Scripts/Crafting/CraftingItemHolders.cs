using UnityEngine;
using System.Collections.Generic;
using RealmGame;
using RealmGame.Event;

[System.Serializable]
public class ItemSection
{
    public string itemName;
    public Transform section;
    public bool loaded;
}

public class CraftingItemHolders : MonoBehaviour, IInteractable
{
    public List<ItemSection> itemSections = new List<ItemSection>();
    public NewInventory inventory;

    public void OnInteract(InteractContextParameters p)
    {
        LoadNextSection();
    }

    private void LoadNextSection()
    {
        if (inventory.activeItem == null)
            return;
        foreach(var section in itemSections)
        {
            if(!section.loaded)
            {
                section.itemName = inventory.activeItem.itemName;
                foreach(var item in inventory.pItems)
                {
                    if(item.itemName == section.itemName)
                    {
                        GameObject drop = Instantiate(item.gameObject, section.section);
                        drop.GetComponent<PickupItem>().stored = true;
                        drop.GetComponent<PickupItem>().canGrab = false;
                        break;
                    }
                }
                section.loaded = true;
                inventory.RemoveItem();
            }
        }
    }
}
