using System.Collections.Generic;
using UnityEngine;

public class Weapon
{
    private WeaponData weaponData;
    private int pa;
    private Vector2Int damage;
    private Vector2Int range;
    private int remainingUsage;
    public int maxUsage;

    private List<Vector2Int> directions;

    public Weapon(WeaponData weaponData){
        this.weaponData = weaponData;

        this.pa = weaponData.pa;
        this.damage = weaponData.damage;
        this.range = weaponData.range;
        this.maxUsage = weaponData.maxUsage;
        remainingUsage = maxUsage;

        directions = new List<Vector2Int>();
        if (weaponData.directions_0 != null && weaponData.directions_0.Length == 3){
            if (weaponData.directions_0[0]) directions.Add(new Vector2Int(-1, 1));
            if (weaponData.directions_0[1]) directions.Add(new Vector2Int(0, 1));
            if (weaponData.directions_0[2]) directions.Add(new Vector2Int(1, 1));
        }
        if (weaponData.directions_1 != null && weaponData.directions_1.Length == 3){
            if (weaponData.directions_1[0]) directions.Add(new Vector2Int(-1, 0));
            if (weaponData.directions_1[1]) directions.Add(new Vector2Int(0, 0));
            if (weaponData.directions_1[2]) directions.Add(new Vector2Int(1, 0));
        }
        if (weaponData.directions_2 != null && weaponData.directions_2.Length == 3){
            if (weaponData.directions_2[0]) directions.Add(new Vector2Int(-1, -1));
            if (weaponData.directions_2[1]) directions.Add(new Vector2Int(0, -1));
            if (weaponData.directions_2[2]) directions.Add(new Vector2Int(1, -1));
        }
    }

    public void ApplyUpgrade(UpgradeStats upgradeStats){
        string variable = upgradeStats.GetUpgradeData().variable;
        int value = upgradeStats.GetValue();
        if (variable.Equals("damage")){
            damage.x += value;
            damage.y += value;
        }
        else if (variable.Equals("damage critic")){
            damage.y += value;
        }
        else if (variable.Equals("range min")){
            range.x += value;
        }
        else if (variable.Equals("range max")){
            range.y += value;
        }
        else if (variable.Equals("max usage")){
            maxUsage += value;
        }
        else Debug.Log("Unknown variable : " + variable);
    }

    public void PrepareTurn(){
        remainingUsage = maxUsage;
    }
    public void Use(){
        remainingUsage--;
    }

    public WeaponData GetWeaponData(){ return weaponData; }
    public int GetPa(){ return pa; }
    public Vector2Int GetDamage(){ return damage; }
    public Vector2Int GetRange(){ return range; }
    public int GetRemainingUsage(){ return remainingUsage; }
    public int GetMaxUsage(){ return maxUsage; }
    public List<Vector2Int> GetDirections(){ return directions; }

    public bool GetIsReady(){ return remainingUsage > 0; }
}
