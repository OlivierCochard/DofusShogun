using UnityEngine;

public class EntityStats
{
    private Weapons weapons;
    private EntityData entityData;
    private int healthMax;
    private int health;
    private int paMax;
    private int pa;
    private int gold;
    private int critic;

    public EntityStats(EntityData entityData){
        weapons = new Weapons(entityData);
        this.entityData = entityData;
        healthMax = entityData.healthMax;
        health = healthMax;
        paMax = entityData.paMax;
        pa = paMax;
        gold = entityData.gold;
        critic = entityData.critic;
    }

    public EntityData GetEntityData(){ return entityData; }
    public Weapons GetWeapons(){ return weapons; }
    public int GetHealthMax(){ return healthMax; }
    public int GetHealth(){ return health; }
    public int GetCritic(){ return critic; }

    public int GetPaMax(){ return paMax; }
    public int GetPa(){ return pa; }
    public void RemovePa(int amount){
        pa -= amount;
    }

    public int GetGold(){ return gold; }
    public void AddGold(int amount){
        gold += amount;
    }

    public void PrepareTurn(){
        pa = paMax;

        Weapons weapons = GetWeapons();
        if (weapons != null) weapons.PrepareTurn();
    }

    public void ApplyDamage(int amount){
        health -= amount;
    }

    public void ApplyUpgrade(UpgradeStats upgradeStats){
        string variable = upgradeStats.GetUpgradeData().variable;
        int value = upgradeStats.GetValue();
        if (variable.Equals("pa")){
            paMax += value;
        }
        else if (variable.Equals("critic")){
            critic += value;
        }
        else if (variable.Equals("health")){
            health += value;
            healthMax += value;
        }
        else Debug.Log("Unknown variable : " + variable);
    }
}
