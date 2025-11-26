/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexRiverBuilder.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	 Создатель рек (SimCity style)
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
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.Pathfinding;
using MG_HexGameTBS.LineOfSight;

namespace MG_HexGameTBS.River
{
    public class MG_HexRiverBuilder : MonoBehaviour
    {
        private static MG_HexRiverBuilder _instance;

        #region Поля
        [BoxGroup("Settings"), SerializeField] private bool _replaceCellType = true;
        [BoxGroup("Settings"), SerializeField] private bool _replaceBiomes = true;
        [BoxGroup("Settings"), SerializeField] private List<Map.Biome> _dryBiomeToReplaceList = new List<Biome>() { Biome.Arid, Biome.Barren, Biome.Desert, Biome.Savanna };
        [BoxGroup("Settings"), SerializeField] Map.Biome _biomeReplacer = Biome.Forest;
        [BoxGroup("Settings"), SerializeField] private int _maxDistanceReplacer = 2;
        [BoxGroup("Нельзя строить"), Required(InfoMessageType.Error), SerializeField] private List<Map.Terrain> _bannedGroundTypes = new List<Map.Terrain> { Map.Terrain.Mountains, Map.Terrain.Lake, Map.Terrain.Ocean };
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isCreatingStarted = false;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _needToStartPathfinding = false;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private LiquidType _liquidType = LiquidType.None;
        private Vector2Int _chosenStarterCell;
        private Vector2Int _chosenEndCell;
        private Vector2Int _currentUnderMouseCell;
        private readonly HashSet<Vector2Int> _cashedCells = new HashSet<Vector2Int>();
        private Coroutine _drawCoroutine = null;
        private (Vector2Int, RiverDirection)[] _convertedPath = new (Vector2Int, RiverDirection)[0];
        private List<(Vector2Int, int)> _unprocessedPath = new List<(Vector2Int, int)>();
        private List<(Vector2Int, MG_HexCellType)> _replacedCellTypes = new List<(Vector2Int, MG_HexCellType)>();
        #endregion Поля

        public LiquidType LiquidType { get => _liquidType; }
        public List<Map.Terrain> BannedGroundTypes_UNSAFE { get => _bannedGroundTypes; }
        public IReadOnlyList<(Vector2Int, int)> UnprocessedPath { get => _unprocessedPath; }

        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MultiThreadPathExecuter _multiThreadPathExecuter;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private TextMeshPro _costLabel;
        //[PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _riverTileMap;
        //[PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _ghostTileMap;
        #endregion Поля: Необходимые модули/компоненты

