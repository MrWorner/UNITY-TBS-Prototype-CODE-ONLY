///////////////////////////////////////////////
//
//	MG_MouseS_RoadBuilder.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Стратегия для мыши: создание дорог				
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.Control;
using MG_Base.UI;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.Pathfinding;
using MG_HexGameTBS.Road;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

namespace MG_HexGameTBS.Control.Strategy
{
    public class MG_MouseS_RoadBuilder : MG_MouseStrategy
    {
        public enum ActiveRoadTool { None, DirtRoad, Highway, RailRoad, Erasor_x1, Erasor_x2, Erasor_x3, Erasor_Dynamic };

        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_Cursor _сursor;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_HexRoadBuilder _roadBuilder;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MultiThreadPathExecuter _multiThreadPathExecuter;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_DebugPanelController _debugPanelController;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_HintPanelController _editorPanel_UnderPanelText;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isCreatingStarted = false;
        private Camera _mainCamera;
        private GameObject _cameraObject;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private ActiveRoadTool _chosenRoadTool = ActiveRoadTool.None;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private RoadCategory _roadType = RoadCategory.None;

        private Vector3 _previousMousePosition = Vector3.zero;
        private bool _isBuilderActivated = false;
        private MG_HexCellData _underMouseCell;
        private Vector2Int _startPos;

        private bool _isDynamicActivated = false;
        private Vector2Int _startPos_Dynamic;
        private Vector2Int _endPos_Dynamic;
        private Vector2Int _currentPos_Dynamic;
        #endregion Поля

        #region Методы UNITY
        private void Awake()
        {
            _mainCamera = Camera.main;
            _cameraObject = _mainCamera.gameObject;

            _map = _map ?? MG_GameManager.GlobalHexMap;
            _roadBuilder = _roadBuilder ?? MG_GameManager.HexRoadBuilder;
            _multiThreadPathExecuter = _multiThreadPathExecuter ?? MG_GameManager.MultiThreadPathExecuter;

            if (_сursor == null) Debug.Log("<color=red>MG_MouseS_RoadBuilder Awake(): объект '_сursor' не прикреплен!</color>", this);
            if (_debugPanelController == null) Debug.Log("<color=red>MG_MouseS_RoadBuilder Awake(): объект '_debugPanelController' не прикреплен!</color>", this);
            if (_editorPanel_UnderPanelText == null) Debug.Log("<color=red>MG_MouseS_RoadBuilder Awake(): объект '_editorPanel_UnderPanelText' не прикреплен!</color>", this);
        }
        #endregion Методы UNITY

        #region Родительские перегружаемые методы MG_MouseStrategy
        public override void AnyBefore(Vector3 mousePos)
        {

        }

        public override void AnyAfter(Vector3 mousePos)
        {
            MG_CameraWheelZoomer_S.ZoomByMouseWeel(_mainCamera);

            var pos = _map.WorldToCellPos(mousePos);
            var mousePosFixed = _map.CellPosToWorld(pos);
            _сursor.MoveCursorMultiTileIconsIfSet(mousePosFixed);

            if (_isBuilderActivated)
            {
                if (_map.IsValidCell(pos))
                {
                    var cellType = _map.GetCellType(pos);
                    if (_roadBuilder.BannedGroundTypes_UNSAFE.Contains(cellType.Terrain))
                    {
                        _map.GhostTileMap1.ClearAllTiles();
                        _сursor.SetColor(Color.red);
                        _editorPanel_UnderPanelText.Show("Can't build on " + cellType.Terrain, Color.red);
                        return;
                    }
                    else if (pos == _startPos)
                    {
                        _editorPanel_UnderPanelText.Show("Builder is active!", Color.yellow);
                    }
                }
                else
                {
                    _map.GhostTileMap1.ClearAllTiles();
                    _сursor.SetColor(Color.red);
                    _editorPanel_UnderPanelText.Hide();
                    return;
                }

                _сursor.SetColor(Color.white);
                _roadBuilder.UpdatePathfindingInfo(_roadType);
            }
            else
            {
                if (_map.IsValidCell(pos))
                {
                    var cellType = _map.GetCellType(pos);
                    if (_roadBuilder.BannedGroundTypes_UNSAFE.Contains(cellType.Terrain))
                    {
                        _сursor.SetColor(Color.red);
                    }
                    else
                    {
                        _сursor.ResetColor();
                    }
                }
            }

            if (_previousMousePosition == Camera.main.ScreenToWorldPoint(Input.mousePosition))
            {
                return;
            }

            _previousMousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            UpdateDebugLabels();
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
                    OnEnterNewCellPosBuilder(mousePos);
                }
            }

