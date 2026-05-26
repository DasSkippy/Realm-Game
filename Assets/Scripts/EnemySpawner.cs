using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

namespace RealmGame
{
    public class EnemySpawner : MonoBehaviour
    {
        public EnemyController enemy;
        public List<Transform> locations;
        public int spawnCooldown;
        public int spawnCapacity;

        private HashSet<int> full = new HashSet<int>();

        public void Start()
        {
            for (int i = 0; i < spawnCapacity; i++)
            {
                Spawn();
            }
        }

        private void Spawn()
        {
            int choice = Random.Range(0, locations.Count);
            while (full.Contains(choice))
            {
                choice = Random.Range(0, locations.Count);
            }
            var spawned = Instantiate(enemy, locations[choice]);
            spawned.onKilled.AddListener(() => { ClearOccupancy(choice);});
            full.Add(choice);
        }

        private void ClearOccupancy(int index)
        {
            full.Remove(index);
        }
    }
}