using UnityEngine;
using System.Collections;

public class HealthHunger : MonoBehaviour
{
    public int health = 100;
    public int hunger = 100;

    private float hungerDecreaseRate = 1f; //Default rate: 12f
    private float starveRate = 1f; //Default rate: 1.5f
    bool starving;

    private void Start()
    {
        StartCoroutine(GetHungry());
    }

    private void Update()
    {
        Debug.Log("Hunger: " + hunger + ", Health: " + health);

        if (hunger > 100)
            hunger = 100;
        if (health > 100)
            health = 100;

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