        #region Методы UNITY
        private void Awake()
        {
            if (_instance == null)
                _instance = this;
            else
                Debug.Log(("<color=red>MG_HexRiverBuilder Awake(): найден лишний MG_HexRiverBuilder!</color>"), this);

            _map = _map ?? MG_GameManager.GlobalHexMap;
            _multiThreadPathExecuter = _multiThreadPathExecuter ?? MG_GameManager.MultiThreadPathExecuter;

            if (_costLabel == null) Debug.Log("<color=red>MG_HexRiverBuilder Awake(): '_costLabel' не задан!</color>", this);
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void GenerateRivers(Vector2Int pos, Vector2Int posN, LiquidType liquidType)
        {
            _liquidType = liquidType;
            _chosenStarterCell = pos;
            _chosenEndCell = posN;

            //List<(Vector2Int, int)> path = MG_AStarPathfinding.FindPathWithCosts_MapTools(_chosenStarterCell, _chosenEndCell, _bannedGroundTypes);
            List<(Vector2Int, int)> path = MG_AStarPathfinding_EDITOR.FindPath(_chosenStarterCell, _chosenEndCell, _bannedGroundTypes, false);
            path.Add((_chosenStarterCell, 0));

            if (path.Any() && path.Count > 1)
            {
                _convertedPath = ConvertCellsToRiverDirections(path);
                CreateRivers();
            }
            else
            {
                Debug.Log("<color=orange>MG_HexRiverBuilder GenerateRivers</color>: Путь реки получился пустым! Выбранные точки недосягаемы!", this);
            }
        }

        public void PlaceBeginPoint_Editor(Vector2Int pos, LiquidType liquidType)
        {
            if (_isCreatingStarted)
            {
                Debug.Log("<color=red>PlaceEndPoint(): Создание уже в процессе!</color>", this);
                return;
            }

            MG_Faction currentSide = MG_GameManager.TurnManager.CurrentFactionTurn;

            MG_HexCellType cellType = _map.GetCellType(pos);
            if (_bannedGroundTypes.Contains(cellType.Terrain))///currentSide.IsCellDiscovered(cell) == false || 
            {
                return;
            }

            _liquidType = liquidType;
            _chosenStarterCell = pos;
            _isCreatingStarted = true;

            var worldPos = _map.CellPosToWorld(pos);
            _costLabel.gameObject.transform.position = worldPos;
            _costLabel.gameObject.transform.position += new Vector3(0.25f, 0, -1f);
            ///_costLabel.text = "+";
        }

        public void FinishPlacement_Editor()
        {
            if (_isCreatingStarted)
            {
                _isCreatingStarted = false;

                ResetCostLabel();
                ClearGhostTileMap();
                CreateRivers();
            }
            else
            {
                Debug.Log("<color=red>PlaceEndPoint(): Создание не начиналось!</color>", this);
            }
        }


        public void CancelPlacePoint_Editor()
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

        public void RemoveRiver_Editor(Vector2Int pos)
        {
            //MG_HexRiverType emptyRiverType = MG_HexRiverLibrary.GetEmptyRiver();

            if (!_map.Rivers_UNSAFE.ContainsKey(pos))
            {
                return;
            }

            MG_HexRiverData riverData = _map.Rivers_UNSAFE[pos];
            riverData.SetType(null);
            _map.Rivers_UNSAFE.Remove(pos);

            var neighboursPos = _map.GetCellNeighbourPositions(pos);


            foreach (var posN in neighboursPos)
            {
                if (_map.HasRiver(posN) == false)
                    continue;

                DirectionHexPT direction = _map.GetDirectionOfNeighbour(pos, posN);
                RemoveConnection(posN, MG_Direction.ReverseDir(direction), _map.Rivers_UNSAFE[posN].GetRiverType().LiquidType);
            }
        }

        public void RemoveRiver_LiquidType(Vector2Int pos, LiquidType liquidType)
        {
            //MG_HexRiverType emptyRiverType = MG_HexRiverLibrary.GetEmptyRiver();

            if (!_map.Rivers_UNSAFE.ContainsKey(pos))
            {
                return;
            }

            MG_HexRiverData riverData = _map.Rivers_UNSAFE[pos];

            if (riverData.GetRiverType().LiquidType != liquidType)
            {
                return;
            }

            riverData.SetType(null);
            _map.Rivers_UNSAFE.Remove(pos);

            var neighboursPos = _map.GetCellNeighbourPositions(pos);


            foreach (var posN in neighboursPos)
            {
                if (_map.HasRiver(posN) == false)
                    continue;

                DirectionHexPT direction = _map.GetDirectionOfNeighbour(pos, posN);
                RemoveConnection(posN, MG_Direction.ReverseDir(direction), _map.Rivers_UNSAFE[posN].GetRiverType().LiquidType);
            }
        }

        public void CursorMoved_Editor(Vector2Int pos)
        {
            if (_isCreatingStarted)
            {
                //Debug.Log("CursorMoved need to update ghost rivers!");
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

        public void UpdatePathfindingInfo_Editor()
        {
            if (_isCreatingStarted)
            {
                if (_needToStartPathfinding)
                {
                    ResetCostLabel();

                    MG_Faction currentSide = MG_GameManager.TurnManager.CurrentFactionTurn;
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
                            ///bool isRunning = _multiThreadPathExecuter.IsRunning;
                            ///if (isRunning == false)
                            ///{
                                _needToStartPathfinding = false;
                                _multiThreadPathExecuter.Execute(_chosenStarterCell, _chosenEndCell, _bannedGroundTypes);
                            ///}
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
                        ShowPath(_unprocessedPath);
                    }
                }
            }
        }

        public void RemoveAllRivers()
        {
            _map.RemoveAllRivers();
        }
        #endregion Публичные методы

        #region Личные методы
        private void PlaceAndConnectRiver(Vector2Int pos, bool starter, LiquidType liquidType)
        {
            RiverDirection riverDirection = MG_HexRiverFunction.DefineRiverDirectionByNeighbours(pos);
            MG_HexRiverType riverType = MG_HexRiverLibrary.GetRiverType(riverDirection, liquidType);

            MG_HexRiverData riverData = _map.Rivers_UNSAFE[pos];
            riverData.SetType(riverType);

            //Debug.Log("placed!: " + riverType.name + " | riverDirection: " + riverDirection + "| pos:" + _cell.Pos);
            if (starter)
            {
                foreach (var posN in _map.GetCellNeighbourPositions(pos))
                {
                    MG_HexRiverData riverDataN = _map.Rivers_UNSAFE[posN];
                    MG_HexRiverType riverTypeN = riverDataN.GetRiverType();
                    if (riverTypeN.IsEmpty() == false)
                        PlaceAndConnectRiver(posN, false, riverTypeN.LiquidType);
                }
            }
        }

        private void PlaceRiver(Vector2Int pos, RiverDirection direction, LiquidType liquidType)
        {
            ///if (pos.Settlement != null)
            ///    return;

            _map.CreateRiver(pos, direction, liquidType);

            ///MG_PathAreaFixer.FixAfterCellUpdate(cell);
        }

        private void ShowPath(IReadOnlyList<(Vector2Int, int)> path)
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

                _convertedPath = ConvertCellsToRiverDirections(path);
                _drawCoroutine = StartCoroutine(DrawGhostRivers(_convertedPath));
            }
        }

