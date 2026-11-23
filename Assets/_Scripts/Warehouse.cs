using UnityEngine;

public class Warehouse : MonoBehaviour
{
    public Inventory inventory;

    [SerializeField] private WarehouseData warehouseData;

    [SerializeField] private DisplayInventory displayInventory;

    void Awake()
    {
        inventory = new(warehouseData.SlotsCount);

        displayInventory.currentInventory = inventory;
        inventory.OnChanged += displayInventory.UpdateSlot;
    }

}
