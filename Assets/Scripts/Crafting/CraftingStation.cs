using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Recipes
{
    public string itemName;
    public List<PickupItem> requiredMaterials = new List<PickupItem>();
    public PickupItem craftedItem;
    public List<MaterialAmount> materialCounts = new List<MaterialAmount>();
}

[System.Serializable]
public class MaterialAmount
{
    public string materialName;
    public int amount;
    public Sprite image;
}

public class CraftingStation : MonoBehaviour
{
    public List<Recipes> unlockedRecipes = new List<Recipes>();
    public List<PickupItem> currentItems = new List<PickupItem>();

    private Recipes itemToCraft;

    public GameObject hammer;
    public Transform craftedItemLoc;

    public List<NewCraftingItemHolders> craftingHolders = new List<NewCraftingItemHolders>();

    public GameObject blueprint;

    private void Start()
    {
        if (GameStatus.Instance != null)
            unlockedRecipes = GameStatus.Instance.blueprints;
    }

    private void Update()
    {
        if (blueprint != null)
            blueprint.SetActive(unlockedRecipes.Count > 0);
    }

    public void CheckCraft()
    {
        itemToCraft = null;
        RemovePrompt();

        foreach (Recipes recipe in unlockedRecipes)
        {
            List<PickupItem> itemsToCheck = new List<PickupItem>(currentItems);
            int correctItems = 0;

            if (recipe.requiredMaterials.Count != itemsToCheck.Count)
                continue;

            for (int i = 0; i < recipe.requiredMaterials.Count; i++)
            {
                for (int j = 0; j < itemsToCheck.Count; j++)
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

            if (correctItems == recipe.requiredMaterials.Count)
            {
                itemToCraft = recipe;
                PromptCraft();
                return;
            }
        }
    }

    private void PromptCraft()
    {
        if (hammer != null)
            hammer.SetActive(true);
    }

    private void RemovePrompt()
    {
        if (hammer != null)
            hammer.SetActive(false);
    }

    public void Craft()
    {
        if (itemToCraft == null)
            return;

        RemovePrompt();

        foreach (var craftingHolder in craftingHolders)
        {
            if (craftingHolder != null && craftingHolder.currentItem != null)
            {
                craftingHolder.UnloadAll();
            }
        }

        GameObject drop = Instantiate(itemToCraft.craftedItem.gameObject, craftedItemLoc);
        drop.GetComponent<PickupItem>().stored = true;

        currentItems.Clear();
        itemToCraft = null;
    }
}