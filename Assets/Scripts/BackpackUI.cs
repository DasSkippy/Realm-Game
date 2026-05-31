using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class BackpackUI : MonoBehaviour
{
    public Backpack backpack;
    public GameObject textTemplate;
    public RectTransform barRect;
    public TMP_Text amountText;
    public const int BarSize = 480;

    private GameManager gameManager;

    private void Awake()
    {
        backpack = FindFirstObjectByType<Backpack>(FindObjectsInactive.Include);
        gameManager = FindFirstObjectByType<GameManager>();
    }

    public void GenText()
    {
        var contents = textTemplate.transform.parent;
        // clear
        for (int i = 0; i < contents.childCount; i++)
        {
            if (contents.GetChild(i).name == "Item")
            {
                Destroy(contents.GetChild(i).gameObject);
            }
        }
        
        int offset = 0;
        foreach (string i in GetUnique())
        {
            var text = Instantiate(textTemplate, contents);
            text.name = "Item";
            text.GetComponent<RectTransform>().anchoredPosition -= new Vector2(0,offset);
            text.GetComponent<TMP_Text>().text = $"{gameManager.FormalizeText(i)} x{GetAmountFromType(i)}";
            text.SetActive(true);
            offset += 50;
        }

        float hi = (float)BarSize / backpack.maxSize * backpack.GetItems().Count;
        barRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, hi);
        amountText.text = $"{backpack.GetItems().Count}/{backpack.maxSize}";
    }

    // LINQ is sooooooo goated bro
    private string[] GetUnique()
    {
        return backpack.GetItems().Distinct().ToArray();
    }

    private int GetAmountFromType(string type)
    {
        return backpack.GetItems().Count(s => s == type);
    }

    private float GetSize()
    {
        int count = backpack.GetItems().Count;
        if (count == 0)
        {
            return 0;
        }

        return (float) BarSize / backpack.maxSize * count;
    }
}
