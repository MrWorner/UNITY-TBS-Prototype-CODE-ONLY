///////////////////////////////////////////////
//
//	MG_MouseS_CliffsBuilder.cs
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
using MG_HexGameTBS.Cliffs;
using MG_HexGameTBS.Cliffs;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using static MG_HexGameTBS.Cliffs.MG_CliffsCreatorHelper;
using System.Linq;

namespace MG_HexGameTBS.Control.Strategy
{
    public class MG_MouseS_Cliffs : MG_MouseStrategy
    {
        public enum ActiveTool { None, Place, Erasor_OneSide, Erasor_x1, Erasor_x2, Erasor_x3, Erasor_Dynamic };

        #region Поля: Необходимые модули/компоненты     
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_Cursor _сursor;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_HintPanelController _editorPanel_UnderPanelText;

        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_HexCliffsBuilder _hexCliffsBuilder;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MultiThreadPathExecuter _multiThreadPathExecuter;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_DebugPanelController _debugPanelController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private GameObject _marker_CliffsBetweetCells;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_CliffsCreatorHelper _cliffsCreatorHelper;

        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private ActiveTool _chosenTool = ActiveTool.None;

        [BoxGroup("DEBUG"), Required("NOT required", InfoMessageType.Info), SerializeField] TextMeshProUGUI _debugText;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isCreatingStarted = false;
        [BoxGroup("Настройки кисти"), SerializeField] private List<Map.Terrain> _notAllowedCellTypes = new List<Map.Terrain>() { Map.Terrain.Ocean, Map.Terrain.Lake };
        [BoxGroup("Настройки кисти"), SerializeField] private bool _isClassicModeActive = false;
        [BoxGroup("Визуальный маркер курсора"), SerializeField] private bool _isCursorMarkerEnabled = false;
        [BoxGroup("Визуальный маркер курсора"), SerializeField, ReadOnly] private GameObject _cursorMarkerObject;
        [BoxGroup("Визуальный маркер курсора"), SerializeField, ReadOnly] private MG_MouseMarker_Cliffs _cursorMarker;
        [BoxGroup("Визуальный маркер курсора"), SerializeField, ReadOnly] private DirectionHexPT _currentDir;
        [BoxGroup("Визуальный маркер курсора"), SerializeField, ReadOnly] private Vector2Int _currentPos;
        //[BoxGroup("Визуальный маркер курсора"), SerializeField, ReadOnly] private DirectionHexPT _chosenDir;
        //[BoxGroup("Визуальный маркер курсора"), SerializeField, ReadOnly] private Vector3 _chosenWorldPos;

        [BoxGroup("Debug"), SerializeField, ReadOnly] private bool _isCorrectSideToStartCreation = false;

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
            _hexCliffsBuilder = _hexCliffsBuilder ?? MG_GameManager.HexCliffsBuilder;
            _multiThreadPathExecuter = _multiThreadPathExecuter ?? MG_GameManager.MultiThreadPathExecuter;

            if (_сursor == null) Debug.Log("<color=red>MG_MouseS_CliffsBuilder Awake(): объект '_сursor' не прикреплен!</color>", this);
            if (_debugPanelController == null) Debug.Log("<color=red>MG_MouseS_CliffsBuilder Awake(): объект '_debugPanelController' не прикреплен!</color>", this);
            if (_marker_CliffsBetweetCells == null) Debug.Log("<color=red>MG_MouseS_CliffsBuilder Awake(): объект '_marker_CliffsBetweetCells' не прикреплен!</color>", this);
            if (_editorPanel_UnderPanelText == null) Debug.Log("<color=red>MG_MouseS_CliffsBuilder Awake(): объект '_editorPanel_UnderPanelText' не прикреплен!</color>", this);
            if (_cliffsCreatorHelper == null) Debug.Log("<color=red>MG_MouseS_CliffsBuilder Awake(): объект '_cliffsCreatorHelper' не прикреплен!</color>", this);


            //_cliffsCreatorHelper.OnSideCorrectChosen += OnSideCorrectChosen;
            //_cliffsCreatorHelper.OnSideIncorrectChosen += OnSideIncorrectChosen;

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

            _hexCliffsBuilder.ShowPathWhenReady();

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

