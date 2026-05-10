using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[System.Serializable]
public class Recipes
{
    public string itemName;
    public List<PickupItem> requiredMaterials = new List<PickupItem>();
    public PickupItem craftedItem;
}

public class CraftingStation : MonoBehaviour
{
    //public List<Recipes> lockedRecipes = new List<Recipes>();
    public List<Recipes> unlockedRecipes = new List<Recipes>();
    public List<PickupItem> currentItems = new List<PickupItem>();
    private Recipes itemToCraft;

    public GameObject hammer;
    public int correctItems;
    public Transform craftedItemLoc;

    public List<NewCraftingItemHolders> craftingHolders = new List<NewCraftingItemHolders>();

    private void Start()
    {
        unlockedRecipes = GameStatus.Instance.blueprints;
    }

    public void CheckCraft()
    {
        List<PickupItem> itemsToCheck = new List<PickupItem>(currentItems);
        foreach (Recipes recipe in unlockedRecipes)
        {
            correctItems = 0;
            if (recipe.requiredMaterials.Count != itemsToCheck.Count)
            {
                RemovePrompt();
                continue;
            }
            for(int i = 0; i < recipe.requiredMaterials.Count; i++)
            {
                for(int j = 0; j < itemsToCheck.Count; j++)
                {
                    if (itemsToCheck[j] == null)
                        continue;

                    if (itemsToCheck[j].itemName == recipe.requiredMaterials[i].itemName)
                    {
                        itemsToCheck[j] = null;
                        correctItems++;
                        break;
                    }
                }
            }
            if(correctItems == recipe.requiredMaterials.Count)
            {
                itemToCraft = recipe;
                PromptCraft();
                break;
            }
        }
    }

    private void PromptCraft()
    {
        Debug.Log("prompt");
        hammer.SetActive(true);
    }

    private void RemovePrompt()
    {
        Debug.Log("remove prompt");
        hammer.SetActive(false);
    }

    public void Craft()
    {
        hammer.SetActive(false);
        foreach (var craftingHolder in craftingHolders)
        {
            if(craftingHolder.currentItem != null)
            {
                craftingHolder.UnloadAll();
            }
        }
        GameObject drop = Instantiate(itemToCraft.craftedItem.gameObject, craftedItemLoc);
        drop.GetComponent<PickupItem>().stored = true;
        currentItems.Clear();
    }
}