        private (Vector2Int, RiverDirection)[] ConvertCellsToRiverDirections(IReadOnlyList<(Vector2Int, int)> path)
        {
            (Vector2Int, RiverDirection)[] pathConverted = new (Vector2Int, RiverDirection)[path.Count];

            if (path.Any())
            {
                int i = 0;
                int size = path.Count - 1;
                Vector2Int NextCell;
                Vector2Int previousCell;

                if (size == 0)
                {
                    Vector2Int pos = path[0].Item1;
                    pathConverted[i] = (pos, _map.GetRiverDirection(pos));
                    return pathConverted;
                }

                foreach (var tuple in path.ToArray())
                {
                    var pos = tuple.Item1;
                    if (i == 0)
                    {
                        NextCell = path[i + 1].Item1;
                        pathConverted[i] = (pos, DefineRiverDirection(pos, new Vector2Int[1] { NextCell }));
                    }
                    else if (i == size)
                    {
                        previousCell = path[i - 1].Item1;
                        pathConverted[i] = (pos, DefineRiverDirection(pos, new Vector2Int[1] { previousCell }));
                    }
                    else
                    {
                        NextCell = path[i + 1].Item1;
                        previousCell = path[i - 1].Item1;
                        pathConverted[i] = (pos, DefineRiverDirection(pos, new Vector2Int[2] { NextCell, previousCell }));
                    }
                    i++;
                }
            }
            return pathConverted;
        }

