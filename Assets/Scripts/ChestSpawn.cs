using UnityEngine;
using System.Collections.Generic;

public class ChestSpawn : MonoBehaviour
{
    public List<GameObject> chests = new List<GameObject>();

    private void Start()
    {
        foreach (GameObject chest in chests)
        {
            int i = Random.Range(1, 4);

            if (i != 3)
                chest.SetActive(true);
        }
    }
}
