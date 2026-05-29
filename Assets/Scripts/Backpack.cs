using System;
using System.Collections.Generic;
using UnityEngine;

public class Backpack : MonoBehaviour
{
    public int maxSize;
    public AudioSource source;
    public AudioClip pickup;

    private List<PickupItem> _items = new();

    private void Start()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.clip = pickup;
    }

    public void TryAddToBag(PickupItem i)
    {
        if (IsFull()) return;
        
        _items.Add(i);
        i.SetActive(false);

        source.Play();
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
