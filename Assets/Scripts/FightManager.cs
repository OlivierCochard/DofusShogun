using System.Collections.Generic;
using UnityEngine;

public class FightManager : MonoBehaviour
{
    public List<EntityStatus> ApplyEntityWeapon(Weapon weapon, int[][] grid, EntityStatus attackerStatus, WorldManager worldManager, WorldFromGrid worldFromGrid){
        List<EntityStatus> targetsStatus = GetWeaponTargets(weapon, grid, attackerStatus, worldManager, worldFromGrid);
        foreach (EntityStatus targetStatus in targetsStatus){
            ApplyAttack(worldFromGrid, attackerStatus, targetStatus, weapon);
        }
        return targetsStatus;
    }
    List<EntityStatus> GetWeaponTargets(Weapon weapon, int[][] grid, EntityStatus attackerStatus, WorldManager worldManager, WorldFromGrid worldFromGrid){
        List<EntityStatus> res = new List<EntityStatus>();

        List<List<Vector2Int>> allCellWeapon = worldFromGrid.GetAllCellWeapon(weapon.GetDirections(), weapon.GetRange(), grid, attackerStatus);
        List<List<Vector2Int>> forgetCellWeapon = null;
        Vector2Int range = weapon.GetWeaponData().range;
        if (range.x > 1){
            forgetCellWeapon = worldFromGrid.GetAllCellWeapon(weapon.GetDirections(), new Vector2Int(1, range.x-1), grid, attackerStatus);
        }

        for (int i = 0; i < allCellWeapon.Count; i++){
            if (forgetCellWeapon == null) res.AddRange(GetEntityTarget(grid, worldManager, allCellWeapon[i], null, worldFromGrid));
            else res.AddRange(GetEntityTarget(grid, worldManager, allCellWeapon[i], forgetCellWeapon[i], worldFromGrid));
        }
        return res;
    }
    List<EntityStatus> GetEntityTarget(int[][] grid, WorldManager worldManager, List<Vector2Int> cellWeapon, List<Vector2Int> forgetCell,WorldFromGrid worldFromGrid){
        List<EntityStatus> res = new List<EntityStatus>();

        List<Vector2Int> allCell = new List<Vector2Int>();
        if (forgetCell != null) allCell.AddRange(forgetCell);
        allCell.AddRange(cellWeapon);

        foreach (Vector2Int cell in allCell){
            int gridValue = worldFromGrid.GetGridValue(grid, cell.x, cell.y);
            if (gridValue == 1) return res;

            if (forgetCell != null && forgetCell.Contains(cell)) continue;

            EntityStatus targetStatus = worldManager.EntityOnPosition(cell);
            if (targetStatus == null) continue;

            if (forgetCell != null && forgetCell.Contains(cell)) return res;
            res.Add(targetStatus);
        }
        return res;
    }
    void ApplyAttack(WorldFromGrid worldFromGrid, EntityStatus attackerStatus, EntityStatus targetStatus, Weapon weapon){
        Vector2Int damage = weapon.GetWeaponData().damage;
        int critic = attackerStatus.GetEntityStats().GetCritic();
        int rdm = Random.Range(0, 100);
        int damageValue = damage.x;
        if (rdm <= critic) damageValue = damage.y;

        targetStatus.GetEntityStats().ApplyDamage(damageValue);

        worldFromGrid.GenerateDamageValue(targetStatus, -damageValue);
    }
}
