using System.Collections.Generic;
using UnityEngine;

public class Choppable : MonoBehaviour
{
    public List<GameObject> axeDrops = new List<GameObject>();
    public List<GameObject> rockDrops = new List<GameObject>();
    public Transform dropSpot;
    public Animator myAnimator;
    private NewInventory inventory;

    private void Start()
    {
        myAnimator = GetComponent<Animator>();
        inventory = FindFirstObjectByType<NewInventory>();
    }

    public void Break()
    {
        if(inventory.activeItem.itemName == "axe")
        {
            foreach (GameObject obj in axeDrops)
            {
                Instantiate(obj, dropSpot.position, dropSpot.rotation);
            }
        } else if(inventory.activeItem.itemName == "stone")
        {
            foreach (GameObject obj in rockDrops)
            {
                Instantiate(obj, dropSpot.position, dropSpot.rotation);
            }
        }
        Destroy(gameObject);
    }

    public void Fall()
    {
        myAnimator.SetTrigger("fall");
    }
}
