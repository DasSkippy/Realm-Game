using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupItem : MonoBehaviour
{
    public GameObject player;
    public GameObject prompt;

    public string itemName;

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
