using UnityEngine;

public class AxeBehavior : MonoBehaviour
{
    private Animator myAnimator;
    private Transform myCamera;
    public float maxDistance;
    [SerializeField] private float breakTime = 4f;
    public int damage;

    private float holdTimer = 0f;
    private GameObject currentTarget;

    void OnEnable()
    {
        myAnimator = GetComponent<Animator>();
        myAnimator.Rebind();
        myAnimator.Update(0f);
    }

    private void Start()
    {
        myAnimator = GetComponent<Animator>();
        myCamera = GameObject.Find("Main Camera").transform;
    }

    void Update()
    {
        if (Input.GetMouseButton(0)) // holding
        {
            myAnimator.SetBool("Swinging", true);

            if (Physics.Raycast(myCamera.position, myCamera.forward, out RaycastHit hit, maxDistance, LayerMask.GetMask("Choppable")))
            {
                GameObject hitObject = hit.collider.gameObject;
                Animator animator = hit.collider.gameObject.GetComponent<Choppable>().myAnimator;

                // If looking at the SAME object
                if (hitObject == currentTarget)
                {
                    animator.SetBool("isShaking", true);

                    holdTimer += Time.deltaTime;

                    if (holdTimer >= breakTime)
                    {
                        BreakObject(hitObject);
                        ResetHold();
                    }
                }
                else
                {
                    // Looking at a NEW object
                    currentTarget = hitObject;
                    holdTimer = 0f;
                }
            }
            else
            {
                // Not hitting anything
                ResetHold();
            }
        }
        else
        {
            // Mouse released
            ResetHold();
            myAnimator.SetBool("Swinging", false);
        }
    }

    void ResetHold()
    {
        holdTimer = 0f;
        currentTarget = null;
    }

    void BreakObject(GameObject obj)
    {
        obj.GetComponent<Choppable>().Fall();
    }

    public void Attack()
    {
        if (Physics.Raycast(myCamera.position, myCamera.TransformDirection(Vector3.forward), out RaycastHit hit, maxDistance))
        {
            if (hit.collider.CompareTag("Monster"))
            {
                hit.collider.GetComponent<MonsterHealth>().TakeDamage(damage);
            }
        }
    }
}
