using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;

public enum ObjectType
{
    Collectable,
    Minigame,
    NPC
}

public class ObjectInformation : MonoBehaviour, IPointerClickHandler
{
    public UIManager uiManager;

    public ObjectType objectType;
    public int ItemID;
    public string ItemName;
    public string ItemDescription;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        uiManager = GameObject.Find("UI Manager").GetComponent<UIManager>();

        if (uiManager == null) 
        {
            Debug.LogError("No UI Manager Found");
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void CollectObject(int itemID)
    {
        List<int> currentObjectsCollected = GameManager.Instance.collectedObjectIDList;

        if (!currentObjectsCollected.Contains(itemID)) 
        {
            currentObjectsCollected.Add(itemID);
        }
        else
        {
            Debug.Log("Item already found");
        }
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        // Detects left clicks by default
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            Debug.Log($"{gameObject.name} was clicked!");


            switch (objectType)
            {
                case ObjectType.Collectable:
                    CollectObject(ItemID);
                    uiManager.OpenDialogue(ItemID);
                    break;

                case ObjectType.Minigame:
                    uiManager.OpenDialogue(ItemID);
                    break;

                case ObjectType.NPC:
                    uiManager.OpenDialogue(ItemID);
                    break;
            }
        }
    }
}
