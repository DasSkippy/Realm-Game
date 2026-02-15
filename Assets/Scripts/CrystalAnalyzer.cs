using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Unity.Netcode;

[System.Serializable]
public struct CrystalData
{
    public ItemType type;
    public GameObject prefab;
    public GameObject handPrefab;
}
public class CrystalAnalyzer : NetworkBehaviour
{
    public List<CrystalData> crystalTypes = new List<CrystalData>();

    private Inventory inventory;
    private GameManager gameManager; 

    NetworkVariable<bool> loaded = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);
    private NetworkVariable<int> activeCrystalIndex = new NetworkVariable<int>(
        -1, // initial value
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }
    public void Interact(Inventory playerInv)
    {
        Debug.Log("called");
        inventory = playerInv;
        if (!loaded.Value)
        {
            LoadAnalyzer();
        }
        else if (loaded.Value && inventory.isEmpty)
        {
            inventory.AddItem(crystalTypes[activeCrystalIndex.Value].handPrefab);
            EmptyAnalyzer();
        }
        else if (loaded.Value && !inventory.isEmpty)
        {
            gameManager.Title("Crystal Analyzer is full!", Color.red);
        }
    }

    private void LoadAnalyzer()
    {
        int i = 0;
        foreach (CrystalData crystalCurr in crystalTypes)
        {
            if (inventory.isEmpty) break;
            if (inventory.currentItem.GetComponent<ItemInHand>().type == crystalCurr.type)
            {
                LoadAnalyzerServerRpc(i);
                inventory.RemoveItem();
                return;
            }
            i++;
        }
        gameManager.Title("You are not holding a compatible crystal!", Color.red, 18f);
        
    }

    private void EmptyAnalyzer()
    {
        int i = 0;
        foreach (CrystalData crystalCurr in crystalTypes)
        {
            if (crystalCurr.type == crystalTypes[activeCrystalIndex.Value].type)
            {
                EmptyAnalyzerServerRpc(i);
                return;
            }
            i++;
        }

    }

    [ServerRpc(RequireOwnership = false)]
    private void LoadAnalyzerServerRpc(int index)
    {
        loaded.Value = true;
        activeCrystalIndex.Value = index;

        UpdateVisualsClientRpc(index, true); 
    }

    [ServerRpc(RequireOwnership = false)]
    private void EmptyAnalyzerServerRpc(int index)
    {
        loaded.Value = false;
        activeCrystalIndex.Value = -1;

        UpdateVisualsClientRpc(index, false);
    }

    [ClientRpc]
    private void UpdateVisualsClientRpc(int index, bool state)
    {
        crystalTypes[index].prefab.SetActive(state);
        Debug.Log(activeCrystalIndex.Value);
    }
}

