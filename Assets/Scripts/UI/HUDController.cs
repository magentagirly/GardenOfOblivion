using UnityEngine;
using TMPro; // Обязательно для работы с текстом

public class HUDController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private TMP_Text livesText;

    [Header("Game References")]
    [SerializeField] private GameSession gameSession;

    private void Start()
    {
        if (gameSession != null)
        {
            UpdateGoldText(gameSession.Gold);
            UpdateLivesText(gameSession.Lives);
        }
    }

    private void OnEnable()
    {
        if (gameSession != null)
        {
            gameSession.GoldChanged += UpdateGoldText;
            gameSession.LivesChanged += UpdateLivesText;
        }
    }

    private void OnDisable()
    {
        if (gameSession != null)
        {
            gameSession.GoldChanged -= UpdateGoldText;
            gameSession.LivesChanged -= UpdateLivesText;
        }
    }

    private void UpdateGoldText(int amount)
    {
        if (goldText != null)
        {
            goldText.text = $"Золото: {amount}";
        }
    }

    private void UpdateLivesText(int amount)
    {
        if (livesText != null)
        {
            livesText.text = $"Жизни: {amount}";
        }
    }
}