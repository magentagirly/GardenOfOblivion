using UnityEngine;
using TMPro;

public class TowerShopButton : MonoBehaviour
{
    [Header("Data")]
    [Tooltip("Перетащите сюда ассет башни (например, Tower_Needle_T1)")]
    [SerializeField] private TowerData towerData;

    [Header("UI")]
    [Tooltip("Перетащите сюда текст, который находится ВНУТРИ кнопки")]
    [SerializeField] private TMP_Text buttonText;

    private void Start()
    {
        if (towerData != null && buttonText != null)
        {
            buttonText.text = $"{towerData.towerName}\n{towerData.buildCost} золота";
        }
    }
}