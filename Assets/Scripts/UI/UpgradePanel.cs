using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradePanel : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text statsText;
    [SerializeField] private TMP_Text upgradeCostText;
    [SerializeField] private Button upgradeButton;

    private Tower _currentTower;

    private void Start()
    {
        panelRoot.SetActive(false);
        upgradeButton.onClick.AddListener(OnUpgradeClicked);
    }

    public void Show(Tower tower)
    {
        _currentTower = tower;
        panelRoot.SetActive(true);
        UpdateUI();
    }

    public void Hide()
    {
        _currentTower = null;
        panelRoot.SetActive(false);
    }

    private void UpdateUI()
    {
        if (_currentTower == null) return;

        TowerData data = _currentTower.CurrentData;
        nameText.text = data.towerName;
        statsText.text = $"Урон: {data.damage}\nСкорость: {data.fireRate}";

        if (data.nextUpgrade != null)
        {
            upgradeButton.interactable = GameSession.Instance.HasEnough(data.upgradeCost);
            upgradeCostText.text = $"Улучшить ({data.upgradeCost})";
        }
        else
        {
            upgradeButton.interactable = false;
            upgradeCostText.text = "Макс. уровень";
        }
    }

    private void OnUpgradeClicked()
    {
        if (_currentTower == null) return;

        TowerData data = _currentTower.CurrentData;
        if (data.nextUpgrade == null) return;

        if (GameSession.Instance.TrySpend(data.upgradeCost))
        {
            _currentTower.ApplyUpgrade(data.nextUpgrade);
            UpdateUI();
        }
    }
}