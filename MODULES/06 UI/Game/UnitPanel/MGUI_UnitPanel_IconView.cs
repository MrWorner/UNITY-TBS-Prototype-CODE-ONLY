using UnityEngine;
using UnityEngine.UI;
using MG_HexGameTBS.PlaybleObjects;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using MG_HexGameTBS.Unit;

namespace MG_HexGameTBS.UI
{
    public enum UnitPanelDisplayMode
    {
        [Tooltip("Отображает точную копию формации, включая пустые слоты между юнитами.")]
        MirrorFormation,
        [Tooltip("Собирает всех юнитов и отображает их в начале сетки, без пустых слотов между ними.")]
        PackedUnits
    }


    public class MGUI_UnitPanel_IconView : MonoBehaviour
    {
        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private GameObject _gridCellPrefab;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private GridLayoutGroup _gridLayoutGroup;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private RectTransform _gridContainerRect;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("SETTINGS"), SerializeField] private UnitPanelDisplayMode _displayMode = UnitPanelDisplayMode.MirrorFormation;
        [BoxGroup("SETTINGS"), SerializeField] private int _displayRows = 2;
        [BoxGroup("SETTINGS"), SerializeField] private int _displayColumns = 10;
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        #endregion Поля

        private MG_HexDivision _currentDivision;

        #region Публичные методы
        public void DisplayDivision(MG_HexDivision division)
        {
            if (division == null) return;

            _currentDivision = division;
            CreateGrid();
        }
        #endregion Публичные методы

        #region Личные методы
        private void CreateGrid()
        {
            ClearGrid();
            if (_currentDivision == null) return;

            UpdateLayoutGroupToFitContainer();

            var formation = _currentDivision.UnitFormation;
            var formationSlots = new List<MG_Unit>();

            switch (_displayMode)
            {
                case UnitPanelDisplayMode.MirrorFormation:
                    for (int y = 0; y < formation.Height; y++)
                    {
                        for (int x = 0; x < formation.Width; x++)
                        {
                            formationSlots.Add(formation.GetUnitAt(x, y));
                        }
                    }
                    break;

                case UnitPanelDisplayMode.PackedUnits:
                    List<MG_Unit> actualUnits = formation.GetAllUnits();
                    formationSlots.AddRange(actualUnits);
                    int totalFormationSlots = formation.Width * formation.Height;
                    int emptySlotsToAdd = totalFormationSlots - actualUnits.Count;
                    for (int i = 0; i < emptySlotsToAdd; i++)
                    {
                        formationSlots.Add(null);
                    }
                    break;
            }

            ColoredDebug.CLog(gameObject, "<color=cyan>IconView:</color> Создание сетки в режиме <color=yellow>{0}</color>. Слотов в формации: <color=yellow>{1}</color>. Ячеек в панели: <color=lime>{2}</color>.", _ColoredDebug, _displayMode, formationSlots.Count, _displayRows * _displayColumns);

            int totalDisplayCells = _displayRows * _displayColumns;
            for (int i = 0; i < totalDisplayCells; i++)
            {
                GameObject cellGO = Instantiate(_gridCellPrefab, _gridLayoutGroup.transform);
                MGUI_UnitPanel_IconCell cellUI = cellGO.GetComponent<MGUI_UnitPanel_IconCell>();
                if (cellUI != null)
                {
                    bool isAvailable = i < formationSlots.Count;
                    MG_Unit unit = isAvailable ? formationSlots[i] : null;
                    cellUI.Setup(unit, isAvailable);
                }
            }
        }

        private void UpdateLayoutGroupToFitContainer()
        {
            if (_gridContainerRect == null || _gridLayoutGroup == null || _displayRows <= 0 || _displayColumns <= 0) return;

            _gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            _gridLayoutGroup.constraintCount = _displayColumns;

            float containerWidth = _gridContainerRect.rect.width - _gridLayoutGroup.padding.left - _gridLayoutGroup.padding.right;
            float containerHeight = _gridContainerRect.rect.height - _gridLayoutGroup.padding.top - _gridLayoutGroup.padding.bottom;

            float cellWidth = (containerWidth - (_gridLayoutGroup.spacing.x * (_displayColumns - 1))) / _displayColumns;
            float cellHeight = (containerHeight - (_gridLayoutGroup.spacing.y * (_displayRows - 1))) / _displayRows;

            _gridLayoutGroup.cellSize = new Vector2(cellWidth, cellHeight);
            ColoredDebug.CLog(gameObject, "<color=cyan>IconView:</color> Расчет размера ячейки. Результат: <color=yellow>({0:F2}, {1:F2})</color>.", _ColoredDebug, cellWidth, cellHeight);
        }

        private void ClearGrid()
        {
            for (int i = _gridLayoutGroup.transform.childCount - 1; i >= 0; i--)
            {
                Destroy(_gridLayoutGroup.transform.GetChild(i).gameObject);
            }
        }
        #endregion Личные методы
    }
}