        private RiverDirection DefineRiverDirection(Vector2Int pos, Vector2Int[] neighboursCells)
        {
            RiverDirection riverDirection;
            if (_map.Rivers_UNSAFE.ContainsKey(pos))
            {
                riverDirection = _map.Rivers_UNSAFE[pos].GetDirection();
            }
            else
            {
                riverDirection = RiverDirection.None;
            }

            HashSet<DirectionHexPT> directions = MG_HexRiverFunction.ExtractRiverDirection(riverDirection);

            foreach (var posN in neighboursCells)
            {
                DirectionHexPT directionN = _map.GetDirectionOfNeighbour(pos, posN);
                directions.Add(directionN);
            }

            RiverDirection riverDirectionCombined = MG_HexRiverFunction.DefineRiverDirection(directions);

            return riverDirectionCombined;
        }

        /**
        private MG_HexRiverType DefineRiverType(Vector2Int pos, Vector2Int[] neighboursCells)
        {
            RiverDirection riverDirection;
            if (_finalMap.Rivers_UNSAFE.ContainsKey(pos))
            {
                riverDirection = _finalMap.Rivers_UNSAFE[pos].GetDirection();
            }
            else
            {
                riverDirection = RiverDirection.None;
            }

            HashSet<DirectionHexPT> directions = MG_HexRiverFunction.ExtractRiverDirection(riverDirection);

            foreach (var posN in neighboursCells)
            {
                DirectionHexPT directionN = _finalMap.GetDirectionOfNeighbour(pos, posN);
                directions.Add(directionN);
            }

            RiverDirection riverDirectionCombined = MG_HexRiverFunction.DefineRiverDirection(directions);
            MG_HexRiverType riverType = _riverTileLibrary.GetRiver(riverDirectionCombined);

            return riverType;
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

        private IEnumerator DrawGhostRivers((Vector2Int, RiverDirection)[] path)
        {
            //yield return new WaitForSeconds(.1f);
            ClearGhostTileMap();
            if (path.Any())
            {
                foreach (var tuple in path.ToArray())
                {

                    DrawGhostRiver(tuple.Item1, tuple.Item2);
                    //-----------yield return 0f;
                }
                //yield break;
            }
            yield break;
        }

        private void DrawGhostRiver(Vector2Int pos, RiverDirection riverDirection)
        {
            MG_HexRiverType riverType = MG_HexRiverLibrary.GetRiverType(riverDirection, _liquidType);
            _map.GhostTileMap1.SetTile((Vector3Int)pos, riverType.Tile);
            if (_map.GhostTileMap1.GetTileFlags((Vector3Int)pos).Equals(TileFlags.None) == false)
                _map.GhostTileMap1.SetTileFlags((Vector3Int)pos, TileFlags.None);
            _cashedCells.Add(pos);
        }

        private void ReplaceBiomes(Vector2Int pos, int iterationCount = 0)
        {
            var cellType = _map.GetCellType(pos);
            var terrain = cellType.Terrain;
            var biome = cellType.BiomeType;
            var feature = cellType.Feature;

            // Логика для каждого типа жидкости
            switch (_liquidType)
            {
                case LiquidType.Water:
                    // Заменяем биомы только из _dryBiomeToReplaceList на _biomeReplacer
                    if (_dryBiomeToReplaceList.Contains(biome))
                    {
                        ReplaceBiome(pos, terrain, feature, _biomeReplacer, iterationCount);
                    }
                    break;

                case LiquidType.Toxic:
                    // Заменяем все биомы на Wasteland
                    if (biome != Biome.Lava)
                    {
                        ReplaceBiome(pos, terrain, feature, Biome.Wasteland, iterationCount);
                    }
                    break;
                case LiquidType.Lava:
                    // Заменяем все биомы на Burnt, но не трогаем биомы Lava
                    if (biome != Biome.Lava)
                    {
                        ReplaceBiome(pos, terrain, feature, Biome.Burnt, iterationCount);
                    }
                    break;
            }
        }

        private void ReplaceBiome(Vector2Int pos, Map.Terrain terrain, Feature feature, Biome newBiome, int iterationCount)
        {
            var cellType = _map.GetCellType(pos);

            // Устанавливаем новый биом
            var newCellType = MG_HexCellTypeLibrary.GetCellTypeByParameters(terrain, feature, newBiome);
            _map.SetCellType(pos, newCellType);
            _replacedCellTypes.Add((pos, cellType));

            iterationCount++;
            if (iterationCount > _maxDistanceReplacer)
            {
                return;
            }

            // Рекурсивно обрабатываем соседние клетки
            var neighbours = _map.GetHexCellNeighborsPositions(pos);
            foreach (var posN in neighbours)
            {
                ReplaceBiomes(posN, iterationCount);
            }
        }

        private void CreateRivers()
        {
            if (_convertedPath.Any())
            {
                foreach (var tuple in _convertedPath.ToArray())
                {
                    var pos = tuple.Item1;


                    PlaceRiver(pos, tuple.Item2, _liquidType);

                    if (_replaceCellType)
                    {
                        var cellType = _map.GetCellType(pos);
                        var terrain = cellType.Terrain;
                        var biome = cellType.BiomeType;
                        var feature = cellType.Feature;

                        var newCellType = MG_HexCellTypeLibrary.GetCellTypeByParameters(Map.Terrain.Field, Feature.None, biome);
                        _map.SetCellType(pos, newCellType);
                    }

                    if (_replaceBiomes)
                    {
                        ReplaceBiomes(pos);
                    }
                }

                ///Удалить соединение с другими видами рек если выбрана и создается лава
                if (_liquidType == LiquidType.Lava)
                {
                    foreach (var tuple in _convertedPath.ToArray())
                    {
                        var pos = tuple.Item1;

                        var neighbours = _map.GetHexCellNeighborsPositions(pos);
                        foreach (var posN in neighbours)
                        {
                            RemoveRiver_LiquidType(posN, LiquidType.Water);
                            RemoveRiver_LiquidType(posN, LiquidType.Toxic);
                        }
                    }
                }
            }
        }

        private void RemoveConnection(Vector2Int pos, DirectionHexPT direction, LiquidType liquidType)
        {
            if (!_map.Rivers_UNSAFE.ContainsKey(pos))
            {
                Debug.Log("<color=yellow>pos= </color>" + pos, this);
                return;
            }

            HashSet<DirectionHexPT> directions = MG_HexRiverFunction.ExtractRiverDirection(_map.Rivers_UNSAFE[pos].GetRiverType().Direction);
            directions.Remove(direction);
            RiverDirection riverDirectionCombined = MG_HexRiverFunction.DefineRiverDirection(directions);

            //bool hasOtherConnections = CheckIfHasRiverConnections(pos, riverDirectionCombined);

            //Debug.Log("<color=yellow>hasOtherConnections= </color>" + hasOtherConnections, this);

            PlaceRiver(pos, riverDirectionCombined, liquidType);

            //if (hasOtherConnections)
            //{
            //    PlaceRiver(pos, riverDirectionCombined, liquidType);
            //}
            //else
            //{
            //    //PlaceRiver(pos, RiverDirection.None, liquidType);
            //    RemoveRiver(pos);
            //}       
        }

        private bool CheckIfHasRiverConnections(Vector2Int pos, RiverDirection riverDir)
        {
            var neighbours = _map.GetNeighboursWithDirection(pos);
            HashSet<DirectionHexPT> directions = MG_HexRiverFunction.ExtractRiverDirection(riverDir);

            foreach (var neighbour in neighbours)
            {
                foreach (var direction in directions)
                {
                    if (direction == neighbour.Key)
                    {
                        if (_map.Rivers_UNSAFE.ContainsKey(neighbour.Value))
                        {
                            HashSet<DirectionHexPT> directionsN = MG_HexRiverFunction.ExtractRiverDirection(_map.Rivers_UNSAFE[neighbour.Value].GetDirection());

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
