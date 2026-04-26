using UnityEngine;
using RealmGame;
using RealmGame.Event;

public class RangedWeaponBehavior : MonoBehaviour, IClickable
{
    public GameObject bullet;
    public int damage;
    public float speed;
    public Transform firePosition;

    Animator myAnimator;

    private void Start()
    {
        myAnimator = GetComponent<Animator>();
    }

    private Vector3 GetAimPoint()
    {
        Camera cam = Camera.main;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
        {
            return hit.point;
        }

        return ray.GetPoint(1000f);
    }

    private void Shoot()
    {
        Vector3 aimPoint = GetAimPoint();

        Vector3 direction = (aimPoint - firePosition.position).normalized;

        GameObject firedBullet = Instantiate(
            bullet,
            firePosition.position,
            Quaternion.LookRotation(direction)
        );

        Rigidbody rb = firedBullet.GetComponent<Rigidbody>();
        rb.linearVelocity = direction * speed;

        firedBullet.GetComponent<BulletBehavior>().damage = damage;
    }

    public void OnClick()
    {
        myAnimator.Play("fire pistol", 0, 0f);
        Shoot();
    }
}