using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [Header("Path Settings")]
    [SerializeField] private Transform[] waypoints;

    [Header("Waves Settings")]
    [SerializeField] private WaveData[] waves;

    [Header("Pools")]
    [SerializeField] private EnemyPool[] pools;

    public event Action<int> WaveStarted;
    public event Action AllWavesCleared;

    private int _aliveCount;
    private bool _isWaveRunning = false;
    private Dictionary<EnemyData, EnemyPool> _poolDictionary;

    private void Awake()
    {
        _poolDictionary = new Dictionary<EnemyData, EnemyPool>();

        if (pools != null)
        {
            foreach (var pool in pools)
            {
                if (pool != null && pool.Data != null && !_poolDictionary.ContainsKey(pool.Data))
                {
                    _poolDictionary.Add(pool.Data, pool);
                }
            }
        }
    }

    public void SetupWaves(WaveData[] levelWaves)
    {
        waves = levelWaves;
    }

    public void StartSpawning()
    {
        if (_isWaveRunning) return;

        _isWaveRunning = true;
        StartCoroutine(RunAllWaves());
    }

    private IEnumerator RunAllWaves()
    {
        for (int w = 0; w < waves.Length; w++)
        {
            WaveStarted?.Invoke(w + 1);
            yield return StartCoroutine(SpawnWave(waves[w]));

            while (_aliveCount > 0)
            {
                yield return null;
            }

            yield return new WaitForSeconds(waves[w].breakAfter);
        }

        AllWavesCleared?.Invoke();
    }

    private IEnumerator SpawnWave(WaveData wave)
    {
        foreach (var group in wave.groups)
        {
            if (group.delayBefore > 0) yield return new WaitForSeconds(group.delayBefore);

            EnemyPool pool = GetPoolFor(group.enemyData);
            if (pool == null) continue;

            for (int i = 0; i < group.count; i++)
            {
                Enemy enemy = pool.Get();
                if (enemy == null) yield break;

                enemy.Initialize(group.enemyData, waypoints, pool);
                enemy.Died += OnEnemyDied;
                enemy.ReachedCore += OnEnemyReachedCore;

                _aliveCount++;
                yield return new WaitForSeconds(group.interval);
            }
        }
    }

    private EnemyPool GetPoolFor(EnemyData data)
    {
        if (data == null) return null;
        if (_poolDictionary != null && _poolDictionary.TryGetValue(data, out EnemyPool pool)) return pool;
        return null;
    }

    private void OnEnemyDied(Enemy enemy)
    {
        _aliveCount--;
        Unsubscribe(enemy);

        if (GameSession.Instance != null && enemy != null)
        {
            GameSession.Instance.AddGold(enemy.GoldReward);
        }
    }

    private void OnEnemyReachedCore(Enemy enemy)
    {
        _aliveCount--;
        Unsubscribe(enemy);

        if (GameSession.Instance != null)
        {
            GameSession.Instance.LoseLife();
        }
    }

    private void Unsubscribe(Enemy enemy)
    {
        if (enemy != null)
        {
            enemy.Died -= OnEnemyDied;
            enemy.ReachedCore -= OnEnemyReachedCore;
        }
    }
}