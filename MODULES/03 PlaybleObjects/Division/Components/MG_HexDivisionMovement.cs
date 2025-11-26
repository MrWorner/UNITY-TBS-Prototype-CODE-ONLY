// НАЗНАЧЕНИЕ: Управляет всей логикой передвижения дивизии: расчет путей, управление очками действия (ОД), физическое перемещение по карте и определение доступных для хода клеток.
// ОСНОВНЫE ЗАВИСИМОСТИ: MG_HexDivision (для доступа к данным), MG_AStarPathfinding, MG_DijkstraPathfinding, DOTween.
// ПРИМЕЧАНИЕ: Этот компонент реализует интерфейс IPathContainer, предоставляя данные для систем поиска пути.

using Sirenix.OdinInspector;
using UnityEngine;
using System.Collections.Generic;
using MG_Base.Pathfinding;
using System.Linq;
using MG_HexGameTBS.GameManager;
using System.Collections;
using DG.Tweening;
using MG_HexGameTBS.Pathfinding;
using MG_HexGameTBS.Map;
using Terrain = MG_HexGameTBS.Map.Terrain;

namespace MG_HexGameTBS.PlaybleObjects
{
    public class MG_HexDivisionMovement : MonoBehaviour, IPathContainer
    {
        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexDivision _division;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("SETTINGS"), SerializeField] private float _movementAnimationSpeed = 0.3f;
        [BoxGroup("DEBUG"), SerializeField] private bool _ColoredDebug;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private int _availableActionPoints;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isMoving = false;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isPathTroughtBlackFog = false;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isAttacking = false;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_HexDivision _opponentInFight = null;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_PathContainerComponent _pathContainerComponent = new MG_PathContainerComponent();
        #endregion Поля

        #region Свойства
        public int AvailableActionPoints { get => _availableActionPoints; }
        public bool IsMoving { get => _isMoving; }
        public bool IsPathTroughtBlackFog { get => _isPathTroughtBlackFog; }
        public HashSet<Vector2Int> VisibleCells { get; set; } = new HashSet<Vector2Int>();
        #endregion Свойства

        #region Публичные методы
        /// <summary>
        /// Инициализирует компонент ссылкой на основной класс дивизии.
        /// </summary>
        public void Init(MG_HexDivision division)
        {
            _division = division;
            ColoredDebug.CLog(gameObject, "<color=cyan>Movement:</color> Компонент движения для <color=yellow>{0}</color> инициализирован.", _ColoredDebug, _division.name);
        }

        /// <summary>
        /// Восстанавливает очки передвижения до максимума.
        /// </summary>
        public void RefreshMovementPoints()
        {
            _availableActionPoints = _division.Type.MovementPoints;
            ColoredDebug.CLog(gameObject, "<color=cyan>Movement:</color> Очки передвижения для <color=yellow>{0}</color> восстановлены до <color=lime>{1}</color>.", _ColoredDebug, _division.name, _availableActionPoints);
        }

        /// <summary>
        /// Принудительно устанавливает очки действия в 0.
        /// </summary>
        public void ExhaustActionPoints()
        {
            _availableActionPoints = 0;
            ColoredDebug.CLog(gameObject, "<color=orange>Movement:</color> Очки действия для <color=yellow>{0}</color> были исчерпаны.", _ColoredDebug, _division.name);
        }

        /// <summary>
        /// Начинает процесс движения дивизии по заданному пути.
        /// </summary>
        public void Move()
        {
            if (_availableActionPoints <= 0)
            {
                ColoredDebug.CLog(gameObject, "<color=orange>Movement:</color> У юнита <color=yellow>{0}</color> недостаточно очков для передвижения.", _ColoredDebug, _division.name);
                _division.Internal_OnActionFinished(false);
                return;
            }

            List<(Vector2Int, int)> path = ProcessPathForMovement();

            if (path.Any())
            {
                _division.SetOrderReceived();
                ColoredDebug.CLog(gameObject, "<color=cyan>Movement:</color> Юнит <color=yellow>{0}</color> начинает движение по пути из <color=lime>{1}</color> клеток.", _ColoredDebug, _division.name, path.Count);
                StartCoroutine(StartMovingCoroutine(path));
            }
            else
            {
                ColoredDebug.CLog(gameObject, "<color=orange>Movement:</color> Движение для <color=yellow>{0}</color> отменено (нет доступного пути).", _ColoredDebug, _division.name);
                _division.Internal_OnActionFinished(false);
            }
        }

