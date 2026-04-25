using System.Collections;
using UnityEngine;

public class MonsterHealth : MonoBehaviour
{
    public int maxHealth;
    public int health;

    private Renderer objRenderer;
    private Material mat;
    private Color originalColor;

    private Coroutine blinkCoroutine;

    private void Start()
    {
        health = maxHealth;

        objRenderer = GetComponent<Renderer>();
        mat = objRenderer.material;
        originalColor = mat.color;
    }

    private void Update()
    {
        if (health <= 0)
            Die();
    }

    public void TakeDamage(int amount)
    {
        health -= amount;

        // restart blink so it always flashes on hit
        if (blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);

        blinkCoroutine = StartCoroutine(BlinkRed());
    }

    IEnumerator BlinkRed()
    {
        mat.color = Color.red;
        yield return new WaitForSeconds(0.1f);

        mat.color = originalColor;
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}