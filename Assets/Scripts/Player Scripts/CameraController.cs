using UnityEngine;
using UnityEngine.SceneManagement;

public class CameraController : MonoBehaviour
{
    public float sensX, sensY;

    public Transform orientation;

    public bool gamePaused;

    float xRotation, yRotation;

    public bool canControl = true;

    CameraHolder cameraHolder;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        cameraHolder = FindFirstObjectByType<CameraHolder>();
    }

    private void Update()
    {
        if (!gamePaused && canControl)
        {
            // get mouse input
            float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
            float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;

            yRotation += mouseX;
            xRotation -= mouseY;

            xRotation = Mathf.Clamp(xRotation, -90f, 90f);

            // rotate cam and orientation
            transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
            orientation.rotation = Quaternion.Euler(0, yRotation, 0);
        }
    }

    public void Awaken()
    {
        print("awaken");
        cameraHolder.Awaken();
        FindFirstObjectByType<BedBehavior>().Awaken();
    }
}
