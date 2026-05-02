using UnityEngine;

public class GameStatus : MonoBehaviour
{
    static GameStatus ThisIsTheOneAndOnlyGameStatus;
    private bool saved;

    private string[] currentItems = new string[4];
    private int curHealth, curHunger, curStam;
    public int curMinute, curSecond; 

    private void Start()
    {
        if(ThisIsTheOneAndOnlyGameStatus != null)
        {
            Destroy(this.gameObject);
            return;
        }
        ThisIsTheOneAndOnlyGameStatus = this;
        GameObject.DontDestroyOnLoad(this.gameObject);
    }

    private void Update()
    {
        //if(Input.GetKeyDown(KeyCode.P))
        //{
        //    Load();
        //}
    }

    public void Load()
    {
        if (saved)
        {
            //Inv items
            NewInventory inventory = FindFirstObjectByType<NewInventory>();
            inventory.LoadInventory(currentItems);

            //health, hunger, stamina
            HealthHunger healthHunger = FindFirstObjectByType<HealthHunger>();
            healthHunger.health = curHealth;
            healthHunger.hunger = curHunger;
            healthHunger.stamina = curStam;

            //Timer
            TimerBehavior timerBehavior = FindFirstObjectByType<TimerBehavior>();
            timerBehavior.currentMinute = curMinute;
            timerBehavior.currentSecond = curSecond;
        }
    }

    public void Save()
    {
        print("saved");
        saved = true;
        NewInventory inventory = FindFirstObjectByType<NewInventory>();
        currentItems = inventory.InvItems;

        HealthHunger healthHunger = FindFirstObjectByType<HealthHunger>();
        curHealth = healthHunger.health;
        curHunger = healthHunger.hunger;
        curStam = healthHunger.stamina;

        TimerBehavior timerBehavior = FindFirstObjectByType<TimerBehavior>();
        curMinute = timerBehavior.currentMinute;
        curSecond = timerBehavior.currentSecond;
    }
}
