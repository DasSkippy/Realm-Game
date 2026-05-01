using UnityEngine;
using RealmGame;
using RealmGame.Event;
using System.Collections.Generic;

public class ChestBehavior : MonoBehaviour, IInteractable
{
    private Animator myAnimator;
    public List<GameObject> treasureTable = new List<GameObject>();
    public List<Transform> spawnPoints = new List<Transform>();

    private void Start()
    {
        myAnimator = GetComponent<Animator>();
        SpawnTreasure();
    }

    public void OnInteract(InteractContextParameters p)
    {
        myAnimator.SetTrigger("Open");
    }

    private void SpawnTreasure()
    {
        foreach(Transform t in spawnPoints)
        {
            Debug.Log("called");
            GameObject treasure = Instantiate(treasureTable[Random.Range(0, treasureTable.Count)], t);
            treasure.GetComponent<Rigidbody>().isKinematic = true;
        }
    }
}
