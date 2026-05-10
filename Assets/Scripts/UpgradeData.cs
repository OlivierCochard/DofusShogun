using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/UpgradeData", order = 1)]
public class UpgradeData : ScriptableObject
{
    public string type;//weapon, entity, gift
    public string variable;
    public Vector2Int valueRange;
}
