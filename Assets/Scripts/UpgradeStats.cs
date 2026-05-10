using UnityEngine;

public class UpgradeStats
{
    private int value;
    private UpgradeData upgradeData;

    public UpgradeStats(UpgradeData upgradeData){
        value = Random.Range(upgradeData.valueRange.x, upgradeData.valueRange.y);
        this.upgradeData = upgradeData;
    }

    public UpgradeData GetUpgradeData(){ return upgradeData; }
    public int GetValue(){ return value; }
}
