using UnityEngine;
using Unity.Netcode;

public enum ItemType
{
    Flask,
    GreenCrystal,
    RedCrystal,
    YellowCrystal,
}

public class PickupItem : NetworkBehaviour
{
    public ItemType itemType;
    public GameObject itemPrefab;
    public NetworkVariable<bool> isPickedUp = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
     );
    private Rigidbody rb;
    private Collider col;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
    }

    [ServerRpc(RequireOwnership = false)]
    public void PickupServerRpc()
    {
        if(isPickedUp.Value) return;

        isPickedUp.Value = true;
        col.enabled = false;
        rb.isKinematic = true;
    }

    [ServerRpc(RequireOwnership = false)]
    public void DropServerRpc()
    {
        isPickedUp.Value = false;
        col.enabled = true;
        rb.isKinematic = false;
        gameObject.SetActive(true);
    }
}
