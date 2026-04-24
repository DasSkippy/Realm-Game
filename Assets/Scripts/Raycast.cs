using RealmGame;
using RealmGame.Event;
using UnityEngine;

public class Raycast : MonoBehaviour
{
    public float maxDistance;
    NewInventory inventory;

    private void Start()
    {
        inventory = FindFirstObjectByType<NewInventory>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
            Cast();
    }

    private void Cast()
    {
        //Debug.DrawLine(transform.position, transform.position + transform.TransformDirection(Vector3.forward) * maxDistance, Color.red, 2f);
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out RaycastHit hit, maxDistance))
        {
            InteractContextParameters param = null;
            Debug.Log(hit.collider.name);
            var interact = hit.collider.GetComponent<IInteractable>();

            if (hit.collider.CompareTag("Item"))
            {
                param = new InteractWithPickupItemContextParameters(hit.collider.gameObject.GetComponent<PickupItem>());
            }
            interact?.OnInteract(param);
        }
    }
}
