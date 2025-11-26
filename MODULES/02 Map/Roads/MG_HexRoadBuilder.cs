/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexRoadBuilder.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Создатель дорог (SimCity)
//			    
/////////////////////////////////////////////////////////////////////////////////

using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.Pathfinding;
using MG_HexGameTBS.GameManager;

namespace MG_HexGameTBS.Road
{
    public class MG_HexRoadBuilder : MonoBehaviour
    {
        private static MG_HexRoadBuilder _instance;

        #region Поля
        [BoxGroup("Нельзя строить"), Required(InfoMessageType.Error), SerializeField] private List<Map.Terrain> _bannedGroundTypes = new List<Map.Terrain> { Map.Terrain.Mountains, Map.Terrain.Lake, Map.Terrain.Ocean };
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isCreatingStarted = false;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _needToStartPathfinding = false;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private RoadCategory _roadType = RoadCategory.None;
        private Vector2Int _chosenStarterCell;
        private Vector2Int _chosenEndCell;
        private Vector2Int _currentUnderMouseCell;
        private readonly HashSet<Vector2Int> _cashedCells = new HashSet<Vector2Int>();
        private Coroutine _drawCoroutine = null;
        private (Vector2Int, RoadDirection)[] _convertedPath = new (Vector2Int, RoadDirection)[0];
        private List<(Vector2Int, int)> _unprocessedPath = new List<(Vector2Int, int)>();
        #endregion Поля

        public RoadCategory RoadType { get => _roadType; }
        public List<Map.Terrain> BannedGroundTypes_UNSAFE { get => _bannedGroundTypes;  }
        public IReadOnlyList<(Vector2Int, int)> UnprocessedPath { get => _unprocessedPath;  }

        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MultiThreadPathExecuter _multiThreadPathExecuter;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private TextMeshPro _costLabel;
        //[PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _roadTileMap;
        //[PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _ghostTileMap;
        #endregion Поля: Необходимые модули/компоненты

