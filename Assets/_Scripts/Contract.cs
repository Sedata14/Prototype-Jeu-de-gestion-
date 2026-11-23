using UnityEngine;
using System.Collections;
public class Contract
{
    [SerializeField] private Inventory InventorySource;
    [SerializeField] private Inventory InventoryTarget;
    public ItemData item;
    public int delivered;
    public int maxPerDeal = 15;


    public Contract(Inventory inventorySource, Inventory inventoryTarget, ItemData item, int delivered, int maxPerDeal)
    {
        InventorySource = inventorySource;
        InventoryTarget = inventoryTarget;
        this.item = item;
        this.delivered = delivered;
        this.maxPerDeal = maxPerDeal;
    }

    public bool CanDealWork()
    {
        return InventorySource.GetCount(item) > 0 && InventoryTarget.GetAmountThatFits(item,item.quantityPerCycle) > 0;
    }
    
    public IEnumerator DoDeal()
    {
        Debug.Log("Je commence le contrat");
        while (CanDealWork())
        {
            Debug.Log("Je tente un contrat");
            int wanted = Mathf.Min(InventorySource.GetCount(item), maxPerDeal);
            int amount = InventoryTarget.GetAmountThatFits(item, wanted);
            InventoryTarget.AddItem(item,amount);
            Debug.Log("Contrat réussi");
            InventorySource.RemoveItem(item,amount);
            yield return new WaitForSeconds(5f);
        }

        Debug.Log("Contrat terminé");
    }
}
