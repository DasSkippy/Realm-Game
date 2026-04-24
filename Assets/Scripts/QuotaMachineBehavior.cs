using UnityEngine;
using TMPro;
using RealmGame;
using RealmGame.Event;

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

    private void Update()
    {
        SetBlank();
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

    private void SetBlank()
    {

    }

    public void LoadBin(string itemName)
    {
        switch (itemName)
        {
            case "wood":
                if (currWoodQuota < woodQuota)
                {
                    currWoodQuota++;
                    inventory.RemoveItem();
                }
                break;
            case "stone":
                if (currStoneQuota < stoneQuota)
                {
                    currStoneQuota++;
                    inventory.RemoveItem();
                }
                break;
            case "metal":
                if (currMetalQuota < metalQuota)
                {
                    currMetalQuota++;
                    inventory.RemoveItem();
                }
                break;
            case "plastic":
                if (currPlasticQuota < plasticQuota)
                {
                    currPlasticQuota++;
                    inventory.RemoveItem();
                }
                break;
            case "electronics":
                if (currElectronicsQuota < electronicsQuota)
                {
                    currElectronicsQuota++;
                    inventory.RemoveItem();
                }
                break;
            case "gem":
                if (currGemsQuota < gemsQuota)
                {
                    currGemsQuota++;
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
