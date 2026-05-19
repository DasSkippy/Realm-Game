using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[System.Serializable]
public class Icons
{
    public Sprite sprite;
    public string itemName;
}

public class InventoryHUD : MonoBehaviour
{
    public List<Transform> slot = new List<Transform>();
    public List<Image> images = new List<Image>();
    public float percentScale;
    private NewInventory inventory;
    private PlayerControls _controls;
    private InputAction _hotbar;

    private int nextScroll;
    private int currentScroll;

    private void Awake()
    {
        _controls = new();
        _hotbar = _controls.Default.Hotbar;
    }

    private void OnEnable()
    {
        _hotbar.Enable();
        _hotbar.performed += OnHotbar;
    }
    
    private void OnDisable()
    {
        _hotbar.Disable();
        _hotbar.performed -= OnHotbar;
    }

    // Start is called before the first frame update
    void Start()
    {
        inventory = FindFirstObjectByType<NewInventory>();
        nextScroll = 0;
        slot[0].transform.localScale *= percentScale;
        currentScroll = 0;
    }

    private void OnHotbar(InputAction.CallbackContext context)
    {
        int val = (int) _hotbar.ReadValue<float>();
        inventory.SetActiveHotbar(val - 1);
        Highlight(val - 1);
    }

    public void SetNextScrollPos()
    {
        nextScroll++;
        if (nextScroll >= 4)
        {
            nextScroll = 0;
        }
    }

    public void SetNextScrollNeg()
    {
        nextScroll--;
        if (nextScroll < 0)
        {
            nextScroll = 3;
        }
    }

    public void Highlight(int slotNumber)
    {
        DeHighlight(currentScroll);
        currentScroll = slotNumber;
        slot[slotNumber].transform.localScale *= percentScale;
    }

    private void DeHighlight(int slotNumber)
    {
        slot[slotNumber].transform.localScale /= percentScale;
    }

    public void SetIcon(int slotNumber, Sprite image)
    {
        images[slotNumber].sprite = image;
    }
}
