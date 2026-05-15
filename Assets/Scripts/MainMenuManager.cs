using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour {
    [Header("Main Menu")]
    [SerializeField]
    private GameObject mainMenuPanel;
    
    [SerializeField]
    private Button startGameButton;
    
    [SerializeField]
    private Button levelSelectButton;
    
    [SerializeField]
    private Button settingsButton;
    
    [SerializeField]
    private Button quitButton;
    
    [Header("Level Select")]
    [SerializeField]
    private GameObject levelSelectPanel;
    
    [SerializeField]
    private Button backToMenuButton;
    
    [SerializeField]
    private LevelData[] levels;
    
    [SerializeField]
    private GameObject levelButtonPrefab;
    
    [SerializeField]
    private Transform levelButtonContainer;
    
    [Header("Settings")]
    [SerializeField]
    private GameObject settingsPanel;
    
    [SerializeField]
    private Slider musicVolumeSlider;
    
    [SerializeField]
    private Slider sfxVolumeSlider;
    
    [SerializeField]
    private Button backFromSettingsButton;
    
    void Start() {
        ShowMainMenu();
        SetupButtonListeners();
        
        if (levels != null && levels.Length > 0) {
            CreateLevelButtons();
        }
    }
    
    void SetupButtonListeners() {
        if (startGameButton != null) {
            startGameButton.onClick.AddListener(StartGame);
        }
        
        if (levelSelectButton != null) {
            levelSelectButton.onClick.AddListener(ShowLevelSelect);
        }
        
        if (settingsButton != null) {
            settingsButton.onClick.AddListener(ShowSettings);
        }
        
        if (quitButton != null) {
            quitButton.onClick.AddListener(QuitGame);
        }
        
        if (backToMenuButton != null) {
            backToMenuButton.onClick.AddListener(ShowMainMenu);
        }
        
        if (backFromSettingsButton != null) {
            backFromSettingsButton.onClick.AddListener(ShowMainMenu);
        }
    }
    
    void CreateLevelButtons() {
        if (levelButtonContainer == null || levelButtonPrefab == null)
            return;
            
        foreach (Transform child in levelButtonContainer) {
            Destroy(child.gameObject);
        }
        
        for (int i = 0; i < levels.Length; i++) {
            GameObject buttonObj = Instantiate(levelButtonPrefab, levelButtonContainer);
            LevelButton levelButton = buttonObj.GetComponent<LevelButton>();
            
            if (levelButton != null) {
                levelButton.Setup(levels[i], i, IsLevelUnlocked(i));
            } else {
                Button btn = buttonObj.GetComponent<Button>();
                Text btnText = buttonObj.GetComponentInChildren<Text>();
                
                if (btnText != null) {
                    btnText.text = levels[i].levelName;
                }
                
                if (btn != null) {
                    int levelIndex = i;
                    btn.onClick.AddListener(() => LoadLevel(levelIndex));
                }
            }
        }
    }
    
    bool IsLevelUnlocked(int levelIndex) {
        return levelIndex <= PlayerPrefs.GetInt("UnlockedLevel", 0);
    }
    
    public void ShowMainMenu() {
        HideAllPanels();
        if (mainMenuPanel != null) {
            mainMenuPanel.SetActive(true);
        }
    }
    
    public void ShowLevelSelect() {
        HideAllPanels();
        if (levelSelectPanel != null) {
            levelSelectPanel.SetActive(true);
        }
    }
    
    public void ShowSettings() {
        HideAllPanels();
        if (settingsPanel != null) {
            settingsPanel.SetActive(true);
        }
    }
    
    void HideAllPanels() {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);
        if (levelSelectPanel != null)
            levelSelectPanel.SetActive(false);
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }
    
    public void StartGame() {
        if (levels != null && levels.Length > 0) {
            LoadLevel(0);
        } else {
            SceneManager.LoadScene("Level1");
        }
    }
    
    public void LoadLevel(int levelIndex) {
        if (levels != null && levelIndex < levels.Length) {
            LevelData level = levels[levelIndex];
            PlayerPrefs.SetInt("CurrentLevel", levelIndex);
            SceneManager.LoadScene(level.sceneName);
        }
    }
    
    public void QuitGame() {
        Debug.Log("Quit game");
        Application.Quit();
    }
}
