using UnityEngine;
using System.Collections;

public class BulletBehavior : MonoBehaviour
{
    [HideInInspector]
    public int damage;
    public float lifeSpan;

    private void Start()
    {
        StartCoroutine(LifeSpan());
    }

    private void OnTriggerEnter(Collider hit)
    {
        if (hit.CompareTag("Monster"))
        {
            hit.GetComponent<MonsterHealth>().TakeDamage(damage);
        }

        Destroy(gameObject);
    }

    IEnumerator LifeSpan()
    {
        yield return new WaitForSeconds(lifeSpan);
        Destroy(gameObject);
    }    
}