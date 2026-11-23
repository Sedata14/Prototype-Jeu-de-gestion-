using Unity.VisualScripting;
using UnityEngine;

public class TestContract : MonoBehaviour
{
    private Inventory InventorySource;
    private Inventory InventoryTarget;

    public Factory factory;
    public Warehouse warehouse;

    public ItemData item;

    public bool isRunning;

    Contract contract;

    public void Start()
    {
        InventorySource = factory.inventory;
        InventoryTarget = warehouse.inventory;

        contract = new(InventorySource, InventoryTarget, item, 0, 14);
    }

    private void Update()
    {
        if (InventorySource.GetCount(item) > 0 && contract.CanDealWork() && !isRunning)
        {
           StartCoroutine(contract.DoDeal());
           isRunning = true;
        }
    }
}
