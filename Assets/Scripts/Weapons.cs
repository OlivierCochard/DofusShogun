using UnityEngine;

public class Weapons
{
    private Weapon baseWeapon;
    private Weapon rightWeapon;
    private Weapon leftWeapon;

    public Weapons(EntityData entityData){
        if (entityData.baseWeaponData != null) baseWeapon = new Weapon(entityData.baseWeaponData);
        if (entityData.rightWeaponData != null) rightWeapon = new Weapon(entityData.rightWeaponData);
        if (entityData.leftWeaponData != null) leftWeapon = new Weapon(entityData.leftWeaponData);
    }

    public void PrepareTurn(){
        if (baseWeapon != null) baseWeapon.PrepareTurn();
        if (rightWeapon != null) rightWeapon.PrepareTurn();
        if (leftWeapon != null) leftWeapon.PrepareTurn();
    }

    public Weapon GetWeapon(int index){
        if (index == 0) return baseWeapon;
        if (index == 1) return rightWeapon;
        if (index == 2) return leftWeapon;
        return null;
    }
}
