using UnityEngine;

public class RandomRotation : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float randomY = Random.Range(0f, 360f);
        Vector3 rot = transform.eulerAngles;
        transform.rotation = Quaternion.Euler(rot.x, randomY, rot.z);
    }

}