        #region Методы UNITY
        private void Awake()
        {
            if (_instance == null)
                _instance = this;
            else
                Debug.Log(("<color=red>MG_HexRoadBuilder Awake(): найден лишний MG_HexRoadBuilder!</color>"), this);

            _map = _map ?? MG_GameManager.GlobalHexMap;
            _multiThreadPathExecuter = _multiThreadPathExecuter ?? MG_GameManager.MultiThreadPathExecuter;

            if (_costLabel == null) Debug.Log("<color=red>MG_HexRoadBuilder Awake(): '_costLabel' не задан!</color>", this);
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void PlaceBeginPoint(Vector2Int pos, RoadCategory roadType)
        {
            if (_isCreatingStarted)
            {
                Debug.Log("<color=red>PlaceEndPoint(): Создание уже в процессе!</color>", this);
                return;
            }

            MG_HexCellType cellType = _map.GetCellType(pos);
            if (_bannedGroundTypes.Contains(cellType.Terrain))///currentSide.IsCellDiscovered(cell) == false || 
            {
                return;
            }

            _roadType = roadType;
            _chosenStarterCell = pos;
            _isCreatingStarted = true;

            var worldPos = _map.CellPosToWorld(pos);
            _costLabel.gameObject.transform.position = worldPos;
            _costLabel.gameObject.transform.position += new Vector3(0.25f, 0, -1f);
            ///_costLabel.text = "+";
        }

        public void FinishPlacement()
        {
            if (_isCreatingStarted)
            {
                _isCreatingStarted = false;

                ResetCostLabel();
                ClearGhostTileMap();
                CreateRoads();
            }
            else
            {
                Debug.Log("<color=red>PlaceEndPoint(): Создание не начиналось!</color>", this);
            }
        }

        public void CancelPlacePoint()
        {
            if (_isCreatingStarted)
            {
                _isCreatingStarted = false;
                ResetCostLabel();
                ClearGhostTileMap();
            }
            else
            {
                Debug.Log("<color=red>CancelPlacePoint(): Создание не начиналось!</color>", this);
            }
        }

        public void RemoveRoad(Vector2Int pos)
        {

            if (_map.SEPARATE_ROAD_TYPES)
            {
                RoadCategory[] roadTypesArray = new RoadCategory[] { RoadCategory.DirtRoad, RoadCategory.Highway, RoadCategory.RailRoad };

                foreach (var roadType in roadTypesArray)
                {
                    if (!_map.HasRoad(pos, roadType))
                    {
                        continue;
                    }

                    MG_HexRoadData roadData = _map.GetRoad(pos, roadType);
                    roadData.SetType(null);
                    _map.GetRoads_UNSAFE(roadType).Remove(pos);

                    var neighboursPos = _map.GetCellNeighbourPositions(pos);

                    foreach (var posN in neighboursPos)
                    {
                        if (_map.HasRoad(posN, roadType) == false)
                            continue;

                        DirectionHexPT direction = _map.GetDirectionOfNeighbour(pos, posN);
                        RemoveConnection(posN, MG_Direction.ReverseDir(direction), roadType);
                    }
                }
            }
            else
            {
                if (!_map.HasRoad(pos))
                {
                    return;
                }

                MG_HexRoadData roadData = _map.GetRoadData(pos);
                roadData.SetType(null);
                _map.GetRoads_UNSAFE().Remove(pos);

                var neighboursPos = _map.GetCellNeighbourPositions(pos);


                foreach (var posN in neighboursPos)
                {
                    if (_map.HasRoad(posN) == false)
                        continue;

                    DirectionHexPT direction = _map.GetDirectionOfNeighbour(pos, posN);
                    RemoveConnection(posN, MG_Direction.ReverseDir(direction), _map.GetRoadCategory(posN));
                }
            }
        }

        public void CursorMoved(Vector2Int pos)
        {
            if (_isCreatingStarted)
            {
                //Debug.Log("CursorMoved need to update ghost roads!");
                _chosenEndCell = pos;


                if (pos == _chosenStarterCell)
                {
                    var worldPos = _map.CellPosToWorld(pos);
                    _costLabel.gameObject.transform.position = worldPos;
                    _costLabel.gameObject.transform.position += new Vector3(0.25f, 0, -1f);
                    ///_costLabel.text = "+";

                    _map.GhostTileMap1.ClearAllTiles();
                }
                else
                {
                    if (_needToStartPathfinding == false)
                    {
                        _needToStartPathfinding = true;
                    }
                }
            }

            if (pos != _currentUnderMouseCell)
            {
                _currentUnderMouseCell = pos;
                CheckAndStopDrawing();
            }
        }

        public void UpdatePathfindingInfo(RoadCategory type)
        {
            if (_isCreatingStarted)
            {
                if (_needToStartPathfinding)
                {
                    ResetCostLabel();

                    ///MG_Faction currentSide = MG_GameManager.TurnManager.GetCurrentFactionTurn();
                    if (true)///currentSide.IsCellDiscovered(_chosenEndCell)
                    {
                        if (_bannedGroundTypes.Contains(_map.GetCellType(_chosenEndCell).Terrain))
                        {

                            //BEGIN Отмена нахождения пути, если клетка не надлежит к постройки/в тумане для текущей стороны
                            _needToStartPathfinding = false;
                            return;
                            //END Отмена нахождения пути, если клетка не надлежит к постройки/в тумане для текущей стороны
                        }
                        else
                        {
                            bool isRunning = _multiThreadPathExecuter.IsRunning;
                            if (isRunning == false)
                            {
                                _needToStartPathfinding = false;
                                _multiThreadPathExecuter.Execute(_chosenStarterCell, _chosenEndCell, _bannedGroundTypes);
                            }
                        }
                    }
                    else
                    {
                        _needToStartPathfinding = false;
                        return;
                    }
                }
                else
                {
                    bool isReady = _multiThreadPathExecuter.IsReady;

                    if (isReady)
                    {
                        _unprocessedPath = _multiThreadPathExecuter.GetResult();
                        ShowPath(_unprocessedPath, type);
                    }
                }
            }
        }

        public void CreateRoad(Vector2Int pos)
        {
            PlaceAndConnectRoad(pos, true, _roadType);
        }
        #endregion Публичные методы

        #region Личные методы
        private void PlaceAndConnectRoad(Vector2Int pos, bool starter, RoadCategory type)
        {
            if (_map.SEPARATE_ROAD_TYPES)
            {
                RoadDirection roadDirection = MG_HexRoadFunction.DefineRoadDirectionByNeighbours(pos, type);
                MG_HexRoad roadType = MG_HexRoadLibrary.GetRoadType(roadDirection, type);

                MG_HexRoadData roadData = _map.GetRoad(pos, type);
                roadData.SetType(roadType);

                //Debug.Log("placed!: " + roadType.name + " | roadDirection: " + roadDirection + "| pos:" + _cell.Pos);
                if (starter)
                {
                    foreach (var posN in _map.GetCellNeighbourPositions(pos))
                    {
                        if (_map.HasRoad(posN, type) == false)
                            continue;




                        MG_HexRoadData roadDataN = _map.GetRoad(posN, type);

                        if (roadData.GetRoadType().RoadCategory != roadDataN.GetRoadType().RoadCategory)
                        {
                            Debug.Log("<color=red>ERROR!!!!!!!</color>", this);
                        }

                        if (roadData.GetDirection() == RoadDirection.Circle)
                        {
                            Debug.Log("<color=red>CIRCLE!!!!!!!</color>", this);
                        }
                        else
                        {
                            Debug.Log("<color=green>IT WORKS!</color>", this);
                        }

                        if (roadDataN.IsEmptyRoad())
                            continue;

                        MG_HexRoad roadTypeN = roadDataN.GetRoadType();
                        //if (roadTypeN.IsEmpty() == false)
                        PlaceAndConnectRoad(posN, false, roadTypeN.RoadCategory);
                    }
                }
            }
            else
            {
                RoadDirection roadDirection = MG_HexRoadFunction.DefineRoadDirectionByNeighbours(pos);
                MG_HexRoad roadType = MG_HexRoadLibrary.GetRoadType(roadDirection, type);

                MG_HexRoadData roadData = _map.GetRoad(pos);
                roadData.SetType(roadType);

                //Debug.Log("placed!: " + roadType.name + " | roadDirection: " + roadDirection + "| pos:" + _cell.Pos);
                if (starter)
                {
                    foreach (var posN in _map.GetCellNeighbourPositions(pos))
                    {
                        if (_map.HasRoad(posN, type) == false)
                            continue;

                        MG_HexRoadData roadDataN = _map.GetRoad(posN);

                        if (roadDataN.IsEmptyRoad())
                            continue;

                        MG_HexRoad roadTypeN = roadDataN.GetRoadType();
                        //if (roadTypeN.IsEmpty() == false)
                        PlaceAndConnectRoad(posN, false, roadTypeN.RoadCategory);
                    }
                }
            }
        }

        private void PlaceRoad(Vector2Int pos, RoadDirection direction, RoadCategory type)
        {
            ///if (pos.Settlement != null)
            ///    return;

            _map.CreateRoad(pos, direction, type);

            ///MG_PathAreaFixer.FixAfterCellUpdate(cell);
        }

        private void ShowPath(IReadOnlyList<(Vector2Int, int)> path, RoadCategory type)
        {
            if (_drawCoroutine != null)
            {
                StopCoroutine(_drawCoroutine);
            }

            ClearGhostTileMap();

            if (path.Any())
            {
                var pos = path.First().Item1;
                var worldPos = _map.CellPosToWorld(pos);
                _costLabel.gameObject.transform.position = worldPos;
                _costLabel.gameObject.transform.position += new Vector3(0.25f, 0, -1f);
                ///_costLabel.text = "" + path.Count;

                _convertedPath = ConvertCellsToRoadDirections(path, type);
                _drawCoroutine = StartCoroutine(DrawGhostRoads(_convertedPath));
            }
        }

        private (Vector2Int, RoadDirection)[] ConvertCellsToRoadDirections(IReadOnlyList<(Vector2Int, int)> path, RoadCategory type)
        {
            (Vector2Int, RoadDirection)[] pathConverted = new (Vector2Int, RoadDirection)[path.Count];

            if (path.Any())
            {
                int i = 0;
                int size = path.Count - 1;
                Vector2Int NextCell;
                Vector2Int previousCell;

                if (size == 0)
                {
                    Vector2Int pos = path[0].Item1;
                    pathConverted[i] = (pos, _map.GetRoadDirection(pos));
                    return pathConverted;
                }

                foreach (var tuple in path.ToArray())
                {
                    var pos = tuple.Item1;
                    if (i == 0)
                    {
                        NextCell = path[i + 1].Item1;
                        pathConverted[i] = (pos, DefineRoadDirection(pos, new Vector2Int[1] { NextCell }, type));
                    }
                    else if (i == size)
                    {
                        previousCell = path[i - 1].Item1;
                        pathConverted[i] = (pos, DefineRoadDirection(pos, new Vector2Int[1] { previousCell }, type));
                    }
                    else
                    {
                        NextCell = path[i + 1].Item1;
                        previousCell = path[i - 1].Item1;
                        pathConverted[i] = (pos, DefineRoadDirection(pos, new Vector2Int[2] { NextCell, previousCell }, type));
                    }
                    i++;
                }
            }
            return pathConverted;
        }

        /*
        private RoadDirection DefineRoadDirection(Vector2Int pos, Vector2Int[] neighboursCells, RoadCategory roadType)
        {

        }
        */

        private RoadDirection DefineRoadDirection(Vector2Int pos, Vector2Int[] neighboursCells, RoadCategory type)
        {
            if (_map.SEPARATE_ROAD_TYPES)
            {
                HashSet<DirectionHexPT> directions = new HashSet<DirectionHexPT>();

                if (type == RoadCategory.None)
                {
                    RoadCategory[] roadTypesArray = new RoadCategory[] { RoadCategory.DirtRoad, RoadCategory.Highway, RoadCategory.RailRoad };

                    foreach (var roadType in roadTypesArray)
                    {
                        RoadDirection roadDirection;
                        if (_map.HasRoad(pos, roadType))
                        {
                            roadDirection = _map.GetRoadDirection(pos, roadType);
                        }
                        else
                        {
                            roadDirection = RoadDirection.None;
                        }

                        HashSet<DirectionHexPT> temp_Directions = MG_HexRoadFunction.ExtractRoadDirection(roadDirection);
                        foreach (var direction in temp_Directions)
                        {
                            directions.Add(direction);
                        }
                    }

                    foreach (var posN in neighboursCells)
                    {
                        DirectionHexPT directionN = _map.GetDirectionOfNeighbour(pos, posN);
                        directions.Add(directionN);
                    }
                }
                else
                {
                    RoadDirection roadDirection;
                    if (_map.HasRoad(pos, type))
                    {
                        roadDirection = _map.GetRoadDirection(pos, type);
                    }
                    else
                    {
                        roadDirection = RoadDirection.None;
                    }

                    HashSet<DirectionHexPT> temp_Directions = MG_HexRoadFunction.ExtractRoadDirection(roadDirection);
                    foreach (var direction in temp_Directions)
                    {
                        directions.Add(direction);
                    }

                    foreach (var posN in neighboursCells)
                    {
                        DirectionHexPT directionN = _map.GetDirectionOfNeighbour(pos, posN);
                        directions.Add(directionN);
                    }
                }

                RoadDirection roadDirectionCombined = MG_HexRoadFunction.DefineRoadDirection(directions);

                return roadDirectionCombined;
            }
            else
            {
                RoadDirection roadDirection;
                if (_map.HasRoad(pos))
                {
                    roadDirection = _map.GetRoadDirection(pos);
                }
                else
                {
                    roadDirection = RoadDirection.None;
                }

                HashSet<DirectionHexPT> directions = MG_HexRoadFunction.ExtractRoadDirection(roadDirection);

                foreach (var posN in neighboursCells)
                {
                    DirectionHexPT directionN = _map.GetDirectionOfNeighbour(pos, posN);
                    directions.Add(directionN);
                }

                RoadDirection roadDirectionCombined = MG_HexRoadFunction.DefineRoadDirection(directions);

                return roadDirectionCombined;
            }
        }

        /**
        private MG_HexRoad DefineRoadType(Vector2Int pos, Vector2Int[] neighboursCells)
        {
            RoadDirection roadDirection;
            if (_finalMap.Roads.ContainsKey(pos))
            {
                roadDirection = _finalMap.Roads[pos].GetDirection();
            }
            else
            {
                roadDirection = RoadDirection.None;
            }

            HashSet<DirectionHexPT> directions = MG_HexRoadFunction.ExtractRoadDirection(roadDirection);

            foreach (var posN in neighboursCells)
            {
                DirectionHexPT directionN = _finalMap.GetDirectionOfNeighbour(pos, posN);
                directions.Add(directionN);
            }

            RoadDirection roadDirectionCombined = MG_HexRoadFunction.DefineRoadDirection(directions);
            MG_HexRoad roadType = _roadTileLibrary.GetRoad(roadDirectionCombined);

            return roadType;
        }
        **/

        private void CheckAndStopDrawing()
        {
            if (_drawCoroutine != null)
            {
                StopCoroutine(_drawCoroutine);
                ClearGhostTileMap();
            }
        }

        private void ClearGhostTileMap()
        {
            if (_cashedCells.Any())
            {
                foreach (var pos in _cashedCells)
                    _map.GhostTileMap1.SetTile((Vector3Int)pos, null);
                _cashedCells.Clear();
            }
        }

        private IEnumerator DrawGhostRoads((Vector2Int, RoadDirection)[] path)
        {
            //yield return new WaitForSeconds(.1f);
            ClearGhostTileMap();
            if (path.Any())
            {
                foreach (var tuple in path.ToArray())
                {
                    DrawGhostRoad(tuple.Item1, tuple.Item2);
                    //-----------yield return 0f;
                }
                //yield break;
            }
            yield break;
        }

        private void DrawGhostRoad(Vector2Int pos, RoadDirection roadDirection)
        {
            MG_HexRoad roadType = MG_HexRoadLibrary.GetRoadType(roadDirection, _roadType);
            _map.GhostTileMap1.SetTile((Vector3Int)pos, roadType.Tile);
            if (_map.GhostTileMap1.GetTileFlags((Vector3Int)pos).Equals(TileFlags.None) == false)
                _map.GhostTileMap1.SetTileFlags((Vector3Int)pos, TileFlags.None);
            _cashedCells.Add(pos);
        }

        private void CreateRoads()
        {
            //yield return new WaitForSeconds(.1f);
            ///ClearGhostTileMap();
            if (_convertedPath.Any())
            {
                foreach (var tuple in _convertedPath.ToArray())
                {

                    PlaceRoad(tuple.Item1, tuple.Item2, _roadType);
                    //-----------yield return 0f;
                }
                //yield break;
            }
        }

        private void RemoveConnection(Vector2Int pos, DirectionHexPT direction, RoadCategory roadType)
        {
            if (_map.SEPARATE_ROAD_TYPES)
            {
                if (!_map.HasRoad(pos, roadType))
                {
                    Debug.Log("<color=yellow>pos= </color>" + pos, this);
                    return;
                }
               
                HashSet<DirectionHexPT> directions = MG_HexRoadFunction.ExtractRoadDirection(_map.GetRoadDirection(pos, roadType));     
                directions.Remove(direction);
                RoadDirection roadDirectionCombined = MG_HexRoadFunction.DefineRoadDirection(directions);

                if (roadDirectionCombined != RoadDirection.None)
                {
                    PlaceRoad(pos, roadDirectionCombined, roadType);
                }
                else
                {
                    RemoveRoad(pos);
                }

            }
            else
            {
                if (!_map.HasRoad(pos))
                {
                    Debug.Log("<color=yellow>pos= </color>" + pos, this);
                    return;
                }

                HashSet<DirectionHexPT> directions = MG_HexRoadFunction.ExtractRoadDirection(_map.GetRoadDirection(pos));
                directions.Remove(direction);
                RoadDirection roadDirectionCombined = MG_HexRoadFunction.DefineRoadDirection(directions);
                PlaceRoad(pos, roadDirectionCombined, roadType);
            }
        }

        private bool CheckIfHasRoadConnections(Vector2Int pos, RoadDirection roadDir)
        {
            var neighbours = _map.GetNeighboursWithDirection(pos);
            HashSet<DirectionHexPT> directions = MG_HexRoadFunction.ExtractRoadDirection(roadDir);

            foreach (var neighbour in neighbours)
            {
                foreach (var direction in directions)
                {
                    if (direction == neighbour.Key)
                    {
                        if (_map.HasRoad(neighbour.Value))
                        {
                            HashSet<DirectionHexPT> directionsN = MG_HexRoadFunction.ExtractRoadDirection(_map.GetRoadDirection(neighbour.Value));

                            DirectionHexPT reversedDirection = MG_Direction.ReverseDir(direction);

                            if (directionsN.Contains(reversedDirection))
                            {
                                Debug.Log("<color=green>NDirections= </color>" + directionsN + " vs " + reversedDirection, this);
                                return true;
                            }
                        }
                    }
                }
            }

            return false;
        }

        private void ResetCostLabel()
        {
            if (string.IsNullOrEmpty(_costLabel.text) == false)
                _costLabel.text = "";
        }
        #endregion Личные методы
    }
}
