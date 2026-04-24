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
// give it the pickupItem script, and name it accordingly. Then you must add that prefab to the
// "pItems" list on inventory under the main camera component as well as add it to the prefab folder under Assets
//
// Then you must create an item for the inventory to show in the players hand. To do this, add your pickup
// item as a child under inventory. Size and position it as necessary, remove the rigidbody, collider, and
// PickupItem components. Then add an Item script onto it, name it accordingly. Finally add it to the list
// "Items" under the Inventory script
//
//-------------------------------------------//

public class NewInventory : MonoBehaviour
{
    // C style memory fart array
    private InventoryEntry[] _data = new InventoryEntry[4];
    private int _nextOpenSlot = 0;
    
    private string[] InvItems = new string[4];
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
    public Transform parentTransform;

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

        if (currentItems == 4)
            full = true;
        else if (currentItems < 4)
            full = false;
    }
    
    // Shoutout LateUpdate
    private void LateUpdate()
    {
        if (!activeItem) return;
        
        activeItem.transform.localPosition = Vector3.zero;
    }

    private void SetEmpty()
    {
        for (int i = 0; i < 4; i++)
        {
            InvItems[i] = empty;
            _data[i] = null;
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
        activeItem.gameObject.SetActive(false);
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
        }
    }

    // Returns entry found or null
    private InventoryEntry AddIfFound(InventoryEntry entry)
    {
        // Don't even bother if not stackable
        if (!entry.Item.isStackable || IsEmpty()) return null;
        
        print($"stacked: {entry.Item.itemName}");
        foreach (InventoryEntry e in _data)
        {
            if (e == null) continue;
            if (entry.Item.itemName == e.Item.itemName)
            {
                e.Amount++;
                return e;
            }
        }

        return null;
    }

    // Circular array goat loop
    private void AddInternal(InventoryEntry entry)
    {
        _data[_nextOpenSlot] = entry;

        for (int i = _nextOpenSlot; i < _data.Length; i++)
        {
            print(i % _data.Length);
            if (_data[i % _data.Length] == null)
            {
                _nextOpenSlot = i % _data.Length;
                return;
            }
        }
        // No open slot bruh
        _nextOpenSlot = -1;
    }

    // Try add bc it might fail and like not add
    public bool TryAddItem(Item i)
    {
        // Add data first
        var entry = new InventoryEntry(i);

        // If it's alr in the array just add amount
        var stackedEntry = AddIfFound(entry);
        
        if (stackedEntry == null)
        {
            if (IsFull()) return false;
            AddInternal(entry);
        }
        else
        {
            // If stacked then destroy pickup item and switch to one already in inventory
            Destroy(i.gameObject);
        }
        
        if (activeItem) activeItem.gameObject.SetActive(false);
        
        i.gameObject.GetComponent<Rigidbody>().isKinematic = true;
        i.transform.SetParent(this.transform);
        i.transform.localPosition = Vector3.zero;

        string itemName = i.itemName;
        activeItem = i;
        
        return true;
    }

    private bool IsFull()
    {
        return _nextOpenSlot == -1;
    }

    private bool IsEmpty()
    {
        foreach (var entry in _data)
        {
            if (entry != null)
            {
                return false;
            }
        }

        return true;
    }

    public void AddItem(string itemName)
    {
        if (!full)
        {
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
                    break;
                }
            }
        }
    }
}
