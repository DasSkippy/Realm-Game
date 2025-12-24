using UnityEngine;

public class CameraHolder : MonoBehaviour
{
    public Transform myPlayerHead;

    private void Update()
    {
        transform.position = transform.parent.Find("Body/Head Position").position;
    }
}
