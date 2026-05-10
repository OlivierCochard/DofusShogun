using UnityEngine;

public class Main : MonoBehaviour
{
    public PlayerControler playerControler;
    public WorldManager worldManager;
    public LevelManager levelManager;

    void Start(){
        GenerateAndPrint();
    }

    void GenerateAndPrint(){
        worldManager.GenerateWorld(levelManager);
        playerControler.SetWorldManager(worldManager);
    }

    void Update(){
        if (Input.GetKeyDown(KeyCode.LeftControl)){
            GenerateAndPrint();
        }
    }
}
