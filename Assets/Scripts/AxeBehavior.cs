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

    //Woodcutting audio
    private AudioSource chopSource;
    private AudioClip chopClip;

    //Wall hit audio
    private AudioSource wallHitSource;
    private AudioClip wallHitClip;
    private float wallHitCooldown = 0.4f;
    private float wallHitTimer = 0f;

    private Vector3 startPosition, startScale;
    private Quaternion startRotation;

    void OnEnable()
    {
        myAnimator = GetComponent<Animator>();
        myAnimator.Rebind();
        myAnimator.Update(0f);
    }

    private void Start()
    {
        startPosition = transform.localPosition;
        startRotation = transform.localRotation;
        startScale = transform.localScale;
        myAnimator = GetComponent<Animator>();
        myCamera = GameObject.Find("Main Camera").transform;

        //Setup woodcutting audio from Resources folder
        chopClip = Resources.Load<AudioClip>("woodcutting");
        chopSource = gameObject.AddComponent<AudioSource>();
        chopSource.clip = chopClip;
        chopSource.playOnAwake = false;
        chopSource.loop = true;
        chopSource.volume = 0.6f;
        chopSource.spatialBlend = 0f;

        //Setup wall hit audio from Resources folder
        wallHitClip = Resources.Load<AudioClip>("wallhit");
        wallHitSource = gameObject.AddComponent<AudioSource>();
        wallHitSource.clip = wallHitClip;
        wallHitSource.playOnAwake = false;
        wallHitSource.loop = false;
        wallHitSource.volume = 0.5f;
        wallHitSource.spatialBlend = 0f;
    }

    void Update()
    {
        if (wallHitTimer > 0f)
        {
            wallHitTimer -= Time.deltaTime;
        }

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

                    //Play woodcutting sound
                    StopWallSound();
                    if (!chopSource.isPlaying)
                    {
                        chopSource.Play();
                    }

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
            else if (Physics.Raycast(myCamera.position, myCamera.forward, out RaycastHit wallHit, maxDistance))
            {
                // Hitting a non-choppable surface (wall, floor, etc)
                StopChopSound();
                if (wallHitTimer <= 0f)
                {
                    wallHitSource.pitch = Random.Range(0.85f, 1.15f);
                    wallHitSource.PlayOneShot(wallHitClip);
                    wallHitTimer = wallHitCooldown;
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
            ResetPosition();
        }
    }

    private void ResetPosition()
    {
        transform.localPosition = startPosition;
        transform.localRotation = startRotation;
        transform.localScale = startScale;
    }

    void StopChopSound()
    {
        if (chopSource != null && chopSource.isPlaying)
        {
            chopSource.Stop();
        }
    }

    void StopWallSound()
    {
        wallHitTimer = 0f;
    }

    void ResetHold()
    {
        holdTimer = 0f;
        currentTarget = null;
        StopChopSound();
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
