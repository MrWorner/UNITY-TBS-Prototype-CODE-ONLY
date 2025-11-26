// НАЗНАЧЕНИЕ: Управляет всеми визуальными аспектами дивизии. Отвечает за подсветку, пульсацию, индикаторы, спрайты, а также видимость юнита в "тумане войны" и его отображение в стеке с другими юнитами.
// ОСНОВНЫЕ ЗАВИСИМОСТИ: MG_HexDivision (для доступа к данным), MG_HexDivisionHighlighter, MG_DivisionStackIndicatorController.
// ПРИМЕЧАНИЕ: Этот компонент реализует IVisibility и содержит статичный метод UpdateStackVisibility для управления отображением нескольких юнитов на одной клетке.

using Sirenix.OdinInspector;
using UnityEngine;
using MG_Base.LineOfSight;
using System.Linq;
using System.Collections.Generic;
using MG_HexGameTBS.GameManager;

namespace MG_HexGameTBS.PlaybleObjects
{
    public class MG_HexDivisionVisuals : MonoBehaviour, IVisibility
    {
        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexDivision _division;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private GameObject _backgroundGameObject;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_HexDivisionHighlighter _unitHighlighter;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_HexDivisionIndicators _divisionIndicators;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_HexDivisionBrightnessPulsator _brightnessPulsator;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_DivisionStackIndicatorController _stackIndicatorController;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("SETTINGS"), Required, SerializeField] private Sprite _backgroundSprite_Army;
        [BoxGroup("SETTINGS"), Required, SerializeField] private Sprite _backgroundSprite_Unarmed;
        [BoxGroup("DEBUG"), SerializeField] private bool _ColoredDebug;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private Visibility _currentVisibility = Visibility.Visible;
        #endregion Поля

        #region Публичные методы
        /// <summary>
        /// Инициализирует компонент и настраивает начальные визуальные параметры.
        /// </summary>
        public void Init(MG_HexDivision division)
        {
            _division = division;
            _unitHighlighter.SetSide(_division.Side);
            transform.position = MG_GameManager.GlobalHexMap.CellPosToWorld(_division.Pos);

            if (_division.Type.IsMCV)
                _division.Background.sprite = _backgroundSprite_Unarmed;
            else
                _division.Background.sprite = _backgroundSprite_Army;

            ColoredDebug.CLog(gameObject, "<color=cyan>Visuals:</color> Компонент визуала для <color=yellow>{0}</color> инициализирован.", _ColoredDebug, _division.name);
        }

        /// <summary>
        /// Активирует визуальные эффекты при выборе юнита.
        /// </summary>
        public void Select()
        {
            _unitHighlighter.Select(true);
            UpdateActionPointIndicator();
        }

        /// <summary>
        /// Деактивирует визуальные эффекты при снятии выбора.
        /// </summary>
        public void Deselect()
        {
            _unitHighlighter.Deselect();
        }

        /// <summary>
        /// Включает подсветку для союзного юнита.
        /// </summary>
        public void Highlight_AllyForSelection()
        {
            _unitHighlighter.Start_AllyForSelection();
        }

        /// <summary>
        /// Включает подсветку для вражеского юнита.
        /// </summary>
        public void Highlight_EnemyForAttack()
        {
            _unitHighlighter.Start_EnemyForAttack();
        }

        /// <summary>
        /// Останавливает все эффекты подсветки на юните.
        /// </summary>
        public void StopHighlighting()
        {
            _unitHighlighter.Stop();
        }

        /// <summary>
        /// Запускает эффект пульсации фона.
        /// </summary>
        public void StartPulsatingBackground()
        {
            _brightnessPulsator.StartPulsation();
        }

        /// <summary>
        /// Останавливает эффект пульсации фона.
        /// </summary>
        public void StopPulsatingBackground()
        {
            _brightnessPulsator.StopPulsation();
        }

        /// <summary>
        /// Обновляет индикатор очков действия.
        /// </summary>
        public void UpdateActionPointIndicator()
        {
            bool hasAvailableMoves = _division.Movement.GetPathContainer().PathInRange.Any();
            _divisionIndicators.UpdateIndicator(_division.AvailableActionPoints, _division.Type.MovementPoints, hasAvailableMoves);

            if (_division.AvailableActionPoints >= _division.Type.MovementPoints && hasAvailableMoves && !_division.HasBeenOrdered)
            {
                StartPulsatingBackground();
            }
            else
            {
                StopPulsatingBackground();
            }
        }

        /// <summary>
        /// Включает или отключает видимость объекта Background и его дочерних элементов.
        /// </summary>
        public void SetVisualsActive(bool isActive)
        {
            if (_backgroundGameObject != null && _backgroundGameObject.activeSelf != isActive)
            {
                _backgroundGameObject.SetActive(isActive);
            }
        }

        /// <summary>
        /// Обновляет видимость всех дивизий на указанной клетке.
        /// </summary>
        public static void UpdateStackVisibility(Vector2Int cellPos)
        {
            var map = MG_GameManager.GlobalHexMap;
            if (!map.IsCellOccupied(cellPos)) return;

            var allUnitsOnCell = map.GetOccupyingUnits(cellPos);
            var stationaryUnits = allUnitsOnCell.Where(u => !u.IsMoving).ToList();
            MG_HexDivision stationaryUnitToMakeVisible = null;

            if (stationaryUnits.Any())
            {
                stationaryUnitToMakeVisible = stationaryUnits.FirstOrDefault(u => u.IsSelected)
                                           ?? stationaryUnits.OrderByDescending(u => GetTypePriority(u.Type.HexDivisionType)).First();
            }

            var sortedAllUnitsForUI = allUnitsOnCell.OrderByDescending(u => GetTypePriority(u.Type.HexDivisionType)).ToList();

            foreach (var unit in allUnitsOnCell)
            {
                bool shouldBeVisible = unit.IsMoving || (stationaryUnitToMakeVisible != null && unit.EqualsUID(stationaryUnitToMakeVisible));
                unit.Visuals.SetVisualsActive(shouldBeVisible);

                if (unit.Visuals._stackIndicatorController != null)
                {
                    unit.Visuals._stackIndicatorController.UpdateIndicators(sortedAllUnitsForUI, stationaryUnitToMakeVisible);
                }
            }
        }
        #endregion

        #region Личные методы
        private static int GetTypePriority(HexDivisionType type)
        {
            switch (type)
            {
                case HexDivisionType.LandArmy: return 4;
                case HexDivisionType.Air: return 3;
                case HexDivisionType.Navy: return 2;
                case HexDivisionType.MCV: return 1;
                default: return 0;
            }
        }
        #endregion

        #region Интерфейс IVisibility
        public void SetVisibility(Visibility visibility)
        {
            _division.Icon.enabled = visibility == Visibility.Visible;
            _currentVisibility = visibility;
            _unitHighlighter.SetVisibility(visibility);
        }
        public bool IsVisible() => _currentVisibility == Visibility.Visible;
        public bool IsGreyFog() => _currentVisibility == Visibility.GreyFog;
        public bool IsBlackFog() => _currentVisibility == Visibility.BlackFog;
        #endregion
    }
}