                        DirectionHexPT dir = MG_HexCliffsFunction.GetClosestSidePoint(mousePos, pos);
                        _map.CreateCliffs(pos, dir);
                    }
                }
            }
            else if (_chosenTool == ActiveTool.Erasor_OneSide)
            {
                Vector2Int pos = _map.WorldToCellPos(mousePos);
                if (_map.IsValidCell(pos))
                {
                    DirectionHexPT dir = MG_HexCliffsFunction.GetClosestSidePoint(mousePos, pos);
                    _map.RemoveCliffsByDir(pos, dir);

                    /*
                    DirectionHexPT dirN = MG_Direction.ReverseDir(dir);
                    Vector2Int posN = _map.GetNeighbourByDirection(pos, dir);
                    _map.RemoveCliffsByDir(posN, dirN);
                    */
                }
            }
            else if (_chosenTool == ActiveTool.Erasor_x1)
            {
                Vector2Int pos = _map.WorldToCellPos(mousePos);
                RemoveCliffs_AllInCell(pos);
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
                        RemoveCliffs_AllInCell(correctedPos);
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
                        RemoveCliffs_AllInCell(correctedPos);
                    }
                }
            }

            UpdateDebugLabels();
        }

        private void RemoveCliffs_AllInCell(Vector2Int pos)
        {
            if (_map.IsValidCell(pos))
            {
                DirectionHexPT[] directions = (DirectionHexPT[])Enum.GetValues(typeof(DirectionHexPT));
                foreach (DirectionHexPT dir in directions)
                {
                    _map.RemoveCliffsByDir(pos, dir);
                }
            }
        }

        public override void LeftClickDown(Vector3 mousePos)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            if (_chosenTool == ActiveTool.Place)
            {
                if (!_isBuilderActivated)
                {
                    if (_isCorrectSideToStartCreation)
                    {
                        ///ActivateBuilder(mousePos);
                        _isBuilderActivated = true;
                        _cliffsCreatorHelper.SetStarterData(_currentPos, _currentDir);
                    }
                }
                else
                {
                    _isBuilderActivated = false;
                    _cliffsCreatorHelper.ApplyCliffs();
                    ///ApplyAndDeactivateBuilder(mousePos);
                }
            }
            else if (_chosenTool == ActiveTool.Erasor_OneSide)
            {
                Vector2Int pos = _map.WorldToCellPos(mousePos);
                if (_map.IsValidCell(pos))
                {
                    DirectionHexPT dir = MG_HexCliffsFunction.GetClosestSidePoint(mousePos, pos);
                    _map.RemoveCliffsByDir(pos, dir);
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
                    _isBuilderActivated = false;
                    _cliffsCreatorHelper.CancelPreview();
                    //CancelBuilder();
                }
                else
                {
                    RemoveCliffs_OneSide(mousePos);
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
                    Debug.Log("<color=orange>!_isBuilderActivated RemoveCliffs</color>", this);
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
                    DirectionHexPT dir = MG_HexCliffsFunction.GetClosestSidePoint(mousePos, pos);
                    _map.RemoveCliffsByDir(pos, dir);
                }
            }

            UpdateDebugLabels();
        }

        public override void OnStrategyDeactivated()
        {
            _cliffsCreatorHelper.FullReset();
            _cliffsCreatorHelper.SwitchMode(Mode.Off);
        }

        public override void OnStrategyActivated()
        {
            _cliffsCreatorHelper.SwitchMode(Mode.On);
            _cliffsCreatorHelper.SwitchCreatorMode(BuilderHelperMode.WaitingToChooseSide);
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
            _cursorMarkerObject = Instantiate(_marker_CliffsBetweetCells, new Vector3(0, 0, 0), Quaternion.identity);
            _cursorMarkerObject.transform.SetParent(this.gameObject.transform);
            _cursorMarkerObject.SetActive(false);

            _cursorMarker = _cursorMarkerObject.GetComponent<MG_MouseMarker_Cliffs>();
        }


        private void UpdateCursorMarkerPos(Vector3 mousePos)
        {
            Vector2Int pos = _map.WorldToCellPos(mousePos);
            _currentPos = pos;
            _currentDir = MG_HexCliffsFunction.GetClosestSidePoint(mousePos, pos);

            ///-- Включить/Отключить видимость маркера курсора в зависимости от существования клетки
            if (_map.IsValidCell(pos))
            {
                if (_cursorMarkerObject.activeSelf == false)
                {
                    _cursorMarkerObject.SetActive(true);
                }

                var worldPosSide = MG_HexCliffsFunction.GetRealPosOfDirCell(_currentDir, pos);
                _cursorMarker.SetPosition(worldPosSide);
                Tilemap ghostTilemap = _map.GhostTileMap1;
                var currentSide = _map.GetCurrentClosestNeighbourSideToMousePos();
                bool hasCliffs = _map.HasCliffsByDir(pos, currentSide);

                if (hasCliffs)
                {
                    _cursorMarker.SetColor(Color.green);
                    _isCorrectSideToStartCreation = true;
                }
                else
                {
                    if (_cliffsCreatorHelper.AvailableSidesDataList.Any(md => md.Pos == pos && md.Sides.Contains(currentSide)))
                    {
                        _cursorMarker.SetColor(Color.green);
                        _isCorrectSideToStartCreation = true;
                    }
                    else
                    {
                        _cursorMarker.SetColor(Color.red);
                        _isCorrectSideToStartCreation = false;
                    }
                }
            }
            else
            {
                _isCorrectSideToStartCreation = false;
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

                if (_map.HasAnyCliffs(cell.pos))
                    labelText += " | Cliffs: <color=green>" + _map.GetCliffsDirection(cell.pos) + "</color>";
                else
                    labelText += " | Cliffs: <color=red>" + _map.GetCliffsDirection(cell.pos) + "</color>";
            }
            else
            {

                labelText += "Cell: <color=yellow>--</color>";
                labelText += " | Tool: <color=yellow>" + _chosenTool + "</color>";
                labelText += " | Activated: <color=yellow>" + _isBuilderActivated + "</color>";
                labelText += " | Has CliffsBuilder: <color=yellow>--</color>";
            }

            _debugPanelController.Show(labelText);
        }

        private void UpdateHintInformation(Vector3 mousePos)
        {
            Vector2Int pos = _map.WorldToCellPos(mousePos);

            ///-- Включить/Отключить видимость маркера курсора в зависимости от существования клетки
            if (_map.IsValidCell(pos))
            {
                var chosenDir = MG_HexCliffsFunction.GetClosestSidePoint(mousePos, pos);
                bool hasCliffs = _map.HasCliffsByDir(pos, chosenDir);
                if (hasCliffs)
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
                        var posN = _map.GetNeighbourByDirection(pos, chosenDir);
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
            //_chosenDir = MG_HexCliffsFunction.GetClosestSidePoint(mousePos, pos);
            //_chosenPos = MG_HexCliffsFunction.GetRealPosOfDirCell(_chosenDir, pos);
            /*
            bool hasCliffs = _map.HasCliffsByDir(pos, _chosenDir, Type.None);
            if (hasCliffs)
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
                var posN = _map.GetNeighbourByDirection(pos, _currentDir);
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
            _hexCliffsBuilder.PlaceBeginPoint(mousePos);
        }

        private void UpdateInfoForBuilder(Vector3 mousePos)
        {
            if (!_map.IsValidCell(mousePos))
                return;

            if (!_isBuilderActivated)
                return;

            _hexCliffsBuilder.UpdateInfoForBuilder(mousePos);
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
            _hexCliffsBuilder.FinishPlacement();
        }

        private void RemoveCliffs_OneSide(Vector3 mousePos)
        {
            Vector2Int pos = _map.WorldToCellPos(mousePos);

            if (_map.IsValidCell(pos))
            {
                DirectionHexPT dir = MG_HexCliffsFunction.GetClosestSidePoint(mousePos, pos);
                _map.RemoveCliffsByDir(pos, dir);
            }
        }

        private void CancelBuilder()
        {
            _hexCliffsBuilder.CancelPlacement();
            _isBuilderActivated = false;
        }
        #endregion Личные методы (Builder)

        #region Личные методы (Dynamic)
        private void ActivateDynamic(Vector3 mousePos)
        {
            _isDynamicActivated = true;
            _startPos_Dynamic = (Vector2Int)_map.WorldToCellPos(mousePos);
        }

        private void ApplyAndDeactivateDynamic(Vector3 mousePos)
        {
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
                RemoveCliffs_AllInCell(newPos);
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
                            RemoveCliffs_AllInCell(newPos);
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
                            RemoveCliffs_AllInCell(newPos);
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
                            RemoveCliffs_AllInCell(newPos);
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
                            RemoveCliffs_AllInCell(newPos);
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

        private void OnSideCorrectChosen(SideData sideData)
        {
            Tilemap ghostTilemap = _map.GhostTileMap1;
            ghostTilemap.ClearAllTiles();

            MG_HexCliffsType cliffsType = MG_HexCliffsFunction.ConvertDirsToType(new DirectionHexPT[] { sideData.Side });
            var tile = cliffsType.Tile;
            ghostTilemap.SetTile((Vector3Int)sideData.Pos, tile);
        }

        private void OnSideIncorrectChosen(SideData sideData)
        {
            Tilemap ghostTilemap = _map.GhostTileMap1;
            ghostTilemap.ClearAllTiles();
        }
        #endregion Личные методы (Dynamic)
    }
}
