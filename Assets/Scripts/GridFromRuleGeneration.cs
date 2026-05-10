using UnityEngine;

public class GridFromRuleGeneration 
{
    private int[][] grid;

    public int[][] GetGrid(){ return grid; }

    public void GenerateGridFromRuleGeneration(RuleGenerationData ruleGenerationData, int size)
    {
        //BASE
        grid = new int[size][];
        for (int x = 0; x < size; x++){
            grid[x] = new int[size];
            for (int y = 0; y < size; y++){
                if (TryGenerateValue(+1, ruleGenerationData.wallRule.x, x, y)) continue;
                if (TryGenerateValue(-1, ruleGenerationData.voidRule.x, x, y)) continue;
            }
        }

        //COPY
        int[][] grid_ = new int[size][];
        for (int x = 0; x < size; x++){
            grid_[x] = new int[size];
            for (int y = 0; y < size; y++){
                grid_[x][y] = grid[x][y];
            }
        }

        //AROUND
        for (int x = 0; x < size; x++){
            for (int y = 0; y < size; y++){
                TryGenerateAround(grid_, x, y, ruleGenerationData);
            }
        }
    }

    private bool TryGenerateValue(int value, int percentage, int x, int y){
        if (x < 0 || y < 0 || x >= grid.Length || y >= grid.Length) return false;

        int rdm = Random.Range(0, 100);
        if (rdm < percentage){
            grid[x][y] = value;
            return true;
        }
        return false;
    }
    private void TryGenerateAround(int[][] grid_, int x, int y, RuleGenerationData ruleGenerationData){
        int value = grid_[x][y];

        int percentage = 0;
        if (value == 1){
            percentage = ruleGenerationData.wallRule.y;
        }
        else if (value == -1){
            percentage = ruleGenerationData.voidRule.y;
        }

        TryGenerateValue(value, percentage, x + 1, y);
        TryGenerateValue(value, percentage, x - 1, y);
        TryGenerateValue(value, percentage, x, y + 1);
        TryGenerateValue(value, percentage, x, y - 1);
    }
}
