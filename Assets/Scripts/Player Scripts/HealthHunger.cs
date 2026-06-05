using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class HealthHunger : MonoBehaviour
{
    public int maxHealth = 100;
    public int maxHunger = 100;
    public int maxStamina = 100;

    [HideInInspector]
    public int health, hunger, stamina;

    public float hungerDecreaseRate = 1f; //Default rate: 12f
    public float starveRate = 1f; //Default rate: 1.5f
    public float tiredRate = 0.05f; //Default rate: 0.05f
    public float energyRate = 0.1f; //Default rate: 0.1f
    public float waitToRefill = 2f;
    bool starving;

    private int hungerTick;
    public int hungerTickMax;

    private PlayerController playerController;
    private bool isTicking, isStamEmpty, ableToSprint;
    public Image bar;
    private Color barColor;

    private GameManager gameManager;

    private AudioSource dmgSource;
    private AudioClip dmgClip;
    private int previousHealth;
    private bool dmgReady;

    private void Start()
    {
        playerController = FindFirstObjectByType<PlayerController>();
        health = maxHealth;
        hunger = maxHunger;
        stamina = maxStamina;
        StartCoroutine(GetHungry());
        ableToSprint = true;
        barColor = bar.color;
        gameManager = FindFirstObjectByType<GameManager>();
        previousHealth = health;
        dmgClip = Resources.Load<AudioClip>("player_damage");
        dmgSource = gameObject.AddComponent<AudioSource>();
        dmgSource.playOnAwake = false;
        dmgSource.loop = false;
        dmgSource.spatialBlend = 0f;
    }

    private void Update()
    {
        //Debug.Log("Stamina: " + stamina);

        if (hunger > maxHunger)
            hunger = maxHunger;
        if (health > maxHealth)
            health = maxHealth;
        if (stamina > maxStamina)
            stamina = maxStamina;

        if (hunger < 0)
            hunger = 0;
        if (health < 0)
            health = 0;
        if(health == 0)
        {
            Die();
        }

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

        if (stamina <= 0f)
        {
            stamina = 0;
            isStamEmpty = true;
            ableToSprint = false;
        }

        if(!ableToSprint)
        {
            playerController.canSprint = false;
            playerController.isSprinting = false;
        } else
        {
            playerController.canSprint = true;
        }

        if (playerController.isSprinting && !isTicking)
            Sprint();
        else if (!playerController.isSprinting && !isStamEmpty && !isTicking && stamina < maxStamina)
        {
            Refill();
        }
        else if (isStamEmpty && !isTicking)
        {
            isTicking = true;
            StartCoroutine(WaitToRefill());
        }

        if (!ableToSprint)
        {
            barColor.a = 0.5f;
            bar.color = barColor;
        }else
        {
            barColor.a = 1f;
            bar.color = barColor;
        }

        if (dmgReady && health < previousHealth && dmgClip != null)
            dmgSource.PlayOneShot(dmgClip);
        previousHealth = health;
        dmgReady = true;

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

    public void AddHealth(int amount)
    {
        health += amount;
    }

    private void Sprint()
    {
        isTicking = true;
        StartCoroutine(GetTired());
    }

    private void Refill()
    {
        isTicking = true;
        StartCoroutine(RefillStam());

    }

    IEnumerator GetTired()
    {
        //Debug.Log("drain");
        stamina -= 1;
        yield return new WaitForSeconds(tiredRate);
        isTicking = false;
    }

    IEnumerator RefillStam()
    {
        //Debug.Log("refill");
        stamina += 1;
        hungerTick++;
        ableToSprint = true;
        if (hungerTick >= hungerTickMax)
        {
            hungerTick = 0;
            hunger--;
        }
        yield return new WaitForSeconds(energyRate);
        isTicking = false;
    }

    IEnumerator WaitToRefill()
    {
        yield return new WaitForSeconds(waitToRefill);
        ableToSprint = false;
        isStamEmpty = false;
        StartCoroutine(RefillStam());
    }

    private void Die()
    {
        gameManager.Lose("You Died!");
    }
}
