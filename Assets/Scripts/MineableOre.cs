using UnityEngine;
using System.Collections.Generic;

public class MineableOre : MonoBehaviour
{
    public List<GameObject> drops = new List<GameObject>();
    public Transform dropSpot;
    public void Break()
    {
        foreach(GameObject obj in drops)
        {
            Instantiate(obj, dropSpot.position, dropSpot.rotation);
        }
        Destroy(gameObject);
    }
}
