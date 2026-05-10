using System.Collections.Generic;
using UnityEngine;

public class WorldManager : MonoBehaviour
{
    public FightManager fightManager;
    public UiManager uiManager;

    public WorldFromGrid worldFromGrid;

    private int distanceMinimalSecuriteSpawnEnemy;
    public int minimumTryAmountToSpawnEntity;

    private EntityStatus playerStatus;
    private List<EntityStatus> entityStatusList;
    private List<EntityStatus> entityStatusDeadList;
    private int currentEntityStatusIndex;

    private int[][] grid;
    private int spawnEntityTryAmount;

    private LevelManager levelManager;
    private bool canExplore;
    public PlayerControler playerControler;
    private Vector2Int nextPlayerPosition;

    private int turnNumber;
    private float turnNextWave;

    public UpgradeManager upgradeManager;

    public EntityStatus GetPlayerStatus(){ return playerStatus; }

    public void GenerateWorld(LevelManager levelManager){
        this.levelManager = levelManager;
        LevelData levelData = levelManager.GetLevelData();
        if (levelData == null) return;

        distanceMinimalSecuriteSpawnEnemy = levelData.ruleGenerationData.mapSize;

        turnNumber = 1;
        currentEntityStatusIndex = 0;
        turnNextWave = 1 + levelManager.GetEnemyAmount() * 4;
        uiManager.ModifyPopup();

        GridFromRuleGeneration gridFromRuleGeneration = new GridFromRuleGeneration();
        gridFromRuleGeneration.GenerateGridFromRuleGeneration(levelData.ruleGenerationData, levelManager.GetMapSize());
        grid = gridFromRuleGeneration.GetGrid();

        //verifie que le monde contient les 3 types de tuiles + nombre optimal de tuiles infranchissables
        List<int> valueList = new List<int>();
        int cellAvailable = 0;
        for (int x = 0; x < grid.Length; x++){
            for (int y = 0; y < grid.Length; y++){
                valueList.Add(grid[x][y]);
                if (grid[x][y] != 0) continue;
                cellAvailable++;
            }
        }
        float cellAvailablePercentage = ((float)cellAvailable / (float)(grid.Length * grid.Length)) * 100f;
        if ((valueList.Contains(-1) == false || valueList.Contains(0) == false || valueList.Contains(1) == false) || (cellAvailablePercentage < levelData.ruleGenerationData.cellAvailablePercentage.x || cellAvailablePercentage > levelData.ruleGenerationData.cellAvailablePercentage.y)){
            GenerateWorld(levelManager);
            return;
        }

        worldFromGrid.GenerateWorldFromGrid(levelData.ruleGenerationData, grid);


        int xPos = -1;
        int yPos = -1;
        if (playerStatus != null){
            xPos = playerStatus.GetEntityPosition().x;
            yPos = playerStatus.GetEntityPosition().y;

            Vector2Int direction = playerStatus.GetEntityDirection();
            if (direction == Vector2Int.up || direction == Vector2Int.down){
                if (yPos == 0) yPos = grid.Length-1;
                else yPos = 0;
            }
            else if (direction == Vector2Int.right || direction == Vector2Int.left){
                if (xPos == 0) xPos = grid.Length-1;
                else xPos = 0;
            }
        }
        nextPlayerPosition = new Vector2Int(xPos, yPos);
        GenerateEntitys(levelManager.GetEnemyAmount(), nextPlayerPosition, true);


        worldFromGrid.GeneratePlayerMovement(playerStatus.GetEntityStats().GetPa(), grid, playerStatus.GetEntityPosition(), this);
        uiManager.HealthRefresh(playerStatus.GetEntityStats());
        uiManager.PaRefresh(playerStatus.GetEntityStats());
        uiManager.LevelManagerRefresh(levelManager);
    }

    public void ApplyNextTurn(){
        if (canExplore) return;

        uiManager.ModifyPopup();
        uiManager.WeaponInfo();
        uiManager.LevelManagerRefresh(levelManager);
        uiManager.ResetWeaponLogo(playerStatus.GetEntityStats().GetWeapons());

        currentEntityStatusIndex++;
        if (currentEntityStatusIndex >= entityStatusList.Count){
            currentEntityStatusIndex = 0;
        }

        entityStatusList[currentEntityStatusIndex].GetEntityStats().PrepareTurn();
        if (playerStatus == entityStatusList[currentEntityStatusIndex]){
            //FIN DE DELAI WAVE
            turnNumber++;
            if (turnNumber >= turnNextWave){
                int nextEnemyAmount = levelManager.NextWave();
                if (nextEnemyAmount != -1){
                    GenerateEntitys(nextEnemyAmount, playerStatus.GetEntityPosition(), false);
                    turnNextWave = turnNumber + (nextEnemyAmount * 4);
                    ApplyNextTurn();
                    return;
                }
                turnNextWave = Mathf.Infinity;
            }

            playerControler.PrepareTurn();
            uiManager.WeaponRefresh(playerStatus.GetEntityStats().GetWeapons());
            uiManager.PaRefresh(playerStatus.GetEntityStats());
            worldFromGrid.GeneratePlayerMovement(playerStatus.GetEntityStats().GetPa(), grid, playerStatus.GetEntityPosition(), this);
            return;
        }

        //BOT
        ApplyNextTurn();
    }

