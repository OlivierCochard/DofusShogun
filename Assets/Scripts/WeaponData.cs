using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/WeaponData", order = 1)]
public class WeaponData : ScriptableObject
{
    public int pa;
    public Vector2Int damage;
    public Vector2Int range;
    public int maxUsage;
    public Sprite sprite;

    public bool[] directions_0;
    public bool[] directions_1;
    public bool[] directions_2;
}
