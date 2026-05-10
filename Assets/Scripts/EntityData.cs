using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/EntityData", order = 1)]
public class EntityData : ScriptableObject
{
    public string nickName;
    public int healthMax;
    public int paMax;
    public int gold;
    public int critic;

    public Sprite[] sprites;
    //0: front, 1: back... 

    public WeaponData baseWeaponData;
    public WeaponData rightWeaponData;
    public WeaponData leftWeaponData;
}
