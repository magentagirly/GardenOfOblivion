using System;
using UnityEngine;

public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }

    public int Gold { get; private set; }
    public int Lives { get; private set; }

    public event Action<int> GoldChanged;
    public event Action<int> LivesChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Initialize(int startingGold, int startingLives)
    {
        Gold = startingGold;
        Lives = startingLives;
        GoldChanged?.Invoke(Gold);
        LivesChanged?.Invoke(Lives);
    }

    public bool HasEnough(int amount) => Gold >= amount;

    public bool TrySpend(int amount)
    {
        if (Gold < amount) return false;
        Gold -= amount;
        GoldChanged?.Invoke(Gold);
        return true;
    }

    public void AddGold(int amount)
    {
        Gold += amount;
        GoldChanged?.Invoke(Gold);
    }

    public void LoseLife()
    {
        Lives--;
        LivesChanged?.Invoke(Lives);
        if (Lives <= 0)
        {
            // Логика проигрыша
        }
    }
}