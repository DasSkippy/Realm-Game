using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System;
using TMPro;
using UnityEngine.Localization.Settings;

public class CurPickupItem
{
    public string prefabName;
    public Vector3 position;
    public Quaternion rotation;
    public bool stored;
};

public class CraftingHolderSaveData
{
    public int index;
    public bool loaded;
    public string currentItemName;
}

public class GameStatus : MonoBehaviour
{
    public List<PickupItem> startItems = new List<PickupItem>();
    public Transform startItemSpawn;

    public static GameStatus Instance;
    private bool saved;
    public bool hasLoaded;

    public bool showHelp;
    public bool stopControl;

    public int day;
    private TextMeshProUGUI dayText;

    private string[] currentItems = new string[4];
    private int curHealth, curHunger, curStam;
    private int curMinute, curSecond; 

    //PickupItems
    private List<CurPickupItem> curPickupItems = new List<CurPickupItem>();
    public List<PickupItem> prefabs = new List<PickupItem>();
    private Dictionary<string, PickupItem> prefabLookup;

    //Return Box
    public List<PickupItem> returnItems = new List<PickupItem>();
    private Transform returnItemsSpawn;

    //Player
    private Vector3 playerPos = new Vector3(-2, 1, 40.3f);
    private Quaternion playerRot;
    private Transform player;
    private Vector3 playerSpawn = new Vector3(-21.6f, 1.1f, 58);

    //Quota
    private Dictionary<string, int> maxQuotaGS = new Dictionary<string, int>();
    private Dictionary<string, int> curQuotaGS = new Dictionary<string, int>();

    //Analyzer
    private string crystalName;

    //CraftingStation
    private List<CraftingHolderSaveData> craftingHolders = new List<CraftingHolderSaveData>();

    //Blueprints
    public List<Recipes> blueprints = new List<Recipes>();

    //Backpack
    public List<string> backpackItems = new List<string>();

    //Options
    private float vol, sensx, sensy;

    //Scene transition audio
    private AudioSource transitionSource;
    private AudioClip transitionClip;

