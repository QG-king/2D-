using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelButton : MonoBehaviour {
    [SerializeField]
    private Text levelNameText;
    
    [SerializeField]
    private Text waveCountText;
    
    [SerializeField]
    private Image lockImage;
    
    [SerializeField]
    private Image[] stars;
    
    [SerializeField]
    private Button button;
    
    private LevelData levelData;
    private int levelIndex;
    private bool isUnlocked;
    
    public void Setup(LevelData data, int index, bool unlocked) {
        levelData = data;
        levelIndex = index;
        isUnlocked = unlocked;
        
        if (levelNameText != null) {
            levelNameText.text = data.levelName;
        }
        
        if (waveCountText != null) {
            waveCountText.text = data.totalWaves + " Waves";
        }
        
        if (button != null) {
            button.interactable = isUnlocked;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClick);
        }
        
        if (lockImage != null) {
            lockImage.gameObject.SetActive(!isUnlocked);
        }
        
        UpdateStars();
    }
    
    void UpdateStars() {
        int starCount = PlayerPrefs.GetInt("LevelStars_" + levelIndex, 0);
        
        for (int i = 0; i < stars.Length; i++) {
            if (stars[i] != null) {
                stars[i].enabled = i < starCount;
            }
        }
    }
    
    void OnClick() {
        if (isUnlocked && levelData != null) {
            PlayerPrefs.SetInt("CurrentLevel", levelIndex);
            SceneManager.LoadScene(levelData.sceneName);
        }
    }
}
