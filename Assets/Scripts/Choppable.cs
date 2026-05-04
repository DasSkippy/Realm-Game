using System.Collections.Generic;
using UnityEngine;

public class Choppable : MonoBehaviour
{
    public List<GameObject> drops = new List<GameObject>();
    public Transform dropSpot;
    public Animator myAnimator;

    private void Start()
    {
        myAnimator = GetComponent<Animator>();
    }

    public void Break()
    {
        foreach (GameObject obj in drops)
        {
            Instantiate(obj, dropSpot.position, dropSpot.rotation);
        }
        Destroy(gameObject);
    }

    public void Fall()
    {
        myAnimator.SetTrigger("fall");
    }
}
