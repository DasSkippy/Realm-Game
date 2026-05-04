using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using RealmGame;
using RealmGame.Event;

[System.Serializable]
public class Crystal
{
    public GameObject crystalObj;
    public string crystalName;
}

public class CrystalAnalyzer : MonoBehaviour, IInteractable
{
    public List<Crystal> crystals = new List<Crystal>();
    private NewInventory inventory;
    private GameManager gameManager; 

    private string activeCrystal = "";
    private bool loaded = false;

    private void Start()
    {
        inventory = FindFirstObjectByType<NewInventory>();
        gameManager = FindFirstObjectByType<GameManager>();
    }

    public virtual void OnInteract(InteractContextParameters p)
    {
        if (!loaded)
        {
            LoadAnalyzer();
        }
        else if (loaded && !inventory.IsFull())
        {
            inventory.AddItem(activeCrystal);
            EmptyAnalyzer();
        }
        else if (loaded && inventory.IsFull())
        {
            gameManager.Title("Inventory is full!", Color.red);
        }
        Debug.Log("hello");
    }

    private void LoadAnalyzer()
    {
        foreach (Crystal crystal in crystals)
        {
            if (inventory.activeItem.itemName == crystal.crystalName)
            {
                crystal.crystalObj.SetActive(true);
                loaded = true;
                inventory.RemoveItem();
                activeCrystal = crystal.crystalName;
                return;
            }
        }
        gameManager.Title("You are not holding a compatible crystal!", Color.red);
    }

    private void EmptyAnalyzer()
    {
        foreach (Crystal crystal in crystals)
        {
            if (crystal.crystalName == activeCrystal)
            {
                crystal.crystalObj.SetActive(false);
                loaded = false;
                activeCrystal = "";
                return;
            }
        }
    }
}

