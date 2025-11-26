//////////////////////////////////////////////////////////////////////////
//
//	MG_MouseS_Resource.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Стратегия для мыши: Создание ресурсов				
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.Control;
using MG_Base.UI;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.UI.ScenarioEditor;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using static MG_HexGameTBS.UI.ScenarioEditor.MGUI_ResourceBrushController;

namespace MG_HexGameTBS.Control.Strategy
{
    public class MG_MouseS_Resource : MG_MouseStrategy
    {
        private static MG_MouseS_Resource _instance;
        public static MG_MouseS_Resource Instance { get => _instance; }

        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_Cursor _сursor;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_HintPanelController _editorPanel_UnderPanelText;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tile _hexTile_Sims;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tile _hexTile_Sims_RED;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_DebugPanelController _debugPanelController;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [BoxGroup("Debug"), SerializeField, ReadOnly] private MG_HexResourceSO _chosenType_Left;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private MG_HexResourceSO _chosenType_Right;
        [BoxGroup("Debug"), SerializeField, ReadOnly] Vector3Int _clickedPos;
        [BoxGroup("Debug"), SerializeField, ReadOnly] Mode _chosenMode = Mode.Size_x1;
        [BoxGroup("Создавать ли клетки на пустой локации"), SerializeField] bool _isCreateNewCellAllowed;
        [BoxGroup("Debug"), SerializeField, ReadOnly] bool _isDynamicActivedByLeftClick = true;

        [BoxGroup("Debug"), SerializeField, ReadOnly] bool _isEraserModeEnabled_LeftClick = false;
        [BoxGroup("Debug"), SerializeField, ReadOnly] bool _isEraserModeEnabled_RightClick = false;

        private Camera _mainCamera;
        private GameObject _cameraObject;

        private bool _isDynamicActivated = false;
        private Vector2Int _startPos_Dynamic;
        private Vector2Int _endPos_Dynamic;
        private Vector2Int _currentPos_Dynamic;
        #endregion Поля

        #region Публичные методы
        public void SetChosenLeftType(MG_HexResourceSO type)
        {
            _chosenType_Left = type;
        }

        public void SetChosenRightType(MG_HexResourceSO type)
        {
            _chosenType_Right = type;
        }

        public void SetLeftEraserMode(bool val)
        {
            _isEraserModeEnabled_LeftClick = val;
        }

        public void SetRightEraserMode(bool val)
        {
            _isEraserModeEnabled_RightClick = val;
        }
        #endregion Публичные методы

        #region Методы UNITY
        private void Awake()
        {
            _mainCamera = Camera.main;
            _cameraObject = _mainCamera.gameObject;

            if (_instance)
            {
                Debug.Log("<color=red>MG_MouseS_ResourceBrush Awake(): объект '_instance' уже назначен!</color>", this);
            }
            else
            {
                _instance = this;
            }

            ///_finalMap = _finalMap ?? MG_GameManager.GlobalHexMap;
            ///if (_chosenType_Left == null) Debug.Log("<color=red>MG_MouseS_GroundBrush Awake(): объект '_groundType' не прикреплен!</color>", this);
            ///if (_chosenType_Right == null) Debug.Log("<color=red>MG_MouseS_GroundBrush Awake(): объект '_groundTypeAfterRemove' не прикреплен!</color>", this);
            ///
            if (_editorPanel_UnderPanelText == null) Debug.Log("<color=red>MG_MouseS_ResourceBrush Awake(): объект '_editorPanel_UnderPanelText' не прикреплен!</color>", this);
            if (_map == null) Debug.Log("<color=red>MG_MouseS_ResourceBrush Awake(): объект '_finalMap' не прикреплен!</color>", this);
            if (_сursor == null) Debug.Log("<color=red>MG_MouseS_ResourceBrush Awake(): объект '_сursor' не прикреплен!</color>", this);
            if (_hexTile_Sims == null) Debug.Log("<color=red>MG_MouseS_ResourceBrush Awake(): объект '_hexTile_Sims' не прикреплен!</color>", this);
            if (_hexTile_Sims_RED == null) Debug.Log("<color=red>MG_MouseS_ResourceBrush Awake(): объект '_hexTile_Sims_RED' не прикреплен!</color>", this);
            if (_debugPanelController == null) Debug.Log("<color=red>MG_MouseS_ResourceBrush Awake(): объект '_debugPanelController' не прикреплен!</color>", this);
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

            UpdateDebugLabels();
        }

