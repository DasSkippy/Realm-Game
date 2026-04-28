using UnityEngine;

public class PlayerController : MonoBehaviour
{
    CharacterController myController;

    public GameObject myCamera;
    private Animator myAnimator;
    private Animator itemAnimator;

    public float walkSpeed;
    public float sprintSpeed;
    [HideInInspector]
    public bool isSprinting = false;
    [HideInInspector]
    public bool canSprint = true;
    public float gravity = -22f;
    public float jumpHeight;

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

    // Start is called before the first frame update
    void Start()
    {
        myController = GetComponent<CharacterController>();
        myAnimator = myCamera.GetComponentInChildren<Animator>();
        itemAnimator = gameObject.GetComponentInChildren<Animator>();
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

    // Update is called once per frame
    void Update()
    {
        if (!gamePaused)
        {
            Gravity();
            MyInput();
            //Animate();
            if (Input.GetButtonDown("Jump") && isGrounded)
            {
                Jump();
            }

            //Check if Sprinting
            if (Input.GetKeyDown(KeyCode.LeftShift) && canSprint)
                isSprinting = true;
            else if (Input.GetKeyUp(KeyCode.LeftShift))
                isSprinting = false;

            //Check if Crouching
            if (Input.GetKeyDown(KeyCode.LeftControl))
            {
                isCrouching = true;
                Crouch();
            }
            else if (Input.GetKeyUp(KeyCode.LeftControl))
            {
                isCrouching = false;
                Crouch();
            }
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
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        if (move.magnitude == 0f)
        {
            isWalking = false;
        }

        if (isSprinting && !isCrouching)
        {
            myController.Move(move * sprintSpeed * Time.deltaTime);
        }
        else if (!isSprinting && !isCrouching)
        {
            myController.Move(move * walkSpeed * Time.deltaTime);
            if (move.magnitude > 0f)
                isWalking = true;
        }
        else if (isCrouching)
        {
            myController.Move(move * crouchSpeed * Time.deltaTime);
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
