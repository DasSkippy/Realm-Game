using RealmGame;
using RealmGame.Event;
using UnityEngine;

public class ItemHolder : MonoBehaviour, IInteractable
{
    private static GameState _gameState;

    private GameObject itemStored;

    private bool HasItem => itemStored != null;

    public void Start()
    {
        if (!_gameState)
        {
            _gameState = GameObject.Find("GameState").GetComponent<GameState>();
        }
    }

    public void Update()
    {
        Debug.Log("HasItem: " + HasItem);
    }

    public virtual void OnInteract(InteractContextParameters p)
    {
        // PUT ITEM BACK INTO INVENTORY
        if (HasItem && !_gameState.inventory.full)
        {
            Debug.Log("Removing item from shelf");

            _gameState.inventory.AddItem(
                itemStored.GetComponent<PickupItem>().itemName
            );

            RemoveItem();
        }
        // PLACE ITEM ON SHELF
        else if (!HasItem && _gameState.inventory.activeItem != null)
        {
            Debug.Log("Placing item on shelf");
            PickupItem prefab = new PickupItem();
            foreach(PickupItem item in _gameState.inventory.pItems)
            {
                if(_gameState.inventory.activeItem.itemName == item.itemName)
                {
                    prefab = item;
                    break;
                }
            }

            _gameState.inventory.RemoveItem();

            itemStored = Instantiate(prefab.gameObject, transform);
            itemStored.transform.localPosition = Vector3.zero;
            itemStored.transform.localRotation = Quaternion.identity;

            itemStored.GetComponent<Collider>().enabled = false;
            itemStored.GetComponent<PickupItem>().stored = true;
        }
    }

    private void RemoveItem()
    {
        if (itemStored != null)
        {
            Destroy(itemStored);
            itemStored = null;
        }
    }
}