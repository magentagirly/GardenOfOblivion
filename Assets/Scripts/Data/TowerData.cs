using UnityEngine;

[CreateAssetMenu(menuName = "TD/Tower Data")]
public class TowerData : ScriptableObject
{
    [Header("Identity")]
    public string towerName;
    public GameObject prefab;

    [Header("Build")]
    [Min(0)] public int buildCost = 50;

    [Header("Combat")]
    [Min(0.1f)] public float range = 3f;
    [Min(0.1f)] public float fireRate = 1f;
    [Min(0)] public float damage = 10f;
    public TowerAttackType attackType;

    [Tooltip("Может ли башня стрелять по летающим врагам")]
    public bool canTargetFlying = false;

    [Header("Projectile (Только для одиночных башен)")]
    [Tooltip("Префаб снаряда. Если пусто — урон наносится мгновенно")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 10f;

    [Header("Slow Effect (Только для Стазиса)")]
    [Range(0.1f, 1f)] public float slowMultiplier = 0.5f;
    public float slowDuration = 2f;

    [Header("Upgrade")]
    public TowerData nextUpgrade;
    [Min(0)] public int upgradeCost;
}

public enum TowerAttackType { SingleTarget, Area, Slow }