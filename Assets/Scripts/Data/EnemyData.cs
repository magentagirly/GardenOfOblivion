using UnityEngine;

[CreateAssetMenu(menuName = "TD/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Identity")]
    public string enemyId;
    public GameObject prefab;

    [Header("Stats")]
    [Min(1)] public float maxHealth = 100f;
    [Min(0.1f)] public float moveSpeed = 2f;
    [Min(0)] public int goldReward = 10;

    [Header("Behavior")]
    public EnemyBehaviorType behaviorType;
}

public enum EnemyBehaviorType { GroundSlow, GroundFast, Flying }