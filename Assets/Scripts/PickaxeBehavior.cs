using UnityEngine;

public class PickaxeBehavior : MonoBehaviour
{
    private Animator myAnimator;
    private Transform myCamera;
    public float maxDistance;
    [SerializeField] private float breakTime = 4f;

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
            myAnimator.SetBool("swinging", true);

            if (Physics.Raycast(myCamera.position, myCamera.forward, out RaycastHit hit, maxDistance, LayerMask.GetMask("Mineable")))
            {
                GameObject hitObject = hit.collider.gameObject;
                print("mining");

                // If looking at the SAME object
                if (hitObject == currentTarget)
                {
                    print(holdTimer);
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
            myAnimator.SetBool("swinging", false);
        }
    }

    void ResetHold()
    {
        holdTimer = 0f;
        currentTarget = null;
    }

    void BreakObject(GameObject obj)
    {
        obj.GetComponent<MineableOre>().Break();
    }
}
