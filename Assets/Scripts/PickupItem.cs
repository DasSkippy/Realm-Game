using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupItem : MonoBehaviour
{
    public GameObject player;
    public GameObject prompt;

    public string itemName;

    private void Start()
    {
        if (player == null)
            player = FindFirstObjectByType<PlayerController>().gameObject;
        if (prompt == null)
            prompt = GameObject.Find("Prompt");
    }

    public void SetActive(bool value)
    {
        gameObject.SetActive(value);
    }

    private void OpenPrompt()
    {
        prompt.SetActive(true);
    }

    private void ClosePrompt()
    {
        prompt.SetActive(false);
    }
}
