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
        //if(currentItem != null)
        //    Debug.Log(currentItem.name);
    }

    public void AddItem(GameObject itemToAdd)
    {
        if (isEmpty)
        {
            Equip(itemToAdd);
        }
    }

    public void PickupItem(Transform itemPos)
    {
        Debug.Log("Picking up item: " + itemPos.name);
        NetworkObject networkObject = itemPos.GetComponent<NetworkObject>();

        networkObject.TrySetParent(gameObject.transform, false);
        networkObject.transform.localPosition = handPosition.localPosition;
        networkObject.transform.localRotation = handPosition.localRotation;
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
        // Only on local player
        if (!IsLocalPlayer) return;

        currentItem = Instantiate(item);
        currentItem.transform.SetParent(handPosition, false);
        currentItem.transform.localPosition = Vector3.zero;
        currentItem.transform.localRotation = Quaternion.identity;
    }

    private void UnEquip()
    {
        Destroy(handPosition.GetChild(0).gameObject);
        currentItem = null;
    }
}
