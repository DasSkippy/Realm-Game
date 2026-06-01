using System;
using System.Collections;
using System.Collections.Generic;
using RealmGame;
using RealmGame.Event;
using UnityEngine;

public class PickupItem : MonoBehaviour, IInteractable
{
    public GameObject player;
    public GameObject prompt;

    public bool stored;
    public bool canGrab = true;
    private Rigidbody rb;
    public bool skipSaveItem;

    private static GameState _gameState;

    public string itemName;

    public void Start()
    {
        if(GetComponent<Rigidbody>())
            rb = GetComponent<Rigidbody>();

        if (!_gameState)
        {
            _gameState = GameObject.Find("GameState").GetComponent<GameState>();
        }
    }

    private void Update()
    {
        if(rb != null)
        {
            if (stored)
                rb.isKinematic = true;
            else
                rb.isKinematic = false;
        }
    }

    public virtual void OnInteract(InteractContextParameters p)
    {
        if(canGrab)
        {
            var param = (InteractWithPickupItemContextParameters) p;

            if (_gameState.inventory.activeItem && _gameState.inventory.activeItem.itemName is "backpack" or "large_backpack")
            {
                _gameState.inventory.activeItem.gameObject.GetComponent<Backpack>().TryAddToBag(param.Item);
                return;
            } 
            _gameState.inventory.AddItemFromPickup(param.Item);
        }
    }

    public void SetActive(bool value)
    {
        gameObject.SetActive(value);
    }

    private void OpenPrompt()
    {
        prompt.SetActive(true);
    }

    private void ClosePrompt()
    {
        prompt.SetActive(false);
    }
}
