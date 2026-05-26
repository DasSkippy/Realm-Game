using System;
using UnityEngine;

public class SimpleSpin : MonoBehaviour
{
    public Vector3 spinDir;
    public float spinSpeed;
    private void FixedUpdate()
    {
        transform.Rotate(spinDir, spinSpeed);
    }
}
