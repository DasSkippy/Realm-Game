using UnityEngine;
using TMPro;
using RealmGame;
using System.Collections.Generic;
using RealmGame.Event;

public class QuotaMachineBehavior : MonoBehaviour, IInteractable
{   
    public TextMeshProUGUI myText;
    private NewInventory inventory;
    public Dictionary<string, int> maxQuota = new Dictionary<string, int>();
    public Dictionary<string, int> curQuota = new Dictionary<string, int>()
    {
        {"Wood", 0},
        {"Stone", 0},
        {"Plastic", 0},
        {"Metal", 0},
        {"Electronics", 0},
        {"Gems", 0}
    };

    private void Start()
    {
        if(!GameStatus.Instance.hasLoaded)
            SetQuota();
        
        SetDisplay();
        inventory = FindFirstObjectByType<NewInventory>();
    }

    private void Update()
    {
        SetBlank();
    }

    private void SetQuota()
    {
        int day = GameStatus.Instance.day;
        maxQuota.Add("Wood", Random.Range(0, 10 + (day * 2)));
        maxQuota.Add("Stone", Random.Range(0, 10 + (day * 2)));
        maxQuota.Add("Plastic", Random.Range(0, 10 + (day * 2)));
        maxQuota.Add("Metal", Random.Range(0, 7 + (day * 2)));
        maxQuota.Add("Electronics", Random.Range(0, 5 + (day * 2)));
        maxQuota.Add("Gems", Random.Range(0, (day + 1) / 3));
    }

    public void SetDisplay()
    {
        myText.text = "";
        foreach (KeyValuePair<string, int> pair in maxQuota)
        {
            if(pair.Value > 0)
            {
                myText.text += pair.Key + ": " + curQuota[pair.Key] + "/" + pair.Value + "\n \n";
            }
        }
    }

    private void SetBlank()
    {

    }

    public void LoadBin(string itemName)
    {
        switch (itemName)
        {
            case "wood":
                if (curQuota["Wood"] < maxQuota["Wood"])
                {
                    curQuota["Wood"]++;
                    inventory.RemoveItem();
                }
                break;
            case "stone":
                if (curQuota["Stone"] < maxQuota["Stone"])
                {
                    curQuota["Stone"]++;
                    inventory.RemoveItem();
                }
                break;
            case "metal":
                if (curQuota["Metal"] < maxQuota["Metal"])
                {
                    curQuota["Metal"]++;
                    inventory.RemoveItem();
                }
                break;
            case "plastic":
                if (curQuota["Plastic"] < maxQuota["Plastic"])
                {
                    curQuota["Plastic"]++;
                    inventory.RemoveItem();
                }
                break;
            case "electronics":
                if (curQuota["Electronics"] < maxQuota["Electronics"])
                {
                    curQuota["Electronics"]++;
                    inventory.RemoveItem();
                }
                break;
            case "gem":
                if (curQuota["Gems"] < maxQuota["Gems"])
                {
                    curQuota["Gems"]++;
                    inventory.RemoveItem();
                }
                break;
        }
        SetDisplay();
    }

    public virtual void OnInteract(InteractContextParameters p)
    {
        LoadBin(inventory.activeItem?.itemName);
    }
}
