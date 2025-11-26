using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using MG_HexGameTBS.Unit;
using Sirenix.OdinInspector;

namespace MG_HexGameTBS.UI
{
    public class MGUI_Formation_GridCell : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
    {
        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _unitIcon;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _background;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _highlight;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("SETTINGS"), SerializeField] private Color _highlightColor = new Color(1, 1, 1, 0.2f);
        [BoxGroup("SETTINGS"), SerializeField] private Color _dropTargetColor = new Color(0.5f, 1f, 0.5f, 0.3f);
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        #endregion Поля

        private MGUI_UnitFormation _formationUI;
        private Vector2Int _gridPosition;

        #region Свойства
        public MG_Unit CurrentUnit { get; private set; }
        public Vector2Int GridPosition { get => _gridPosition; }
        public Image UnitIcon { get => _unitIcon; }
        #endregion Свойства

        #region Публичные методы
        public void Setup(MGUI_UnitFormation formationUI, Vector2Int gridPosition)
        {
            _formationUI = formationUI;
            _gridPosition = gridPosition;
            _highlight.gameObject.SetActive(false);
        }

        public void SetUnit(MG_Unit unit, Vector2Int anchorPosition)
        {
            CurrentUnit = unit;

            bool isAnchor = (anchorPosition == _gridPosition);
            bool hasUnit = unit != null;

            _unitIcon.enabled = hasUnit && isAnchor;
            if (hasUnit && isAnchor)
            {
                _unitIcon.sprite = unit.UnitType.Icon;
            }

            _background.color = hasUnit ? Color.white : new Color(0.5f, 0.5f, 0.5f, 0.5f);
        }

        public void SetDragSourceVisuals(bool isDragSource)
        {
            _unitIcon.color = isDragSource ? new Color(1f, 1f, 1f, 0.5f) : Color.white;
        }

        public void SetUnitVisible(bool isVisible)
        {
            _unitIcon.enabled = isVisible;
        }

        #endregion Публичные методы

        #region Интерфейсы событий
        public void OnPointerEnter(PointerEventData eventData)
        {
            _highlight.gameObject.SetActive(true);
            _highlight.color = (_formationUI.IsDragging && _formationUI.DraggedCell != this) ? _dropTargetColor : _highlightColor;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _highlight.gameObject.SetActive(false);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left && CurrentUnit != null && !_formationUI.IsAnimating)
            {
                _formationUI.StartDragging(this);
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_formationUI.IsDragging)
            {
                _formationUI.UpdateDragPosition(eventData.position);
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            _formationUI.EndDragging();
        }

        public void OnDrop(PointerEventData eventData)
        {
            _formationUI.DropOnCell(this);
        }
        #endregion Интерфейсы событий
    }
}