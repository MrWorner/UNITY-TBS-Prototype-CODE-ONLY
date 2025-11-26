using UnityEngine;
using Sirenix.OdinInspector;

public class MG_GhostBuilding : MonoBehaviour
{
    #region Поля: Required
    [PropertyOrder(-1), BoxGroup("Required"), Required("Missing Reference"), SerializeField] private SpriteRenderer _ghostBuildingSpriteRenderer;
    [PropertyOrder(-1), BoxGroup("Required"), Required("Missing Reference"), SerializeField] private SpriteRenderer _ghostBackgroundSpriteRenderer;
    #endregion Поля: Required

    #region Поля
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] protected bool _ColoredDebug;
    #endregion Поля

    #region Свойства
    public SpriteRenderer GhostBuildingSpriteRenderer { get => _ghostBuildingSpriteRenderer; }
    public SpriteRenderer GhostBackgroundSpriteRenderer { get => _ghostBackgroundSpriteRenderer; }
    #endregion Свойства

    #region Методы UNITY
    private void Awake()
    {
        if (_ghostBuildingSpriteRenderer == null) DebugUtils.LogMissingReference(this, nameof(_ghostBuildingSpriteRenderer));
        if (_ghostBackgroundSpriteRenderer == null) DebugUtils.LogMissingReference(this, nameof(_ghostBackgroundSpriteRenderer));
    }
    #endregion Методы UNITY
}
