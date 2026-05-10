using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public List<LevelData> levelDataList;
    private int levelDataIndex;
    private int mapIndex;
    private int waveIndex;

    public LevelData GetLevelData(){
        if (levelDataIndex >= levelDataList.Count) return null;
        return levelDataList[levelDataIndex]; 
    }
    public int[] GetMap(){ 
        LevelData levelData = GetLevelData();
        if (levelData == null) return null;

        if (mapIndex == 0 && levelData.enemysAmount_0.Length > 0) return levelData.enemysAmount_0;
        if (mapIndex == 1 && levelData.enemysAmount_1.Length > 0) return levelData.enemysAmount_1;
        if (mapIndex == 2 && levelData.enemysAmount_2.Length > 0) return levelData.enemysAmount_2;
        return null;
    }
    public int GetEnemyAmount(){ 
        int[] map = GetMap();
        if (map == null || map.Length <= 0 || waveIndex < 0) return -1;
        return map[waveIndex]; 
    }

    public int GetWaveIndex(){ return waveIndex; }
    public int GetWaveAmount(){
        int[] map = GetMap();
        if (map == null) return -1;
        return map.Length;
    }

    public int GetMapIndex(){ return mapIndex; }
    public int GetMapAmount(){
        int res = 0;
        LevelData levelData = GetLevelData();
        if (levelData.enemysAmount_0 != null && levelData.enemysAmount_0.Length > 0) res++;
        if (levelData.enemysAmount_1 != null && levelData.enemysAmount_1.Length > 0) res++;
        if (levelData.enemysAmount_2 != null && levelData.enemysAmount_2.Length > 0) res++;
        return res;
    }

    public int GetLevelIndex(){ return levelDataIndex; }
    public int GetLevelAmount(){ return levelDataList.Count; }


    public int GetMapSize(){
        return GetLevelData().ruleGenerationData.mapSize;
    }

    public LevelData NextLevelData(){
        //print("NextLevelData");
        levelDataIndex++;
        if (levelDataIndex >= levelDataList.Count){
            print("Victory");
            return null;
        }
        return GetLevelData();
    }
    public int[] NextMap(){
        //print("NextMap");
        mapIndex++;
        waveIndex = 0;
        if (GetMap() == null){
            mapIndex = 0;
            NextLevelData();
        }
        return GetMap();
    }
    public int NextWave(){
        //print("NextWave");
        if (waveIndex != -1) waveIndex++;

        int[] map = GetMap();
        if (map == null){//fin
            //print("finJeu");
            return -3;
        }

        if (waveIndex >= GetMap().Length){
            waveIndex = -1;
            //NextMap();
            print("finManche");
            return -1;
        }
        return GetEnemyAmount();
    }
}
