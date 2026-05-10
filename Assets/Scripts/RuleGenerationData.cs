using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/RuleGenerationData", order = 1)]
public class RuleGenerationData : ScriptableObject
{   
    public Vector2Int cellAvailablePercentage;
    public Vector2Int wallRule;
    public Vector2Int voidRule;

    public Sprite[] voidSprite_0;
    public Sprite[] voidSprite_1;
    public Sprite floorSprite_0;
    public Sprite floorSprite_1;
    public Sprite wallSprite;
    public Sprite sideSprite;

    public int mapSize;
}
