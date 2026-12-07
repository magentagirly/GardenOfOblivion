using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TowerManager : MonoBehaviour
{
    [Header("Shop Settings")]
    [SerializeField] private TowerData[] availableTowers;
    [SerializeField] private LayerMask buildPadLayer;
    [SerializeField] private LayerMask roadLayer;

    [Header("Shop UI")]
    [SerializeField] private Button[] shopButtons;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = Color.green;

    [Header("Upgrade UI")]
    [SerializeField] private UpgradePanel upgradePanel;

    public event Action<Tower> TowerPlaced;

    private string _restrictedTowerId = "";
    private TowerData _selectedTowerToBuild;
    private int _selectedIndex = -1;

    private void Update()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            CancelTowerSelection();
            if (upgradePanel != null) upgradePanel.Hide();
            return;
        }

        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        var towerHit = Physics2D.OverlapPoint(mousePos, LayerMask.GetMask("Tower"));
        if (towerHit != null && towerHit.TryGetComponent(out Tower clickedTower))
        {
            if (upgradePanel != null) upgradePanel.Show(clickedTower);
            return;
        }

        if (upgradePanel != null) upgradePanel.Hide();

        if (_selectedTowerToBuild == null) return;

        if (Physics2D.OverlapPoint(mousePos, roadLayer) != null)
        {
            return;
        }

        var padHit = Physics2D.OverlapPoint(mousePos, buildPadLayer);
        if (padHit != null)
        {
            Collider2D towerNearby = Physics2D.OverlapCircle(mousePos, 0.5f, LayerMask.GetMask("Tower"));
            if (towerNearby != null) return;

            if (!string.IsNullOrEmpty(_restrictedTowerId) && !_selectedTowerToBuild.towerName.Contains(_restrictedTowerId))
            {
                return;
            }

            if (GameSession.Instance.TrySpend(_selectedTowerToBuild.buildCost))
            {
                var towerObj = Instantiate(_selectedTowerToBuild.prefab, mousePos, Quaternion.identity);
                var tower = towerObj.GetComponent<Tower>();
                tower.Initialize(_selectedTowerToBuild);
                TowerPlaced?.Invoke(tower);
            }
        }
    }

    public void SelectTower(int index)
    {
        if (_selectedIndex == index)
        {
            CancelTowerSelection();
            return;
        }

        _selectedTowerToBuild = availableTowers[index];
        _selectedIndex = index;
        UpdateButtonHighlights();

        if (upgradePanel != null) upgradePanel.Hide();
    }

    private void CancelTowerSelection()
    {
        _selectedTowerToBuild = null;
        _selectedIndex = -1;
        UpdateButtonHighlights();
    }

    private void UpdateButtonHighlights()
    {
        for (int i = 0; i < shopButtons.Length; i++)
        {
            var image = shopButtons[i].GetComponent<Image>();
            if (image != null)
            {
                image.color = (i == _selectedIndex) ? selectedColor : normalColor;
            }
        }
    }

    public void RestrictToTower(string towerNamePart)
    {
        _restrictedTowerId = towerNamePart;
    }

    public void ClearRestriction()
    {
        _restrictedTowerId = "";
    }
}
