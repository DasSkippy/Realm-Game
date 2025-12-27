using UnityEngine;
using Unity.Netcode;

public class Raycast : NetworkBehaviour
{
    public float maxDistance;
    Inventory inventory;

    private void Start()
    {
        inventory = GetComponentInChildren<Inventory>();
    }

    private void Update()
    {
        if(!IsOwner) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            Vector3 origin = transform.position;
            Vector3 direction = transform.TransformDirection(Vector3.forward);
            CastServerRpc(origin, direction);
        }
    }

    [ServerRpc]
    private void CastServerRpc(Vector3 origin, Vector3 direction)
    {
        //Debug.DrawLine(transform.position, transform.position + transform.TransformDirection(Vector3.forward) * maxDistance, Color.red, 2f);
        if (Physics.Raycast(origin, direction, out RaycastHit hit, maxDistance))
        {
            Debug.Log(hit.collider.name);
            if (hit.collider.GetComponent<PickupItem>())
            {
                inventory.AddItem(hit.collider.GetComponent<PickupItem>().itemPrefab);
                hit.collider.GetComponent<NetworkObject>().Despawn(true);
            }
            else if (hit.collider.GetComponent<CrystalAnalyzer>())
            {
                hit.collider.GetComponent<CrystalAnalyzer>().Interact();
            } else if (hit.collider.GetComponent<ButtonBehavior>())
            {
                hit.collider.GetComponent<ButtonBehavior>().PressButton();
            }
        }
    }
}
