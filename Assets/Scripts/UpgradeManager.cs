using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public UpgradeData[] weaponsUpgrade;
    public UpgradeData[] entitysUpgrade;

    private UpgradeData GetRandomWeaponUpgrade(){
        int rdm = Random.Range(0, weaponsUpgrade.Length);
        return weaponsUpgrade[rdm];
    }
    private UpgradeData GetRandomEntityUpgrade(){
        int rdm = Random.Range(0, entitysUpgrade.Length);
        return entitysUpgrade[rdm];
    }
    public UpgradeData GetRandomUpgradeData(){
        UpgradeData upgradeDada = null;

        int rdm = Random.Range(0, 2);
        if (rdm == 0){
            upgradeDada = GetRandomWeaponUpgrade();
        }
        else {
            upgradeDada = GetRandomEntityUpgrade();
        }

        return upgradeDada;
    }
}
