using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FactoryData", menuName = "Scriptable Objects/FactoryData")]
public class FactoryData : BuildingData
{
    public List<ItemData> itemsToProduce = new();
    public int SlotsCount;
}
