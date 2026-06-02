using UnityEngine;

public class KeyScriptAnim : MonoBehaviour
{
    public PortalDoor portalDoor;

    public void OpenDoor()
    {
        portalDoor.OpenDoor();
    }

    public void KeyRemoved()
    {
        portalDoor.KeyRemoved();
    }
}
