using UnityEngine;
using System.Collections;

public class HealthHunger : MonoBehaviour
{
    public int maxHealth = 100;
    public int maxHunger = 100;

    [HideInInspector]
    public int health, hunger;

    public float hungerDecreaseRate = 1f; //Default rate: 12f
    public float starveRate = 1f; //Default rate: 1.5f
    bool starving;

    private void Start()
    {
        health = maxHealth;
        hunger = maxHunger;
        StartCoroutine(GetHungry());
    }

    private void Update()
    {
        //Debug.Log("Hunger: " + hunger + ", Health: " + health);

        if (hunger > maxHunger)
            hunger = maxHunger;
        if (health > maxHealth)
            health = maxHealth;

        if (hunger <= 0 && !starving)
        {
            starving = true;
            StartCoroutine(Starve());
        }
        else if (hunger > 0 && starving)
        {
            starving = false;
            StartCoroutine(GetHungry());
        }
    }

    IEnumerator GetHungry()
    {
        yield return new WaitForSeconds(hungerDecreaseRate);
        hunger--;
        if(hunger > 0)
            StartCoroutine(GetHungry());
    }

    IEnumerator Starve()
    {
        yield return new WaitForSeconds(starveRate);
        health--;
        if(health > 0 && starving)
            StartCoroutine(Starve());
    }

    public void AddHunger(int amount)
    {
        hunger += amount;
    }
}
