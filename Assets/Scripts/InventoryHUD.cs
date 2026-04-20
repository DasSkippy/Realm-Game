using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class InventoryHUD : MonoBehaviour
{
    public List<Transform> slot = new List<Transform>();
    public float percentScale;

    private int nextScroll;
    private int currentScroll;

    // Start is called before the first frame update
    void Start()
    {
        nextScroll = 0;
        slot[0].transform.localScale *= percentScale;
        currentScroll = 0;
    }

    // Update is called once per frame
    void Update()
    {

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
}
