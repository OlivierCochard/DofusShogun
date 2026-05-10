using UnityEngine;
using TMPro;

public class EntityStatus
{
    private Vector2Int entityPosition;
    private EntityStats entityStats;
    private Transform entityTransform;
    private Vector2Int entityDirection;

    public EntityStatus(Vector2Int entityPosition){
        this.entityPosition = entityPosition;
    }

    public void SetEntityDirection(Vector2Int entityDirection){
        this.entityDirection = entityDirection;

        bool flipX = false;
        if (entityDirection == Vector2Int.down || entityDirection == Vector2Int.left){
            flipX = true;
        }
        entityTransform.GetComponent<SpriteRenderer>().flipX = flipX;

        Sprite sprite = entityStats.GetEntityData().sprites[1];
        if (entityDirection == Vector2Int.down || entityDirection == Vector2Int.right){
            sprite = entityStats.GetEntityData().sprites[0];
        }
        entityTransform.GetComponent<SpriteRenderer>().sprite = sprite;
    }
    public void SetEntityPosition(Vector2Int entityPosition){
        this.entityPosition = entityPosition;
    }
    public void SetEntityData(EntityData entityData){
        entityStats = new EntityStats(entityData);
    }
    public void SetEntityTransform(Transform entityTransform){
        this.entityTransform = entityTransform;
    }

    public Vector2Int GetEntityDirection(){ return entityDirection; }
    public Transform GetEntityTransform(){ return entityTransform; }
    public Vector2Int GetEntityPosition(){ return entityPosition; }
    public EntityStats GetEntityStats(){ return entityStats; }

    public void ApplyRandomDirection(){
        Vector2Int[] directions = new Vector2Int[4]{
            Vector2Int.up,
            Vector2Int.right,
            Vector2Int.left,
            Vector2Int.down,
        };
        int rdm = Random.Range(0, directions.Length);
        SetEntityDirection(directions[rdm]);
    }
    public void ApplyDirectionFromBorder(int[][] grid){
        if (entityPosition.y == 0) SetEntityDirection(Vector2Int.up);
        else if (entityPosition.y == grid.Length-1) SetEntityDirection(Vector2Int.down);
        else if (entityPosition.x == 0) SetEntityDirection(Vector2Int.right);
        else if (entityPosition.x == grid.Length-1) SetEntityDirection(Vector2Int.left);
        else SetEntityDirection(Vector2Int.zero);
    }

    public void ApplyDeath(){
        SpriteRenderer spriteRenderer = entityTransform.GetComponent<SpriteRenderer>();
        EntityData entityData = entityStats.GetEntityData();
        spriteRenderer.sortingOrder = 1;
        if (spriteRenderer.sprite == entityData.sprites[0]){
            spriteRenderer.sprite = entityData.sprites[2];
        }
        else if (spriteRenderer.sprite == entityData.sprites[1]){
            spriteRenderer.sprite = entityData.sprites[3];
        }
        else spriteRenderer.sprite = null;

        spriteRenderer = entityTransform.GetComponentsInChildren<SpriteRenderer>()[1];
        spriteRenderer.color = Color.clear;

        entityTransform.GetComponentInChildren<TextMeshProUGUI>().text = "";
    }
    public void PrepareCollect(Color color){
        SpriteRenderer spriteRenderer = entityTransform.GetComponent<SpriteRenderer>();
        spriteRenderer.sortingOrder = 2;
        spriteRenderer = entityTransform.GetComponentsInChildren<SpriteRenderer>()[1];
        spriteRenderer.color = color;
    }
}
