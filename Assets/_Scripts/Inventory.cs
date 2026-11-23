using System;
using System.Collections.Generic;
using UnityEngine;
public class Inventory
{
    public List<Slot> slots = new ();
    public ItemData itemtest;
    public event Action<int,ItemData, int> OnChanged;
    public Inventory(int slotCount)
    {
        for (int i = 0; i < slotCount; i++) slots.Add(new Slot());
        Debug.Log($"Initialized an inventory with : {slots.Count} slots");
    }

    public bool HasItem(ItemData item)
    {
        foreach (Slot slot in slots) 
        {
            if (slot.item == item) {  return true; }
        }
        return false;
    }

    public int GetCount(ItemData item)
    {
        int count = 0;
        foreach (var slot in slots)
        {
            if(slot.item == item && slot.Quantity > 0) count += slot.Quantity;
        }
        return count;
    }

    public int GetTotalCount()
    {
        int total = 0;  
        foreach (var slot in slots)
        {
            if(slot.item != null)
            {
                total = slot.Quantity;
            }
        }
        return total;   
    }

    public int GetAmountThatFits(ItemData item, int quantity)
    {
        int amountThatFits = 0;
        foreach (var slot in slots)
        {
            if (slot.item == null) amountThatFits += item.maxBySlot;
            else if (slot.item == item) amountThatFits += item.maxBySlot - slot.Quantity;

            if (amountThatFits >= quantity) return quantity;
        }
        return amountThatFits;
    }

    public void AddItem(ItemData item,int quantity)
    {
        int remaining = quantity;
        for(int i = 0; i < slots.Count; i++)
        {
            if (slots[i].item == item && slots[i].Quantity < item.maxBySlot)
            {
                int amountThatFits = item.maxBySlot - slots[i].Quantity;
                int quantityToAdd = Mathf.Min(remaining, amountThatFits);
                remaining -= quantityToAdd;
                slots[i].Quantity += quantityToAdd;
                OnChanged?.Invoke(i, item, slots[i].Quantity);
            }
            if (remaining <= 0) return;
        }

        for (int y = 0; y < slots.Count; y++)
        {
            if (slots[y].item == null)
            {
                int quantityToAdd = Mathf.Min(remaining, item.maxBySlot);
                slots[y].item = item;
                slots[y].Quantity = quantityToAdd;
                remaining -= quantityToAdd;
                OnChanged?.Invoke(y, item, slots[y].Quantity);

            }
            if (remaining <= 0) return;
        }


    }

    public void RemoveItem(ItemData item, int quantity) 
    {
        int remaining = quantity;
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].item == item)
            {
                int quantityToRemove = Mathf.Min(remaining, slots[i].Quantity);
                slots[i].Quantity -= quantityToRemove;
                remaining -= quantityToRemove;
                if (slots[i].Quantity <= 0)
                {
                    Debug.Log("Le slot , contenant {slots[i].Quantity} {slots[i].item.name} va être nettoyer.");
                    slots[i].item = null;
                }
                OnChanged?.Invoke(i, slots[i].item, slots[i].Quantity);
                Debug.Log("On a remove :)");
            }
            if (remaining <= 0) return;
        }
    }
}
