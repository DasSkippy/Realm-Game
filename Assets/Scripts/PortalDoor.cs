using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class PortalDoor : MonoBehaviour
{
    public Animator doorAnim, keyAnim;
    private bool opened;
    private bool animating;
    private bool loading;

    public Vector3 doorRot;
    public Vector3 keyPos;
    public Vector3 keyRot;
    public GameObject keys;

    CrystalAnalyzer analyzer;

    private void Start()
    {
        doorAnim = GetComponent<Animator>();
        analyzer = GetComponent<CrystalAnalyzer>();
    }

    //public void OnInteract(InteractContextParameters p)
    //{
    //    StartAnim();
    //}

    public void StartAnim()
    {
        if (!animating)
        {
            doorAnim.ResetTrigger("Open");
            animating = true;
            if (!opened)
            {
                keyAnim.SetTrigger("Turn Key");
            }
            else
            {
                doorAnim.SetTrigger("Close");
            }
            opened = !opened;
        }
    }

    public void OpenDoor()
    {
        if(!loading)
            doorAnim.SetTrigger("Open");
        loading = false;
    }

    public void Opened()
    {
        animating = false;
    }

    public void DoorClosed()
    {
        keyAnim.SetTrigger("Close");
    }

    public void KeyRemoved()
    {
        analyzer.EmptyAnalyzer();
        animating = false;
    }

    public void LoadSave()
    {
        //keys.transform.localPosition = keyPos;
        //keys.transform.localRotation = Quaternion.Euler(keyRot);
        //transform.localRotation = Quaternion.Euler(doorRot);
        loading = true;
        keyAnim.Play("key turn", 0, 0f);
        keyAnim.Update(0f);
        doorAnim.Play("open door", 0, 0f);
        doorAnim.Update(0f);
        opened = true;
    }
}
