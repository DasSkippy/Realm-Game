using UnityEngine;
using RealmGame;
using RealmGame.Event;

public class NewCraftingItemHolders : MonoBehaviour, IInteractable
{
    public bool loaded;
    public string currentItemName;
    public int index;
    NewInventory inventory;
    public GameObject currentItem;
    CraftingStation craftingStation;

    private void Start()
    {
        inventory = FindFirstObjectByType<NewInventory>();
        craftingStation = FindFirstObjectByType<CraftingStation>();
    }

    public void OnInteract(InteractContextParameters p)
    {
        if (!loaded)
            Load();
        else
            UnLoad();
    }

    private void Load()
    {
        if (inventory.activeItem == null)
            return;

        foreach (var item in inventory.pItems)
        {
            if (item.itemName == inventory.activeItem.itemName)
            {
                //Debug.Log("LOADED");
                currentItem = Instantiate(item.gameObject, transform);
                currentItem.GetComponent<PickupItem>().stored = true;
                currentItem.GetComponent<PickupItem>().canGrab = false;
                currentItem.GetComponent<PickupItem>().skipSaveItem = true;
                currentItemName = currentItem.GetComponent<PickupItem>().itemName;
                break;
            }
        }
        loaded = true;
        craftingStation.currentItems.Add(currentItem.GetComponent<PickupItem>());
        inventory.RemoveItem();
        craftingStation.CheckCraft();
    }

    private void UnLoad()
    {
        if (inventory.IsFull())
            return;

        craftingStation.currentItems.Remove(currentItem.GetComponent<PickupItem>());
        inventory.AddItem(currentItemName);
        Destroy(currentItem);
        currentItem = null;
        currentItemName = "";
        loaded = false;
        craftingStation.CheckCraft();
    }

    public void UnloadAll()
    {
        Destroy(currentItem);
        loaded = false;
        currentItem = null;
        currentItemName = "";
    }

    public void LoadFromSave()
    {
        foreach(var item in inventory.pItems)
        {
            if(item.itemName == currentItemName)
            {
                currentItem = Instantiate(item.gameObject, transform);
                currentItem.GetComponent<PickupItem>().stored = true;
                currentItem.GetComponent<PickupItem>().canGrab = false;
                currentItem.GetComponent<PickupItem>().skipSaveItem = true;
                break;
            }
        }
        if (currentItem == null)
            return;
        craftingStation.currentItems.Add(currentItem.GetComponent<PickupItem>());
        craftingStation.CheckCraft();
    }
}
