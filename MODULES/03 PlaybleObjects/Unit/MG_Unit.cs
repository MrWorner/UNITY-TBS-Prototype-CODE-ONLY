using Sirenix.OdinInspector;
using UnityEngine;

namespace MG_HexGameTBS.Unit
{
    public class MG_Unit : MonoBehaviour
    {
        #region Поля
        [BoxGroup("SETTINGS"), Required, SerializeField] private MG_UnitTypeSO _unitType;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private int _rank;
        [BoxGroup("DEBUG"), SerializeField] private bool _ColoredDebug;
        #endregion Поля

        #region Свойства
        public MG_UnitTypeSO UnitType { get => _unitType; }
        ///public Vector2Int FormationSize => _unitType != null ? new Vector2Int(_unitType.WidthInFormation, _unitType.HeightInFormation) : Vector2Int.one;
        #endregion Свойства

        #region Публичные методы
        public void Initialize(MG_UnitTypeSO unitType)
        {
            _unitType = unitType;
            if (_unitType != null)
            {
                gameObject.name = _unitType.UnitName;
                ColoredDebug.CLog(gameObject, "<color=green>MG_Unit:</color> Юнит <color=yellow>{0}</color> инициализирован.", _ColoredDebug, gameObject.name);
            }
            else
            {
                ColoredDebug.CLog(gameObject, "<color=red>MG_Unit:</color> Попытка инициализации юнита с null UnitTypeSO.", _ColoredDebug);
            }
        }
        #endregion Публичные методы
    }
}