        /// <summary>
        /// Находит путь до цели и возвращает его вместе со стоимостью.
        /// </summary>
        public List<(Vector2Int, int)> FindPath(Vector2Int destination)
        {
            var currentPath = MG_AStarPathfinding.FindPathWithCosts(destination, this);
            _pathContainerComponent.SetCurrentPath(currentPath);
            _pathContainerComponent.SetIsPathTroughtBlackFog(false);
            _isPathTroughtBlackFog = false;

            foreach (var (cellPos, _) in currentPath)
            {
                if (!_division.Side.IsCellDiscovered(cellPos))
                {
                    _isPathTroughtBlackFog = true;
                    break;
                }
            }

            var pathCost = currentPath.Sum(p => p.Item2);
            _pathContainerComponent.SetPathCost(pathCost);

            return currentPath;
        }

        /// <summary>
        /// Проверяет, является ли клетка проходимой для данной дивизии.
        /// </summary>
        public bool IsWalkableCellPos(Vector2Int pos)
        {
            var map = MG_GameManager.GlobalHexMap;
            if (!map.GetCellData(pos).IsValid()) return false;
            if (_division.Type.UnwalkableGroundTypes.Contains(map.GetCellData(pos).cellType.Terrain)) return false;

            if (map.IsCellOccupied(pos))
            {
                var unitsOnCell = map.GetOccupyingUnits(pos);
                // Можно двигаться на клетку с врагом для атаки.
                if (unitsOnCell.Any(u => u.Side != _division.Side))
                {
                    return true;
                }

                // Нельзя двигаться на клетку, если там уже стоит ДРУГОЙ юнит того же типа.
                if (unitsOnCell.Any(u => u.Type.isSameDivisionType(_division.Type) && !u.EqualsUID(_division)))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Рассчитывает все клетки, доступные для передвижения с текущими очками действия.
        /// </summary>
        public void GenerateAvailableDestinations()
        {
            MG_DijkstraPathfinding.FindArea(this);
        }
        #endregion

        #region Личные методы
        private List<(Vector2Int, int)> ProcessPathForMovement()
        {
            bool isTryingToGoTrouhgEnemy = false;
            Vector2Int previousCellPos = _division.Pos;
            var map = MG_GameManager.GlobalHexMap;

            List<(Vector2Int, int)> reversedPath = _pathContainerComponent.CurrentPath.ToList();
            reversedPath.Reverse();

            List<(Vector2Int, int)> processedPath = new List<(Vector2Int, int)>();
            foreach (var tuple in reversedPath)
            {
                Vector2Int nextPos = tuple.Item1;
                int price = tuple.Item2;

                MG_HexCellType cellType = map.GetCellType(nextPos);
                Terrain grountType = cellType.Terrain;
                DirectionHexPT dir = map.GetDirectionOfNeighbour(previousCellPos, nextPos);
                bool hasRoadInStraightDirection = false;
                if (map.HasRoad(nextPos))
                {
                    hasRoadInStraightDirection = map.HasStraightRoadByDir(previousCellPos, dir);
                }

                bool isUnwalkable = _division.Type.UnwalkableGroundTypes.Contains(grountType);
                if (isUnwalkable && hasRoadInStraightDirection == false)
                    break;

                if (map.HasCliffsByDir(previousCellPos, dir) && hasRoadInStraightDirection == false) break;
                if (map.HasEarthquakeTrenchByDir(previousCellPos, dir) && hasRoadInStraightDirection == false) break;

                if (_availableActionPoints >= price)
                {
                    if (_division.Side.IsCellVisible(nextPos) == false)
                    {
                        var units = map.GetOccupyingUnits(nextPos);
                        if (units.Any())
                        {
                            MG_HexDivision notVisibleUnit = units[0];
                            if (notVisibleUnit != null && !notVisibleUnit.Side.Equals(_division.Side))
                            {
                                isTryingToGoTrouhgEnemy = true;
                                break;
                            }
                        }
                    }

                    _availableActionPoints -= price;
                    processedPath.Add((nextPos, price));
                }
                else
                    break;
                previousCellPos = nextPos;
            }

            if (!isTryingToGoTrouhgEnemy)
            {
                int size = processedPath.Count - 1;
                int skippedCount = 0;
                _isAttacking = false;

                while (size > -1)
                {
                    var tuple = processedPath[size];
                    Vector2Int otherPos = tuple.Item1;
                    int price = tuple.Item2;

                    if (map.IsCellOccupied(otherPos))
                    {
                        MG_HexDivision targetUnit = map.GetOccupyingUnits(otherPos)[0];
                        if (!targetUnit.Side.Equals(_division.Side))
                        {
                            skippedCount++;
                            if (skippedCount == 1)
                            {
                                _isAttacking = true;
                                _opponentInFight = targetUnit;
                            }
                            else
                            {
                                if (_isAttacking)
                                    _isAttacking = false;
                            }

                            processedPath.Remove(tuple);
                            _availableActionPoints += price;
                        }
                        else
                        {
                            break;
                        }
                    }
                    else
                    {
                        break;
                    }
                    size--;
                }
            }

            return processedPath;
        }


        private IEnumerator StartMovingCoroutine(IReadOnlyList<(Vector2Int, int)> path)
        {
            if (path == null || path.Count == 0)
            {
                _isMoving = false;
                _division.Internal_OnActionFinished(false);
                yield break;
            }

            _isMoving = true;
            _division.Visuals.SetVisualsActive(true);
            var sequence = DOTween.Sequence();

            for (int i = 0; i < path.Count; i++)
            {
                Vector2Int nextPos = path[i].Item1;
                MG_HexCellData nextCell = MG_GameManager.GlobalHexMap.GetCellData(nextPos);
                Vector3 targetWorldPos = new Vector3(nextCell.worldPos.x, nextCell.worldPos.y, transform.localPosition.z);

                ColoredDebug.CLog(gameObject, "<color=cyan>Movement:</color> <color=yellow>{0}</color> движется на <color=lime>{1}</color>.", _ColoredDebug, _division.name, nextPos);
                sequence.Append(transform.DOLocalMove(targetWorldPos, _movementAnimationSpeed)
                    .SetEase(Ease.Linear));

                sequence.AppendCallback(() =>
                {
                    var departingCell = _division.Pos;

                    MG_GameManager.GlobalHexMap.RemoveOccupiedCellFromUnit(departingCell, _division);
                    _division.InternalSetPosition(nextPos);
                    MG_GameManager.GlobalHexMap.SetCellOccupied(_division.Pos, _division);

                    MG_HexDivisionVisuals.UpdateStackVisibility(departingCell);
                    MG_HexDivisionVisuals.UpdateStackVisibility(_division.Pos);

                    MG_GameManager.LineOfSight.UpdateFOV(_division);
                });
            }

            yield return sequence.WaitForCompletion();
            _isMoving = false;
            FinishMove();
        }

        private void FinishMove()
        {
            ColoredDebug.CLog(gameObject, "<color=green>Movement:</color> <color=yellow>{0}</color> завершил движение на <color=lime>{1}</color>.", _ColoredDebug, _division.name, _division.Pos);

            if (_isAttacking)
            {
                if (_availableActionPoints > 0)
                {
                    _division.Internal_OnAttackAction(_division, _opponentInFight);
                    _availableActionPoints -= 1;
                    ColoredDebug.CLog(gameObject, "<color=red>Movement:</color> <color=yellow>{0}</color> атакует <color=yellow>{1}</color>!", _ColoredDebug, _division.name, _opponentInFight.name);
                }
                else
                {
                    ColoredDebug.CLog(gameObject, "<color=orange>Movement:</color> Недостаточно ОП для атаки у <color=yellow>{0}</color>.", _ColoredDebug, _division.name);
                }
            }

            GenerateAvailableDestinations();
            _division.Visuals.UpdateActionPointIndicator();
            _division.Internal_OnActionFinished(true);
        }
        #endregion

        #region Интерфейс IPathContainer
        public MG_PathContainerComponent GetPathContainer() => _pathContainerComponent;
        public int GetAvailableMovementPoints() => _availableActionPoints;
        public MG_Faction GetSide() => _division.Side;
        public Vector2Int GetCurrentPosition() => _division.Pos;
        public IReadOnlyList<Terrain> GetUnwalkableCellTypes() => _division.Type.UnwalkableGroundTypes;
        public int GetAvailableActionPoints() => _availableActionPoints;
        #endregion
    }
}