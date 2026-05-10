using UnityEngine;

public class CameraHolder : MonoBehaviour
{
    public Transform myPlayerHead;
    private bool sleeping;
    private Animator myAnimator;
    public CameraController cameraController;
    public PlayerController playerController;
    public GameManager manager;

    private void Start()
    {
        myAnimator = GetComponentInChildren<Animator>();
        myAnimator.enabled = false;
    }

    private void Update()
    {
        if(!sleeping)
            BackToPlayer();
    }

    private void BackToPlayer()
    {
        //print("back to player");
        transform.position = myPlayerHead.position;
    }

    public void Sleep(Transform sleepPos)
    {
        sleeping = true;
        cameraController.canControl = false;
        playerController.canControl = false;
        transform.position = sleepPos.position;
        transform.rotation = sleepPos.rotation;
        myAnimator.enabled = true;
        myAnimator.SetTrigger("sleep");
    }

    public void Awaken()
    {
        sleeping = false;
        cameraController.canControl = true;
        playerController.canControl = true;
        myAnimator.enabled = false;
        manager.NextDay();
    }
}
