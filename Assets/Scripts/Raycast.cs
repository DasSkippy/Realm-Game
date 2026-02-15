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
                    inventory.AddItem(hit.collider.GetComponent<PickupItem>().itemPrefab);
                    DespawnServerRpc(hit.collider.GetComponent<NetworkObject>());
                    Debug.Log("pickup item");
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
    
    [ServerRpc]
    private void DespawnServerRpc(NetworkObjectReference objectReference)
    {
        if (objectReference.TryGet(out NetworkObject networkObject))
        {
            networkObject.Despawn(true);
        }
    }
}
