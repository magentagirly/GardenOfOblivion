using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelButton : MonoBehaviour
{
    [SerializeField] private LevelData levelData;
    [SerializeField] private TMP_Text levelNameText;

    private void Start()
    {
        if (levelData != null && levelNameText != null)
        {
            levelNameText.text = levelData.displayName;
        }
    }

    public void OnLevelButtonClicked()
    {
        if (levelData != null)
        {
            SceneManager.LoadScene(levelData.sceneName);
        }
    }
}