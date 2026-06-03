using UnityEngine;
using RealmGame;
using RealmGame.Event;

public class FoodBehavior : MonoBehaviour, IClickable
{
    public int feedAmount;
    public int healAmount;
    HealthHunger healthHunger;
    NewInventory inventory;
    private AudioClip consumeClip;

    private void Start()
    {
        healthHunger = FindFirstObjectByType<HealthHunger>();
        inventory = FindFirstObjectByType<NewInventory>();
        consumeClip = Resources.Load<AudioClip>("consume");
    }

    public void OnClick()
    {
        if (consumeClip != null)
            AudioSource.PlayClipAtPoint(consumeClip, transform.position);
        inventory.RemoveItem();
        healthHunger.AddHunger(feedAmount);
        healthHunger.AddHealth(healAmount);
    }
}
