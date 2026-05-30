using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class DimensionSave : MonoBehaviour
{
    public int currentDimensionIndex;
    private bool[] saved = new bool[10];

    //Pickup Items
    public List<CurPickupItem>[] curPickupItems = new List<CurPickupItem>[10];
    public List<PickupItem> prefabs = new List<PickupItem>();
    private Dictionary<string, PickupItem> prefabLookup;

    private void Awake()
    {
        for (int i = 0; i < curPickupItems.Length; i++)
        {
            curPickupItems[i] = new List<CurPickupItem>();
        }

        prefabLookup = new Dictionary<string, PickupItem>();
        prefabs = FindFirstObjectByType<NewInventory>().pItems;

        foreach (PickupItem prefab in prefabs)
        {
            PickupItem p = prefab;
            if (p != null)
            {
                prefabLookup[p.itemName] = prefab;
            }
        }
    }

    public void LoadDim()
    {
        if (saved[currentDimensionIndex])
        {
            LoadPickupItems();

        }
    }

    public void SaveDim()
    {
        saved[currentDimensionIndex] = true;
        SavePickupItems();
    }

    private void LoadPickupItems()
    {
        foreach (CurPickupItem item in curPickupItems[currentDimensionIndex])
        {
            if (prefabLookup.TryGetValue(item.prefabName, out PickupItem prefab))
            {
                GameObject newItem = Instantiate(prefab.gameObject, item.position, item.rotation);
                newItem.GetComponent<PickupItem>().stored = item.stored;
            }
        }

        curPickupItems[currentDimensionIndex].Clear();
    }

    private void SavePickupItems()
    {
        PickupItem[] findAllItems = FindObjectsByType<PickupItem>(FindObjectsSortMode.None);
        foreach (PickupItem item in findAllItems)
        {
            if (item.skipSaveItem) { continue; }
            CurPickupItem curItem = new CurPickupItem();
            curItem.prefabName = item.itemName;
            curItem.position = item.transform.position;
            curItem.rotation = item.transform.rotation;
            curItem.stored = item.stored;
            curPickupItems[currentDimensionIndex].Add(curItem);
        }
    }
}
