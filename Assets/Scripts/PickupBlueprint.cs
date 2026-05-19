using UnityEngine;
using RealmGame;
using RealmGame.Event;
using TMPro;

public class PickupBlueprint : MonoBehaviour, IInteractable
{
    public string blueprintName;
    public Recipes recipe;
    private GameObject blueprintUI;

    private void Start()
    {
        foreach(var blueprint in GameStatus.Instance.blueprints)
        {
            if(blueprint.itemName == recipe.itemName)
            {
                Destroy(gameObject);
                return;
            }
        }
        blueprintUI = GameObject.Find("Blueprint Prompt");
    }
    public void OnInteract(InteractContextParameters p)
    {
        GameStatus.Instance.blueprints.Add(recipe);
        blueprintUI.GetComponentInChildren<TextMeshProUGUI>().text = blueprintName + "\nBlueprint\nCollected";
        blueprintUI.GetComponent<Animator>().SetTrigger("showPrompt");
        Destroy(gameObject);
    }
}
