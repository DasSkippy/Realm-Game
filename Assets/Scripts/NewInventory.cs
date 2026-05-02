using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Xml.Serialization;
using RealmGame;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEditor.Progress;

//-------------------------------------------//
// INVENTORY READ ME:
// ===================
// When adding new inventory items you must create a pickup item with the rigidbody and collider,
// give it the pickupItem script, name it accordingly, and tag it as an Item. Then you must add that prefab to the
// "pItems" list on inventory under the main camera component as well as add it to the prefab folder under Assets
//
// Then you must create an item for the inventory to show in the players hand. To do this, add your pickup
// item as a child under inventory. Size and position it as necessary, remove the rigidbody, collider, and
// PickupItem components. Then add an Item script onto it, name it accordingly. Finally add it to the list
// "Items" under the Inventory script
//
// NOTE: naming structure is as follows: All lower case, spaces are underscores
// EXAMPLE: "Can Of Food" is named "can_of_food", "Metal is named "metal"
//-------------------------------------------//

public class NewInventory : MonoBehaviour
{
    public string[] InvItems = new string[4];
    public List<Item> items = new List<Item>();
    public Item activeItem;

    //Drop
    public Transform dropLocation;
    public List<PickupItem> pItems = new List<PickupItem>();
    PickupItem drop;
    public GameObject myPlayer, myPrompt;
    public float throwStrength;

    private string empty = "empty";

    public GameObject HUD;

    private int currentItems = 0;
    private int currentItemNumber = 0;

    public bool full;

    // Start is called before the first frame update
    void Start()
    {
        SetEmpty();
    }

    // Update is called once per frame
    void Update()
    {
        Scroll();

        if (Input.GetKeyDown(KeyCode.Q) && activeItem != null)
        {
            Drop();
        }

        if (Input.GetMouseButtonDown(0))
            Click();

        if (currentItems == 4)
            full = true;
        else if (currentItems < 4)
            full = false;
    }

    private void Click()
    {
        activeItem?.gameObject.GetComponent<IClickable>()?.OnClick();
    }

    private void SetEmpty()
    {
        for (int i = 0; i < 4; i++)
        {
            InvItems[i] = empty;
        }
    }

    private void Scroll()
    {
        if (Input.GetAxis("Mouse ScrollWheel") > 0f)
        {
            HUD.gameObject.GetComponentInChildren<InventoryHUD>().SetNextScrollPos();
            SwitchItemPos();
        }
        if (Input.GetAxis("Mouse ScrollWheel") < 0f)
        {
            HUD.gameObject.GetComponentInChildren<InventoryHUD>().SetNextScrollNeg();
            SwitchItemNeg();
        }
    }

    private void Drop()
    {
        for (int i = 0; i < pItems.Count; i++)
        {
            if (activeItem.itemName == pItems[i].itemName)
            {
                drop = Instantiate(pItems[i], dropLocation.position, dropLocation.rotation);
                drop.GetComponent<Rigidbody>().AddForce(dropLocation.forward * throwStrength, ForceMode.Impulse);
                drop.GetComponent<PickupItem>().player = myPlayer;
                drop.GetComponent<PickupItem>().prompt = myPrompt;
                drop.GetComponent<PickupItem>().SetActive(true);

                RemoveItem();
                break;
            }
        }
    }

    public void RemoveItem()
    {
        print("here3");
        activeItem.gameObject.SetActive(false);
        activeItem = null;
        currentItems--;
        InvItems[currentItemNumber] = empty;
    }

    private void SwitchItemPos()
    {
        currentItemNumber++;
        if (currentItemNumber >= 4)
        {
            currentItemNumber = 0;
        }
        SetActive();
    }

    private void SwitchItemNeg()
    {
        currentItemNumber--;
        if (currentItemNumber < 0)
        {
            currentItemNumber = 3;
        }
        SetActive();
    }

    public void SetActiveHotbar(int index)
    {
        currentItemNumber = index;
        SetActive();
    }

    private void SetActive()
    {
        if (activeItem != null)
        {
            activeItem.gameObject.SetActive(false);
        }
        HUD.gameObject.GetComponentInChildren<InventoryHUD>().Highlight(currentItemNumber);

        if (InvItems[currentItemNumber] != empty)
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].itemName == InvItems[currentItemNumber])
                {
                    activeItem = items[i];
                    activeItem.gameObject.SetActive(true);
                    break;
                }
            }
        } else
        {
            activeItem = null;
        }
    }

    public void AddItemFromPickup(PickupItem i)
    {
        //print(i.itemName);
        bool result = AddItem(i.itemName);

        if (result)
        {
            Destroy(i.gameObject);
        }
    }

    public bool AddItem(string itemName)
    {
        if (full)
        {
            return false;
        }

        //print("not full");
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].itemName == itemName)
            {
                //UnlockedItems.Add(LockedItems[i]);
                currentItems++;
                //LockedItems.RemoveAt(i);
                for (int j = 0; j < 4; j++)
                {
                    if (InvItems[j] == "empty")
                    {
                        InvItems[j] = itemName;
                        currentItemNumber = j;
                        break;
                    }
                }
                SetActive();
                return true;
            }
        }
        return false;
    }

    //For loading
    public void LoadInventory(string[] items)
    {
        foreach (string item in items)
        {
            AddItem(item);
        }
    }
}
