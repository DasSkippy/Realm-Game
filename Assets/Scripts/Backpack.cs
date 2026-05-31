using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Backpack : MonoBehaviour
{
    public int maxSize;
    public AudioSource source;
    public AudioClip pickup;
    public BackpackUI ui;

    private List<string> _items = new();

    private void Start()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.clip = pickup;
        ui = FindFirstObjectByType<BackpackUI>();
    }

    public void TryAddToBag(PickupItem i)
    {
        if (IsFull()) return;
        
        _items.Add(i.itemName);
        Destroy(i.gameObject);

        source.Play();
        
        ui.GenText();
    }

    public void TryDrop(NewInventory inv)
    {
        string dropName = _items[^1];
        _items.RemoveAt(_items.Count - 1);

        
        PickupItem drop = Instantiate(inv.pItems.First(pi => pi.itemName == dropName), inv.dropLocation.position, inv.dropLocation.rotation);
        drop.GetComponent<Rigidbody>().AddForce(inv.dropLocation.forward * inv.throwStrength, ForceMode.Impulse);
        drop.SetActive(true);
        inv.PlayDropSound();
        
        ui.GenText();
    }
    
    // util

    public List<string> GetItems()
    {
        return _items;
    }

    public bool IsFull()
    {
        return _items.Count >= maxSize;
    }

    public bool IsEmpty()
    {
        return _items.Count == 0;
    }
}
