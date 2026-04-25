using UnityEngine;
using RealmGame;
using RealmGame.Event;

public class MeleeWeapon : MonoBehaviour, IClickable
{
    private Animator myAnimator;
    public int damage;
    public float maxDistance;
    public Transform myCamera;

    private void Start()
    {
        myAnimator = GetComponent<Animator>();
    }

    public virtual void OnClick()
    {
        myAnimator.SetTrigger("Swing");
    }

    public void Attack()
    {
        if (Physics.Raycast(myCamera.position, myCamera.TransformDirection(Vector3.forward), out RaycastHit hit, maxDistance))
        {
            if(hit.collider.CompareTag("Monster"))
            {
                hit.collider.GetComponent<MonsterHealth>().TakeDamage(damage);
            }
        }
    }
}
