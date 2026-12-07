using System.Collections.Generic;
using UnityEngine;

public class EnemyPool : MonoBehaviour
{
    [Header("Pool Settings")]
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private int initialSize = 15;

    public EnemyData Data => enemyData;

    private readonly Queue<Enemy> _pool = new();

    private void Awake()
    {
        for (int i = 0; i < initialSize; i++)
        {
            CreateAndEnqueue();
        }
    }

    private void CreateAndEnqueue()
    {
        GameObject obj = Instantiate(enemyData.prefab, transform);
        obj.SetActive(false);

        if (obj.TryGetComponent(out Enemy enemy))
        {
            _pool.Enqueue(enemy);
        }
    }

    public Enemy Get()
    {
        if (_pool.Count == 0)
        {
            CreateAndEnqueue();
        }

        Enemy enemy = _pool.Dequeue();
        enemy.gameObject.SetActive(true);
        return enemy;
    }

    public void Return(Enemy enemy)
    {
        enemy.gameObject.SetActive(false);
        _pool.Enqueue(enemy);
    }
}