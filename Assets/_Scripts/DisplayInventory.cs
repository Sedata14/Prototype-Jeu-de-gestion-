using UnityEngine;
using System.Collections.Generic;
public class DisplayInventory : MonoBehaviour
{
    [SerializeField] private UISlot spritePrefab;
    [SerializeField] private List<UISlot> slots = new();
    [SerializeField] private float caseLength;
    [SerializeField] private int columns, rows;

    [SerializeField] private ItemData item;
    public Inventory currentInventory;

    public void Start()
    {
        InitInventory(10);
    }

    public void InitInventory(int numberOfSlots)
    {
        rows = numberOfSlots / columns;
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                var sprite = Instantiate(spritePrefab, new Vector3(x * caseLength, y * caseLength, 0), Quaternion.identity, transform);
                sprite.transform.gameObject.name = (y * columns + x).ToString();
                slots.Add(sprite);
            }
        }
    }

    public void UpdateSlot(int index,ItemData item,int quantity)
    {
        Debug.Log($"UpdateSlot {index} {item} {quantity}");
        if (item != null)
        {
            slots[index].text.text = quantity.ToString();
            slots[index].image.sprite = item.image;
        }
        else
        {
            Debug.Log($"L'item envoyé est null, je supprime l'image du slot {index}");
            slots[index].text.text = "";
            slots[index].image.sprite = slots[index].defaultSprite;
        }
    }

}