    private void Awake()
    {
        if(GameStatus.Instance == null && FindFirstObjectByType<CraftingStation>())
            blueprints = FindFirstObjectByType<CraftingStation>().unlockedRecipes;
        if(Instance != null)
        {
            Destroy(this.gameObject);
            return;
        }
        day = 1;
        Instance = this;
        GameObject.DontDestroyOnLoad(this.gameObject);

        SpawnStartItems();
        prefabLookup = new Dictionary<string, PickupItem>();
        prefabs = FindFirstObjectByType<NewInventory>().pItems;

        foreach (PickupItem prefab in prefabs)
        {
            PickupItem p = prefab;
            if (p != null)
            {
                prefabLookup[p.itemName] = prefab;
            }
        }

        FindFirstObjectByType<TutorialManager>()?.StartTutorial();

        transitionClip = Resources.Load<AudioClip>("scene_transition");
        transitionSource = gameObject.AddComponent<AudioSource>();
        transitionSource.playOnAwake = false;
        transitionSource.loop = false;
        transitionSource.spatialBlend = 0f;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (transitionClip != null)
            transitionSource.PlayOneShot(transitionClip);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Update()
    {
        if (dayText == null)
        {
            GameObject obj = GameObject.Find("Day Text");

            if (obj != null)
                dayText = obj.GetComponent<TextMeshProUGUI>();
        }

        if (dayText != null)
        {
            dayText.text = LocalizationSettings.StringDatabase.GetLocalizedString(
                "Main Menu",
                "day_UI",
                new object[] { day }
            );
        }
    }

    public void NextDay()
    {
        day++;
        FindFirstObjectByType<SmartQuotaMachine>().SetQuota();
        FindFirstObjectByType<TimerBehavior>().ResetTimer();
    }

    private void SpawnStartItems()
    {
        foreach(PickupItem item in startItems)
        {
            Instantiate(item.gameObject, startItemSpawn);
        }
    }

    public void Load()
    {
        if (saved)
        {
            print("load");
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

            //Backpack
            Backpack backpack = FindFirstObjectByType<Backpack>(FindObjectsInactive.Include);
            backpack?.Load(backpackItems);

            //Options
            OptionsUI optionsUI = FindFirstObjectByType<OptionsUI>(FindObjectsInactive.Include);
            optionsUI.sensXSlider.value = sensx;
            optionsUI.sensYSlider.value = sensy;
            optionsUI.volSlider.value = vol;
            FindFirstObjectByType<CameraController>().sensX = sensx;
            FindFirstObjectByType<CameraController>().sensY = sensy;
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

        Backpack backpack = FindFirstObjectByType<Backpack>(FindObjectsInactive.Include);
        backpackItems = new List<string>(backpack._items);

        OptionsUI optionsUI = FindFirstObjectByType<OptionsUI>(FindObjectsInactive.Include);
        vol = optionsUI.volSlider.value;
        sensx = optionsUI.sensXSlider.value;
        sensy = optionsUI.sensYSlider.value;
    }

    public void SaveLab()
    {
        SavePickupItems();
        SavePlayer();
        SaveQuota();
        crystalName = FindFirstObjectByType<CrystalAnalyzer>().activeCrystal?.crystalName;
        SaveCraftingStation();
    }

    public void LoadLab()
    {
        //Pickup Items
        LoadPickupItems();
        //Return Items
        LoadReturnItems();
        //Player
        LoadPlayer();
        //Quota
        LoadQuota();
        //Analyzer
        FindFirstObjectByType<CrystalAnalyzer>().LoadAnalyzerFromGS(crystalName);
        //Crafting
        LoadCraftingStation();
    }

    private void SavePickupItems()
    {
        PickupItem[] findAllItems = FindObjectsByType<PickupItem>(FindObjectsSortMode.None);
        foreach (PickupItem item in findAllItems)
        {
            if(item.skipSaveItem) { continue; }
            CurPickupItem curItem = new CurPickupItem();
            curItem.prefabName = item.itemName;
            curItem.position = item.transform.position;
            curItem.rotation = item.transform.rotation;
            curItem.stored = item.stored;
            curPickupItems.Add(curItem);
        }
    }

    private void SavePlayer()
    {
        player = GameObject.Find("Player").transform;
        playerPos = playerSpawn;
        playerRot = Quaternion.Euler(new Vector3(0, 180, 0));
    }

    private void SaveQuota()
    {
        var quotaMachine = FindFirstObjectByType<SmartQuotaMachine>();
        maxQuotaGS = new Dictionary<string, int>(quotaMachine.maxQuota);
        curQuotaGS = new Dictionary<string, int>(quotaMachine.curQuota);
    }

    private void LoadPickupItems()
    {
        foreach (CurPickupItem item in curPickupItems)
        {
            if (prefabLookup.TryGetValue(item.prefabName, out PickupItem prefab))
            {
                GameObject newItem = Instantiate(prefab.gameObject, item.position, item.rotation);
                newItem.GetComponent<PickupItem>().stored = item.stored;
            }
        }

        curPickupItems.Clear();
    }

    private void LoadReturnItems()
    {
        returnItemsSpawn = GameObject.Find("Return Item Spawn").transform;
        foreach (PickupItem obj in returnItems)
        {
            Debug.Log(obj.name + returnItems.Count);
            Instantiate(obj, returnItemsSpawn);
        }
        returnItems.Clear();
    }

    private void LoadPlayer()
    {
        player = GameObject.Find("Player").transform;
        player.position = playerPos;
        player.rotation = playerRot;
    }

    private void LoadQuota()
    {
        if(saved)
        {
            hasLoaded = true;
            var quotaMachine = FindFirstObjectByType<SmartQuotaMachine>();
            quotaMachine.maxQuota = new Dictionary<string, int>(maxQuotaGS);
            quotaMachine.curQuota = new Dictionary<string, int>(curQuotaGS);
            quotaMachine.SetDisplay();
        }
    }

    private void SaveCraftingStation()
    {
        NewCraftingItemHolders[] findAllHolders = FindObjectsByType<NewCraftingItemHolders>(FindObjectsSortMode.None);
        foreach (var holder in findAllHolders)
        {
            //Debug.Log(holder.name + " " + holder.currentItemName);
            CraftingHolderSaveData curHolder = new CraftingHolderSaveData();
            curHolder.index = holder.index;
            curHolder.loaded = holder.loaded;
            curHolder.currentItemName = holder.currentItemName;
            craftingHolders.Add(curHolder);
            //Debug.Log($"SAVING holder {holder.index} name: '{holder.currentItemName}'");
        }
    }

    private void LoadCraftingStation()
    {
        NewCraftingItemHolders[] findAllHolders = FindObjectsByType<NewCraftingItemHolders>(FindObjectsSortMode.None);
        foreach (var holder in findAllHolders)
        {
            foreach(var curHolder in craftingHolders)
            {
                if(curHolder.index == holder.index)
                {
                    //Debug.Log("Loading: " + curHolder.currentItemName);
                    holder.currentItemName = curHolder.currentItemName;
                    holder.loaded = curHolder.loaded;
                    holder.LoadFromSave();
                    break;
                }
            }
        }
        craftingHolders.Clear();
    }
}
