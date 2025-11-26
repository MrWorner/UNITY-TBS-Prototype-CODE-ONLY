///////////////////////////////////////////////
//
//	MG_MouseS_EarthquakeTrenchBuilder.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Стратегия для мыши, создание боковых рек	    				
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.Control;
using MG_Base.UI;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.Pathfinding;
using MG_HexGameTBS.EarthquakeTrench;
using MG_HexGameTBS.EarthquakeTrench;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

namespace MG_HexGameTBS.Control.Strategy
{
    public class MG_MouseS_EarthquakeTrench : MG_MouseStrategy
    {
        public enum ActiveTool { None, Place, Erasor_OneSide, Erasor_x1, Erasor_x2, Erasor_x3, Erasor_Dynamic };

        #region Поля: Необходимые модули/компоненты     
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_Cursor _сursor;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_HintPanelController _editorPanel_UnderPanelText;

        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_HexEarthquakeTrenchBuilder _hexEarthquakeTrenchBuilder;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MultiThreadPathExecuter _multiThreadPathExecuter;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_DebugPanelController _debugPanelController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private GameObject _marker_EarthquakeTrenchBetweetCells;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private ActiveTool _chosenTool = ActiveTool.None;

        [BoxGroup("DEBUG"), Required("NOT required", InfoMessageType.Info), SerializeField] TextMeshProUGUI _debugText;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isCreatingStarted = false;
        [BoxGroup("Настройки кисти"), SerializeField] private List<Map.Terrain> _notAllowedCellTypes = new List<Map.Terrain>() { Map.Terrain.Ocean, Map.Terrain.Lake };
        [BoxGroup("Настройки кисти"), SerializeField] private bool _isClassicModeActive = true;
        [BoxGroup("Визуальный маркер курсора"), SerializeField] private bool _isCursorMarkerEnabled = false;
        [BoxGroup("Визуальный маркер курсора"), SerializeField, ReadOnly] private GameObject _cursorMarkerObject;
        [BoxGroup("Визуальный маркер курсора"), SerializeField, ReadOnly] private MG_MouseMarker_EarthquakeTrench _cursorMarker;
        [BoxGroup("Визуальный маркер курсора"), SerializeField, ReadOnly] private DirectionHexPT _chosenDir;
        [BoxGroup("Визуальный маркер курсора"), SerializeField, ReadOnly] private Vector3 _chosenPos;

        private Camera _mainCamera;
        private GameObject _cameraObject;

        private Vector3 _previousMousePosition = Vector3.zero;
        private bool _isBuilderActivated = false;
        private MG_HexCellData _underMouseCell;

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
            _hexEarthquakeTrenchBuilder = _hexEarthquakeTrenchBuilder ?? MG_GameManager.HexEarthquakeTrenchBuilder;
            _multiThreadPathExecuter = _multiThreadPathExecuter ?? MG_GameManager.MultiThreadPathExecuter;

            if (_сursor == null) Debug.Log("<color=red>MG_MouseS_EarthquakeTrenchBuilder Awake(): объект '_сursor' не прикреплен!</color>", this);
            if (_debugPanelController == null) Debug.Log("<color=red>MG_MouseS_EarthquakeTrenchBuilder Awake(): объект '_debugPanelController' не прикреплен!</color>", this);
            if (_marker_EarthquakeTrenchBetweetCells == null) Debug.Log("<color=red>MG_MouseS_EarthquakeTrenchBuilder Awake(): объект '_marker_EarthquakeTrenchBetweetCells' не прикреплен!</color>", this);
            if (_editorPanel_UnderPanelText == null) Debug.Log("<color=red>MG_MouseS_EarthquakeTrenchBuilder Awake(): объект '_editorPanel_UnderPanelText' не прикреплен!</color>", this);

            CreateCursorMarker();
        }
        #endregion Методы UNITY

        #region Родительские перегружаемые методы MG_MouseStrategy

        public override void AnyBefore(Vector3 mousePos)
        {
            UpdateCursorMarkerPos(mousePos);
            UpdateInfoForBuilder(mousePos);
            UpdateHintInformation(mousePos);
        }

