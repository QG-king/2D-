using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum gameStatus
{
    next, play, gameover, win
}

public class GameManager : Singleton<GameManager> {
    [Header("Wave Settings")]
    [SerializeField]
    private int totalWaves = 10;
    [SerializeField]
    private int baseEnemies = 3;
    [SerializeField]
    private int enemiesPerSpawn = 1;
    [SerializeField]
    private int enemyTypeChangeInterval = 5;

    [Header("References")]
    [SerializeField]
    public Text totalMoneyLabel;
    [SerializeField]
    private Text currentWaveLabel;
    [SerializeField]
    private Text totalEscapedLabel;
    [SerializeField]
    private GameObject spawnPoint;
    [SerializeField]
    private Enemy[] enemies;
    [SerializeField]
    private Text playButtonLabel;
    [SerializeField]
    private Button playButton;
    [SerializeField]
    private Button mainMenuButton;
    
    [Header("Level Complete")]
    [SerializeField]
    private GameObject levelCompletePanel;
    [SerializeField]
    private Text levelCompleteText;
    [SerializeField]
    private Image[] levelCompleteStars;
    [SerializeField]
    private Button nextLevelButton;
    [SerializeField]
    private Button levelCompleteMainMenuButton;

    [Header("Game State")]
    private int waveNumber = 0;
    public int totalMoney = 10;
    private int totalEscaped = 0;
    private int roundEscaped = 0;
    private int totalKilled = 0;
    private int enemiesToSpawn = 1;
    private int enemiesSpawnedThisWave = 0;
    private int totalEnemiesThisWave = 3;
    private gameStatus currentState = gameStatus.play;
    private AudioSource audioSource;

    public List<Enemy> EnemyList = new List<Enemy>();
    const float spawnDelay = 2f;

    public int TotalMoney
    {
        get { return totalMoney; }
        set
        {
            totalMoney = value;
            if (totalMoneyLabel != null)
                totalMoneyLabel.text = totalMoney.ToString();
        }
    }

    public int TotalEscape
    {
        get { return totalEscaped; }
        set { totalEscaped = value; }
    }
 
    public int RoundEscaped
    {
        get { return roundEscaped; }
        set { roundEscaped = value; }
    }

    public int TotalKilled
    {
        get { return totalKilled; }
        set { totalKilled = value; }
    }

    public AudioSource AudioSource
    {
        get { return audioSource; }
    }
    
    void Awake()
    {
        ResetAllVariables();
    }
    
    void ResetAllVariables()
    {
        waveNumber = 0;
        totalMoney = 10;
        totalEscaped = 0;
        roundEscaped = 0;
        totalKilled = 0;
        enemiesToSpawn = 1;
        enemiesSpawnedThisWave = 0;
        currentState = gameStatus.play;
        totalEnemiesThisWave = baseEnemies;
        UpdateEnemyTypes();
        Debug.Log("All variables reset - wave 0, enemies: " + totalEnemiesThisWave);
    }
    
    void Start () {
        audioSource = GetComponent<AudioSource>();
        playButton.gameObject.SetActive(true);
        currentState = gameStatus.play;
        playButtonLabel.text = "Play";
        
        if (mainMenuButton != null) {
            mainMenuButton.onClick.AddListener(ReturnToMainMenu);
        }
        
        SetupLevelCompleteButtons();
        
        if (levelCompletePanel != null) {
            levelCompletePanel.SetActive(false);
        }
        
        Debug.Log("GameManager Start");
	}
	
	void SetupLevelCompleteButtons() {
	    if (nextLevelButton != null) {
	        nextLevelButton.onClick.AddListener(GoToNextLevel);
	    }
	    
	    if (levelCompleteMainMenuButton != null) {
	        levelCompleteMainMenuButton.onClick.AddListener(ReturnToMainMenu);
	    }
	}
	
	void Update () {
        handleEscape();
	}