        public void SetMode(MGUI_ResourceBrushController.Mode chosenMode)
        {
            _chosenMode = chosenMode;

            if (_isDynamicActivated)
            {
                ResetDynamic();
                _isDynamicActivated = false;
            }
        }

        public override void Idling(Vector3 mousePos)
        {
            MG_CameraDragger.CheckAndDisableDrag();

            if (_isDynamicActivated)
            {
                OnEnterNewCellPos_Dynamic(mousePos);
            }
        }

        public override void LeftClick(Vector3 mousePos)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            MG_CameraDragger.CheckAndDisableDrag();

            Vector2Int pos = (Vector2Int)_map.WorldToCellPos(mousePos);


            switch (_chosenMode)
            {
                case MGUI_ResourceBrushController.Mode.Size_x1:

                    if (!_isEraserModeEnabled_LeftClick)
                    {
                        _map.CreateResource(pos, _chosenType_Left);
                    }
                    else
                    {
                        _map.RemoveResource(pos);
                    }

                    break;
                case MGUI_ResourceBrushController.Mode.Size_x2:

                    if (!_isEraserModeEnabled_LeftClick)
                    {
                        _map.CreateResource(pos, _chosenType_Left);
                    }
                    else
                    {
                        _map.RemoveResource(pos);
                    }

                    for (int i = 0; i < 3; i++)
                    {
                        HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(pos.x, pos.y, 0)), i);

                        foreach (Vector3Int hexCellPos in ringCells)
                        {
                            int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                            int row = hexCellPos.z;
                            Vector2Int correctedPos = new Vector2Int(col, -row);

                            if (_map.IsValidCell(correctedPos) == false)
                                continue;

                            if (!_isEraserModeEnabled_LeftClick)
                            {
                                _map.CreateResource(correctedPos, _chosenType_Left);
                            }
                            else
                            {
                                _map.RemoveResource(correctedPos);
                            }
                        }
                    }
                    break;
                case MGUI_ResourceBrushController.Mode.Size_x3:

                    if (!_isEraserModeEnabled_LeftClick)
                    {
                        _map.CreateResource(pos, _chosenType_Left);
                    }
                    else
                    {
                        _map.RemoveResource(pos);
                    }

