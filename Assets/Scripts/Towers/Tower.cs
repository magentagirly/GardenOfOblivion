using UnityEngine;

public class Tower : MonoBehaviour
{
    [Header("Visual Feedback")]
    [SerializeField] private SpriteRenderer towerSprite;
    [SerializeField] private GameObject level2Visual;
    [SerializeField] private GameObject level3Visual;

    private TowerData _currentData;
    public TowerData CurrentData => _currentData;

    private float _nextShotTime;
    private readonly Collider2D[] _hitColliders = new Collider2D[32];
    private ContactFilter2D _filter;

    private void Awake()
    {
        _filter = ContactFilter2D.noFilter;
        _filter.useTriggers = true;
    }

    public void Initialize(TowerData data)
    {
        _currentData = data;
        _nextShotTime = 0f;
        UpdateVisuals();
    }

    public void ApplyUpgrade(TowerData nextData)
    {
        _currentData = nextData;
        UpdateVisuals();
    }

    private void Update()
    {
        if (_currentData == null) return;
        if (Time.time < _nextShotTime) return;

        Enemy target = FindTarget();

        if (target != null)
        {
            Attack(target);
            _nextShotTime = Time.time + (1f / _currentData.fireRate);
        }
    }

    private Enemy FindTarget()
    {
        int count = Physics2D.OverlapCircle(transform.position, _currentData.range, _filter, _hitColliders);

        Enemy bestTarget = null;
        float closestDistance = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            if (_hitColliders[i] != null && _hitColliders[i].TryGetComponent(out Enemy enemy))
            {
                if (!enemy.IsAlive) continue;

                if (enemy.EnemyType == EnemyBehaviorType.Flying && !_currentData.canTargetFlying) continue;

                float distance = Vector2.Distance(transform.position, enemy.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    bestTarget = enemy;
                }
            }
        }

        return bestTarget;
    }

    private void Attack(Enemy target)
    {
        switch (_currentData.attackType)
        {
            case TowerAttackType.SingleTarget:
                if (_currentData.projectilePrefab != null)
                {
                    GameObject projObj = Instantiate(_currentData.projectilePrefab, transform.position, Quaternion.identity);
                    Projectile proj = projObj.GetComponent<Projectile>();

                    if (proj != null)
                    {
                        proj.Setup(target, _currentData.damage, _currentData.projectileSpeed);
                    }
                    else
                    {
                        Debug.LogError($"На префабе снаряда {_currentData.projectilePrefab.name} НЕТ скрипта Projectile! Урон нанесен напрямую.");
                        target.TakeDamage(_currentData.damage);
                        Destroy(projObj);
                    }
                }
                else
                {
                    target.TakeDamage(_currentData.damage);
                }
                break;

            case TowerAttackType.Area:
                ApplyAreaDamage(target.transform.position);
                break;

            case TowerAttackType.Slow:
                if (_currentData.damage > 0) target.TakeDamage(_currentData.damage);
                target.ApplySlow(_currentData.slowMultiplier, _currentData.slowDuration);
                break;
        }
    }

    private void ApplyAreaDamage(Vector3 center)
    {
        float areaRadius = _currentData.range * 0.5f;
        int count = Physics2D.OverlapCircle(center, areaRadius, _filter, _hitColliders);

        for (int i = 0; i < count; i++)
        {
            if (_hitColliders[i] != null && _hitColliders[i].TryGetComponent(out Enemy enemy) && enemy.IsAlive)
            {
                enemy.TakeDamage(_currentData.damage);
            }
        }
    }

    private void UpdateVisuals()
    {
        if (level2Visual != null) level2Visual.SetActive(false);
        if (level3Visual != null) level3Visual.SetActive(false);

        if (_currentData.towerName.Contains("II") || _currentData.towerName.Contains("2"))
        {
            if (level2Visual != null) level2Visual.SetActive(true);
        }
        else if (_currentData.towerName.Contains("III") || _currentData.towerName.Contains("3"))
        {
            if (level2Visual != null) level2Visual.SetActive(true);
            if (level3Visual != null) level3Visual.SetActive(true);
        }
    }
}