using UnityEngine;

public class BulletBehavior : MonoBehaviour
{
    public int damage;

    private void OnTriggerEnter(Collider hit)
    {
        if (hit.CompareTag("Monster"))
        {
            hit.GetComponent<MonsterHealth>().TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}