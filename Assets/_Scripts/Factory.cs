using UnityEngine;

public class Factory : MonoBehaviour
{
    public Inventory inventory;
    private Production production;

    [SerializeField] private FactoryData factoryData;

    [SerializeField] private DisplayInventory displayInventory;

    private ItemData _item;
    private void Awake()
    {
        inventory = new(factoryData.SlotsCount);
        production = new(factoryData.itemsToProduce)
        {
            inventory = inventory
        };

        inventory.OnChanged += StartProduction;
        displayInventory.currentInventory = inventory;
        inventory.OnChanged += displayInventory.UpdateSlot;
        StartCoroutine(production.Produce(factoryData.itemsToProduce[0]));
    }

    public void StartProduction(int index,ItemData item, int quantity)
    {
        if (!production.isProducing && inventory.GetAmountThatFits(production.itemsToProduce[0], production.itemsToProduce[0].quantityPerCycle) > 0) StartCoroutine(production.Produce(production.itemsToProduce[0]));
    }

    public void TestRemove()
    {
        inventory.RemoveItem(production.itemsToProduce[0], 15);
    }
}
