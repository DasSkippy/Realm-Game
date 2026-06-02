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
    public string sceneName;
    public int index;
}

public class CrystalAnalyzer : MonoBehaviour, IInteractable
{
    public List<Crystal> crystals = new List<Crystal>();
    private NewInventory inventory;
    private GameManager gameManager; 
    private PortalDoor portalDoor;

    public Crystal activeCrystal = null;
    public bool loaded = false;

    private void Start()
    {
        inventory = FindFirstObjectByType<NewInventory>();
        gameManager = FindFirstObjectByType<GameManager>();
        portalDoor = GetComponent<PortalDoor>();
    }

    public virtual void OnInteract(InteractContextParameters p)
    {
        Debug.Log("HELLLOOO!!");
        if (!loaded)
        {
            LoadAnalyzer(inventory.activeItem?.itemName);
        }
        else if (loaded && !inventory.IsFull())
        {
            //inventory.AddItem(activeCrystal.crystalName);
            portalDoor.StartAnim();
        }
        else if (loaded && inventory.IsFull())
        {
            gameManager.Title("Inventory is full!", Color.red);
        }
    }

    private void LoadAnalyzer(string crystalName)
    {
        foreach (Crystal crystal in crystals)
        {
            if (crystalName == crystal.crystalName)
            {
                crystal.crystalObj.SetActive(true);
                loaded = true;
                inventory.RemoveItem();
                activeCrystal = crystal;
                portalDoor.StartAnim();
                return;
            }
        }
        gameManager.Title("You are not holding a compatible crystal!", Color.red);
    }

    public void LoadAnalyzerFromGS(string crystalName)
    {
        foreach (Crystal crystal in crystals)
        {
            if (crystalName == crystal.crystalName)
            {
                crystal.crystalObj.SetActive(true);
                loaded = true;
                activeCrystal = crystal;
                portalDoor.LoadSave();
                return;
            }
        }
    }

    public void EmptyAnalyzer()
    {
        foreach (Crystal crystal in crystals)
        {
            if (crystal.crystalName == activeCrystal.crystalName)
            {
                inventory.AddItem(activeCrystal.crystalName);
                crystal.crystalObj.SetActive(false);
                loaded = false;
                activeCrystal = null;
                return;
            }
        }
    }

    public string GetScene()
    {
        return activeCrystal.sceneName;
    }
}