                    for (int i = 0; i < 6; i++)
                    {
                        HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(pos.x, pos.y, 0)), i);

                        foreach (Vector3Int hexCellPos in ringCells)
                        {
                            int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                            int row = hexCellPos.z;
                            Vector2Int correctedPos = new Vector2Int(col, -row);

                            if (_map.IsValidCell(correctedPos) == false)
                                continue;

                            if (!_isEraserModeEnabled_LeftClick)
                            {
                                _map.CreateResource(correctedPos, _chosenType_Left);
                            }
                            else
                            {
                                _map.RemoveResource(correctedPos);
                            }
                        }
                    }

                    break;
                case MGUI_ResourceBrushController.Mode.Fill:
                    ReplaceCellTypeInArea(pos, _chosenType_Left);
                    break;
                case MGUI_ResourceBrushController.Mode.Replace:
                    ReplaceCellTypeInAllCellsOfChosenT(pos, _chosenType_Left);
                    break;
                case MGUI_ResourceBrushController.Mode.Dynamic:
                    break;
                case MGUI_ResourceBrushController.Mode.Erasor_x1:
                    _map.RemoveResource(pos);
                    break;
                case MGUI_ResourceBrushController.Mode.Erasor_x2:
                    _map.RemoveResource(pos);
                    for (int i = 0; i < 3; i++)
                    {
                        HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(pos.x, pos.y, 0)), i);

                        foreach (Vector3Int hexCellPos in ringCells)
                        {
                            int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                            int row = hexCellPos.z;
                            Vector2Int correctedPos = new Vector2Int(col, -row);

                            if (_map.IsValidCell(correctedPos) == false)
                                continue;

                            _map.RemoveResource(correctedPos);
                        }
                    }
                    break;
                case MGUI_ResourceBrushController.Mode.Erasor_x3:
                    _map.RemoveResource(pos);
                    for (int i = 0; i < 6; i++)
                    {
                        HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(pos.x, pos.y, 0)), i);

                        foreach (Vector3Int hexCellPos in ringCells)
                        {
                            int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                            int row = hexCellPos.z;
                            Vector2Int correctedPos = new Vector2Int(col, -row);

                            if (_map.IsValidCell(correctedPos) == false)
                                continue;

                            _map.RemoveResource(correctedPos);
                        }
                    }
                    break;
                case MGUI_ResourceBrushController.Mode.Erasor_Dynamic:
                    break;
                case MGUI_ResourceBrushController.Mode.None:
                    break;
                default:
                    //Debug.Log("<color=red>MG_MouseS_GroundBrush LeftClick(): 'DEFAULT!'!</color>", this);
                    break;
            }
        }

        public override void RightClick(Vector3 mousePos)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            MG_CameraDragger.CheckAndDisableDrag();

            Vector2Int pos = (Vector2Int)_map.WorldToCellPos(mousePos);

            switch (_chosenMode)
            {
                case MGUI_ResourceBrushController.Mode.Size_x1:

                    if (!_isEraserModeEnabled_RightClick)
                    {
                        _map.RemoveResource(pos);
                    }
                    else
                    {
                        _map.RemoveResource(pos);
                    }

                    break;
                case MGUI_ResourceBrushController.Mode.Size_x2:

                    _map.RemoveResource(pos);

                    for (int i = 0; i < 3; i++)
                    {
                        HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(pos.x, pos.y, 0)), i);

                        foreach (Vector3Int hexCellPos in ringCells)
                        {
                            int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                            int row = hexCellPos.z;
                            Vector2Int correctedPos = new Vector2Int(col, -row);

                            if (_map.IsValidCell(correctedPos) == false)
                                continue;

                            _map.RemoveResource(correctedPos);
                        }
                    }

                    break;
                case MGUI_ResourceBrushController.Mode.Size_x3:

                    _map.RemoveResource(pos);

                    for (int i = 0; i < 6; i++)
                    {
                        HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(pos.x, pos.y, 0)), i);

                        foreach (Vector3Int hexCellPos in ringCells)
                        {
                            int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                            int row = hexCellPos.z;
                            Vector2Int correctedPos = new Vector2Int(col, -row);

                            if (_map.IsValidCell(correctedPos) == false)
                                continue;

                            _map.RemoveResource(correctedPos);
                        }
                    }

                    break;
                case MGUI_ResourceBrushController.Mode.Fill:
                    ReplaceCellTypeInArea(pos, null);
                    break;
                case MGUI_ResourceBrushController.Mode.Replace:
                    ReplaceCellTypeInAllCellsOfChosenT(pos, null);
                    break;
                case MGUI_ResourceBrushController.Mode.Dynamic:
                    break;
                case MGUI_ResourceBrushController.Mode.None:
                    break;
                case MGUI_ResourceBrushController.Mode.Erasor_x1:
                    _map.RemoveResource(pos);
                    break;
                case MGUI_ResourceBrushController.Mode.Erasor_x2:
                    _map.RemoveResource(pos);
                    for (int i = 0; i < 3; i++)
                    {
                        HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(pos.x, pos.y, 0)), i);

                        foreach (Vector3Int hexCellPos in ringCells)
                        {
                            int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                            int row = hexCellPos.z;
                            Vector2Int correctedPos = new Vector2Int(col, -row);

                            if (_map.IsValidCell(correctedPos) == false)
                                continue;

                            _map.RemoveResource(correctedPos);
                        }
                    }
                    break;
                case MGUI_ResourceBrushController.Mode.Erasor_x3:
                    _map.RemoveResource(pos);
                    for (int i = 0; i < 6; i++)
                    {
                        HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(pos.x, pos.y, 0)), i);

                        foreach (Vector3Int hexCellPos in ringCells)
                        {
                            int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                            int row = hexCellPos.z;
                            Vector2Int correctedPos = new Vector2Int(col, -row);

                            if (_map.IsValidCell(correctedPos) == false)
                                continue;

                            _map.RemoveResource(correctedPos);
                        }
                    }
                    break;
                case MGUI_ResourceBrushController.Mode.Erasor_Dynamic:
                    break;
                default:
                    //Debug.Log("<color=red>MG_MouseS_GroundBrush LeftClick(): 'DEFAULT!'!</color>", this);
                    break;
            }
        }

        public override void LeftClickDown(Vector3 mousePos)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            switch (_chosenMode)
            {
                case MGUI_ResourceBrushController.Mode.Dynamic:

                    if (!_isDynamicActivated)
                    {
                        _isDynamicActivedByLeftClick = true;
                        ActivateDynamic(mousePos);
                    }
                    else
                    {
                        ApplyAndDeactivateDynamic(mousePos);
                    }
                    break;
                    
                case MGUI_ResourceBrushController.Mode.Erasor_Dynamic:

                    if (!_isDynamicActivated)
                    {
                        _isDynamicActivedByLeftClick = false;///нужно чтобы удаление происходило
                        ActivateDynamic(mousePos);
                    }
                    else
                    {
                        ApplyAndDeactivateDynamic(mousePos);
                    }
                    break;

                default:
                    //Debug.Log("<color=red>MG_MouseS_GroundBrush LeftClick(): 'DEFAULT!'!</color>", this);
                    break;
            }
        }


        public override void RightClickDown(Vector3 mousePos)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            switch (_chosenMode)
            {
                case MGUI_ResourceBrushController.Mode.Dynamic:

                    if (!_isDynamicActivated)
                    {
                        _isDynamicActivedByLeftClick = false;
                        ActivateDynamic(mousePos);
                    }
                    else
                    {
                        ResetDynamic();
                    }

                    break;
                case MGUI_ResourceBrushController.Mode.Erasor_Dynamic:

                    if (!_isDynamicActivated)
                    {
                        _isDynamicActivedByLeftClick = false;///нужно чтобы удаление происходило
                        ActivateDynamic(mousePos);
                    }
                    else
                    {
                        ApplyAndDeactivateDynamic(mousePos);
                    }
                    break;
                default:
                    //Debug.Log("<color=red>MG_MouseS_GroundBrush LeftClick(): 'DEFAULT!'!</color>", this);
                    break;
            }
        }

        public override void MiddleClick(Vector3 mousePos)
        {
            MG_CameraDragger.Drag(_mainCamera, _cameraObject);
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

        #region Личные методы
        private void UpdateDebugLabels()
        {
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            MG_HexCellData cell = _map.TryGetCell(worldPos);

            string labelText = "";

            if (cell.IsValid())
            {
                labelText += "Cell: <color=yellow>" + cell.pos.x + " " + cell.pos.y + "</color>";
                labelText += " | Tool: <color=yellow>" + _chosenMode + "</color>";
                labelText += " | Chosen Type: <color=yellow>" + _chosenType_Left.ResourceTypeSO.ResourceName + "</color>";

                if (_map.HasAnyResources(cell.pos))
                {
                    labelText += " | Resources: <color=green>" + _map.GetResourceType(cell.pos).ResourceTypeSO.ResourceName + "</color>";
                    labelText += " | Amount: <color=yellow>" + _map.GetResourceData(cell.pos).GetAmount() + "</color>";
                }

                else
                    labelText += " | Resources: <color=red>None</color>";
            }
            else
            {
                labelText += "Cell: <color=yellow>--</color>";
                labelText += " | Tool: <color=yellow>" + _chosenMode + "</color>";
                labelText += " | Chosen Type: <color=yellow>" + _chosenType_Left.ResourceTypeSO.ResourceName + "</color>";
            }

            _debugPanelController.Show(labelText);
        }
        #endregion Личные методы

        #region Личные методы (Dynamic)
        private void ActivateDynamic(Vector3 mousePos)
        {
            Debug.Log("ActivateDynamic(Vector3 mousePos)");
            _isDynamicActivated = true;
            _startPos_Dynamic = (Vector2Int)_map.WorldToCellPos(mousePos);
        }

        private void ApplyAndDeactivateDynamic(Vector3 mousePos)
        {
            MG_HexResourceSO type;
            if (_isDynamicActivedByLeftClick)
            {
                type = _chosenType_Left;
            }
            else
            {
                type = null;
            }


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

                if (_map.IsValidCell(newPos) == false)
                    return;

                if (type != null)
                {
                    _map.CreateResource(newPos, type);
                }
                else
                {
                    _map.RemoveResource(newPos);
                }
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

                            if (_map.IsValidCell(newPos) == false)
                                continue;

                            if (type != null)
                            {
                                _map.CreateResource(newPos, type);
                            }
                            else
                            {
                                _map.RemoveResource(newPos);
                            }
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

                            if (_map.IsValidCell(newPos) == false)
                                continue;

                            if (type != null)
                            {
                                _map.CreateResource(newPos, type);
                            }
                            else
                            {
                                _map.RemoveResource(newPos);
                            }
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

                            if (_map.IsValidCell(newPos) == false)
                                continue;

                            if (type != null)
                            {
                                _map.CreateResource(newPos, type);
                            }
                            else
                            {
                                _map.RemoveResource(newPos);
                            }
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

                            if (_map.IsValidCell(newPos) == false)
                                continue;

                            if (type != null)
                            {
                                _map.CreateResource(newPos, type);
                            }
                            else
                            {
                                _map.RemoveResource(newPos);
                            }
                        }
                    }
                }
            }
        }

        private void GenerateGhostCells(Vector2Int pos)
        {
            Tile chosenTile;
            if (_isDynamicActivedByLeftClick)
            {
                chosenTile = _hexTile_Sims;
            }
            else
            {
                chosenTile = _hexTile_Sims_RED;
            }

            Tilemap ghostTilemap = _map.GhostTileMap1;
            ghostTilemap.ClearAllTiles();

            _endPos_Dynamic = pos;

            int x_start = _startPos_Dynamic.x;
            int y_start = _startPos_Dynamic.y;

            int x_end = _endPos_Dynamic.x;
            int y_end = _endPos_Dynamic.y;

            if (x_start == x_end && y_start == y_end)
            {
                ghostTilemap.SetTile(new Vector3Int(x_start, y_start, 0), chosenTile);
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

                            if (_map.IsValidCell(newPos) == false)
                                continue;

                            ghostTilemap.SetTile(newPos, chosenTile);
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

                            if (_map.IsValidCell(newPos) == false)
                                continue;

                            ghostTilemap.SetTile(newPos, chosenTile);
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

                            if (_map.IsValidCell(newPos) == false)
                                continue;

                            ghostTilemap.SetTile(newPos, chosenTile);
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

                            if (_map.IsValidCell(newPos) == false)
                                continue;

                            ghostTilemap.SetTile(newPos, chosenTile);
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

        #region Личные методы (FILL and Replace)
        private void ReplaceCellTypeInArea(Vector2Int pos, MG_HexResourceSO newType)
        {
            if (!_map.IsValidCell(pos))
            {
                return;
            }

            MG_HexResourceSO oldType = _map.GetResourceType(pos);

            if (oldType == newType)
            {
                return;
            }

            Stack<Vector2Int> cellsToCheck = new Stack<Vector2Int>();
            cellsToCheck.Push(pos);

            while (cellsToCheck.Count > 0)
            {
                Vector2Int currentPos = cellsToCheck.Pop();

                if (_map.IsValidCell(currentPos))
                {
                    MG_HexResourceSO currentType = _map.GetResourceType(currentPos);

                    if (currentType == oldType)
                    {
                        _map.CreateResource(currentPos, newType);

                        var neighborsPosList = _map.GetHexCellNeighborsPositions(currentPos);

                        foreach (Vector2Int neighborPos in neighborsPosList)
                        {
                            cellsToCheck.Push(neighborPos);
                        }
                    }
                }
            }
        }

        private void ReplaceCellTypeInAllCellsOfChosenT(Vector2Int pos, MG_HexResourceSO newType)
        {
            if (!_map.IsValidCell(pos))
            {
                return;
            }

            MG_HexResourceSO oldType = _map.GetResourceType(pos);

            if (oldType == newType)
            {
                return;
            }

            MG_HexCellData[,] cells = _map.GetAllCells();

            foreach (MG_HexCellData cell in cells)
            {
                if (cell.cellType == oldType)
                {
                    _map.CreateResource(cell.pos, newType);
                }
            }

            foreach (var resource in _map.Resources_UNSAFE.ToHashSet())
            {
                if (resource.Value.GetResourceType() != newType)
                {
                    _map.CreateResource(resource.Key, newType);
                }
            }
        }
        #endregion Личные методы (FILL and Replace)

    }


}