            if (_isDynamicActivated)
            {
                OnEnterNewCellPos_Dynamic(mousePos);
            }
            else if (_isBuilderActivated)
            {
                ShowCost();
            }
        }

        public override void LeftClick(Vector3 mousePos)
        {

            MG_CameraDragger.CheckAndDisableDrag();

            Vector2Int pos = (Vector2Int)_map.WorldToCellPos(mousePos);

            switch (_chosenRoadTool)
            {
                case ActiveRoadTool.Erasor_x1:
                    RemoveRoadByBuilder(mousePos);
                    break;
                case ActiveRoadTool.Erasor_x2:
                    for (int i = 0; i < 3; i++)
                    {
                        HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(pos.x, pos.y, 0)), i);

                        foreach (Vector3Int hexCellPos in ringCells)
                        {
                            int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                            int row = hexCellPos.z;
                            Vector2Int correctedPos = new Vector2Int(col, -row);
                            RemoveRoadByBuilder(correctedPos);
                        }
                    }
                    break;
                case ActiveRoadTool.Erasor_x3:
                    for (int i = 0; i < 6; i++)
                    {
                        HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(pos.x, pos.y, 0)), i);

                        foreach (Vector3Int hexCellPos in ringCells)
                        {
                            int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                            int row = hexCellPos.z;
                            Vector2Int correctedPos = new Vector2Int(col, -row);
                            RemoveRoadByBuilder(correctedPos);
                        }
                    }
                    break;
                case ActiveRoadTool.Erasor_Dynamic:
                    break;
                default:
                    break;
            }

            UpdateDebugLabels();
        }

        public override void LeftClickDown(Vector3 mousePos)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            if (_chosenRoadTool == ActiveRoadTool.DirtRoad || _chosenRoadTool == ActiveRoadTool.Highway || _chosenRoadTool == ActiveRoadTool.RailRoad)
            {
                var pos = _map.WorldToCellPos(mousePos);
                if (_map.IsValidCell(pos) == false)
                {
                    return;
                }
                  
                var cellType = _map.GetCellType(pos);
                if (_roadBuilder.BannedGroundTypes_UNSAFE.Contains(cellType.Terrain))
                {
                    return;
                }

                if (!_isBuilderActivated)
                {
                    //Debug.Log("<color=green>ActivateBuilder</color>", this);
                    ActivateBuilder(mousePos);
                }
                else
                {
                    //Debug.Log("<color=purple>ApplyAndDeactivateBuilder</color>", this);
                    ApplyAndDeactivateBuilder(mousePos);
                    _editorPanel_UnderPanelText.Hide();
                }
            }
            else if (_chosenRoadTool == ActiveRoadTool.Erasor_Dynamic)
            {
                if (!_isDynamicActivated)
                {
                    ActivateDynamic(mousePos);
                }
                else
                {
                    ApplyAndDeactivateDynamic(mousePos);
                }
            }

            UpdateDebugLabels();
        }

        public override void RightClickDown(Vector3 mousePos)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }


            if (_chosenRoadTool == ActiveRoadTool.DirtRoad || _chosenRoadTool == ActiveRoadTool.Highway || _chosenRoadTool == ActiveRoadTool.RailRoad)
            {
                if (_isBuilderActivated)
                {
                    CancelBuilder();
                }
            }
            else if (_chosenRoadTool == ActiveRoadTool.Erasor_Dynamic)
            {
                if (_isDynamicActivated)
                {
                    ResetDynamic();
                }
            }
            else
            {
                /**
                if (_isBuilderActivated)
                {
                    CancelBuilder();
                }
                else
                {
                    RemoveRoad(mousePos);
                }
                **/

                Vector2Int pos = (Vector2Int)_map.WorldToCellPos(mousePos);

                switch (_chosenRoadTool)
                {
                    case ActiveRoadTool.Erasor_x1:
                        RemoveRoadByBuilder(mousePos);
                        break;
                    case ActiveRoadTool.Erasor_x2:
                        for (int i = 0; i < 3; i++)
                        {
                            HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(pos.x, pos.y, 0)), i);

                            foreach (Vector3Int hexCellPos in ringCells)
                            {
                                int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                                int row = hexCellPos.z;
                                Vector2Int correctedPos = new Vector2Int(col, -row);
                                RemoveRoadByBuilder(correctedPos);
                            }
                        }
                        break;
                    case ActiveRoadTool.Erasor_x3:
                        for (int i = 0; i < 6; i++)
                        {
                            HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(pos.x, pos.y, 0)), i);

                            foreach (Vector3Int hexCellPos in ringCells)
                            {
                                int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                                int row = hexCellPos.z;
                                Vector2Int correctedPos = new Vector2Int(col, -row);
                                RemoveRoadByBuilder(correctedPos);
                            }
                        }
                        break;
                    case ActiveRoadTool.Erasor_Dynamic:
                        break;
                    default:
                        break;
                }
            }

            UpdateDebugLabels();
        }

        public override void MiddleClick(Vector3 mousePos)
        {
            MG_CameraDragger.Drag(_mainCamera, _cameraObject);
        }

        public override void RightClick(Vector3 mousePos)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            MG_CameraDragger.CheckAndDisableDrag();

            UpdateDebugLabels();
        }

        public override void OnStrategyDeactivated()
        {
            //throw new NotImplementedException();
        }

        public override void OnStrategyActivated()
        {
            //throw new NotImplementedException();
        }
        #endregion Родительские перегружаемые методы MG_MouseStrategy

        public void SetChosenRoadType(ActiveRoadTool chosenType)
        {
            if (_isBuilderActivated)
            {
                CancelBuilder();
            }

            _chosenRoadTool = chosenType;

            switch (chosenType)
            {
                case ActiveRoadTool.None:
                    break;
                case ActiveRoadTool.DirtRoad:
                    _roadType = RoadCategory.DirtRoad;
                    break;
                case ActiveRoadTool.Highway:
                    _roadType = RoadCategory.Highway;
                    break;
                case ActiveRoadTool.RailRoad:
                    _roadType = RoadCategory.RailRoad;
                    break;
                case ActiveRoadTool.Erasor_x1:
                    break;
                case ActiveRoadTool.Erasor_x2:
                    break;
                case ActiveRoadTool.Erasor_x3:
                    break;
                case ActiveRoadTool.Erasor_Dynamic:
                    break;
                default:
                    break;
            }
        }

        #region Личные методы
        private void OnEnterCell(MG_HexCellData cell)
        {
            _underMouseCell = cell;
        }

        private void UpdateDebugLabels()
        {
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            MG_HexCellData cell = _map.TryGetCell(worldPos);

            string labelText = "";

            if (cell.IsValid())
            {
                labelText += "Cell: <color=yellow>" + cell.pos.x + " " + cell.pos.y + "</color>";
                labelText += " | Tool: <color=yellow>" + _chosenRoadTool + "</color>";
                labelText += " | Activated: <color=yellow>" + _isBuilderActivated + "</color>";


                if (_map.SEPARATE_ROAD_TYPES)
                {
                    if (_map.HasRoad(cell.pos, RoadCategory.DirtRoad))
                        labelText += " | Dirt: <color=green>" + _map.GetRoadDirection(cell.pos, RoadCategory.DirtRoad) + "</color>";
                    else
                        labelText += " | Dirt: <color=red>" + _map.GetRoadDirection(cell.pos, RoadCategory.DirtRoad) + "</color>";

                    if (_map.HasRoad(cell.pos, RoadCategory.Highway))
                        labelText += " | Highway: <color=green>" + _map.GetRoadDirection(cell.pos, RoadCategory.Highway) + "</color>";
                    else
                        labelText += " | Highway: <color=red>" + _map.GetRoadDirection(cell.pos, RoadCategory.Highway) + "</color>";

                    if (_map.HasRoad(cell.pos, RoadCategory.RailRoad))
                        labelText += " | Rail: <color=green>" + _map.GetRoadDirection(cell.pos, RoadCategory.RailRoad) + "</color>";
                    else
                        labelText += " | Rail: <color=red>" + _map.GetRoadDirection(cell.pos, RoadCategory.RailRoad) + "</color>";
                }
                else
                {
                    if (_map.HasRoad(cell.pos))
                    {
                        labelText += " | Has Road: <color=green> Yes</color>";
                        labelText += " | Road Direction: <color=green>" + _map.GetRoadDirection(cell.pos) + "</color>";
                        labelText += " | Road Category: <color=green>" + _map.GetRoadCategory(cell.pos) + "</color>";
                    }
                    else
                    {
                        labelText += " | Has Road: <color=red> No</color>";
                    }
                }
            }
            else
            {
                labelText += "Cell: <color=yellow>--</color>";
                labelText += " | Tool: <color=yellow>" + _chosenRoadTool + "</color>";
                labelText += " | Activated: <color=yellow>" + _isBuilderActivated + "</color>";
                labelText += " | Has Road: <color=yellow>--</color>";
            }

            _debugPanelController.Show(labelText);
        }

        private void ShowCost()
        {
            var path = _roadBuilder.UnprocessedPath;
            if (path.Count == 0)
            {
                _editorPanel_UnderPanelText.Hide();
                return;
            }

            int cost = 0;
            foreach (var item in path)
            {
                cost += item.Item2;
            }

            _editorPanel_UnderPanelText.Show("Lenght: " + path.Count + " | Cost: " + cost);
        }
        #endregion Личные методы

        #region Личные методы (Builder)
        private void ActivateBuilder(Vector3 mousePos)
        {
            if (!_map.IsValidCell(mousePos))
            {
                return;
            }

            _isBuilderActivated = true;

            _startPos = (Vector2Int)_map.WorldToCellPos(mousePos);

            _roadBuilder.PlaceBeginPoint(_startPos, _roadType);
        }

        private void OnEnterNewCellPosBuilder(Vector3 mousePos)
        {
            if (!_map.IsValidCell(mousePos))
            {
                return;
            }

            if (_isBuilderActivated)
            {
                Vector2Int pos = (Vector2Int)_map.WorldToCellPos(mousePos);
                _roadBuilder.CursorMoved(pos);
            }
        }

        private void ApplyAndDeactivateBuilder(Vector3 mousePos)
        {
            if (!_map.IsValidCell(mousePos))
            {
                return;
            }

            Vector2Int pos = (Vector2Int)_map.WorldToCellPos(mousePos);
            if (pos == _startPos)
            {
                CancelBuilder();
                return;
            }

            _isBuilderActivated = false;
            _roadBuilder.FinishPlacement();
        }

        private void RemoveRoadByBuilder(Vector3 mousePos)
        {
            if (!_map.IsValidCell(mousePos))
            {
                return;
            }

            Vector2Int pos = (Vector2Int)_map.WorldToCellPos(mousePos);
            RemoveRoadByBuilder(pos);
        }

        private void RemoveRoadByBuilder(Vector2Int pos)
        {
            if (!_map.IsValidCell(pos))
            {
                return;
            }

            _roadBuilder.RemoveRoad(pos);
        }

        private void CancelBuilder()
        {
            _roadBuilder.CancelPlacePoint();
            _isBuilderActivated = false;
        }
        #endregion Личные методы (Builder)

        #region Личные методы (Dynamic)
        private void ActivateDynamic(Vector3 mousePos)
        {
            Debug.Log("ActivateDynamic(Vector3 mousePos)");
            _isDynamicActivated = true;
            _startPos_Dynamic = (Vector2Int)_map.WorldToCellPos(mousePos);
        }

        private void ApplyAndDeactivateDynamic(Vector3 mousePos)
        {

            Debug.Log("ApplyAndDeactivateDynamic(Vector3 mousePos)");

            ResetDynamic();
            _endPos_Dynamic = (Vector2Int)_map.WorldToCellPos(mousePos);

            _isDynamicActivated = false;

            Tilemap ghostTilemap = _map.GhostTileMap1;
            ghostTilemap.ClearAllTiles();

            int x_start = _startPos_Dynamic.x;
            int y_start = _startPos_Dynamic.y;

            int x_end = _endPos_Dynamic.x;
            int y_end = _endPos_Dynamic.y;


            if (x_start == x_end && y_start == y_end)
            {
                Vector2Int newPos = new Vector2Int(x_start, y_start);
                RemoveRoadByBuilder(mousePos);
                return;
            }

            if (x_start < x_end)
            {
                if (y_start < y_end)
                {
                    for (int x = x_start; x < x_end + 1; x++)
                    {
                        for (int y = y_start; y < y_end + 1; y++)
                        {
                            Vector2Int newPos = new Vector2Int(x, y);
                            RemoveRoadByBuilder(newPos);
                        }
                    }
                }
                else
                {
                    for (int x = x_start; x < x_end + 1; x++)
                    {
                        for (int y = y_start; y > y_end - 1; y--)
                        {
                            Vector2Int newPos = new Vector2Int(x, y);
                            RemoveRoadByBuilder(newPos);
                        }
                    }
                }
            }
            else
            {
                if (y_start < y_end)
                {
                    for (int x = x_start; x > x_end - 1; x--)
                    {
                        for (int y = y_start; y < y_end + 1; y++)
                        {
                            Vector2Int newPos = new Vector2Int(x, y);
                            RemoveRoadByBuilder(newPos);
                        }
                    }
                }
                else
                {
                    for (int x = x_start; x > x_end - 1; x--)
                    {
                        for (int y = y_start; y > y_end - 1; y--)
                        {
                            Vector2Int newPos = new Vector2Int(x, y);
                            RemoveRoadByBuilder(newPos);
                        }
                    }
                }
            }
        }

        private void GenerateGhostCells(Vector2Int pos)
        {
            Tilemap ghostTilemap = _map.GhostTileMap1;
            ghostTilemap.ClearAllTiles();

            _endPos_Dynamic = pos;

            int x_start = _startPos_Dynamic.x;
            int y_start = _startPos_Dynamic.y;

            int x_end = _endPos_Dynamic.x;
            int y_end = _endPos_Dynamic.y;

            if (x_start == x_end && y_start == y_end)
            {
                ghostTilemap.SetTile(new Vector3Int(x_start, y_start, 0), _сursor.EditorCursor_GridErasorTile);
                _editorPanel_UnderPanelText.Show(1 + "x" + 1 + " = " + 1);
                return;
            }

            int xCount = 0;
            int yCount = 0;


            if (x_start < x_end)
            {
                if (y_start < y_end)
                {
                    for (int x = x_start; x < x_end + 1; x++)
                    {
                        xCount++;
                        yCount = 0;
                        for (int y = y_start; y < y_end + 1; y++)
                        {
                            yCount++;
                            var newPos = new Vector3Int(x, y, 0);
                            ghostTilemap.SetTile(newPos, _сursor.EditorCursor_GridErasorTile);
                        }
                    }
                }
                else
                {
                    for (int x = x_start; x < x_end + 1; x++)
                    {
                        xCount++;
                        yCount = 0;
                        for (int y = y_start; y > y_end - 1; y--)
                        {
                            yCount++;
                            var newPos = new Vector3Int(x, y, 0);
                            ghostTilemap.SetTile(newPos, _сursor.EditorCursor_GridErasorTile);
                        }
                    }
                }
            }
            else
            {

                if (y_start < y_end)
                {
                    for (int x = x_start; x > x_end - 1; x--)
                    {
                        xCount++;
                        yCount = 0;
                        for (int y = y_start; y < y_end + 1; y++)
                        {
                            yCount++;
                            var newPos = new Vector3Int(x, y, 0);
                            ghostTilemap.SetTile(newPos, _сursor.EditorCursor_GridErasorTile);
                        }
                    }
                }
                else
                {

                    for (int x = x_start; x > x_end - 1; x--)
                    {
                        xCount++;
                        yCount = 0;
                        for (int y = y_start; y > y_end - 1; y--)
                        {
                            yCount++;
                            var newPos = new Vector3Int(x, y, 0);
                            ghostTilemap.SetTile(newPos, _сursor.EditorCursor_GridErasorTile);
                        }
                    }
                }
            }

            string text = xCount + "x" + yCount + " = " + (xCount * yCount);
            _editorPanel_UnderPanelText.Show(text);

        }

        private void OnEnterNewCellPos_Dynamic(Vector3 mousePos)
        {
            Tilemap ghostTilemap = _map.GhostTileMap1;
            Vector2Int pos = (Vector2Int)ghostTilemap.WorldToCell(mousePos);

            if (_currentPos_Dynamic != pos)
            {
                _currentPos_Dynamic = pos;

                GenerateGhostCells(pos);
            }
        }

        private void ResetDynamic()
        {
            Tilemap ghostTilemap = _map.GhostTileMap1;
            ghostTilemap.ClearAllTiles();
            _isDynamicActivated = false;

            _editorPanel_UnderPanelText.Hide();
        }
        #endregion Личные методы (Dynamic)
    }
}