    public void ApplyPlayerDirection(Vector2Int direction){
        ApplyEntityDirection(playerStatus, direction);
    }
    void ApplyEntityDirection(EntityStatus entityStatus, Vector2Int direction){
        Vector2Int newPosition = direction + entityStatus.GetEntityPosition();

        if (canExplore == false){
            if (IsCellAccessible(newPosition) == false || EntityOnPosition(newPosition) != null || playerStatus.GetEntityStats().GetPa() < 1) return;

            entityStatus.SetEntityDirection(direction);
            worldFromGrid.MoveEntity(entityStatus, newPosition);
            if (playerStatus == entityStatus){
                RemoveUpdateEntityPa(playerStatus, 1);
                worldFromGrid.GeneratePlayerMovement(playerStatus.GetEntityStats().GetPa(), grid, playerStatus.GetEntityPosition(), this);
            }
            return;
        }

        //EXIT
        if (IsCellAccessible(newPosition) == false && IsCellExit(newPosition)){
            canExplore = false;
            levelManager.NextMap();
            entityStatus.GetEntityStats().PrepareTurn();
            entityStatus.SetEntityDirection(direction);
            GenerateWorld(levelManager);
            UpgradeData upgradeData = upgradeManager.GetRandomUpgradeData();
            uiManager.CastUpgrade(upgradeData);
            return;
        }

        //CAN EXPLORE
        if (IsCellAccessible(newPosition) == false) return;

        LootOnPosition(newPosition);
        entityStatus.SetEntityDirection(direction);
        worldFromGrid.MoveEntity(entityStatus, newPosition);
        return;
    }
    void LootOnPosition(Vector2Int position){
        for (int i = 0; i < entityStatusDeadList.Count; i++){
            if (position == entityStatusDeadList[i].GetEntityPosition() == false){ continue; }

            playerStatus.GetEntityStats().AddGold(entityStatusDeadList[i].GetEntityStats().GetGold());
            uiManager.CastGoldEvolution(entityStatusDeadList[i].GetEntityStats().GetGold());
            worldFromGrid.GenerateGoldValue(playerStatus, entityStatusDeadList[i].GetEntityStats().GetGold());
            uiManager.GoldRefresh(playerStatus.GetEntityStats());

            Destroy(entityStatusDeadList[i].GetEntityTransform().gameObject);
            entityStatusDeadList.Remove(entityStatusDeadList[i]);
            i--;
        }
    }

    public void ApplyPlayerRotation(Vector2Int direction){
        if (playerStatus.GetEntityStats().GetPa() < 1) return;
        if (direction == playerStatus.GetEntityDirection()) return;
        if (canExplore) return;

        RemoveUpdateEntityPa(playerStatus, 1);
        worldFromGrid.GeneratePlayerMovement(playerStatus.GetEntityStats().GetPa(), grid, playerStatus.GetEntityPosition(), this);
        ApplyEntityRotation(playerStatus, direction);
    }
    void ApplyEntityRotation(EntityStatus entityStatus, Vector2Int direction){
        entityStatus.SetEntityDirection(direction);
    }

    public void UpdateWantRotation(bool wantRotation){
        uiManager.ResetWeaponLogo(playerStatus.GetEntityStats().GetWeapons());
        uiManager.WeaponInfo();
        if (canExplore) return;

        if (wantRotation){
            if (playerStatus.GetEntityStats().GetPa() < 1) return;
            worldFromGrid.GenerateWantRotation(playerStatus);
            return;
        }

        worldFromGrid.GeneratePlayerMovement(playerStatus.GetEntityStats().GetPa(), grid, playerStatus.GetEntityPosition(), this);
    }

