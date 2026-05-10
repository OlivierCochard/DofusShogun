using UnityEngine;

public class PlayerControler : MonoBehaviour
{
    private WorldManager worldManager;
    private bool wantRotation;
    private int attackIndex;

    public void SetWorldManager(WorldManager worldManager){
        this.worldManager = worldManager;
        attackIndex = -1;
    }

    void Update(){
        if (worldManager == null) return;

        //nextTurn
        if (Input.GetKeyDown(KeyCode.Space)){
            worldManager.ApplyNextTurn();
            return;
        }
        //attackIndex
        if (Input.GetKeyDown(KeyCode.J) || Input.GetKeyDown(KeyCode.K) || Input.GetKeyDown(KeyCode.L)){
            int currentAttackIndex = GetAttackIndex();
            if (currentAttackIndex == attackIndex){
                worldManager.ApplyPlayerAttack(attackIndex);
                return;
            }
            else {
                attackIndex = currentAttackIndex;
            }
        }
        //wantRotation
        if (Input.GetKeyDown(KeyCode.R)){
            attackIndex = -1;
            wantRotation = !wantRotation;
            worldManager.UpdateWantRotation(wantRotation);
        }

        Vector2Int direction = GetDirection();
        if (IsDirectionValid(direction)){
            if (attackIndex != -1){
                worldManager.UpdateWantRotation(false);
                attackIndex = -1;
                return;
            }

            if (wantRotation == false){
                worldManager.ApplyPlayerDirection(direction);
                return;
            }

            worldManager.ApplyPlayerRotation(direction);
            wantRotation = false;
            return;
        }

        if (attackIndex != -1){
            bool done = worldManager.ApplyPlayerAttackView(attackIndex);
            if (done == false){
                attackIndex = -1;
            }
            return;
        }
    }

    public void PrepareTurn(){
        attackIndex = -1;
        wantRotation = false;
    }

    int GetAttackIndex(){
        if (Input.GetKeyDown(KeyCode.J) && !Input.GetKeyDown(KeyCode.K) && !Input.GetKeyDown(KeyCode.L)) return 0;
        if (!Input.GetKeyDown(KeyCode.J) && Input.GetKeyDown(KeyCode.K) && !Input.GetKeyDown(KeyCode.L)) return 1;
        if (!Input.GetKeyDown(KeyCode.J) && !Input.GetKeyDown(KeyCode.K) && Input.GetKeyDown(KeyCode.L)) return 2;
        return -1;
    }

    Vector2Int GetDirection(){
        Vector2Int direction = Vector2Int.zero;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) direction += Vector2Int.up;
        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) direction += Vector2Int.down;
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) direction += Vector2Int.right;
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) direction += Vector2Int.left;

        return direction;
    }
    bool IsDirectionValid(Vector2Int direction){
        return Mathf.Abs(direction.x + direction.y) == 1;
    }
}
