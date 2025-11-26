using Sirenix.OdinInspector;
using UnityEngine;

public class MG_HexDivisionIndicators : MonoBehaviour
{
    [PropertyOrder(-1), BoxGroup("Required"), Required, SerializeField] private SpriteRenderer _actionPointIndicator;
    [PropertyOrder(-1), BoxGroup("Required"), Required, SerializeField] private SpriteRenderer _icon;
    [BoxGroup("DEBUG"), SerializeField] private bool _ColoredDebug;

    #region Публичные методы
    public void UpdateIndicator(int currentPoints, int maxPoints, bool hasAvailableMoves)
    {
        if (currentPoints <= 0 || !hasAvailableMoves)
        {
            _actionPointIndicator.color = Color.grey;
            _icon.color = Color.grey;
            ColoredDebug.CLog(gameObject, "<color=cyan>Indicator:</color> Установлен <color=red>КРАСНЫЙ</color> цвет. ОД: <color=yellow>{0}/{1}</color>. Есть ходы: <color=yellow>{2}</color>.", _ColoredDebug, currentPoints, maxPoints, hasAvailableMoves);
        }
        else if (currentPoints < maxPoints)
        {
            _actionPointIndicator.color = Color.yellow;
            _icon.color = Color.white;
            ColoredDebug.CLog(gameObject, "<color=cyan>Indicator:</color> Установлен <color=yellow>ЖЕЛТЫЙ</color> цвет. ОД: <color=yellow>{0}/{1}</color>.", _ColoredDebug, currentPoints, maxPoints);
        }
        else
        {
            _actionPointIndicator.color = Color.green;
            _icon.color = Color.white;
            ColoredDebug.CLog(gameObject, "<color=cyan>Indicator:</color> Установлен <color=green>ЗЕЛЕНЫЙ</color> цвет. ОД: <color=yellow>{0}/{1}</color>.", _ColoredDebug, currentPoints, maxPoints);
        }
    }
    #endregion
}