    public bool ApplyPlayerAttackView(int index){
        Weapon weapon = playerStatus.GetEntityStats().GetWeapons().GetWeapon(index);
        if (canExplore || weapon == null || weapon.GetWeaponData().pa > playerStatus.GetEntityStats().GetPa()){
            uiManager.WeaponInfo();
            UpdateWantRotation(false);
            return false;
        }

        uiManager.WeaponInfo(playerStatus.GetEntityStats().GetWeapons(), weapon, index);
        worldFromGrid.GeneratePlayerWeapon(weapon, grid, playerStatus, this);
        return true;
    }
    public void ApplyPlayerAttack(int index){
        if (canExplore) return;

        Weapon weapon = playerStatus.GetEntityStats().GetWeapons().GetWeapon(index);
        if (weapon.GetIsReady() == false) return;

        UpdateWantRotation(false);
        uiManager.WeaponInfo();
        RemoveUpdateEntityPa(playerStatus, weapon.GetWeaponData().pa);

        weapon.Use();
        uiManager.WeaponRefresh(playerStatus.GetEntityStats().GetWeapons());
        
        List<EntityStatus> targetsStatus = fightManager.ApplyEntityWeapon(weapon, grid, playerStatus, this, worldFromGrid);
        if (targetsStatus == null || targetsStatus.Count == 0) return;

        for (int i = 0; i < targetsStatus.Count; i++){
            if (targetsStatus[i].GetEntityStats().GetHealth() > 0) continue;
            ApplyDeath(targetsStatus[i]);
        }
    }
    void ApplyDeath(EntityStatus targetStatus){
        if (entityStatusList.Contains(targetStatus)){
            entityStatusList.Remove(targetStatus);
        }
        else Debug.LogWarning("Failed to remove targetStatus from entityStatusList!");

        entityStatusDeadList.Add(targetStatus);
        targetStatus.ApplyDeath();

        // Fin de la vague : ne reste que le joueur
        bool isEnd = entityStatusList.Count <= 1;
        print(entityStatusList.Count + " <= 1 : " + isEnd + "\nDEAD : " + targetStatus.GetEntityStats().GetEntityData().name + "; " + targetStatus.GetEntityPosition());
        if (isEnd == false){
            string log = entityStatusList.Count + " :";
            foreach (EntityStatus tmp in entityStatusList){
                log += "\n=> " + tmp.GetEntityStats().GetEntityData().name + "; " + tmp.GetEntityPosition();
            }
            Debug.Log(log);
        }
        if (isEnd){
            int nextEnemyAmount = levelManager.NextWave();
            if (nextEnemyAmount != -1){
                GenerateEntitys(levelManager.GetEnemyAmount(), playerStatus.GetEntityPosition(), false);
                Debug.Log("NEW entityStatusList.Count : " + entityStatusList.Count);

                if (turnNextWave != Mathf.Infinity)
                    turnNextWave = turnNumber + (nextEnemyAmount * 4);

                ApplyNextTurn();
                return;
            }

            // Fin du jeu, pas d'autre vague
            foreach (EntityStatus enemyDeathStatus in entityStatusDeadList){
                enemyDeathStatus.PrepareCollect(worldFromGrid.goldColor);
            }

            LootOnPosition(playerStatus.GetEntityPosition());
            worldFromGrid.GenerateExit(grid);
            uiManager.ModifyPopup("ENEMY ELIMINATED", "COLLECT AND EXIT");
            canExplore = true;
        }
    }


    void RemoveUpdateEntityPa(EntityStatus entityStatus, int amount){
        entityStatus.GetEntityStats().RemovePa(amount);
        if (entityStatus == playerStatus){
            if (entityStatus.GetEntityStats().GetPa() <= 0) uiManager.ModifyPopup("PRESS SPACE", "TO END YOUR TURN");
            
            uiManager.CastPaEvolution(-amount);
            uiManager.PaRefresh(entityStatus.GetEntityStats());
        }
    }

