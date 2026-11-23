using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{

    public new string name;
    public string description;
    public Sprite image;
    public int price;
    public float productionDuration;
    public int maxBySlot;
    public int quantityPerCycle;
}
