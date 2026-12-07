using System.Collections;
using UnityEngine;
using TMPro;
public class TutorialController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private TMP_Text text;

    [Header("Game References")]
    [SerializeField] private TowerManager towerManager;

    private void Start()
    {
    }

    private IEnumerator TutorialSequence()
    {
        yield return null;

        yield return StartCoroutine(StepPlaceNeedle());

    }

    private IEnumerator StepPlaceNeedle()
    {
        tutorialPanel.SetActive(true);
        text.text = "Поставь Игломёт на свободную платформу.";

        towerManager.RestrictToTower("Needle");

        bool placed = false;

        System.Action<Tower> onTowerPlaced = (t) =>
        {
            if (t.CurrentData.towerName.Contains("Игломёт"))
                placed = true;
        };

        towerManager.TowerPlaced += onTowerPlaced;

        while (!placed)
        {
            yield return null;
        }

        towerManager.TowerPlaced -= onTowerPlaced;

        towerManager.ClearRestriction();
        tutorialPanel.SetActive(false);

        Debug.Log("Шаг туториала выполнен!");
    }
}