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

    private static GameState _gameState;

    public string itemName;

    public void Start()
    {
        if (!_gameState)
        {
            _gameState = GameObject.Find("GameState").GetComponent<GameState>();
        }
    }

    public virtual void OnInteract(InteractContextParameters p)
    {
        var param = (InteractWithPickupItemContextParameters) p;
        _gameState.inventory.AddItemFromPickup(param.Item);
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
