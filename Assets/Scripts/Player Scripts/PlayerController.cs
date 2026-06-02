using RealmGame;
using RealmGame.Event;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerController : MonoBehaviour
{
    CharacterController myController;

    public GameObject myCamera;
    private Animator myAnimator;
    private Animator itemAnimator;
    private PlayerControls _controls;
    private InputAction _move;
    private InputAction _interact;
    private InputAction _jump;
    private InputAction _crouch;
    private InputAction _sprint;

    public float walkSpeed;
    public float sprintSpeed;
    [HideInInspector]
    public bool isSprinting = false;
    [HideInInspector]
    public bool canSprint = true;
    public float gravity = -22f;
    public float jumpHeight;
    [FormerlySerializedAs("maxDistance")] public float maxRaycastDistance;

    Vector3 velocity;

    private bool isCrouching = false;
    private bool isWalking = false;
    public float crouchSpeed;
    Vector3 crouch;

    public Transform groundCheck;
    public float groundDistance = 0.2f;
    public LayerMask groundMask;
    bool isGrounded = true;

    public bool gamePaused;
    public bool canControl = true;

    //Footstep audio
    private AudioSource footstepSource;
    private AudioClip footstepClip;
    private AudioClip landClip;
    private bool hasJumped;
    public float walkStepRate = 0.5f;
    public float sprintStepRate = 0.3f;
    private float stepTimer;

    //Water audio
    private AudioSource waterSource;
    private AudioClip splashClip;
    private AudioClip waterClip;
    private bool inWater;

    void Awake()
    {
        _controls = new();
        _interact = _controls.Default.Interact;
        _move = _controls.Default.Movement;
        _jump = _controls.Default.Jump;
        _crouch = _controls.Default.Crouch;
        _sprint = _controls.Default.Sprint;
    }

    private void OnEnable()
    {
        _interact.Enable();
        _jump.Enable();
        _controls.Enable();
        _sprint.Enable();
        _move.Enable();
        _interact.performed += OnInteract;
        _jump.performed += OnJump;
    }

    private void OnDisable()
    {
        _interact.Disable();
        _jump.Disable();
        _sprint.Disable();
        _controls.Disable();
        _move.Disable();
        _interact.performed -= OnInteract;
        _jump.performed -= OnJump;
    }
    
    // Start is called before the first frame update
    void Start()
    {
        myController = GetComponent<CharacterController>();
        myAnimator = myCamera.GetComponentInChildren<Animator>();
        itemAnimator = gameObject.GetComponentInChildren<Animator>();

        //Setup footstep audio from Resources folder
        footstepClip = Resources.Load<AudioClip>("footsteps");
        landClip = Resources.Load<AudioClip>("sprint_land");
        if (footstepSource == null)
        {
            footstepSource = gameObject.AddComponent<AudioSource>();
            footstepSource.clip = footstepClip;
            footstepSource.playOnAwake = false;
            footstepSource.loop = false;
            footstepSource.volume = 0.5f;
            footstepSource.spatialBlend = 0f;
        }

        splashClip = Resources.Load<AudioClip>("water_splash");
        waterClip = Resources.Load<AudioClip>("inside_water");
        if (waterSource == null)
        {
            waterSource = gameObject.AddComponent<AudioSource>();
            waterSource.clip = waterClip;
            waterSource.playOnAwake = false;
            waterSource.loop = true;
            waterSource.volume = 0.5f;
            waterSource.spatialBlend = 0f;
        }
    }

    /*public void LoadData(GameData data)
    {
        this.transform.position = data.playerPosition;
        this.transform.rotation = data.playerRotation;
    }

    public void SaveData(ref GameData data)
    {
        data.playerPosition = this.transform.position;
        data.playerRotation = this.transform.rotation;
    }*/

    private void OnInteract(InputAction.CallbackContext context)
    {
        //print("EIORGB");
        Debug.DrawRay(myCamera.transform.position, myCamera.transform.TransformDirection(Vector3.forward) * maxRaycastDistance, Color.blue, 100f);
        if (Physics.Raycast(myCamera.transform.position, myCamera.transform.TransformDirection(Vector3.forward), out RaycastHit hit2, maxRaycastDistance, LayerMask.GetMask("Item")))
        {
            InteractContextParameters param = null;
            Debug.Log(hit2.collider.name);
            var interact = hit2.collider.GetComponent<IInteractable>();

            if (hit2.collider.CompareTag("Item"))
            {
                param = new InteractWithPickupItemContextParameters(hit2.collider.gameObject.GetComponent<PickupItem>());
                interact?.OnInteract(param);
                //return;
            }
        }

        if (Physics.Raycast(myCamera.transform.position, myCamera.transform.TransformDirection(Vector3.forward), out RaycastHit hit, maxRaycastDistance))
        {
            InteractContextParameters param = null;
            Debug.Log(hit.collider.name);
            var interact = hit.collider.GetComponent<IInteractable>();

            if (!hit.collider.CompareTag("Item"))
            {
                //param = new InteractWithPickupItemContextParameters(hit.collider.gameObject.GetComponent<PickupItem>());
                interact?.OnInteract(param);
            }
        }

    }
    
    private void OnJump(InputAction.CallbackContext context)
    {
        if (!isGrounded) return;
        Jump();
    }

    // Update is called once per frame
    void Update()
    {
        if (!gamePaused && canControl)
        {
            Gravity();
            MyInput();
            //Animate();
            
            // sprint check
            isSprinting = _sprint.IsPressed();

            //Check if Crouching
            isCrouching = _crouch.IsPressed();
            if (_crouch.WasPerformedThisFrame() || _crouch.WasReleasedThisFrame()) Crouch();

            HandleFootsteps();
            HandleWater();
        }
    }

    private void HandleFootsteps()
    {
        if (inWater) return;

        if (isGrounded && hasJumped)
        {
            hasJumped = false;
            if (landClip != null)
                footstepSource.PlayOneShot(landClip);
        }

        bool inputMoving = _move.ReadValue<Vector2>().magnitude > 0.1f;
        bool moving = inputMoving && isGrounded;

        if (moving)
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                footstepSource.pitch = Random.Range(0.9f, 1.1f);
                footstepSource.Play();
                stepTimer = isSprinting ? sprintStepRate : walkStepRate;
            }
        }
        else if (!inputMoving)
        {
            stepTimer = 0f;
        }
    }

    private void HandleWater()
    {
        if (!inWater) return;

        bool inputMoving = _move.ReadValue<Vector2>().magnitude > 0.1f;

        if (inputMoving && !waterSource.isPlaying)
            waterSource.Play();
        else if (!inputMoving && waterSource.isPlaying)
            waterSource.Stop();
    }

    private bool splashPlayed;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Water") && !splashPlayed)
        {
            splashPlayed = true;
            footstepSource.Stop();
            stepTimer = 0f;
            if (splashClip != null)
                footstepSource.PlayOneShot(splashClip);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Water"))
            inWater = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Water"))
        {
            inWater = false;
            splashPlayed = false;
            waterSource.Stop();
        }
    }

    private void Crouch()
    {
        Vector3 currentScale = transform.localScale;
        if (isCrouching)
        {
            currentScale.y /= 2;
        }
        else if (!isCrouching)
        {
            currentScale.y *= 2;
        }
        transform.localScale = currentScale;
    }

    private void Jump()
    {
        velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        hasJumped = true;
    }

    private void Gravity()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = 0f;
        }

        velocity.y += gravity * Time.deltaTime;

        myController.Move(velocity * Time.deltaTime);
    }

    private void MyInput()
    {
        Vector2 movement = _move.ReadValue<Vector2>();
        float x = movement.x;
        float z = movement.y;

        Vector3 move = transform.right * x + transform.forward * z;

        if (move.magnitude == 0f)
        {
            isWalking = false;
        }

        if (isSprinting && !isCrouching)
        {
            myController.Move(move * (sprintSpeed * Time.deltaTime));
        }
        else if (!isSprinting && !isCrouching)
        {
            myController.Move(move * (walkSpeed * Time.deltaTime));
            if (move.magnitude > 0f)
                isWalking = true;
        }
        else if (isCrouching)
        {
            myController.Move(move * (crouchSpeed * Time.deltaTime));
        }
    }

    private void Animate()
    {
        myAnimator.SetBool("Walking", isWalking);
        myAnimator.SetBool("Running", isSprinting);
        /*itemAnimator.SetBool("Walking", isWalking);
        itemAnimator.SetBool("Running", isSprinting);*/
    }
}
