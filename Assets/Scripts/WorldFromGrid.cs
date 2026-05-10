using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WorldFromGrid : MonoBehaviour
{
    public Transform entityParent;
    public GameObject playerPrefab;
    public GameObject enemyPrefab;

    public Transform environmentParent;
    public Transform interactionParent;
    public Color movementColor;
    public Color attackColor;
    public Color impossibleAttackColor;
    public Color goldColor;
    public Color exitColor;

    public GameObject cellPrefab;
    public GameObject northPrefab;
    public GameObject southPrefab;

    public GameObject wantRotationPrefab;
    public GameObject wantAttackPrefab;

    public Vector2 xGap;
    public Vector2 yGap;

    public EntityData playerData;
    public List<EntityData> enemyDataList;

    public Camera cam;

    public void GenerateWorldFromGrid(RuleGenerationData ruleGenerationData, int[][] grid){
        RemoveEnvironment();

        cam.transform.position = new Vector3(xGap.x * (grid.Length-1), 0, -10);

        for (int x = 0; x < grid.Length; x++){
            for (int y = 0; y < grid.Length; y++){
                int sortingOrder = 0;
                Sprite sprite = null;
                if (grid[x][y] == -1){
                    if ((x % 2 != 0 || y % 2 != 0) && ((x+1) % 2 != 0 || (y+1) % 2 != 0)){
                        sprite = ChoiceFloorSprite(ruleGenerationData.voidSprite_0, grid, x, y);
                    }
                    else {
                        sprite = ChoiceFloorSprite(ruleGenerationData.voidSprite_1, grid, x, y);
                    }
                }
                else if (grid[x][y] == 0){
                    sprite = ruleGenerationData.floorSprite_0;
                    if ((x % 2 != 0 || y % 2 != 0) && ((x+1) % 2 != 0 || (y+1) % 2 != 0)){
                        sprite = ruleGenerationData.floorSprite_1;
                    }
                }
                else if (grid[x][y] == 1){
                    sprite = ruleGenerationData.wallSprite;
                    sortingOrder = 2;
                }

                GameObject obj = Instantiate(cellPrefab, x * xGap + y * yGap, Quaternion.identity, environmentParent);
                obj.GetComponent<SpriteRenderer>().sortingOrder = sortingOrder;
                obj.GetComponent<SpriteRenderer>().sprite = sprite;
                obj.name = x + ", " + y;
            }
        }

        //BORDURES
        for (int x = 0; x < grid.Length; x++){
            for (int y = 0; y < grid.Length; y++){
                if ((y == 0 || y == grid.Length - 1) || ((x == 0 || x == grid.Length - 1) && (y != 0 && y != grid.Length - 1))) {
                    GameObject obj = Instantiate(cellPrefab, x * xGap + y * yGap, Quaternion.identity, environmentParent);
                    obj.GetComponent<SpriteRenderer>().sortingOrder = -1;
                    obj.GetComponent<SpriteRenderer>().sprite = ruleGenerationData.sideSprite;
                    obj.name = "side : " + x + ", " + y;
                }
            }
        }

        //NORTH && SOUTH
        /*
        for (int x = 0; x < grid.Length; x++){
            int y = grid.Length-1;
            if (((x % 2 != 0 || y % 2 != 0) && ((x+1) % 2 != 0 || (y+1) % 2 != 0) || grid[x][y] != 0) == false) Instantiate(northPrefab, x * xGap + y * yGap, Quaternion.identity, environmentParent);
            y = 0;
            if (((x % 2 != 0 || y % 2 != 0) && ((x+1) % 2 != 0 || (y+1) % 2 != 0) || grid[x][y] != 0) == false) Instantiate(southPrefab, x * xGap + y * yGap, Quaternion.identity, environmentParent);
        }
        */
    }
    Sprite ChoiceFloorSprite(Sprite[] sprites, int[][] grid, int x, int y){
        int upValue = GetGridValue(grid, x, y + 1);
        int downValue = GetGridValue(grid, x, y - 1);
        int rightValue = GetGridValue(grid, x + 1, y);
        int leftValue = GetGridValue(grid, x - 1, y);

        //normal void
        if (upValue != -1){
            if (leftValue != -1){
                return sprites[0];
            }
            else {
                return sprites[1];
            }
        }
        if (leftValue != -1){
            return sprites[2];
        }
        return sprites[5];
    }
    public int GetGridValue(int[][] grid, int x, int y){
        if (x < 0 || y < 0 || x >= grid.Length || y >= grid.Length) return -2;
        return grid[x][y];
    }

    public void MoveEntity(EntityStatus entityStatus, Vector2Int position){
        entityStatus.GetEntityTransform().position = position.x * xGap + position.y * yGap;
        entityStatus.SetEntityPosition(position);
    }

    public void GeneratePlayer(EntityStatus entityStatus, bool soft){
        if (soft){
            entityStatus.SetEntityTransform(Instantiate(playerPrefab, entityStatus.GetEntityPosition().x * xGap + entityStatus.GetEntityPosition().y * yGap, Quaternion.identity, entityParent).transform);
            entityStatus.SetEntityDirection(entityStatus.GetEntityDirection());
            return;
        }

        entityStatus.SetEntityTransform(Instantiate(playerPrefab, entityStatus.GetEntityPosition().x * xGap + entityStatus.GetEntityPosition().y * yGap, Quaternion.identity, entityParent).transform);
        entityStatus.SetEntityData(playerData);
        entityStatus.ApplyRandomDirection();
    }
    public void GenerateEnemy(int[][] grid, EntityStatus entityStatus, bool generatePlayer){
        entityStatus.SetEntityTransform(Instantiate(enemyPrefab, entityStatus.GetEntityPosition().x * xGap + entityStatus.GetEntityPosition().y * yGap, Quaternion.identity, entityParent).transform);
        entityStatus.SetEntityData(GetRandomEnemyData());

        //DIRECTION
        if (generatePlayer) entityStatus.ApplyRandomDirection();
        else entityStatus.ApplyDirectionFromBorder(grid);
    }

    public void GenerateWantRotation(EntityStatus entityStatus){
        RemoveInteraction();

        GameObject obj = Instantiate(wantRotationPrefab, entityStatus.GetEntityTransform().position, Quaternion.identity, interactionParent);
        List<Vector2Int> directions = new List<Vector2Int>(){
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right,
        };
        directions.Remove(entityStatus.GetEntityDirection());

        foreach (Vector2Int direction in directions){
            obj = Instantiate(cellPrefab, (entityStatus.GetEntityPosition().x + direction.x) * xGap + (entityStatus.GetEntityPosition().y + direction.y) * yGap, Quaternion.identity, interactionParent);
            obj.GetComponent<SpriteRenderer>().color = goldColor;
            obj.GetComponent<SpriteRenderer>().sortingOrder = 3;
        }
    }

    public void GeneratePlayerMovement(int pa, int[][] grid, Vector2Int playerPosition, WorldManager worldManager){
        foreach (Transform childTransform in interactionParent){
            Destroy(childTransform.gameObject);
        }

        List<Vector2Int> allAvailableCell = GetAvailableCellAroundPlayer(pa, grid, playerPosition, worldManager);
        foreach (Vector2Int availableCell in allAvailableCell){
            GameObject obj = Instantiate(cellPrefab, availableCell.x * xGap + availableCell.y * yGap, Quaternion.identity, interactionParent);
            obj.GetComponent<SpriteRenderer>().color = movementColor;
            obj.GetComponent<SpriteRenderer>().sortingOrder = 1;
        }
    }
    List<Vector2Int> GetAvailableCellAroundPlayer(int pa, int[][] grid, Vector2Int playerPosition, WorldManager worldManager){
        List<Vector2Int> allCellAtRange = new List<Vector2Int>();
        for (int x = playerPosition.x - pa; x <= playerPosition.x + pa; x++){
            for (int y = playerPosition.y - pa; y <= playerPosition.y + pa; y++){
                if (GetGridValue(grid, x, y) == -2) continue;
                if (GetDistance(playerPosition, new Vector2Int(x, y)) > pa) continue;

                allCellAtRange.Add(new Vector2Int(x, y));
            }
        }

        List<Vector2Int> allAvailableCell = new List<Vector2Int>();
        PathFinding pathFinding = new PathFinding();
        foreach (Vector2Int cellAtRange in allCellAtRange){
            List<Vector2Int> path = pathFinding.FindPath(grid, playerPosition, cellAtRange, worldManager);
            if (path == null || path.Count > pa || path.Count == 0) continue;

            allAvailableCell.Add(cellAtRange);
        }

        return allAvailableCell;
    }
    int GetDistance(Vector2Int startPosition, Vector2Int endPosition){
        return Mathf.Abs(startPosition.x - endPosition.x) + Mathf.Abs(startPosition.y - endPosition.y);
    }

    public void GeneratePlayerWeapon(Weapon weapon, int[][] grid, EntityStatus playerStatus, WorldManager worldManager){
        RemoveInteraction();

        GameObject obj = Instantiate(wantAttackPrefab, playerStatus.GetEntityTransform().position, Quaternion.identity, interactionParent);
        Vector2Int range = weapon.GetWeaponData().range;

        List<List<Vector2Int>> allCellWeapon = GetAllCellWeapon(weapon.GetDirections(), range, grid, playerStatus);
        List<List<Vector2Int>> forgetCellWeapon = null;
        if (range.x > 1){
            forgetCellWeapon = GetAllCellWeapon(weapon.GetDirections(), new Vector2Int(1, range.x-1), grid, playerStatus);
        }

        for (int i = 0; i < allCellWeapon.Count; i++){
            if (forgetCellWeapon == null) GenerateWeaponCell(weapon, grid, worldManager, allCellWeapon[i], null);
            else GenerateWeaponCell(weapon, grid, worldManager, allCellWeapon[i], forgetCellWeapon[i]);
        }
    }
    public List<List<Vector2Int>> GetAllCellWeapon(List<Vector2Int> directions, Vector2Int range, int[][] grid, EntityStatus playerStatus){
        List<List<Vector2Int>> res = new List<List<Vector2Int>>();

        List<Vector2Int> directionConverted = ConvertDirections(directions, playerStatus.GetEntityDirection());
        foreach (Vector2Int direction in directionConverted){
            res.Add(GetCellWeaponDirection(direction, range, grid, playerStatus.GetEntityPosition()));
        }
        return res;
    }
    List<Vector2Int> ConvertDirections(List<Vector2Int> directions, Vector2Int playerDirection){
        List<Vector2Int> res = new List<Vector2Int>();

        foreach (Vector2Int dir in directions)
        {
            Vector2Int converted = dir;

            if (playerDirection == Vector2Int.down){
                converted = -dir;
            }
            else if (playerDirection == Vector2Int.right){
                converted = new Vector2Int(dir.y, -dir.x);
            }
            else if (playerDirection == Vector2Int.left){
                converted = new Vector2Int(-dir.y, dir.x);
            }
            res.Add(converted);
        }

        return res;
    }
    List<Vector2Int> GetCellWeaponDirection(Vector2Int direction, Vector2Int range, int[][] grid, Vector2Int playerPosition){
        if (direction == Vector2Int.zero) return new List<Vector2Int>(){ playerPosition };

        List<Vector2Int> res = new List<Vector2Int>();
        for (int i = range.x; i <= range.y; i++){
            res.Add(playerPosition + direction * i);
        }

        return res;
    }
    void GenerateWeaponCell(Weapon weapon, int[][] grid, WorldManager worldManager, List<Vector2Int> weaponCell, List<Vector2Int> forgetCell){
        List<Vector2Int> allCell = new List<Vector2Int>();
        if (forgetCell != null) allCell.AddRange(forgetCell);
        allCell.AddRange(weaponCell);

        bool stop = false;
        foreach (Vector2Int cell in allCell){
            int gridValue = GetGridValue(grid, cell.x, cell.y);
            if (gridValue == 1) stop = true;

            if (forgetCell != null && forgetCell.Contains(cell)) continue;

            GameObject obj = Instantiate(cellPrefab, cell.x * xGap + cell.y * yGap, Quaternion.identity, interactionParent);
            SpriteRenderer spriteRenderer = obj.GetComponent<SpriteRenderer>();
            spriteRenderer.sortingOrder = 1;

            //PAS PRET ou INACCESSIBLE
            if (weapon.GetIsReady() == false || stop || cell.x < 0 || cell.y < 0 || cell.x >= grid.Length || cell.y >= grid.Length){
                spriteRenderer.color = impossibleAttackColor;
                spriteRenderer.sortingOrder = 3;
                continue;
            }

            //SI ACCESSIBLE
            spriteRenderer.color = attackColor;
            if (gridValue == -1){
                spriteRenderer.color = impossibleAttackColor;
            }
            continue;
        }
    }

    public void GenerateExit(int[][] grid){
        RemoveInteraction();

        for (int y = 0; y < grid.Length; y++){
            if (grid[0][y] == 0){
                GenerateExit(-1, y);
            }
            if (grid[grid.Length-1][y] == 0){
                GenerateExit(grid.Length, y);
            }
        }
        for (int x = 0; x < grid.Length; x++){
            if (grid[x][0] == 0){
                GenerateExit(x, -1);
            }
            if (grid[x][grid.Length-1] == 0){
                GenerateExit(x, grid.Length);
            }
        }
    }
    void GenerateExit(int x, int y){
        GameObject obj = Instantiate(cellPrefab, x * xGap + y * yGap, Quaternion.identity, interactionParent);
        obj.GetComponent<SpriteRenderer>().color = exitColor;
        obj.GetComponent<SpriteRenderer>().sortingOrder = 1;
    }

    void RemoveEnvironment(){
        foreach (Transform childTransform in environmentParent){
            Destroy(childTransform.gameObject);
        }
    }
    public void RemoveEntity(){
        foreach (Transform childTransform in entityParent){
            Destroy(childTransform.gameObject);
        }
    }
    void RemoveInteraction(){
        foreach (Transform childTransform in interactionParent){
            Destroy(childTransform.gameObject);
        }
    }

    EntityData GetRandomEnemyData(){
        int rdm = Random.Range(0, enemyDataList.Count);
        return enemyDataList[rdm];
    }

    public Transform uiParent;
    public float addPosValueY;
    public GameObject valuePrefab;

    public void GenerateGoldValue(EntityStatus entityStatus, int value){
        GenerateValue(entityStatus, value, goldColor);
    }
    public void GenerateDamageValue(EntityStatus entityStatus, int value){
        GenerateValue(entityStatus, value, attackColor);

        entityStatus.GetEntityTransform().GetComponentInChildren<TextMeshProUGUI>().text = entityStatus.GetEntityStats().GetHealth() + "/" + entityStatus.GetEntityStats().GetHealthMax();
    }
    void GenerateValue(EntityStatus entityStatus, int value, Color color){
        if (value == 0) return;
        string text = value > 0 ? "+" + value : value.ToString();

        Transform canvasTransform = entityStatus.GetEntityTransform().GetComponentInChildren<Canvas>().transform;
        GameObject obj = Instantiate(valuePrefab, canvasTransform);
        obj.transform.localPosition = Vector2.zero + new Vector2(0, addPosValueY);

        obj.GetComponentInChildren<Rigidbody2D>().linearVelocity = Vector2.up * 0.5f;
        obj.GetComponentInChildren<TextMeshProUGUI>().color = color;
        obj.GetComponentInChildren<TextMeshProUGUI>().text = text;

        Destroy(obj, 1f);
    }

}
