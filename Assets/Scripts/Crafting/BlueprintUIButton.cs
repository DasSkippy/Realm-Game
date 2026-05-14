using UnityEngine;
using UnityEngine.EventSystems;

public class CustomUIElement : MonoBehaviour, IPointerClickHandler
{
    public BlueprintUI blueprintUI;
    public int pageIncrement;

    public void OnPointerClick(PointerEventData eventData)
    {
        blueprintUI.SetPage(pageIncrement);
    }
}