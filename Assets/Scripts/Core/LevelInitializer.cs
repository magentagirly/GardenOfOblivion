using UnityEngine;

public class LevelInitializer : MonoBehaviour
{
    [Header("Level Settings")]
    [Tooltip("Перетащите сюда ассет уровня (например, Level_01)")]
    [SerializeField] private LevelData levelData;

    [Header("Managers")]
    [SerializeField] private WaveSpawner waveSpawner;
    [SerializeField] private GameSession gameSession;

    private void Start()
    {
        if (levelData == null)
        {
            Debug.LogError("В LevelInitializer не перетащен ассет LevelData!");
            return;
        }

        if (gameSession != null)
        {
            gameSession.Initialize(levelData.startingGold, levelData.startingLives);
        }

        if (waveSpawner != null)
        {
            waveSpawner.SetupWaves(levelData.waves);
        }
    }
}