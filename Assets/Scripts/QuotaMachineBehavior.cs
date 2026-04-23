using UnityEngine;
using TMPro;
using RealmGame;

public class QuotaMachineBehavior : MonoBehaviour, IInteractable
{
    private int woodQuota, stoneQuota, metalQuota, plasticQuota, electronicsQuota, gemsQuota;
    private int currWoodQuota, currStoneQuota, currMetalQuota, currPlasticQuota, currElectronicsQuota, currGemsQuota;
    public TextMeshProUGUI woodText, stoneText, metalText, plasticText, electronicsText, gemsText;
    private NewInventory inventory;

    private void Start()
    {
        SetQuota();
        SetDisplay();
        inventory = FindFirstObjectByType<NewInventory>();
    }

    private void SetQuota()
    {
        woodQuota = Random.Range(0, 10);
        stoneQuota = Random.Range(0, 10);
        metalQuota = Random.Range(0, 10);
        plasticQuota = Random.Range(0, 10);
        electronicsQuota = Random.Range(0, 10);
        gemsQuota = Random.Range(0, 5);
    }

    private void SetDisplay()
    {
        woodText.text = "Wood: " + currWoodQuota + "/" + woodQuota;
        stoneText.text = "Stone: " + currStoneQuota + "/" + stoneQuota;
        metalText.text = "Metal: " + currMetalQuota + "/" + metalQuota;
        plasticText.text = "Plastic: " + currPlasticQuota + "/" + plasticQuota;
        electronicsText.text = "Electronics: " + currElectronicsQuota + "/" + electronicsQuota;
        gemsText.text = "Gems: " + currGemsQuota + "/" + gemsQuota;
    }

    public void LoadBin(string itemName)
    {
        switch (itemName)
        {
            case "wood":
                if (currWoodQuota < woodQuota) currWoodQuota++;
                break;
            case "stone":
                if (currStoneQuota < stoneQuota) currStoneQuota++;
                break;
            case "metal":
                if (currMetalQuota < metalQuota) currMetalQuota++;
                break;
            case "plastic":
                if (currPlasticQuota < plasticQuota) currPlasticQuota++;
                break;
            case "electronic":
                if (currElectronicsQuota < electronicsQuota) currElectronicsQuota++;
                break;
            case "gem":
                if (currGemsQuota < gemsQuota) currGemsQuota++;
                break;
        }
        SetDisplay();
    }

    public void OnInteract()
    {
        string itemToAdd;
    }
}
