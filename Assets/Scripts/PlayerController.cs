using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;

public class PlayerController : NetworkBehaviour
{
    CharacterController myController;
    Inventory myInventory;

    public GameObject myCamera;
    private Animator myAnimator;
    private Animator itemAnimator;

    public Transform dropPosition;
    public List<GameObject> pickupPrefabs = new List<GameObject>();
    public float throwForce = 2f;
    public float walkSpeed;
    public float sprintSpeed;
    private bool isSprinting = false;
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
        //myAnimator = myCamera.GetComponentInChildren<Animator>();
        itemAnimator = gameObject.GetComponentInChildren<Animator>();
        myInventory = GetComponentInChildren<Inventory>();
        myCamera = GetComponentInChildren<Camera>().gameObject;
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
        if(!IsOwner) return;

        if(Input.GetKeyDown(KeyCode.Q))
        {
            Drop();
        }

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
            if (Input.GetKeyDown(KeyCode.LeftShift))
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

    private void Drop()
    {
        if (myInventory.isEmpty) return;

        ItemType type = myInventory.currentItem.GetComponent<ItemInHand>().type;
        Vector3 forward = myCamera.transform.forward;
        DropServerRpc(type, forward);
        myInventory.RemoveItem();
        //Debug.Log(type + " : " + (int)type);
    }

    [ServerRpc]
    private void DropServerRpc(ItemType type, Vector3 forward)
    {
        if ((int)type >= pickupPrefabs.Count) return;
        
        GameObject prefabToSpawn = pickupPrefabs[(int)type];

        GameObject drop = Instantiate(prefabToSpawn, dropPosition.position, Quaternion.identity);
        drop.GetComponent<Rigidbody>().AddForce(transform.forward * throwForce, ForceMode.Impulse);
        drop.GetComponent<NetworkObject>().Spawn(true);
    }
}
