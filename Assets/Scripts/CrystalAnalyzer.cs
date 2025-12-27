using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class CrystalAnalyzer : MonoBehaviour
{
    public List<GameObject> crystals = new List<GameObject>();
    private Inventory inventory;
    private GameManager gameManager; 

    private GameObject activeCrystal;
    private bool loaded = false;

    private void Start()
    {
        inventory = FindFirstObjectByType<Inventory>();
        gameManager = FindFirstObjectByType<GameManager>();
    }
    public void Interact()
    {
        if (!loaded)
        {
            LoadAnalyzer();
        }
        else if (loaded && inventory.isEmpty)
        {
            inventory.AddItem(activeCrystal);
            EmptyAnalyzer();
        }
        else if (loaded && !inventory.isEmpty)
        {
            gameManager.Title("Crystal Analyzer is full!", Color.red);
        }
    }

    private void LoadAnalyzer()
    {
        foreach (GameObject crystal in crystals)
        {
            if (inventory.currentItem == crystal)
            {
                crystal.SetActive(true);
                loaded = true;
                inventory.RemoveItem();
                activeCrystal = crystal;
                return;
            }
        }
        gameManager.Title("You are not holding a compatible crystal!", Color.red);
    }

    private void EmptyAnalyzer()
    {
        foreach (GameObject crystal in crystals)
        {
            if (crystal == activeCrystal)
            {
                crystal.SetActive(false);
                loaded = false;
                activeCrystal = null;
                return;
            }
        }
    }
}

