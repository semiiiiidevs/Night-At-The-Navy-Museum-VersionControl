using System.Net;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemContainer : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text itemHeader;
    public TMP_Text itemDescription;
    public Image itemImage;
    public Sprite itemSprite;

    [Header("Object Information Referece")]
    public ObjectData objectData;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Initialize(int objectID)
    {
        bool objectFound = false;
        ObjectItem item;

        foreach (ObjectItem i in objectData.objects)
        {
            if(i.objectID == objectID)
            {
                objectFound = true;
                item = i;

                itemHeader.text = item.objectName;
                itemDescription.text = item.objectDescription;

                SpriteRenderer itemsr = item.objectPrefab.GetComponent<SpriteRenderer>();
                itemSprite = itemsr.sprite;

                itemImage.sprite = itemSprite;

                break;
            }
        }

        if (!objectFound)
        {
            Debug.Log("No objects found!");
        }

    }
}
