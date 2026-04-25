using UnityEngine;
using RealmGame;
using RealmGame.Event;

public class FoodBehavior : MonoBehaviour, IClickable
{
    public int feedAmount;
    HealthHunger healthHunger;
    NewInventory inventory;

    private void Start()
    {
        healthHunger = FindFirstObjectByType<HealthHunger>();
        inventory = FindFirstObjectByType<NewInventory>();
    }

    public void OnClick()
    {
        inventory.RemoveItem();
        healthHunger.AddHunger(feedAmount);
    }
}
