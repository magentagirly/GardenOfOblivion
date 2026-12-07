using UnityEngine;

public class BuildPad : MonoBehaviour
{
    [HideInInspector] public Tower currentTower;
    public bool IsFree => currentTower == null;
}