    void GenerateEntitys(int enemyAmount, Vector2Int position, bool generatePlayer){
        //PLAYER
        if (generatePlayer){
            while (GeneratePlayer(position) == false){
                if (spawnEntityTryAmount > minimumTryAmountToSpawnEntity){
                    spawnEntityTryAmount = 0;
                    GenerateWorld(levelManager);
                    return;
                }
            }
        }

        //ENEMYS
        for (int i = 0; i < enemyAmount; i++){
            while (GenerateEnemy(generatePlayer) == false){
                if (spawnEntityTryAmount > minimumTryAmountToSpawnEntity){
                    spawnEntityTryAmount = 0;
                    GenerateWorld(levelManager);
                    return;
                }  
            }
        }
    }
    bool GenerateEnemy(bool generatePlayer){
        int x = Random.Range(0, grid.Length);
        int y = Random.Range(0, grid.Length);
        int xy = Random.Range(0, 2);

        x = Random.Range(0, grid.Length);
        y = Random.Range(0, grid.Length); 
        if (xy == 0){
            x = Random.Range(0, 2) * (grid.Length-1);
        }
        else if (xy == 1){
            y = Random.Range(0, 2) * (grid.Length-1);
        }

        if ((grid[x][y] != 0) || EntityOnPosition(new Vector2Int(x, y)) != null || nextPlayerPosition == new Vector2Int(x, y)){
            spawnEntityTryAmount++;
            return false;
        }
        if (GetDistance(new Vector2Int(x, y), nextPlayerPosition) < distanceMinimalSecuriteSpawnEnemy){
            spawnEntityTryAmount++;
            return false;
        }

        Vector2Int cellAmountAvailable = CellAmountFromPlayerPosition(new Vector2Int(x, y));
        float percentageAmountAvailable = ((float)cellAmountAvailable.x / (float)cellAmountAvailable.y) * 100f;
        
        if ((grid[x][y] != 0) || percentageAmountAvailable < minimumTryAmountToSpawnEntity){
            spawnEntityTryAmount++;
            return false;
        }
        spawnEntityTryAmount = 0;

        EntityStatus entityStatus = new EntityStatus(new Vector2Int(x, y));
        entityStatusList.Add(entityStatus);
        worldFromGrid.GenerateEnemy(grid, entityStatus, generatePlayer);
        return true;
    }
    bool GeneratePlayer(Vector2Int position){  
        entityStatusList = new List<EntityStatus>();
        if (playerStatus != null) entityStatusList.Add(playerStatus);

        worldFromGrid.RemoveEntity();

        int x = Random.Range(0, grid.Length);
        int y = Random.Range(0, grid.Length);

        if (position != new Vector2Int(-1, -1)){
            x = position.x;
            y = position.y;
        }

        if (grid[x][y] != 0){
            if (playerStatus != null) GenerateWorld(levelManager);
            spawnEntityTryAmount++;
            return false;
        } 

        Vector2Int cellAmountAvailable = CellAmountFromPlayerPosition(new Vector2Int(x, y));
        float percentageAmountAvailable = ((float)cellAmountAvailable.x / (float)cellAmountAvailable.y) * 100f;
        
        if (percentageAmountAvailable < minimumTryAmountToSpawnEntity){
            spawnEntityTryAmount++;
            return false;
        }
        spawnEntityTryAmount = 0;

        //generation player
        if (playerStatus == null){
            entityStatusList = new List<EntityStatus>();
            EntityStatus entityStatus = new EntityStatus(new Vector2Int(x, y));
            playerStatus = entityStatus;
            entityStatusList.Add(entityStatus);
            worldFromGrid.GeneratePlayer(entityStatus, false);
        }
        else {
            foreach (EntityStatus entityStatus in entityStatusDeadList){
                Destroy(entityStatus.GetEntityTransform().gameObject);
            }
            playerStatus.SetEntityPosition(new Vector2Int(x, y));
            worldFromGrid.GeneratePlayer(playerStatus, true);
        }
        entityStatusDeadList = new List<EntityStatus>();

        uiManager.WeaponRefresh(playerStatus.GetEntityStats().GetWeapons());
        return true;
    }

    int GetDistance(Vector2Int startPosition, Vector2Int endPosition){
        return Mathf.Abs(startPosition.x - endPosition.x) + Mathf.Abs(startPosition.y - endPosition.y);
    }
    Vector2Int CellAmountFromPlayerPosition(Vector2Int playerPosition){
        PathFinding pathFinding = new PathFinding();
        int cellAvailableMax = 0;
        int cellAvailable = 0;
        for (int x = 0; x < grid.Length; x++){
            for (int y = 0; y < grid.Length; y++){
                if (grid[x][y] != 0) continue;

                cellAvailableMax++;
                List<Vector2Int> pathList = pathFinding.FindPath(grid, playerPosition, new Vector2Int(x, y), null);
                if (pathList != null) cellAvailable++;
            }
        }
        return new Vector2Int(cellAvailable, cellAvailableMax);
    }
    public EntityStatus EntityOnPosition(Vector2Int checkedPosition){
        foreach (EntityStatus entityStatus in entityStatusList){
            if (entityStatus.GetEntityPosition() == checkedPosition) return entityStatus;
        }
        return null;
    }
    bool IsCellAccessible(Vector2Int position){
        if (position.x < 0 || position.y < 0 || position.x >= grid.Length || position.y >= grid.Length) return false;
        int value = grid[position.x][position.y];
        return value == 0;
    }
    bool IsCellExit(Vector2Int position){
        return (position.x == -1 || position.y == -1 || position.x == grid.Length || position.y == grid.Length);
    }
}
