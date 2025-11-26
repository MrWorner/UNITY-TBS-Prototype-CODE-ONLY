using UnityEngine;
using UnityEngine.UI;
using MG_HexGameTBS.Unit;
using Sirenix.OdinInspector;

namespace MG_HexGameTBS.UI
{
    public class MGUI_UnitPanel_IconCell : MonoBehaviour
    {
        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _unitIcon;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _background;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Sprite _emptyIconSprite;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("SETTINGS"), SerializeField] private Color _unitBackgroundColor = Color.yellow;
        [BoxGroup("SETTINGS"), SerializeField] private Color _emptySlotColor = Color.white;
        [BoxGroup("SETTINGS"), SerializeField] private Color _unavailableSlotColor = Color.gray;
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        #endregion Поля

        #region Публичные методы
        public void Setup(MG_Unit unit, bool isAvailableSlot)
        {
            if (!isAvailableSlot)
            {
                SetUnavailable();
                return;
            }

            if (unit != null)
            {
                SetUnit(unit);
            }
            else
            {
                SetEmpty();
            }
        }
        #endregion Публичные методы

        #region Личные методы
        private void SetUnit(MG_Unit unit)
        {
            _unitIcon.enabled = true;
            _unitIcon.sprite = unit.UnitType.Icon;
            _background.color = _unitBackgroundColor;
            ColoredDebug.CLog(gameObject, $"<color=cyan>IconCell:</color> Установлен юнит <color=yellow>{unit.UnitType.name}</color>.", _ColoredDebug);
        }

        private void SetEmpty()
        {
            _unitIcon.enabled = true;
            _unitIcon.sprite = _emptyIconSprite;
            _background.color = _emptySlotColor;
        }

        private void SetUnavailable()
        {
            _unitIcon.enabled = false;
            _background.color = _unavailableSlotColor;
        }
        #endregion Личные методы
    }
}