using UnityEngine;

[CreateAssetMenu(menuName = "TD/Tutorial Step")]
public class TutorialStep : ScriptableObject
{
    [TextArea] public string message;
    public TutorialActionType requiredAction;
    public string highlightObjectName;
}

public enum TutorialActionType
{
    PlaceNeedleTower,
    StartWave,
    UpgradeTower,
    PlaceStasisTower
}