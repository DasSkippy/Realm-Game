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
        if (hasItem && !_gameState.inventory.IsFull())
        {
            _gameState.inventory.AddItem(itemStored.GetComponent<PickupItem>().itemName);
            RemoveItem();
        }
        else if (_gameState.inventory.activeItem != null && !hasItem)
        {
            foreach (PickupItem pickupItem in _gameState.inventory.pItems)
            {
                if (pickupItem.itemName == _gameState.inventory.activeItem.itemName)
                {
                    _gameState.inventory.RemoveItem();
                    itemToStore = pickupItem.gameObject;
                    break;
                }
            }
            itemStored = Instantiate(itemToStore, transform.position, Quaternion.identity);
            itemStored.GetComponent<Rigidbody>().isKinematic = true;
            hasItem = true;
        }
    }

    private void RemoveItem()
    {
        Destroy(itemStored);
        hasItem = false;
    }
}
