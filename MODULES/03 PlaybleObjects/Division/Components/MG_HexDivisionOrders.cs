// НАЗНАЧЕНИЕ: Отвечает за обработку и выполнение специфических приказов дивизии, таких как авто-разведка, развертывание MCV, обмен юнитами и т.д.
// ОСНОВНЫЕ ЗАВИСИМОСТИ: MG_HexDivision (для контекста и вызова других компонентов), DOTween (для анимаций).
// ПРИМЕЧАНИЕ: Этот компонент реализует IHexDivisionOrder.

using Sirenix.OdinInspector;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using DG.Tweening;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Building;

namespace MG_HexGameTBS.PlaybleObjects
{
    public class MG_HexDivisionOrders : MonoBehaviour, IHexDivisionOrder
    {
        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexDivision _division;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("DEBUG"), SerializeField] private bool _ColoredDebug;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private DivisionOrderType _currentOrder = DivisionOrderType.NotSet;
        #endregion Поля

        #region Свойства
        public DivisionOrderType CurrentOrder { get => _currentOrder; }
        #endregion

        #region Публичные методы
        /// <summary>
        /// Инициализирует компонент ссылкой на основной класс дивизии.
        /// </summary>
        public void Init(MG_HexDivision division)
        {
            _division = division;
            ColoredDebug.CLog(gameObject, "<color=cyan>Orders:</color> Компонент приказов для <color=yellow>{0}</color> инициализирован.", _ColoredDebug, _division.name);
        }

        /// <summary>
        /// Обменивает местами две дивизии, если это возможно.
        /// </summary>
        public void SwapUnits(MG_HexDivision otherUnit)
        {
            if (otherUnit == null || otherUnit == _division)
            {
                ColoredDebug.CLog(gameObject, "<color=red>Orders:</color> Невозможно поменяться местами с null или самим собой.", _ColoredDebug);
                return;
            }

            if (_division.AvailableActionPoints <= 0 || otherUnit.AvailableActionPoints <= 0)
            {
                ColoredDebug.CLog(gameObject, "<color=red>Orders:</color> Один из юнитов не имеет очков действия для обмена.", _ColoredDebug);
                return;
            }

            ColoredDebug.CLog(gameObject, "<color=cyan>Orders:</color> Начинаем обмен позициями между <color=yellow>{0}</color> и <color=yellow>{1}</color>.", _ColoredDebug, _division.name, otherUnit.name);
            var map = MG_GameManager.GlobalHexMap;

            Vector2Int pos1 = _division.Pos;
            Vector2Int pos2 = otherUnit.Pos;

            Vector3 targetPos1 = map.CellPosToWorld(pos2);
            Vector3 targetPos2 = map.CellPosToWorld(pos1);

            map.RemoveOccupiedCellFromUnit(pos1, _division);
            map.RemoveOccupiedCellFromUnit(pos2, otherUnit);

            var sequence = DOTween.Sequence();
            sequence.Join(transform.DOMove(targetPos1, 0.5f).SetEase(Ease.OutQuad));
            sequence.Join(otherUnit.transform.DOMove(targetPos2, 0.5f).SetEase(Ease.OutQuad));

            sequence.OnComplete(() =>
            {
                _division.InternalSetPosition(pos2);
                otherUnit.InternalSetPosition(pos1);

                map.SetCellOccupied(pos2, _division);
                map.SetCellOccupied(pos1, otherUnit);

                MG_HexDivisionVisuals.UpdateStackVisibility(pos1);
                MG_HexDivisionVisuals.UpdateStackVisibility(pos2);

                _division.Movement.ExhaustActionPoints();
                otherUnit.Movement.ExhaustActionPoints();

                _division.SetOrderReceived();
                otherUnit.SetOrderReceived();

                _division.Visuals.UpdateActionPointIndicator();
                otherUnit.Visuals.UpdateActionPointIndicator();

                if (MG_GameManager.LineOfSight != null)
                {
                    MG_GameManager.LineOfSight.UpdateFOV(_division);
                    MG_GameManager.LineOfSight.UpdateFOV(otherUnit);
                }

                ColoredDebug.CLog(gameObject, "<color=green>Orders:</color> Обмен позициями успешно завершен.", _ColoredDebug);
            });
        }

        /// <summary>
        /// Разворачивает MCV в базу и уничтожает юнит.
        /// </summary>
        public void DeployMCV()
        {
            MG_BuildingTypeSO type = MG_BuildingLibrary.Instance.GetElement("hq");
            MG_GameManager.GlobalHexMap.CreateBuilding(_division.Pos, type, _division.Side, null);
            ColoredDebug.CLog(gameObject, "<color=cyan>MCV:</color> Здание <color=yellow>{0}</color> идет развертывание! <color=lime>{1}</color>.", _ColoredDebug, type.BuildingName, _division.Pos);
            _division.Kill();
        }
        #endregion

        #region Личные методы (Логика приказов)
        private void AutoExplore()
        {
            ColoredDebug.CLog(gameObject, "<color=lime>Orders:</color> <color=yellow>{0}</color> начинает авторазведку.", _ColoredDebug, _division.name);
            if (_division.AvailableActionPoints <= 0)
            {
                _division.SetOrderReceived();
                return;
            }

            _division.Movement.GenerateAvailableDestinations();
            var reachableCells = _division.Movement.GetPathContainer().PathInRange;
            if (!reachableCells.Any())
            {
                _division.SetOrderReceived();
                return;
            }

            var unexploredReachable = reachableCells.Where(pos => _division.Side.IsCellBlackFog(pos)).ToList();
            List<(Vector2Int, int)> targetList;

            if (unexploredReachable.Any())
            {
                targetList = unexploredReachable.Select(cell => (cell, _division.Movement.FindPath(cell).Sum(p => p.Item2)))
                                                .Where(t => t.Item2 > 0 && t.Item2 <= _division.AvailableActionPoints)
                                                .ToList();
            }
            else
            {
                targetList = reachableCells.Select(cell => (cell, _division.Movement.FindPath(cell).Sum(p => p.Item2)))
                                           .Where(t => t.Item2 > 0 && t.Item2 <= _division.AvailableActionPoints)
                                           .ToList();
            }

            if (targetList.Any())
            {
                var bestTarget = targetList.OrderByDescending(t => t.Item2).First();
                _division.Movement.FindPath(bestTarget.Item1);
                _division.Movement.Move();
            }
            else
            {
                _division.SetOrderReceived();
            }
        }
        #endregion

        #region Интерфейс IHexDivisionOrder
        public void SetOrder(DivisionOrderType orderType)
        {
            _currentOrder = orderType;
            ColoredDebug.CLog(gameObject, "<color=cyan>Orders:</color> Юниту <color=yellow>{0}</color> отдан приказ: <color=lime>{1}</color>.", _ColoredDebug, _division.name, orderType);
        }

        public void ExecuteOrder()
        {
            ColoredDebug.CLog(gameObject, "<color=cyan>Orders:</color> <color=yellow>{0}</color> выполняет приказ: <color=lime>{1}</color>.", _ColoredDebug, _division.name, _currentOrder);
            switch (_currentOrder)
            {
                case DivisionOrderType.AutoExplore:
                    AutoExplore();
                    break;
                case DivisionOrderType.SkipTurn:
                case DivisionOrderType.Guard:
                    _division.SetOrderReceived();
                    _division.Visuals.UpdateActionPointIndicator();
                    break;
                case DivisionOrderType.Disband:
                    _division.Kill();
                    return;
            }
            _currentOrder = DivisionOrderType.NotSet;
        }
        #endregion
    }
}