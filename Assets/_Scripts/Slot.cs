using UnityEngine;
public class Slot
{
    public ItemData item = null;
    private int quantity = 0;
    public int Quantity
    {
        get { return quantity; }
        set {
            quantity = Mathf.Max(0, value);
            if (quantity == 0) item = null;  
        }
    }
}
