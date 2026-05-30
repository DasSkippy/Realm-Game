using UnityEngine;

public class ObjectSave : MonoBehaviour
{
    bool isDestroyed;

    private void Start()
    {
        if(isDestroyed)
            gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        isDestroyed = true;
    }
}
