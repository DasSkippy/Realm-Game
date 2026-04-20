using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    public bool empty = true;
    public List<GameObject> items = new List<GameObject>();
    public List<GameObject> groundItems = new List<GameObject>();
    public string itemInHand;

    public Transform dropPosition;
    public float throwStrength;

    // public InventoryItem[] inventoryItems;

    // TODO move and change to modern input system
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Drop();
        }
    }
    /*
    public void AddItem(GameObject itemOnGround)
    {
        for(int i = 0; i < 4; i++)
        {
            if (inventoryItems[i] == null)
            {
                foreach(GameObject item in items)
                {
                    if(item.name == itemOnGround.name)
                    {
                        itemInHand = item.name;
                        empty = false;
                        item.SetActive(true);
                        Destroy(itemOnGround);
                        break;
                    }
                }
            }
        }
    }
    */

    public void AddItemByName(string name)
    {
        if (empty)
        {
            foreach (GameObject item in items)
            {
                if (item.name == name)
                {
                    itemInHand = item.name;
                    empty = false;
                    item.SetActive(true);
                    break;
                }
            }
        }
    }

    public void RemoveItem()
    {
        if(!empty)
        {
            items.Find(item => item.name == itemInHand).SetActive(false);
            itemInHand = "";
            empty = true;
        }
    }

    private void Drop()
    {
        if(!empty)
        {
            GameObject drop = Instantiate(groundItems.Find(item => item.name == itemInHand), dropPosition.position, Quaternion.identity);
            drop.name = itemInHand;
            drop.GetComponent<Rigidbody>().AddForce(dropPosition.forward * throwStrength, ForceMode.Impulse);
            items.Find(item => item.name == itemInHand).SetActive(false);
            itemInHand = "";
            empty = true;
        }
    }
}
