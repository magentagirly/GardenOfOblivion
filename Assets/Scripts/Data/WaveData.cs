using UnityEngine;

[System.Serializable]
public class SpawnGroup
{
    public EnemyData enemyData;
    [Min(1)] public int count = 5;
    [Min(0.1f)] public float interval = 0.5f;
    [Min(0)] public float delayBefore = 0f;
}

[CreateAssetMenu(menuName = "TD/Wave Data")]
public class WaveData : ScriptableObject
{
    public SpawnGroup[] groups;
    [Tooltip("Пауза после зачистки волны, сек")]
    [Min(0)] public float breakAfter = 5f;
}