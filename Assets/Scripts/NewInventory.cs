using System.Collections;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class NewInventory : MonoBehaviour
{
    private string[] InvItems = new string[4];
    public List<Item> LockedItems = new List<Item>();
    public List<Item> UnlockedItems = new List<Item>();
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

        if (currentItems == 4)
            full = true;
        else if (currentItems < 4)
            full = false;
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

                activeItem.gameObject.SetActive(false);
                currentItems--;

                for (int j = 0; j < UnlockedItems.Count; j++)
                {
                    if (UnlockedItems[j].itemName == InvItems[currentItemNumber])
                    {
                        LockedItems.Add(UnlockedItems[j]);
                        UnlockedItems.RemoveAt(j);
                        InvItems[currentItemNumber] = empty;
                        break;
                    }
                }
                break;
            }
        }
    }

    public void RemoveItem()
    {
        activeItem.gameObject.SetActive(false);
        currentItems--;

        for (int j = 0; j < UnlockedItems.Count; j++)
        {
            if (UnlockedItems[j].itemName == InvItems[currentItemNumber])
            {
                LockedItems.Add(UnlockedItems[j]);
                UnlockedItems.RemoveAt(j);
                InvItems[currentItemNumber] = empty;
                break;
            }
        }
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
            for (int i = 0; i < UnlockedItems.Count; i++)
            {
                if (UnlockedItems[i].itemName == InvItems[currentItemNumber])
                {
                    activeItem = UnlockedItems[i];
                    activeItem.gameObject.SetActive(true);
                    break;
                }
            }
        }
    }

    public void AddItem(string itemName)
    {
        if (!full)
        {
            if (LockedItems.Count > 0)
            {
                for (int i = 0; i < LockedItems.Count; i++)
                {
                    if (LockedItems[i].itemName == itemName)
                    {
                        UnlockedItems.Add(LockedItems[i]);
                        currentItems++;
                        LockedItems.RemoveAt(i);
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
}
