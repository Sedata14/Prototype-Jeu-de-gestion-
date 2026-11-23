using UnityEngine;
using UnityEngine.UI;
[CreateAssetMenu(fileName = "BuildingData", menuName = "Scriptable Objects/BuildingData")]
public class BuildingData : ScriptableObject
{
    public new string name;
    public string description;
    public Image image;
    public int constructionCost;
    public int costPerDay;
}
