using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public event Action<Enemy> Died;
    public event Action<Enemy> ReachedCore;

    public EnemyBehaviorType EnemyType => _data.behaviorType;
    public bool IsAlive => !_isDead && _currentHealth > 0;
    public int GoldReward => _data != null ? _data.goldReward : 0;

    private EnemyData _data;
    private EnemyMovement _movement;
    private EnemyPool _pool;

    private float _currentHealth;
    private float _slowMultiplier = 1f;
    private float _slowUntil;
    private bool _isDead;

    private void Awake()
    {
        _movement = GetComponent<EnemyMovement>();
    }

    public void Initialize(EnemyData data, Transform[] path, EnemyPool pool)
    {
        _data = data;
        _pool = pool;
        _currentHealth = data.maxHealth;
        _slowMultiplier = 1f;
        _isDead = false;

        if (_movement != null)
        {
            _movement.Initialize(path, data.moveSpeed);
        }
    }

    private void Update()
    {
        if (_slowMultiplier < 1f && Time.time > _slowUntil)
        {
            _slowMultiplier = 1f;
        }

        if (_movement != null)
        {
            _movement.SpeedMultiplier = _slowMultiplier;
        }
    }

    public void TakeDamage(float amount)
    {
        if (_isDead) return;

        _currentHealth -= amount;

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    public void ApplySlow(float multiplier, float duration)
    {
        if (_isDead) return;

        if (multiplier < _slowMultiplier)
        {
            _slowMultiplier = multiplier;
        }

        _slowUntil = Time.time + duration;
    }

    private void Die()
    {
        if (_isDead) return;
        _isDead = true;

        Died?.Invoke(this);

        if (_pool != null) _pool.Return(this);
        else gameObject.SetActive(false);
    }

    public void ReachCore()
    {
        if (_isDead) return;
        _isDead = true;

        ReachedCore?.Invoke(this);

        if (_pool != null) _pool.Return(this);
        else gameObject.SetActive(false);
    }
}