using RealmGame;
using UnityEngine;

public class Raycast : MonoBehaviour
{
    public float maxDistance;
    Inventory inventory;

    private void Start()
    {
        inventory = FindFirstObjectByType<Inventory>();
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
            Debug.Log(hit.collider.name);
            var interact = hit.collider.GetComponent<IInteractable>();
            interact?.OnInteract();

            if (hit.collider.GetComponent<PickupItem>())
            {
                inventory.AddItem(hit.collider.gameObject);
            }
            else if (hit.collider.GetComponent<CrystalAnalyzer>())
            {
                hit.collider.GetComponent<CrystalAnalyzer>().Interact();
            } else if (hit.collider.GetComponent<Button>())
            {
                hit.collider.GetComponent<Button>().PressButton();
            }
        }
    }
}
