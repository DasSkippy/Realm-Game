using UnityEngine;
using RealmGame;
using RealmGame.Event;
using System.Collections.Generic;

[System.Serializable]
public class LootEntry
{
    public GameObject prefab;
    public int weight; // higher = more common
}

public class ChestBehavior : MonoBehaviour, IInteractable
{
    private Animator myAnimator;
    private AudioSource sfxSource;
    private AudioClip treasureClip;
    private bool opened;
    public List<LootEntry> treasureTable = new List<LootEntry>();
    public List<LootEntry> largeTreasureTable = new List<LootEntry>();
    public bool canSpawnLarge;
    public Transform largeSpawn;
    public List<Transform> spawnPoints = new List<Transform>();

    private void Start()
    {
        myAnimator = GetComponent<Animator>();
        treasureClip = Resources.Load<AudioClip>("treasure");
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.spatialBlend = 0f;
    }

    public void OnInteract(InteractContextParameters p)
    {
        myAnimator.SetTrigger("Open");
        if (!opened && treasureClip != null)
        {
            sfxSource.PlayOneShot(treasureClip);
            opened = true;
        }
    }

    public void SpawnTreasure()
    {
        int spawnAxe = Random.Range(1, 6);
        if (spawnAxe == 5 && canSpawnLarge)
            SpawnLarge();
        else
        {
            foreach(Transform t in spawnPoints)
            {
                GameObject treasure = Instantiate(GetRandomLoot(), t);
                treasure.GetComponent<PickupItem>().stored = true;
                treasure.GetComponent<PickupItem>().skipSaveItem = true;
            }
        }
    }

    private void SpawnLarge()
    {
        GameObject treasure = Instantiate(GetRandomLargeLoot(), largeSpawn);
        treasure.GetComponent<PickupItem>().stored = true;
        treasure.GetComponent<PickupItem>().skipSaveItem = true;
    }

    private GameObject GetRandomLoot()
    {
        int totalWeight = 0;

        foreach (var entry in treasureTable)
        {
            totalWeight += entry.weight;
        }

        int random = Random.Range(0, totalWeight);

        int current = 0;

        foreach (var entry in treasureTable)
        {
            current += entry.weight;

            if (random < current)
            {
                return entry.prefab;
            }
        }

        return null;
    }

    private GameObject GetRandomLargeLoot()
    {
        int totalWeight = 0;

        foreach (var entry in largeTreasureTable)
        {
            totalWeight += entry.weight;
        }

        int random = Random.Range(0, totalWeight);

        int current = 0;

        foreach (var entry in largeTreasureTable)
        {
            current += entry.weight;

            if (random < current)
            {
                return entry.prefab;
            }
        }

        return null;
    }
}
