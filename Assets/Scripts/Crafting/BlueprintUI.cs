using UnityEngine;
using RealmGame;
using RealmGame.Event;
using TMPro;
using System.Collections.Generic;

public class BlueprintUI : MonoBehaviour, IInteractable
{
    private GameManager gameManager;

    public GameObject menu;
    public GameObject bars;
    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI itemDescriptionText;
    public TextMeshProUGUI pageNumberText;

    private CraftingStation craftingStation;
    private List<Recipes> recipes = new List<Recipes>();

    private int currentPage;
    private int maxPages;
    public bool menuOpened;

    private void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        craftingStation = FindFirstObjectByType<CraftingStation>();
    }

    public void Update()
    {
        recipes = craftingStation.unlockedRecipes;
        maxPages = recipes.Count;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseMenu();
        }

        if(menuOpened)
        {
            GameStatus.Instance.stopControl = true;
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll > 0f)
            {
                SetPage(1);
            } else if (scroll < 0f)
            { 
                SetPage(-1);
            }
        } else
        {
            GameStatus.Instance.stopControl = false;
        }

        pageNumberText.text = currentPage + "/" + maxPages;
    }

    public void CloseMenu()
    {
        menuOpened = false;
        gameManager.stopGame = false;
        FindFirstObjectByType<CameraController>().canControl = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        menu.SetActive(false);
        bars.SetActive(true);
        itemDescriptionText.text = "";
    }

    public void OnInteract(InteractContextParameters p)
    {
        currentPage = 1;
        menuOpened = true;
        OpenMenu();
    }

    private void OpenMenu()
    {
        gameManager.stopGame = true;
        FindFirstObjectByType<CameraController>().canControl = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        menu.SetActive(true);
        bars.SetActive(false);
        ShowPage();
    }

    private void ShowPage()
    {
        itemDescriptionText.text = "";
        Recipes recipe = recipes[currentPage - 1];

        itemNameText.text = gameManager.FormalizeText(recipe.itemName);
        foreach (var material in recipe.materialCounts)
        {
            itemDescriptionText.text += "- x" + material.amount + " " + material.materialName + "\n";
        }
    }

    public void SetPage(int pageInc)
    {
        currentPage += pageInc;
        if (currentPage < 1)
            currentPage = 1;
        else if (currentPage > maxPages)
            currentPage = maxPages;

        ShowPage();
    }
}
