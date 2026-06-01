using UnityEngine;
using UnityEngine.EventSystems;

public class XBehavior : MonoBehaviour, IPointerClickHandler
{
    public BlueprintUI blueprintUI;

    public void OnPointerClick(PointerEventData eventData)
    {
        blueprintUI.CloseMenu();
    }
}
