using UnityEngine;

[CreateAssetMenu(menuName = "TD/Level Data")]
public class LevelData : ScriptableObject
{
    public string sceneName;
    public string displayName;
    public WaveData[] waves;
    [Min(0)] public int startingGold = 100;
    [Min(1)] public int startingLives = 20;
}