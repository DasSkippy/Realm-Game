using UnityEngine;

public class HealthHungerUI : MonoBehaviour
{
    public Transform healthBar, hungerBar;
    HealthHunger healthHunger;

    private void Start()
    {
        healthHunger = FindFirstObjectByType<HealthHunger>();
    }

    private void Update()
    {
        SetHealth();
        SetHunger();
    }

    private void SetHealth()
    {
        float size = 1 * ((float)healthHunger.health / (float)healthHunger.maxHealth);
        if (size > 1)
            size = 1;
        healthBar.localScale = new Vector3(size, 1, 1);
    }

    private void SetHunger()
    {
        float size = 1 * ((float)healthHunger.hunger / (float)healthHunger.maxHunger);
        if (size > 1)
            size = 1;
        hungerBar.localScale = new Vector3(size, 1, 1);
    }
}
