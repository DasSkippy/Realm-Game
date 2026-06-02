using System.Collections.Generic;
using System.Globalization;
using RealmGame;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

//-------------------------------------------//
// INVENTORY READ ME:
// ===================
// When adding new inventory items you must create a pickup item with the rigidbody and collider,
// give it the pickupItem script, name it accordingly, tag and layer it as an Item. Then you must add that prefab to the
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
    public GameObject myHotbarText;

    private string empty = "empty";

    public GameObject HUD;
    public BackpackUI bui;
    public Sprite blankIcon;
    private PlayerControls _controls;
    private InputAction _drop;
    private InputAction _scroll;
    private InputAction _click;

    private int currentItems = 0;
    private int currentItemNumber = 0;

    //Pickup and throw audio
    private AudioSource sfxSource;
    private AudioClip pickupClip;
    private AudioClip throwClip;

    void Awake()
    {
        _controls = new();
        _drop = _controls.Default.Drop;
        _scroll = _controls.Default.Scroll;
        _click = _controls.Default.Click;
    }

    private void OnEnable()
    {
        _drop.Enable();
        _scroll.Enable();
        _click.Enable();
        
        _drop.performed += OnDrop;
        _scroll.performed += OnScroll;
        _click.performed += OnClick;
    }

    private void OnDisable()
    {
        _drop.Disable();
        _scroll.Disable();
        _click.Disable();
        
        _drop.performed -= OnDrop;
        _scroll.performed -= OnScroll;
        _click.performed -= OnClick;
    }

    // Start is called before the first frame update
    void Start()
    {
        bui = FindFirstObjectByType<BackpackUI>(FindObjectsInactive.Include);

        myHotbarText = GameObject.Find("Hotbar Text");
        SetEmpty();

        //Setup pickup and throw audio from Resources folder
        pickupClip = Resources.Load<AudioClip>("pickup");
        throwClip = Resources.Load<AudioClip>("throw");
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.spatialBlend = 0f;
    }

    // i wrapped it
    public void PlayDropSound()
    {
        PlaySound(throwClip);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    private void OnClick(InputAction.CallbackContext context)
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

    private void OnScroll(InputAction.CallbackContext context)
    {
        float dir = _scroll.ReadValue<float>();
        if(!GameStatus.Instance.stopControl)
        {
            if (dir < 0f)
            {
                HUD.gameObject.GetComponentInChildren<InventoryHUD>().SetNextScrollPos();
                SwitchItemPos();
            }
            if (dir > 0f)
            {
                HUD.gameObject.GetComponentInChildren<InventoryHUD>().SetNextScrollNeg();
                SwitchItemNeg();
            }
        }
    }

    private void OnDrop(InputAction.CallbackContext context)
    {
        if(!GameStatus.Instance.stopControl)
        {
            if (activeItem == null) return;

            // weeeee
            Backpack b = activeItem.GetComponent<Backpack>();
            if (b && !b.IsEmpty())
            {
                b.TryDrop(this);
                return;
            }
        
            bui.gameObject.SetActive(false);

            for (int i = 0; i < pItems.Count; i++)
            {
                if (activeItem.itemName == pItems[i].itemName)
                {
                    drop = Instantiate(pItems[i], dropLocation.position, dropLocation.rotation);
                    drop.GetComponent<Rigidbody>().AddForce(dropLocation.forward * throwStrength, ForceMode.Impulse);
                    drop.GetComponent<PickupItem>().player = myPlayer;
                    drop.GetComponent<PickupItem>().prompt = myPrompt;
                    drop.GetComponent<PickupItem>().SetActive(true);

                    PlaySound(throwClip);
                    RemoveItem();
                    break;
                }
            }

        }
    }

    public void RemoveItem()
    {
        activeItem.gameObject.SetActive(false);
        activeItem = null;
        currentItems--;
        InvItems[currentItemNumber] = empty;
        HUD.gameObject.GetComponentInChildren<InventoryHUD>().SetIcon(currentItemNumber, blankIcon);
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
                    HUD.gameObject.GetComponentInChildren<InventoryHUD>().SetIcon(currentItemNumber, activeItem.icon);
                    DisplayHotbarText();
                    break;
                }
            }
        } else
        {
            activeItem = null;
        }
        
        // I have crashed out
        if (activeItem && activeItem.itemName is "backpack" or "large_backpack" && !bui.isActiveAndEnabled)
        {
            bui.backpack = activeItem.GetComponent<Backpack>();
            bui.gameObject.SetActive(true);
            bui.GenText();
        }
        else
        {
            bui.gameObject.SetActive(false);
        }
    }

    public void AddItemFromPickup(PickupItem i)
    {
        print(i.itemName);
        bool result = AddItem(i.itemName);

        if (result)
        {
            PlaySound(pickupClip);
            Destroy(i.gameObject);
        }
    }

    public bool AddItem(string itemName)
    {
        if (IsFull())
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

    public bool IsFull()
    {
        return currentItems == 4;
    }
    
    //For loading
    public void LoadInventory(string[] items)
    {
        foreach (string item in items)
        {
            AddItem(item);
        }
    }

    public static string ToTitleCase(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        string withSpaces = input.Replace("_", " ");
        TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;

        return textInfo.ToTitleCase(withSpaces);
    }

    private void DisplayHotbarText()
    {
        myHotbarText.GetComponent<FadeTextLoop>().Show(ToTitleCase(activeItem.itemName));
    }
}
