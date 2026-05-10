using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/LevelData", order = 1)]
public class LevelData : ScriptableObject
{   
    public RuleGenerationData ruleGenerationData;
    public EntityData[] enemysData;
    public EntityData bossData;
    public int[] enemysAmount_0;
    public int[] enemysAmount_1;
    public int[] enemysAmount_2;
    //public int mapsSize;
}
