using System;
using RealmGame;
using RealmGame.Event;
using UnityEngine;

public class ItemHolder : MonoBehaviour, IInteractable
{
    private static GameState _gameState;
    private GameObject itemToStore, itemStored;
    private bool hasItem;
    
    public void Start()
    {
        if (!_gameState)
        {
            _gameState = GameObject.Find("GameState").GetComponent<GameState>();
        }
    }

    public virtual void OnInteract(InteractContextParameters p)
    {
        if (hasItem && !_gameState.inventory.full)
        {
            Debug.Log("here4");
            _gameState.inventory.AddItem(itemStored.GetComponent<PickupItem>().itemName);
            RemoveItem();
        }
        else if (_gameState.inventory.activeItem != null && !hasItem)
        {
            foreach (PickupItem pickupItem in _gameState.inventory.pItems)
            {
                print("here1");
                if (pickupItem.itemName == _gameState.inventory.activeItem.itemName)
                {
                    print("here2");
                    _gameState.inventory.RemoveItem();
                    itemToStore = pickupItem.gameObject;
                    break;
                }
            }
            itemStored = Instantiate(itemToStore, transform);
            itemStored.GetComponent<Collider>().enabled = false;
            itemStored.GetComponent<PickupItem>().stored = true;
            hasItem = true;
        }
    }

    private void RemoveItem()
    {
        Destroy(itemStored);
        hasItem = false;
    }
}
