using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.Pathfinding;
using MG_HexGameTBS.TurnControl;
using MG_HexGameTBS.HexArrow;
using MG_HexGameTBS.UI;
using MG_Base.Control;
using MG_Base.UI;
using UnityEngine.Events;
using MG_HexGameTBS.MapHighlighter;
using MG_HexGameTBS.CellTracker;
using MG_HexGameTBS.Building;
using MG_HexGameTBS.UI.ConstructionYard;

namespace MG_HexGameTBS.Control.Strategy
{
    public class MG_MouseS_GlobalMapControl : MG_MouseStrategy
    {
        private enum CurrentMode { None, CellSelected, UnitSelected, UnitAndSettlementSelected, UnitChosenToDeploy };

        public UnityAction<MG_HexDivision> OnDivisionSelected;
        public UnityAction<MG_HexDivision> OnDivisionDeselected;
        public UnityAction<Vector2Int> OnMouseInsideCell;

        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_HexArrowLayer _arrowLayerManager;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_TurnManager _turnManager;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_PathAreaVisualizator _pathAreaVisualizator;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_MultiThreadPathExecuter _multiThreadPathExecuter;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_UnderMouseCellStroke _underMouseCellTarget;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TMPro.TextMeshPro _MovementCostLabel;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MGUI_DebugPanelController _debugPanelController;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_Cursor _сursor;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MCVDeploymentHighlighter _MCVDeploymentHighlighter;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MGUI_BuildingPanel _buildingPanel;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MGUI_UnitFactoryPanel _unitPanel;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_HexDivision _chosenUnit;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_HexDivision _movingUnit;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_HexDivision _underMouseUnit;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_HexCellData _underMouseCell;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] bool _needToStartPathfinding = false;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] Camera _mainCamera;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] GameObject _cameraObject;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] CurrentMode _currentMode;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] bool _isUnitMoving = false;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] bool _isUnitMovingToDeployMCV = false;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] Vector2Int _posToDeployMCV;
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        private bool _isInvalidMousePositionOnMap = false;
        private Vector3 _previousMousePosition = Vector3.zero;
        private bool _justExitedBuildMode = false;
        private bool _isSwitchingToBuildMode = false;
        #endregion Поля

        #region Свойства
        public MG_HexDivision ChosenUnit { get => _chosenUnit; }
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            _mainCamera = Camera.main;
            _cameraObject = _mainCamera.gameObject;
            _map = _map ?? MG_GameManager.GlobalHexMap;
            _arrowLayerManager = _arrowLayerManager ?? MG_GameManager.ArrowLayerManager;
            _turnManager = _turnManager ?? MG_GameManager.TurnManager;
            _pathAreaVisualizator = _pathAreaVisualizator ?? MG_GameManager.PathAreaVisualizator;
            _multiThreadPathExecuter = _multiThreadPathExecuter ?? MG_GameManager.MultiThreadPathExecuter;
            _underMouseCellTarget = _underMouseCellTarget ?? MG_GameManager.UnderMouseCellTarget;

            if (_MovementCostLabel == null) DebugUtils.LogMissingReference(this, nameof(_MovementCostLabel));
            if (_cameraObject == null) DebugUtils.LogMissingReference(this, nameof(_cameraObject));
            if (_debugPanelController == null) DebugUtils.LogMissingReference(this, nameof(_debugPanelController));
            if (_сursor == null) DebugUtils.LogMissingReference(this, nameof(_сursor));
            if (_MCVDeploymentHighlighter == null) DebugUtils.LogMissingReference(this, nameof(_MCVDeploymentHighlighter));
            if (_buildingPanel == null) DebugUtils.LogMissingReference(this, nameof(_buildingPanel));
            if (_unitPanel == null) DebugUtils.LogMissingReference(this, nameof(_unitPanel));

            _ignoreMousePinching = false;
        }

        private void Start()
        {
            _MovementCostLabel.text = "";
            _turnManager.OnEndTurn += ResetSelectionAndState;
        }

        private void OnDisable()
        {
            _turnManager.OnEndTurn -= ResetSelectionAndState;
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void SetJustExitedBuildMode()
        {
            _justExitedBuildMode = true;
            ColoredDebug.CLog(gameObject, "<color=cyan>GlobalMapControl:</color> Установлен флаг 'только что вышли из режима строительства'.", _ColoredDebug);
        }

        public void EnterBuildingMode(MG_BuildingTypeSO buildingType, MG_Building constructionYard)
        {
            _isSwitchingToBuildMode = true;
            if (buildingType)
            {
                ColoredDebug.CLog(gameObject, "<color=cyan>GlobalMapControl:</color> Переход в режим строительства для <color=yellow>{0}</color>.", _ColoredDebug, buildingType.BuildingName);
            }
            else
            {
                ColoredDebug.CLog(gameObject, "<color=cyan>GlobalMapControl:</color> Переход в режим строительства для <color=yellow>NULL</color>.", _ColoredDebug);
            }

            MG_MouseS_BuildingPlacement.Instance.StartBuildingMode(buildingType, constructionYard);
        }

        public void ExitBuildingMode()
        {
            MG_GameManager.PlayerController.SetMouseStrategy(this);
        }

        public void ResetSelectionAndState()
        {
            ResetSelectionAndState(false);
        }

        public void ResetSelectionAndState(bool keepBuildingPanelOpen = false)
        {
            ColoredDebug.CLog(gameObject, "<color=maroon>MouseControl:</color> <color=red>Полный сброс состояния!</color> Выбран юнит: <color=yellow>{0}</color>.", _ColoredDebug, _chosenUnit != null ? _chosenUnit.name : "NONE");
            _arrowLayerManager.ClearArrowTileMap();
            ResetMovementCostLabel();

            if (_chosenUnit)
            {
                if (_currentMode == CurrentMode.UnitChosenToDeploy || _isUnitMovingToDeployMCV)
                {
                    _isUnitMovingToDeployMCV = false;
                    _MCVDeploymentHighlighter.Deactivate();
                    _сursor.SetCursorIcon(MG_Cursor.SpriteType.None);
                }

                _chosenUnit.Deselect();
                OnDivisionDeselected?.Invoke(_chosenUnit);
                _chosenUnit = null;
                _underMouseCellTarget.Hide();

                if (_underMouseUnit)
                    _underMouseUnit.Visuals.StopHighlighting();
            }

            if (_buildingPanel.IsVisible && !keepBuildingPanelOpen)
            {
                _buildingPanel.Hide(true);
            }

            if (_unitPanel.IsVisible)
            {
                _unitPanel.Hide();
            }

            _currentMode = CurrentMode.None;
        }

        public override void RightClickDown(Vector3 mousePos)
        {
            if (_justExitedBuildMode)
            {
                _justExitedBuildMode = false;
                ColoredDebug.CLog(gameObject, "<color=cyan>GlobalMapControl:</color> Первый правый клик после режима строительства. Окно НЕ закрыто. Флаг сброшен.", _ColoredDebug);
                return;
            }

            ColoredDebug.CLog(gameObject, "<color=cyan>GlobalMapControl:</color> Обычный правый клик. Вызов ResetSelectionAndState.", _ColoredDebug);
            ResetSelectionAndState();
        }

        public override void OnStrategyDeactivated()
        {
            if (_isSwitchingToBuildMode)
            {
                _isSwitchingToBuildMode = false;
                ColoredDebug.CLog(gameObject, "<color=cyan>GlobalMapControl:</color> Деактивация для перехода в режим строительства. Панель остается открытой.", _ColoredDebug);
                ResetSelectionAndState(true);
            }
            else
            {
                ResetSelectionAndState();
            }
            StrategyDeactivated?.Invoke();
        }

        public override void OnStrategyActivated()
        {
            _justExitedBuildMode = false;
            StrategyActived?.Invoke();
        }

        public void ForceOnClickCell(MG_HexCellData cell)
        {
            switch (_currentMode)
            {
                case CurrentMode.None:
                    OnClickCell_None(cell);
                    break;
                case CurrentMode.CellSelected:
                    break;
                case CurrentMode.UnitSelected:
                    OnClickCell_UnitSelected(cell);
                    break;
                case CurrentMode.UnitAndSettlementSelected:
                    break;
                case CurrentMode.UnitChosenToDeploy:
                    OnClickCell_BuildMode(cell);
                    break;
                default:
                    break;
            }
        }

        public override void AnyBefore(Vector3 mousePos)
        {
            if (_previousMousePosition == Camera.main.ScreenToWorldPoint(Input.mousePosition))
            {
                return;
            }

            _isInvalidMousePositionOnMap = IsInvalidCellUnderMouse();

            if (_isInvalidMousePositionOnMap)
            {
                ClearInfoIfCellIsNotValid();
            }
        }

        public override void AnyAfter(Vector3 mousePos)
        {
            MG_CameraWheelZoomer_S.ZoomByMouseWeel(_mainCamera);

            var pos = _map.WorldToCellPos(mousePos);
            var mousePosFixed = _map.CellPosToWorld(pos);
            _сursor.MoveCursorMultiTileIconsIfSet(mousePosFixed);

            UpdatePathfindingInfo();
            UpdateDebugLabels();

            if (_previousMousePosition == Camera.main.ScreenToWorldPoint(Input.mousePosition))
            {
                return;
            }

            _previousMousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }

        public override void Idling(Vector3 mousePos)
        {
            MG_CameraDragger.CheckAndDisableDrag();

            if (_previousMousePosition == Camera.main.ScreenToWorldPoint(Input.mousePosition))
            {
                return;
            }

            MG_HexCellData cell = _map.TryGetCell(mousePos);
            if (cell.IsValid())
            {
                if (!cell.EqualsUID(_underMouseCell))
                {
                    _underMouseCell = cell;
                    OnEnterCell(cell);
                }
            }
            else
            {
                if (_underMouseUnit != null)
                {
                    _underMouseUnit.Visuals.StopHighlighting();
                    _underMouseUnit = null;
                }
            }
        }

        public override void LeftClick(Vector3 mousePos)
        {
            if (_isUnitMoving)
                return;

            MG_CameraDragger.CheckAndDisableDrag();
        }

        public override void LeftClickDown(Vector3 mousePos)
        {
            if (_isUnitMoving) return;
            if (EventSystem.current.IsPointerOverGameObject()) return;

            _justExitedBuildMode = false;

            MG_HexCellData cell = _map.TryGetCell(mousePos);
            if (cell.IsValid())
            {
                OnClickCell(cell);
            }
        }

        public override void MiddleClick(Vector3 mousePos)
        {
            MG_CameraDragger.Drag(_mainCamera, _cameraObject);
        }

        public override void RightClick(Vector3 mousePos)
        {
            MG_CameraDragger.CheckAndDisableDrag();
        }

        public void ModeToDeployMCV()
        {
            _currentMode = CurrentMode.UnitChosenToDeploy;
            _MCVDeploymentHighlighter.Activate();
        }

        public void ForceSelectUnit(MG_HexDivision unitToSelect)
        {
            if (unitToSelect == null) return;

            // Прямой вызов внутреннего метода выбора, минуя логику перемещения/атаки
            SelectUnit(unitToSelect);
        }
        #endregion

        #region Личные методы
        private void OnClickCell(MG_HexCellData cell)
        {
            if (IsInvalidCellUnderMouse())
            {
                return;
            }

            switch (_currentMode)
            {
                case CurrentMode.None:
                    OnClickCell_None(cell);
                    break;
                case CurrentMode.CellSelected:
                    break;
                case CurrentMode.UnitSelected:
                    OnClickCell_UnitSelected(cell);
                    break;
                case CurrentMode.UnitAndSettlementSelected:
                    break;
                case CurrentMode.UnitChosenToDeploy:
                    OnClickCell_BuildMode(cell);
                    break;
                default:
                    break;
            }
        }

        private void OnClickCell_UnitSelected(MG_HexCellData cell)
        {
            if (_buildingPanel.IsVisible)
                _buildingPanel.Hide(true);

            if (_unitPanel.IsVisible)
                _unitPanel.Hide();

            // Проверяем, занята ли целевая клетка
            if (_map.IsCellOccupied(cell))
            {
                var unitsOnCell = _map.GetOccupyingUnits(cell.pos).ToList();
                var enemyOnCell = unitsOnCell.FirstOrDefault(u => u.Side != _chosenUnit.Side);

                if (enemyOnCell != null)
                {
                    // На клетке враг - это команда на атаку-перемещение.
                    // Просто передаем управление методу Move, он сам разберется.
                }
                else // На клетке только дружественные юниты.
                {
                    // Если на клетке больше одного нашего юнита, и мы кликнули на ту же клетку,
                    // где уже стоит наш выбранный юнит, то это команда на циклический выбор.
                    if (unitsOnCell.Count > 1 && cell.pos == _chosenUnit.Pos)
                    {
                        HandleMultipleUnitsSelection(unitsOnCell, cell);
                        return; // Важно! Выходим, чтобы не выполнять остальную логику (перемещение/отмену выбора).
                    }

                    var sameTypeUnit = unitsOnCell.FirstOrDefault(u => u.Type.isSameDivisionType(_chosenUnit.Type));

                    if (sameTypeUnit != null)
                    {
                        // На клетке есть дружественный юнит ТОГО ЖЕ ТИПА. Двигаться нельзя.
                        // Выполняем логику выбора/отмены выбора/обмена из старой версии.
                        if (sameTypeUnit.EqualsUID(_chosenUnit))
                        {
                            // Кликнули по уже выбранному юниту -> отменяем выбор.
                            if (_currentMode == CurrentMode.UnitChosenToDeploy)
                            {
                                _posToDeployMCV = cell.pos;
                                _isUnitMovingToDeployMCV = false;
                                _MCVDeploymentHighlighter.Deactivate();
                                _сursor.SetCursorIcon(MG_Cursor.SpriteType.None);
                                DeployMCV(sameTypeUnit);
                            }

                            _chosenUnit.Deselect();
                            OnDivisionDeselected?.Invoke(_chosenUnit);
                            _chosenUnit = null;
                            _currentMode = CurrentMode.None;

                            if (_map.HasBuildingOnCell(cell))
                            {
                                var building = _map.GetBuildingOnCell(cell);
                                if (building.IsConstructionYard()) _buildingPanel.Show(building);
                                else if (building.IsMilitaryFactory()) _unitPanel.Show(building);
                            }

                            _underMouseCellTarget.Hide();
                            if (_underMouseUnit) _underMouseUnit.Visuals.StopHighlighting();
                        }
                        else if (MG_GeometryHexFunctions.Cube_distance(_chosenUnit.Pos, sameTypeUnit.Pos) == 1 && _chosenUnit.AvailableActionPoints > 0 && sameTypeUnit.AvailableActionPoints > 0)
                        {
                            // Клик по соседнему дружественному юниту -> меняемся местами.
                            _chosenUnit.Orders.SwapUnits(sameTypeUnit);
                            ResetSelectionAndState();
                        }
                        else
                        {
                            // Клик по другому дружественному юниту -> выбираем его.
                            if (!sameTypeUnit.IsMoving)
                            {
                                _chosenUnit.Deselect();
                                _chosenUnit = sameTypeUnit;
                                sameTypeUnit.Select();
                                _underMouseCellTarget.SetPosition(cell.pos, _chosenUnit);
                                OnDivisionSelected?.Invoke(_chosenUnit);
                            }
                        }
                        ResetMovementCostLabel();
                        return; // ВАЖНО: Выходим из метода, так как движение не должно происходить.
                    }
                    // Если мы дошли досюда, значит на клетке есть дружественные юниты, но ДРУГОГО типа.
                    // Движение разрешено, поэтому мы просто "проваливаемся" дальше к общей логике перемещения.
                }
            }

            // --- ОБЩАЯ ЛОГИКА ПЕРЕМЕЩЕНИЯ ---
            // Сюда попадаем, если:
            // 1. Клетка пуста.
            // 2. На клетке враг (атака-перемещение).
            // 3. На клетке дружественные юниты другого типа.
            if (_needToStartPathfinding)
            {
                Debug.Log("<color=red>OnClickCell_UnitSelected: _needToStartPathfinding!</color>", this);
                return;
            }

            var pathContainer = _chosenUnit.Movement.GetPathContainer();
            if (pathContainer.CurrentPath == null || !pathContainer.CurrentPath.Any()) return; // Проверка на наличие пути

            var firstCell = pathContainer.CurrentPath.Last().Item1;
            if (pathContainer.PathInRange.Contains(firstCell) == false)
            {
                bool skip = true;
                if (_map.IsCellOccupied(firstCell))
                {

                    var unitsOnFirstCell = _map.GetOccupyingUnits(firstCell);
                    var enemyOnFirstCell = unitsOnFirstCell.FirstOrDefault(u => u.Side != _chosenUnit.Side);
                    if (enemyOnFirstCell == null)
                    {

                        if (pathContainer.CurrentPath.Count > 1)
                        {

                            var secondCell = pathContainer.CurrentPath[pathContainer.CurrentPath.Count - 2].Item1;
                            if (pathContainer.PathInRange.Contains(secondCell))
                            {
                                skip = false;
                            }
                        }
                        else
                        {
                            var sameUnitType = unitsOnFirstCell.FirstOrDefault(u => u.Type == _chosenUnit.Type);
                            if (sameUnitType == null)
                            {
                                skip = false;
                            }
                        }
                    }
                }
                if (skip)
                {
                    Debug.Log("<color=red>OnClickCell_UnitSelected: Cancel!</color>", this);
                    return;
                }
            }

            if (!pathContainer.CurrentPath.Any(p => p.Item1 == cell.pos))
            {
                Debug.Log("<color=red>OnClickCell_UnitSelected: Cancel!</color>", this);
                return;
            }

            bool hasUnwalkableGroundTypes = _chosenUnit.Type.UnwalkableGroundTypes.Contains(cell.cellType.Terrain);
            bool hasRoad = _map.HasRoad(cell.pos);
            bool isVisibleCell = _chosenUnit.Side.IsCellVisible(cell.pos);

            if ((hasUnwalkableGroundTypes == false || hasRoad) || !isVisibleCell)
            {
                if (_currentMode == CurrentMode.UnitChosenToDeploy)
                {
                    if (isVisibleCell)
                    {
                        _posToDeployMCV = cell.pos;
                        _isUnitMovingToDeployMCV = true;
                    }
                    else
                    {
                        _isUnitMovingToDeployMCV = false;
                    }
                    _сursor.SetCursorIcon(MG_Cursor.SpriteType.None);
                }

                _movingUnit = _chosenUnit;
                _isUnitMoving = true;
                _chosenUnit.OnEndMove += OnDivisionEndMove;
                _currentMode = CurrentMode.None;
                _chosenUnit.Deselect();
                OnDivisionDeselected?.Invoke(_chosenUnit);
                _chosenUnit.Movement.Move();
                _chosenUnit = null;

                _arrowLayerManager.ClearArrowTileMap();
                _underMouseCellTarget.Hide();
            }
            else
            {
                ColoredDebug.CLog(gameObject, "<color=red>OnClickCell_UnitSelected: Cancel! Looks like unwalkable!</color>", _ColoredDebug);
            }
            ResetMovementCostLabel();
        }

        private void OnClickCell_None(MG_HexCellData cell)
        {
            if (_map.IsCellOccupied(cell.pos))
            {
                // На клетке есть дивизии, запускаем логику их выбора
                var occupyingUnits = _map.GetOccupyingUnits(cell.pos);
                if (occupyingUnits.Count > 1)
                {
                    HandleMultipleUnitsSelection(occupyingUnits, cell);
                }
                else
                {
                    SelectUnit(occupyingUnits[0]);
                }
            }
            // --- НОВЫЙ БЛОК ЛОГИКИ ---
            else if (_map.HasBuildingOnCell(cell))
            {
                // На клетке нет дивизий, но есть здание. Проверим его.
                var building = _map.GetBuildingOnCell(cell);

                // Открываем панель, только если здание принадлежит текущему игроку
                if (building.Side == _turnManager.CurrentPlayer)
                {
                    if (building.IsConstructionYard())
                    {
                        _buildingPanel.Show(building);
                    }
                    else if (building.IsMilitaryFactory())
                    {
                        _unitPanel.Show(building);
                    }
                }
            }
            // --- КОНЕЦ НОВОГО БЛОКА ---
            else
            {
                // Клетка полностью пуста
                ColoredDebug.CLog(gameObject, "<color=cyan>GlobalMapControl:</color> Клик по пустой клетке.", _ColoredDebug);
            }
        }

        private void OnClickCell_BuildMode(MG_HexCellData cell)
        {
            var pos = cell.pos;
            bool isWalkable = ChosenUnit.Movement.IsWalkableCellPos(pos) || _map.HasRoad(pos);
            bool hasAnyEnemyBorder = _map.HasAnyBorder(pos) && _map.GetBorderOwner(pos) != ChosenUnit.Side;
            bool isVisible = ChosenUnit.Side.IsCellVisible(pos);
            bool canBuild = isWalkable && !hasAnyEnemyBorder && isVisible;

            if (canBuild == false)
            {
                ColoredDebug.CLog(gameObject, "<color=red>OnClickCell_BuildMode: Cant build here!</color>", _ColoredDebug);
                ColoredDebug.CLog(gameObject, "<color=red>OnClickCell_BuildMode: isWalkable: </color>" + isWalkable, _ColoredDebug);
                ColoredDebug.CLog(gameObject, "<color=red>OnClickCell_BuildMode: hasAnyEnemyBorder: </color>" + hasAnyEnemyBorder, _ColoredDebug);
                ColoredDebug.CLog(gameObject, "<color=red>OnClickCell_BuildMode: isVisible: </color>" + isVisible, _ColoredDebug);
                ColoredDebug.CLog(gameObject, "<color=red>OnClickCell_BuildMode: canBuild: </color>" + canBuild, _ColoredDebug);
                return;
            }

            _MCVDeploymentHighlighter.Deactivate();
            _isUnitMovingToDeployMCV = true;
            _сursor.SetCursorIcon(MG_Cursor.SpriteType.None);
            OnClickCell_UnitSelected(cell);
        }

        private void OnEnterCell(MG_HexCellData cell)
        {
            _underMouseCell = cell;
            OnMouseInsideCell?.Invoke(cell.pos);

            if (_isUnitMoving)
                return;

            switch (_currentMode)
            {
                case CurrentMode.None:
                    OnEnterCell_None(cell);
                    break;
                case CurrentMode.CellSelected:
                    break;
                case CurrentMode.UnitSelected:
                    OnEnterCell_UnitSelected(cell);
                    break;
                case CurrentMode.UnitAndSettlementSelected:
                    break;
                case CurrentMode.UnitChosenToDeploy:
                    OnEnterCell_BuildMode(cell);
                    break;
                default:
                    break;
            }
        }

        private void OnEnterCell_UnitSelected(MG_HexCellData cell)
        {
            _arrowLayerManager.ClearArrowTileMap();
            ResetMovementCostLabel();

            bool shouldStartPathfinding = false;

            if (_map.IsCellOccupied(cell) && _chosenUnit.Side.IsCellVisible(cell.pos))
            {
                var unitsOnCell = _map.GetOccupyingUnits(cell.pos);
                var enemyOnCell = unitsOnCell.FirstOrDefault(u => u.Side != _chosenUnit.Side);

                if (enemyOnCell != null)
                {
                    // На клетке враг, нужно показать путь для атаки
                    shouldStartPathfinding = true;
                }
                else // Только дружественные юниты
                {
                    var sameTypeUnit = unitsOnCell.FirstOrDefault(u => u.Type.isSameDivisionType(_chosenUnit.Type));
                    if (sameTypeUnit != null)
                    {
                        // Юнит того же типа, блокируем путь и подсвечиваем юнита для выбора
                        shouldStartPathfinding = false;

                        if (_underMouseUnit != null && !_underMouseUnit.EqualsUID(_chosenUnit))
                        {
                            _underMouseUnit.Visuals.StopHighlighting();
                        }

                        _underMouseCellTarget.Hide();
                        _underMouseUnit = sameTypeUnit;

                        if (!_underMouseUnit.EqualsUID(_chosenUnit))
                        {
                            _underMouseUnit.Visuals.Highlight_AllyForSelection();
                        }
                    }
                    else
                    {
                        // Только юниты другого типа, показываем путь
                        shouldStartPathfinding = true;
                    }
                }
            }
            else // Клетка пуста
            {
                shouldStartPathfinding = true;
            }

            if (shouldStartPathfinding)
            {
                // Общая логика для старта поиска пути
                if (_underMouseUnit != null)
                {
                    if (!_underMouseUnit.EqualsUID(_chosenUnit))
                        _underMouseUnit.Visuals.StopHighlighting();
                    _underMouseUnit = null;
                }

                _underMouseCellTarget.SetPosition(cell.pos, _chosenUnit);
                _needToStartPathfinding = true;
            }
        }

        private void OnEnterCell_BuildMode(MG_HexCellData cell)
        {
            OnEnterCell_UnitSelected(cell);
        }

        private void OnEnterCell_None(MG_HexCellData cell)
        {
            if (_underMouseUnit != null)
            {
                _underMouseUnit.Visuals.StopHighlighting();
                _underMouseUnit = null;
            }

            if (_map.IsCellOccupied(cell))
            {
                MG_HexDivision unit = _map.GetOccupyingUnits(cell.pos)[0];
                _underMouseUnit = unit;
                if (unit.Side.EqualsUID(_turnManager.CurrentFactionTurn))
                {
                    _underMouseUnit.Visuals.Highlight_AllyForSelection();
                }
            }
        }

        private void UpdateDebugLabels()
        {
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            MG_HexCellData cell = _map.TryGetCell(worldPos);

            string labelText = "";

            if (cell.IsValid())
            {
                labelText += "CurrentMode: <color=yellow>" + _currentMode + "</color>";
                labelText += " | Cell: <color=yellow>" + cell.pos.x + " " + cell.pos.y + "</color>";
                labelText += " | Neighbours: <color=yellow>" + cell.GetNeighboursPositions().Count + "</color>";
                labelText += " | Player: <color=yellow>" + MG_GameManager.TurnManager.CurrentFactionTurn.name + "</color>";
                labelText += " | Turn: <color=yellow>" + MG_GameManager.TurnManager.Turn + "</color>";

                if (_map.IsCellOccupied(cell))
                {
                    labelText += " | <color=red>Occupied</color>";
                }
                else
                {
                    labelText += " | <color=green>Free</color>";
                }

                MG_Faction side = MG_GameManager.TurnManager.CurrentFactionTurn;
                if (side.IsCellDiscovered(cell.pos))
                {
                    labelText += " | Cell visiblity: <color=green>Discovered</color>";
                }
                else
                {
                    labelText += " | Cell visiblity: <color=orange>Not Discovered</color>";
                }

                if (side.IsCellVisible(cell.pos))
                {
                    labelText += "<color=green> (Visible)</color>";
                }
                else
                {
                    labelText += "<color=orange> (Not Visible)</color>";
                }

                if (_chosenUnit != null)
                {
                    labelText += "<color=green> ChosenUnit= </color>" + _chosenUnit.name;
                }
            }
            else
            {
                labelText += "CurrentMode: <color=yellow>" + _currentMode + "</color>";
                labelText += " | Player: <color=yellow>" + MG_GameManager.TurnManager.CurrentFactionTurn.name + "</color>";
                labelText += " | Turn: <color=yellow>" + MG_GameManager.TurnManager.Turn + "</color>";
            }

            _debugPanelController.Show(labelText);
        }

        private bool IsInvalidCellUnderMouse()
        {
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            return !_map.IsValidWordPos(worldPos);
        }

        private void ClearInfoIfCellIsNotValid()
        {
            if (_arrowLayerManager.IsTilemapClean() == false)
            {
                _arrowLayerManager.ClearArrowTileMap();
                _underMouseCellTarget.Hide();
                ResetMovementCostLabel();
                _underMouseCell = new MG_HexCellData();
            }
        }

        private void UpdatePathfindingInfo()
        {
            if (_isInvalidMousePositionOnMap)
            {
                if (_needToStartPathfinding)
                {
                    _needToStartPathfinding = false;
                }
                return;
            }

            if (_chosenUnit != null)
            {
                if (_chosenUnit.Side.IsCellDiscovered(_underMouseCell.pos))
                {
                    if (!(_chosenUnit.Movement.IsWalkableCellPos(_underMouseCell.pos) || _map.HasRoad(_underMouseCell.pos)))
                    {
                        _needToStartPathfinding = false;
                        _arrowLayerManager.ClearArrowTileMap();
                        ResetMovementCostLabel();
                        return;
                    }
                }
            }

            if (_needToStartPathfinding)
            {
                bool isRunning = _multiThreadPathExecuter.IsRunning;
                if (isRunning == false)
                {
                    _arrowLayerManager.ClearArrowTileMap();
                    _needToStartPathfinding = false;
                    _multiThreadPathExecuter.Execute(_chosenUnit, _underMouseCell.pos);
                }
                else
                {
                    ResetMovementCostLabel();
                }
            }

            bool isReady = _multiThreadPathExecuter.IsReady;
            if (isReady)
            {
                if (_chosenUnit != null)
                {
                    List<(Vector2Int, int)> path = _multiThreadPathExecuter.GetResult();
                    ShowPath(path);
                }
            }
            else
            {
                if (_chosenUnit == null)
                    _arrowLayerManager.CheckAndStopDrawing();
            }
        }

        private void ShowPath(List<(Vector2Int, int)> path)
        {
            if (_underMouseUnit != null)
            {
                return;
            }

            if (path.Any())
            {
                _arrowLayerManager.ShowArrowPath(_chosenUnit.Movement.GetPathContainer().CurrentPath, _chosenUnit.Pos, _chosenUnit.Movement.GetPathContainer().PathInRange);
                _MovementCostLabel.gameObject.transform.position = _map.GetCellData(path.First().Item1).worldPos;
                _MovementCostLabel.gameObject.transform.position += new Vector3(0.25f, 0, -1f);
                if (_chosenUnit.Movement.IsPathTroughtBlackFog)
                    _MovementCostLabel.text = "?";
                else
                    _MovementCostLabel.text = " " + (_chosenUnit.AvailableActionPoints - _chosenUnit.Movement.GetPathContainer().PathCost);
            }
            else
            {
                ResetMovementCostLabel();
            }
        }

        private void ResetMovementCostLabel()
        {
            if (string.IsNullOrEmpty(_MovementCostLabel.text) == false)
                _MovementCostLabel.text = "";
        }

        private void OnDivisionEndMove()
        {
            // Восстанавливаем ссылку на дивизию, которая двигалась
            _chosenUnit = _movingUnit;
            _chosenUnit.OnEndMove -= OnDivisionEndMove;
            _movingUnit = null;

            _isUnitMoving = false;

            if (_isUnitMovingToDeployMCV && _posToDeployMCV == _chosenUnit.Pos)
            {
                _isUnitMovingToDeployMCV = false;
                DeployMCV(_chosenUnit);
                ResetSelectionAndState();
            }
            else
            {
                // Проверяем, может ли дивизия еще действовать
                if (_chosenUnit.Movement.GetPathContainer().PathInRange.Any())
                {
                    // Вместо имитации клика, просто повторно выбираем дивизию, которая двигалась.
                    // Это не вызовет циклическое переключение.
                    SelectUnit(_chosenUnit);
                }
                else
                {
                    // Если очков хода не осталось, сбрасываем выделение.
                    ResetSelectionAndState();
                }
            }
        }

        /// <summary>
        /// Проверяет, можно ли переместить юнит на указанную клетку
        /// </summary>
        private bool CanMoveUnitToCell(MG_HexDivision unit, Vector2Int targetPos)
        {
            // Проверяем, что клетка не занята юнитом того же типа
            if (_map.IsCellOccupiedByType(targetPos, unit.Type.HexDivisionType))
            {
                // Если занята юнитом того же типа, проверяем, не наш ли это юнит
                var existingUnit = _map.GetUnitOfType(targetPos, unit.Type.HexDivisionType);
                if (existingUnit == unit)
                {
                    return false; // Тот же юнит, нельзя двигать
                }

                if (existingUnit.Side == unit.Side)
                {
                    return false; // Наш юнит того же типа уже там
                }

                // Вражеский юнит того же типа - можем атаковать
                return true;
            }

            // Проверяем другие ограничения (местность, расстояние и т.д.)
            return IsValidMoveTarget(unit, targetPos);
        }

        /// <summary>
        /// Обрабатывает выбор из нескольких юнитов на клетке
        /// </summary>
        private void HandleMultipleUnitsSelection(IReadOnlyList<MG_HexDivision> units, MG_HexCellData cell)
        {
            var playerUnits = units.Where(u => u.Side.IsPlayer()).ToList();
            if (!playerUnits.Any())
            {
                if (units.Any()) SelectUnit(units[0]); // Если нет юнитов игрока, выбираем любого другого
                return;
            }

            // 1. Сортируем юнитов по тому же приоритету, по которому они отображаются на карте
            var sortedPlayerUnits = playerUnits.OrderByDescending(u => GetTypePriority(u.Type)).ToList();

            // 2. Ищем, есть ли уже выбранный юнит в этом отсортированном списке
            var currentlySelectedUnitOnThisCell = sortedPlayerUnits.FirstOrDefault(u => _chosenUnit != null && u.EqualsUID(_chosenUnit));

            if (currentlySelectedUnitOnThisCell != null)
            {
                // СЛУЧАЙ А: Юнит на этой клетке уже выбран. Значит, нужно выбрать СЛЕДУЮЩЕГО по кругу.
                int currentIndex = sortedPlayerUnits.IndexOf(currentlySelectedUnitOnThisCell);
                int nextIndex = (currentIndex + 1) % sortedPlayerUnits.Count;
                SelectUnit(sortedPlayerUnits[nextIndex]);
            }
            else
            {
                // СЛУЧАЙ Б: Это первый клик по стопке. Выбираем самого приоритетного (видимого) юнита.
                SelectUnit(sortedPlayerUnits[0]);
            }
        }

        /// <summary>
        /// Обрабатывает атаку или движение к врагам
        /// </summary>
        private void HandleAttackOrMovement(MG_HexDivision attacker, MG_HexCellData targetCell, List<MG_HexDivision> enemies)
        {
            // Проверяем, можем ли мы атаковать с текущей позиции
            if (CanAttackFromCurrentPosition(attacker, targetCell.pos))
            {
                // Атакуем
                StartAttack(attacker, enemies);
            }
            else
            {
                // Двигаемся для атаки
                StartUnitMovement(attacker, targetCell);
            }
        }

        /// <summary>
        /// Проверяет дополнительные условия для движения (местность, расстояние)
        /// </summary>
        private bool IsValidMoveTarget(MG_HexDivision unit, Vector2Int targetPos)
        {
            // Здесь может быть логика проверки местности, расстояния и т.д.
            // В базовой реализации просто возвращаем true
            return true;
        }

        /// <summary>
        /// Проверяет, можно ли атаковать с текущей позиции
        /// </summary>
        private bool CanAttackFromCurrentPosition(MG_HexDivision attacker, Vector2Int targetPos)
        {
            var distance = Vector2Int.Distance(attacker.Pos, targetPos);
            return distance <= attacker.Type.AttackRange;
        }

        /// <summary>
        /// Начинает атаку
        /// </summary>
        private void StartAttack(MG_HexDivision attacker, List<MG_HexDivision> targets)
        {
            // TODO: Реализовать логику атаки
            ColoredDebug.CLog(gameObject, $"<color=red>ATTACK:</color> {attacker.name} attacks {targets.Count} enemies!", _ColoredDebug);
        }

        /// <summary>
        /// Выбирает юнита
        /// </summary>
        private void SelectUnit(MG_HexDivision unit)
        {
            // --- ИЗМЕНЕНИЕ ЗДЕСЬ: Принудительно закрываем панели перед выбором ---
            if (_buildingPanel.IsVisible)
            {
                _buildingPanel.Hide(true);
            }
            if (_unitPanel.IsVisible)
            {
                _unitPanel.Hide();
            }
            // --- КОНЕЦ ИЗМЕНЕНИЯ ---

            if (_chosenUnit != null)
            {
                _chosenUnit.Deselect();
                OnDivisionDeselected?.Invoke(_chosenUnit);
            }

            _chosenUnit = unit;
            _chosenUnit.Select();
            _currentMode = CurrentMode.UnitSelected;
            OnDivisionSelected?.Invoke(_chosenUnit);

            ColoredDebug.CLog(gameObject, $"<color=cyan>GlobalMapControl:</color> Выбран юнит: <color=yellow>{unit.name}</color> типа {unit.Type.HexDivisionType}", _ColoredDebug);
        }

        /// <summary>
        /// Начинает движение юнита
        /// </summary>
        private void StartUnitMovement(MG_HexDivision unit, MG_HexCellData targetCell)
        {
            // TODO: Реализовать логику движения
            ColoredDebug.CLog(gameObject, $"<color=green>MOVE:</color> {unit.name} moves to {targetCell.pos}", _ColoredDebug);
        }



        /// <summary>
        /// Показывает индикатор множественных юнитов на клетке
        /// </summary>
        public void ShowMultipleUnitsIndicator(Vector2Int pos, HashSet<HexDivisionType> unitTypes)
        {
            // Показать иконки или счетчик типов юнитов
            // Например, маленькие иконки в углах клетки для каждого типа
        }

        /// <summary>
        /// Скрывает индикатор множественных юнитов
        /// </summary>
        public void HideMultipleUnitsIndicator(Vector2Int pos)
        {
            // Скрыть визуальные индикаторы
        }


        private void DeployMCV(MG_HexDivision unit)
        {
            unit.Orders.DeployMCV();
        }

        // Поместите этот метод в класс MG_MouseS_GlobalMapControl
        private static int GetTypePriority(MG_HexDivisionTypeSO type)
        {
            if (type == null) return 0;
            switch (type.HexDivisionType)
            {
                case HexDivisionType.LandArmy: return 4;
                case HexDivisionType.Air: return 3;
                case HexDivisionType.Navy: return 2;
                case HexDivisionType.MCV: return 1;
                default: return 0;
            }
        }
        #endregion
    }
}