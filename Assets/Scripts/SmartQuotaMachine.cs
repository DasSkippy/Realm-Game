using UnityEngine;
using TMPro;
using RealmGame;
using System.Collections.Generic;
using RealmGame.Event;

[System.Serializable]
public class DailyQuota
{
    public int day;
    public List<QuotaMats> quotaMats = new List<QuotaMats>();
}

[System.Serializable]
public class QuotaMats
{
    public string matName;
    public int minAmount;
    public int maxAmount;
}

public class SmartQuotaMachine : MonoBehaviour, IInteractable
{
    private NewInventory inventory;
    private GameManager gameManager;
    
    public List<DailyQuota> dailyQuota = new List<DailyQuota>();
    public int totalQuota;
    public bool quotaMet;
    public TextMeshProUGUI myText;
    public GameObject myTitle;

    public Dictionary<string, int> maxQuota = new Dictionary<string, int>();
    public Dictionary<string, int> curQuota = new Dictionary<string, int>();

    private void Start()
    {
        if (!GameStatus.Instance.hasLoaded)
        {
            SetQuota();
        }

        inventory = FindFirstObjectByType<NewInventory>();
        gameManager = FindFirstObjectByType<GameManager>();
    }

    public void SetQuota()
    {
        maxQuota.Clear();
        curQuota.Clear();
        foreach(var todaysQuota in dailyQuota[GameStatus.Instance.day - 1].quotaMats)
        {
            maxQuota.Add(todaysQuota.matName, Random.Range(todaysQuota.minAmount, todaysQuota.maxAmount + 1));
            curQuota.Add(todaysQuota.matName, 0);
        }
        SetDisplay();
    }

    public void SetDisplay()
    {
        myTitle.SetActive(true);
        totalQuota = 0;
        myText.text = "";
        foreach (KeyValuePair<string, int> pair in maxQuota)
        {
            if (pair.Value > 0)
            {
                myText.text += pair.Key + ": " + curQuota[pair.Key] + "/" + pair.Value + "\n \n";
                totalQuota++;
            }
        }
    }

    public void LoadBin(string itemName)
    {
        foreach(var quota in maxQuota)
        {
            if (quota.Key == gameManager.FormalizeText(itemName))
            {
                if (curQuota[quota.Key] < quota.Value)
                {
                    curQuota[quota.Key]++;
                    inventory.RemoveItem();
                }
            }
        }
        SetDisplay();
        CheckQuota();
    }

    public virtual void OnInteract(InteractContextParameters p)
    {
        LoadBin(inventory.activeItem?.itemName);
    }

    private void CheckQuota()
    {
        int index = 0;
        foreach (KeyValuePair<string, int> pair in maxQuota)
        {
            if (pair.Value != 0 && pair.Value == curQuota[pair.Key])
            {
                index++;
                //Debug.Log(curQuota[pair.Key] + "/" + pair.Value);
            }
            if (index == totalQuota)
                QuotaMet();
        }
        //Debug.Log(index + "/" +  totalQuota);
    }

    private void QuotaMet()
    {
        myText.text = "QUOTA MET!\n Sleep to next day";
        myTitle.SetActive(false);
        quotaMet = true;
    }
}
