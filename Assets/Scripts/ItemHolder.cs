using System;
using RealmGame;
using RealmGame.Event;
using UnityEngine;

public class ItemHolder : MonoBehaviour, IInteractable
{
    private static GameState _gameState;
    
    public void Start()
    {
        if (!_gameState)
        {
            _gameState = GameObject.Find("GameState").GetComponent<GameState>();
        }
    }

    GameObject GetItem()
    {
        return transform.childCount > 0 ? transform.GetChild(0).gameObject : null;
    }

    public virtual void OnInteract(InteractContextParameters p)
    {
        if (GetItem())
        {
            // _gameState.inventory.TryAddItem(GetItem().GetComponent<Item>());
        }
        else
        {
            _gameState.inventory.RemoveItem();
            Item activeItem = _gameState.inventory.activeItem;
            activeItem.transform.SetParent(transform);
            activeItem.gameObject.SetActive(true);
            activeItem.transform.position = transform.position;
        }
    }
}
