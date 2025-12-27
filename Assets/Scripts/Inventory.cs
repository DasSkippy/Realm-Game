using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;
using Unity.Netcode;

public class Inventory : NetworkBehaviour
{
    public bool isEmpty => currentItem == null;
    public GameObject currentItem = null;

    public Transform handPosition;

    public void Update()
    {
        if(currentItem != null)
            Debug.Log(currentItem.name);
    }

    public void AddItem(GameObject itemToAdd)
    {
        if (isEmpty)
        {
            Equip(itemToAdd);
        }
    }

    public void RemoveItem()
    {
        if (!isEmpty)
        {
            UnEquip();
        }
    }

    private void Equip(GameObject item)
    {
        if(!IsOwner) return;

        currentItem = item;
        GameObject itemInHand = Instantiate(item, handPosition);
    }

    private void UnEquip()
    {
        Destroy(handPosition.GetChild(0).gameObject);
        currentItem = null;
    }
}