    IEnumerator spawn()
    {
        Debug.Log("=== SPAWNING WAVE " + (waveNumber + 1) + " ===");
        Debug.Log("Total enemies this wave: " + totalEnemiesThisWave);
        Debug.Log("Enemy types available: " + enemiesToSpawn);
        
        if (enemies == null || enemies.Length == 0)
        {
            Debug.LogError("ENEMIES ARRAY IS EMPTY! Please assign enemies in Inspector!");
            yield break;
        }
        
        if (spawnPoint == null)
        {
            Debug.LogError("SPAWN POINT IS NULL! Please assign spawnPoint in Inspector!");
            yield break;
        }

        int actualEnemiesPerSpawn = Mathf.Max(1, enemiesPerSpawn);
        int typeCount = Mathf.Clamp(enemiesToSpawn, 1, enemies.Length);

        while (enemiesSpawnedThisWave < totalEnemiesThisWave)
        {
            for (int i = 0; i < actualEnemiesPerSpawn && enemiesSpawnedThisWave < totalEnemiesThisWave; i++)
            {
                int randomEnemyIndex = Random.Range(0, typeCount);
                Enemy newEnemy = Instantiate(enemies[randomEnemyIndex]);
                newEnemy.transform.position = spawnPoint.transform.position;
                enemiesSpawnedThisWave++;
                Debug.Log("Spawned enemy " + enemiesSpawnedThisWave + "/" + totalEnemiesThisWave + " (type: " + randomEnemyIndex + ")");
            }
            yield return new WaitForSeconds(spawnDelay);
        }
        
        Debug.Log("=== SPAWNING COMPLETE FOR WAVE " + (waveNumber + 1) + " ===");
    }

    public void RegisterEnemy(Enemy enemy)
    {
        if (!EnemyList.Contains(enemy))
        {
            EnemyList.Add(enemy);
        }
    }

    public void UnregisterEnemy(Enemy enemy)
    {
        if (EnemyList.Contains(enemy))
        {
            EnemyList.Remove(enemy);
        }
        Destroy(enemy.gameObject);
    }

    public void DestroyAllEnemies()
    {
        GameObject[] enemiesInScene = GameObject.FindGameObjectsWithTag("Enemy");
        Debug.Log("Destroying " + enemiesInScene.Length + " enemies in scene");
        foreach(GameObject e in enemiesInScene)
        {
            Destroy(e);
        }
        EnemyList.Clear();
    }

    public void AddMoney(int amount)
    {
        TotalMoney += amount;
    }

    public void SubtractMoney(int amount)
    {
        TotalMoney -= amount;
    }

    public void isWaveOver()
    {
        totalEscapedLabel.text = "Escaped " + TotalEscape + "/10";
        
        int totalProcessed = RoundEscaped + TotalKilled;
        int enemiesInScene = GameObject.FindGameObjectsWithTag("Enemy").Length;
        
        Debug.Log("--- WAVE CHECK ---");
        Debug.Log("RoundEscaped: " + RoundEscaped);
        Debug.Log("TotalKilled: " + TotalKilled);
        Debug.Log("TotalEnemiesThisWave: " + totalEnemiesThisWave);
        Debug.Log("EnemiesSpawned: " + enemiesSpawnedThisWave);
        Debug.Log("TotalProcessed: " + totalProcessed);
        Debug.Log("EnemiesInScene: " + enemiesInScene);
        
        bool allSpawned = enemiesSpawnedThisWave >= totalEnemiesThisWave;
        bool allProcessed = totalProcessed >= totalEnemiesThisWave;
        bool noneLeft = enemiesInScene == 0;
        
        Debug.Log("Conditions: allSpawned=" + allSpawned + ", allProcessed=" + allProcessed + ", noneLeft=" + noneLeft);
        
        if (allSpawned && (allProcessed || noneLeft))
        {
            Debug.Log("--- WAVE IS OVER ---");
            setCurrentGameState();
            ShowMenu();
        }
    }

    public void setCurrentGameState()
    {
        Debug.Log("setCurrentGameState - waveNumber: " + waveNumber + ", totalWaves: " + totalWaves);
        
        if(totalEscaped >= 10)
        {
            currentState = gameStatus.gameover;
            Debug.Log("GAME OVER");
        }
        else if ((waveNumber + 1) >= totalWaves)
        {
            currentState = gameStatus.win;
            Debug.Log("YOU WIN - LEVEL COMPLETE");
            CompleteLevel();
        }
        else
        {
            currentState = gameStatus.next;
            Debug.Log("NEXT WAVE AVAILABLE");
        }
    }

    public void ShowMenu()
    {
        Debug.Log("ShowMenu - currentState: " + currentState);
        switch (currentState)
        {
            case gameStatus.gameover:
                playButtonLabel.text = "Play Again!";
                AudioSource.PlayOneShot(SoundManager.Instance.Gameover);
                break;
            case gameStatus.next:
                playButtonLabel.text = "Next Wave";
                break;
            case gameStatus.play:
                playButtonLabel.text = "Play";
                break;
            case gameStatus.win:
                playButtonLabel.text = "Play Again!";
                AudioSource.PlayOneShot(SoundManager.Instance.Gameover);
                break;
        }
        playButton.gameObject.SetActive(true);
    }

