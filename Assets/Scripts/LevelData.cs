using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewLevelData", menuName = "Tower Defense/Level Data", order = 1)]
public class LevelData : ScriptableObject
{
    [Header("Level Info")]
    public string levelName = "Level 1";
    public string levelDescription = "First level";
    public int levelIndex = 0;
    
    [Header("Level Settings")]
    public int totalWaves = 10;
    public int baseEnemies = 3;
    public int startMoney = 100;
    public int enemyTypeChangeInterval = 5;
    
    [Header("Scene")]
    public string sceneName = "Level1";
    
    [Header("Difficulty")]
    public int difficultyRating = 1;
}
