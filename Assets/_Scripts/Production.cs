using System.Collections.Generic;
using System.Collections;
using UnityEngine;
public class Production
{
    public List<ItemData> itemsToProduce = new();

    public bool isProducing;

    public Inventory inventory;
    public Production(List<ItemData> itemDatas)
    {
        for (int i = 0; i < itemDatas.Count; i++)
        {
            itemsToProduce.Add(itemDatas[i]);
        }
    }

    public IEnumerator Produce(ItemData item)
    {
        isProducing = true;
        //Debug.Log($"On tente d'ajouter {item.name}, combien peut rentrer ? {inventory.GetAmountThatFits(item, item.quantityPerCycle)}");
        while (inventory.GetAmountThatFits(item, item.quantityPerCycle) > 0)
        {
            yield return new WaitForSeconds(item.productionDuration);
            inventory.AddItem(item, item.quantityPerCycle);
            //Debug.Log("Added an item");
         
        }

        //Debug.Log("fin de prod");
        isProducing = false;
    }

    public bool CanProduce(ItemData item)
    {
        return inventory.GetAmountThatFits(item, item.quantityPerCycle) > 0;
    }
}