    public void playButtonPressed()
    {
        Debug.Log("=== PLAY BUTTON PRESSED ===");
        Debug.Log("Current State: " + currentState);
        
        switch (currentState)
        {
            case gameStatus.next:
                SetupNextWave();
                break;
            case gameStatus.win:
                ReturnToMainMenu();
                return;
            default:
                ResetAllVariables();
                TowerManager.Instance.DestroyAllTower();
                TowerManager.Instance.RenameTagsBuildSites();
                totalEscapedLabel.text = "Escaped " + totalEscaped + "/10";
                AudioSource.PlayOneShot(SoundManager.Instance.NewGame);
                Debug.Log("Starting NEW GAME");
                break;
        }
        
        DestroyAllEnemies();
        enemiesSpawnedThisWave = 0;
        currentWaveLabel.text = "Wave " + (waveNumber + 1);
        StartCoroutine(spawn());
        playButton.gameObject.SetActive(false);
    }

    private void SetupNextWave()
    {
        waveNumber += 1;
        totalEnemiesThisWave = baseEnemies + waveNumber;
        UpdateEnemyTypes();
        
        roundEscaped = 0;
        totalKilled = 0;
        enemiesSpawnedThisWave = 0;
        
        Debug.Log("=== NEXT WAVE SETUP ===");
        Debug.Log("Wave Number: " + (waveNumber + 1));
        Debug.Log("Total Enemies: " + totalEnemiesThisWave);
        Debug.Log("Enemy Types: " + enemiesToSpawn);
    }

    private void UpdateEnemyTypes()
    {
        if (enemies == null || enemies.Length == 0)
            return;
        
        int currentWave = waveNumber + 1;
        int typeIndex = (currentWave - 1) / enemyTypeChangeInterval;
        enemiesToSpawn = Mathf.Clamp(typeIndex + 1, 1, enemies.Length);
        
        Debug.Log("Enemy types updated - Wave: " + currentWave + ", TypeIndex: " + typeIndex + ", TypesAvailable: " + enemiesToSpawn);
    }

    private void handleEscape()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TowerManager.Instance.disableDragSprite();
            TowerManager.Instance.towerButtonPressed = null;
        }
    }
    
    public void ReturnToMainMenu()
    {
        Debug.Log("Returning to main menu");
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
    
    public void CompleteLevel()
    {
        Debug.Log("Level Complete!");
        
        int currentLevel = PlayerPrefs.GetInt("CurrentLevel", 0);
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 0);
        
        if (currentLevel >= unlockedLevel)
        {
            PlayerPrefs.SetInt("UnlockedLevel", currentLevel + 1);
        }
        
        int stars = CalculateStars();
        PlayerPrefs.SetInt("LevelStars_" + currentLevel, Mathf.Max(stars, PlayerPrefs.GetInt("LevelStars_" + currentLevel, 0)));
        
        PlayerPrefs.Save();
        
        ShowLevelCompletePanel(stars, currentLevel);
    }
    
    private int CalculateStars()
    {
        int escaped = TotalEscape;
        if (escaped == 0) return 3;
        if (escaped <= 2) return 2;
        return 1;
    }
    
    private void ShowLevelCompletePanel(int stars, int currentLevel)
    {
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
            
            if (levelCompleteText != null)
            {
                levelCompleteText.text = "??? " + (currentLevel + 1) + " ????";
            }
            
            for (int i = 0; i < levelCompleteStars.Length; i++)
            {
                if (levelCompleteStars[i] != null)
                {
                    levelCompleteStars[i].enabled = i < stars;
                }
            }
            
            if (nextLevelButton != null)
            {
                int nextLevelIndex = currentLevel + 1;
                bool hasNextLevel = nextLevelIndex < 2;
                nextLevelButton.gameObject.SetActive(hasNextLevel);
            }
        }
        else
        {
            if (playButton != null && playButtonLabel != null)
            {
                currentState = gameStatus.win;
                playButtonLabel.text = "Main Menu";
                playButton.gameObject.SetActive(true);
            }
        }
    }
    
    public void GoToNextLevel()
    {
        int currentLevel = PlayerPrefs.GetInt("CurrentLevel", 0);
        int nextLevel = currentLevel + 1;
        
        if (nextLevel < 2)
        {
            PlayerPrefs.SetInt("CurrentLevel", nextLevel);
            string sceneName = "Level" + (nextLevel + 1);
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        }
        else
        {
            ReturnToMainMenu();
        }
    }
}