        public override void AnyAfter(Vector3 mousePos)
        {
            MG_CameraWheelZoomer_S.ZoomByMouseWeel(_mainCamera);

            var pos = _map.WorldToCellPos(mousePos);
            var mousePosFixed = _map.CellPosToWorld(pos);
            _сursor.MoveCursorMultiTileIconsIfSet(mousePosFixed);

            _hexEarthquakeTrenchBuilder.ShowPathWhenReady();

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
                }
            }

            if (_isDynamicActivated)
            {
                OnEnterNewCellPos_Dynamic(mousePos);
            }
        }

        public override void LeftClick(Vector3 mousePos)
        {
            MG_CameraDragger.CheckAndDisableDrag();

            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            if (_isClassicModeActive)
            {
                if (_chosenTool == ActiveTool.Place)
                {
                    Vector2Int pos = _map.WorldToCellPos(mousePos);

                    if (_map.IsValidCell(pos))
                    {
                        if (IsCursorOnWater(mousePos))
                        {
                            return;
                        }

                        DirectionHexPT dir = MG_HexEarthquakeTrenchFunction.GetClosestSidePoint(mousePos, pos);
                        _hexEarthquakeTrenchBuilder.PutEarthquakeTrench(pos, dir);
                        Debug.Log("<color=green>Classic mode!</color>", this);
                    }
                }
            }
            else if (_chosenTool == ActiveTool.Erasor_OneSide)
            {
                Vector2Int pos = _map.WorldToCellPos(mousePos);
                if (_map.IsValidCell(pos))
                {
                    DirectionHexPT dir = MG_HexEarthquakeTrenchFunction.GetClosestSidePoint(mousePos, pos);
                    _hexEarthquakeTrenchBuilder.RemoveEarthquakeTrenchByDir(pos, dir);

                    DirectionHexPT dirN = MG_Direction.ReverseDir(dir);
                    Vector2Int posN = _map.GetNeighbourByDirection(pos, dir);

                    _hexEarthquakeTrenchBuilder.RemoveEarthquakeTrenchByDir(posN, dirN);
                }
            }
            else if (_chosenTool == ActiveTool.Erasor_x1)
            {
                Vector2Int pos = _map.WorldToCellPos(mousePos);
                RemoveEarthquakeTrench_AllInCell(pos);
            }
            else if (_chosenTool == ActiveTool.Erasor_x2)
            {
                Vector2Int pos = _map.WorldToCellPos(mousePos);

                for (int i = 0; i < 3; i++)
                {
                    HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(pos.x, pos.y, 0)), i);

                    foreach (Vector3Int hexCellPos in ringCells)
                    {
                        int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                        int row = hexCellPos.z;
                        Vector2Int correctedPos = new Vector2Int(col, -row);
                        RemoveEarthquakeTrench_AllInCell(correctedPos);
                    }
                }
            }

            else if (_chosenTool == ActiveTool.Erasor_x3)
            {
                Vector2Int pos = _map.WorldToCellPos(mousePos);

                for (int i = 0; i < 6; i++)
                {
                    HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(pos.x, pos.y, 0)), i);

                    foreach (Vector3Int hexCellPos in ringCells)
                    {
                        int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                        int row = hexCellPos.z;
                        Vector2Int correctedPos = new Vector2Int(col, -row);
                        RemoveEarthquakeTrench_AllInCell(correctedPos);
                    }
                }
            }

            UpdateDebugLabels();
        }

        private void RemoveEarthquakeTrench_AllInCell(Vector2Int pos)
        {
            if (_map.IsValidCell(pos))
            {
                DirectionHexPT[] directions = (DirectionHexPT[])Enum.GetValues(typeof(DirectionHexPT));

                foreach (DirectionHexPT dir in directions)
                {
                    _hexEarthquakeTrenchBuilder.RemoveEarthquakeTrenchByDir(pos, dir);

                    DirectionHexPT dirN = MG_Direction.ReverseDir(dir);
                    Vector2Int posN = _map.GetNeighbourByDirection(pos, dir);

                    _hexEarthquakeTrenchBuilder.RemoveEarthquakeTrenchByDir(posN, dirN);
                }
            }
        }

        public override void LeftClickDown(Vector3 mousePos)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            if (_chosenTool == ActiveTool.Place )
            {
                if (!_isBuilderActivated)
                {
                    ActivateBuilder(mousePos);
                }
                else
                {
                    ApplyAndDeactivateBuilder(mousePos);
                }
            }
            else if (_chosenTool == ActiveTool.Erasor_OneSide)
            {
                Vector2Int pos = _map.WorldToCellPos(mousePos);
                if (_map.IsValidCell(pos))
                {
                    DirectionHexPT dir = MG_HexEarthquakeTrenchFunction.GetClosestSidePoint(mousePos, pos);
                    _hexEarthquakeTrenchBuilder.RemoveEarthquakeTrenchByDir(pos, dir);

                    DirectionHexPT dirN = MG_Direction.ReverseDir(dir);
                    Vector2Int posN = _map.GetNeighbourByDirection(pos, dir);

                    _hexEarthquakeTrenchBuilder.RemoveEarthquakeTrenchByDir(posN, dirN);
                }
            }
            else if (_chosenTool == ActiveTool.Erasor_Dynamic)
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

            if (_chosenTool == ActiveTool.Place)
            {
                if (_isBuilderActivated)
                {
                    CancelBuilder();
                }
                else
                {
                    RemoveEarthquakeTrench_OneSide(mousePos);
                }
            }
            else if (_chosenTool == ActiveTool.Erasor_Dynamic)
            {
                if (_isDynamicActivated)
                {
                    ResetDynamic();
                }
            }
            else
            {
                if (_isBuilderActivated)
                {
                    Debug.Log("<color=green>_isBuilderActivated CancelBuilder</color>", this);
                    CancelBuilder();
                }
                else
                {
                    Debug.Log("<color=orange>!_isBuilderActivated RemoveEarthquakeTrench</color>", this);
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
            MG_CameraDragger.CheckAndDisableDrag();

            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            if (_chosenTool == ActiveTool.Place || _chosenTool == ActiveTool.Erasor_OneSide)
            {
                Vector2Int pos = _map.WorldToCellPos(mousePos);
                if (_map.IsValidCell(pos))
                {
                    DirectionHexPT dir = MG_HexEarthquakeTrenchFunction.GetClosestSidePoint(mousePos, pos);
                    _hexEarthquakeTrenchBuilder.RemoveEarthquakeTrenchByDir(pos, dir);

                    DirectionHexPT dirN = MG_Direction.ReverseDir(dir);
                    Vector2Int posN = _map.GetNeighbourByDirection(pos, dir);

                    _hexEarthquakeTrenchBuilder.RemoveEarthquakeTrenchByDir(posN, dirN);
                }
            }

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

        public void SetActiveTool(ActiveTool chosenType)
        {
            if (_isBuilderActivated)
            {
                CancelBuilder();
            }

            _chosenTool = chosenType;

            switch (chosenType)
            {
                case ActiveTool.None:
                    _cursorMarker.Hide();
                    break;
                case ActiveTool.Place:
                    _cursorMarker.Show();
                    _cursorMarker.SwitchSpriteToBasicRhomb();
                    break;
                case ActiveTool.Erasor_OneSide:
                    _cursorMarker.Show();
                    _cursorMarker.SwitchSpriteToEraser();
                    break;
                case ActiveTool.Erasor_x1:
                    _cursorMarker.Hide();
                    break;
                case ActiveTool.Erasor_x2:
                    _cursorMarker.Hide();
                    break;
                case ActiveTool.Erasor_x3:
                    _cursorMarker.Hide();
                    break;
                case ActiveTool.Erasor_Dynamic:
                    _cursorMarker.Hide();
                    break;
                default:
                    _cursorMarker.Hide();
                    break;
            }
        }

        #region Личные методы
        private void OnEnterCell(MG_HexCellData cell)
        {
            _underMouseCell = cell;
        }

        private void CreateCursorMarker()
        {
            _cursorMarkerObject = Instantiate(_marker_EarthquakeTrenchBetweetCells, new Vector3(0, 0, 0), Quaternion.identity);
            _cursorMarkerObject.transform.SetParent(this.gameObject.transform);
            _cursorMarkerObject.SetActive(false);

            _cursorMarker = _cursorMarkerObject.GetComponent<MG_MouseMarker_EarthquakeTrench>();
        }

        private void UpdateCursorMarkerPos(Vector3 mousePos)
        {
            Vector2Int pos = _map.WorldToCellPos(mousePos);

            ///-- Включить/Отключить видимость маркера курсора в зависимости от существования клетки
            if (_map.IsValidCell(pos))
            {
                if (_cursorMarkerObject.activeSelf == false)
                {
                    _cursorMarkerObject.SetActive(true);
                }

                _chosenDir = MG_HexEarthquakeTrenchFunction.GetClosestSidePoint(mousePos, pos);
                _chosenPos = MG_HexEarthquakeTrenchFunction.GetRealPosOfDirCell(_chosenDir, pos);

                bool hasEarthquakeTrench = _map.HasEarthquakeTrenchByDir(pos, _chosenDir);

                _cursorMarker.SetPosition(_chosenPos);
                Color markerColor = _cursorMarker.GetColor();
                if (hasEarthquakeTrench)
                {
                    if (markerColor.Equals(Color.green) == false)
                    {
                        _cursorMarker.SetColor(Color.green);
                    }
                }
                else
                {
                    var isChosenDirOnWater = _map.IsWater(pos);
                    if (isChosenDirOnWater)
                    {
                        if (markerColor.Equals(Color.red) == false)
                        {
                            _cursorMarker.SetColor(Color.red);
                        }
                    }
                    else
                    {
                        var posN = _map.GetNeighbourByDirection(pos, _chosenDir);
                        if (_map.IsValidCell(posN))
                        {
                            var isChosenDirOnWaterN = _map.IsWater(posN);
                            if (isChosenDirOnWaterN)
                            {
                                if (markerColor.Equals(Color.red) == false)
                                {
                                    _cursorMarker.SetColor(Color.red);
                                }
                            }
                            else if (markerColor.Equals(Color.yellow) == false)
                            {
                                _cursorMarker.SetColor(Color.yellow);
                            }
                        }
                        else if (markerColor.Equals(Color.red) == false)
                        {
                            //_cursorMarker.SetColor(Color.red);
                        }
                    }
                }
            }
            else
            {
                if (_cursorMarkerObject.activeSelf)
                {
                    _cursorMarkerObject.SetActive(false);
                }
                return;
            }
        }

        private void UpdateDebugLabels()
        {
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            MG_HexCellData cell = _map.TryGetCell(worldPos);

            string labelText = "";

            if (cell.IsValid())
            {

                labelText += "Cell: <color=yellow>" + cell.pos.x + " " + cell.pos.y + "</color>";
                labelText += " | Tool: <color=yellow>" + _chosenTool + "</color>";
                labelText += " | Activated: <color=yellow>" + _isBuilderActivated + "</color>";

                if (_map.HasAnyEarthquakeTrench(cell.pos))
                    labelText += " | EarthquakeTrench: <color=green>" + _map.GetEarthquakeTrenchDirection(cell.pos) + "</color>";
                else
                    labelText += " | EarthquakeTrench: <color=red>" + _map.GetEarthquakeTrenchDirection(cell.pos) + "</color>";
            }
            else
            {

                labelText += "Cell: <color=yellow>--</color>";
                labelText += " | Tool: <color=yellow>" + _chosenTool + "</color>";
                labelText += " | Activated: <color=yellow>" + _isBuilderActivated + "</color>";
                labelText += " | Has EarthquakeTrenchBuilder: <color=yellow>--</color>";
            }

            _debugPanelController.Show(labelText);
        }

        private void UpdateHintInformation(Vector3 mousePos)
        {
            Vector2Int pos = _map.WorldToCellPos(mousePos);

            ///-- Включить/Отключить видимость маркера курсора в зависимости от существования клетки
            if (_map.IsValidCell(pos))
            {
                _chosenDir = MG_HexEarthquakeTrenchFunction.GetClosestSidePoint(mousePos, pos);
                _chosenPos = MG_HexEarthquakeTrenchFunction.GetRealPosOfDirCell(_chosenDir, pos);
                bool hasEarthquakeTrench = _map.HasEarthquakeTrenchByDir(pos, _chosenDir);
                if (hasEarthquakeTrench)
                {

                }
                else
                {
                    var isChosenDirOnWater = _map.IsWater(pos);
                    if (isChosenDirOnWater)
                    {
                        _editorPanel_UnderPanelText.Show("Can't place on water!", Color.red);
                    }
                    else
                    {
                        var posN = _map.GetNeighbourByDirection(pos, _chosenDir);
                        if (_map.IsValidCell(posN))
                        {
                            var isChosenDirOnWaterN = _map.IsWater(posN);
                            if (isChosenDirOnWaterN)
                            {
                                _editorPanel_UnderPanelText.Show("Can't place on water!", Color.red);
                            }
                            else
                            {
                                _editorPanel_UnderPanelText.Hide();
                            }
                        }
                        else
                        {
                            _editorPanel_UnderPanelText.Hide();
                        }
                    }
                }
            }
            else
            {
                _editorPanel_UnderPanelText.Hide();
            }
        }

        private bool IsCursorOnWater(Vector3 mousePos)
        {
            Vector2Int pos = _map.WorldToCellPos(mousePos);
            //_chosenDir = MG_HexEarthquakeTrenchFunction.GetClosestSidePoint(mousePos, pos);
            //_chosenPos = MG_HexEarthquakeTrenchFunction.GetRealPosOfDirCell(_chosenDir, pos);
            /*
            bool hasEarthquakeTrench = _map.HasEarthquakeTrenchByDir(pos, _chosenDir, Type.None);
            if (hasEarthquakeTrench)
            {
                return true;
            }
            else
            {
                var isChosenDirOnWater = _map.IsWater(pos);
                if (isChosenDirOnWater)
                {
                    return true;
                }
                else
                {
                    var posN = _map.GetNeighbourByDirection(pos, _chosenDir);
                    if (_map.IsValidCell(posN))
                    {
                        var isChosenDirOnWaterN = _map.IsWater(posN);
                        if (isChosenDirOnWaterN)
                        {
                            return true;
                        }
                    }
                }
            }
            */

            var isChosenDirOnWater = _map.IsWater(pos);
            if (isChosenDirOnWater)
            {
                return true;
            }
            else
            {
                var posN = _map.GetNeighbourByDirection(pos, _chosenDir);
                if (_map.IsValidCell(posN))
                {
                    var isChosenDirOnWaterN = _map.IsWater(posN);
                    if (isChosenDirOnWaterN)
                    {
                        return true;
                    }
                }
            }


            return false;
        }
        #endregion Личные методы

        #region Личные методы (Builder)
        private void ActivateBuilder(Vector3 mousePos)
        {
            if (!_map.IsValidCell(mousePos))
            {
                return;
            }

            if (IsCursorOnWater(mousePos))
            {
                return;
            }

            _isBuilderActivated = true;
            _hexEarthquakeTrenchBuilder.PlaceBeginPoint(mousePos);
        }

        private void UpdateInfoForBuilder(Vector3 mousePos)
        {
            if (!_map.IsValidCell(mousePos))
                return;

            if (!_isBuilderActivated)
                return;

            _hexEarthquakeTrenchBuilder.UpdateInfoForBuilder(mousePos);
        }

        private void ApplyAndDeactivateBuilder(Vector3 mousePos)
        {
            if (!_map.IsValidCell(mousePos))
            {
                return;
            }

            if (IsCursorOnWater(mousePos))
            {
                return;
            }

            _isBuilderActivated = false;
            _hexEarthquakeTrenchBuilder.FinishPlacement();
        }

        private void RemoveEarthquakeTrench_OneSide(Vector3 mousePos)
        {
            Vector2Int pos = _map.WorldToCellPos(mousePos);

            if (_map.IsValidCell(pos))
            {
                DirectionHexPT dir = MG_HexEarthquakeTrenchFunction.GetClosestSidePoint(mousePos, pos);
                _hexEarthquakeTrenchBuilder.RemoveEarthquakeTrenchByDir(pos, dir);

                DirectionHexPT dirN = MG_Direction.ReverseDir(dir);
                Vector2Int posN = _map.GetNeighbourByDirection(pos, dir);

                _hexEarthquakeTrenchBuilder.RemoveEarthquakeTrenchByDir(posN, dirN);
            }
        }

        private void CancelBuilder()
        {
            _hexEarthquakeTrenchBuilder.CancelPlacement();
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
                RemoveEarthquakeTrench_AllInCell(newPos);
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
                            RemoveEarthquakeTrench_AllInCell(newPos);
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
                            RemoveEarthquakeTrench_AllInCell(newPos);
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
                            RemoveEarthquakeTrench_AllInCell(newPos);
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
                            RemoveEarthquakeTrench_AllInCell(newPos);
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
