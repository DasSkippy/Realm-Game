using UnityEngine;
using Unity.Netcode;

public class Raycast : NetworkBehaviour
{
    public float maxDistance;
    Inventory inventory;

    private void Start()
    {
        inventory = GetComponentInParent<Inventory>();
    }

    private void Update()
    {
        if(!IsOwner) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            Vector3 origin = transform.position;
            Vector3 direction = transform.TransformDirection(Vector3.forward);
            
            if (Physics.Raycast(origin, direction, out RaycastHit hit, maxDistance))
            {
                //Debug.Log(hit.collider.name);
                if (hit.collider.GetComponent<PickupItem>())
                {
                    inventory.PickupItem(hit.collider.transform);
                    hit.collider.GetComponent<PickupItem>().PickupServerRpc();
                }
                else if (hit.collider.GetComponent<CrystalAnalyzer>())
                {
                    hit.collider.GetComponent<CrystalAnalyzer>().Interact(GetComponentInParent<Inventory>());
                    Debug.Log("Interacted with Crystal Analyzer");
                }
                else if (hit.collider.GetComponent<ButtonBehavior>())
                {
                    hit.collider.GetComponent<ButtonBehavior>().PressButton();
                }
            }
        }

    }
}
