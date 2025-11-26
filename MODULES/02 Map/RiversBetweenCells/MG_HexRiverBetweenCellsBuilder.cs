/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexRiverBetweenCellsBuilder.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Строитель продвинутых рек
//			    
/////////////////////////////////////////////////////////////////////////////////

using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Pathfinding;
using MG_HexGameTBS.River;

namespace MG_HexGameTBS.RiverBetweenCells
{
    public class MG_HexRiverBetweenCellsBuilder : MonoBehaviour
    {
        private static MG_HexRiverBetweenCellsBuilder _instance;
        #region Поля: Необходимые модули/компоненты
        //[PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_HexRiverBetweenCellsLibrary _hexRiverBetweenCellsLibrary;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MultiThreadPathExecuter _multiThreadPathExecuter;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [BoxGroup("Settings"), SerializeField] private bool _replaceCellType = true;
        [BoxGroup("Settings"), SerializeField] private bool _replaceBiomes = true;
        [BoxGroup("Settings"), SerializeField] private List<Map.Biome> _dryBiomeToReplaceList = new List<Biome>() { Biome.Arid, Biome.Barren, Biome.Desert, Biome.Savanna };
        [BoxGroup("Settings"), SerializeField] Map.Biome _biomeReplacer = Biome.Forest;
        [BoxGroup("Settings"), SerializeField] private int _maxDistanceReplacer = 1;
        [BoxGroup("Настройки"), Required(InfoMessageType.Error), SerializeField] private List<Map.Terrain> _bannedGroundTypes = new List<Map.Terrain> { Map.Terrain.Lake, Map.Terrain.Ocean };
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isCreatingStarted = false;

        private Vector2Int _chosenStarterPos;
        private LiquidType _chosenLiquidType;
        private Vector2Int _currentUnderMouseCellPos;
        private DirectionHexPT _chosenStarterDir = DirectionHexPT.None;
        private DirectionHexPT _closestDirToMousePos = DirectionHexPT.None;
        private (Vector2Int starterPos, DirectionHexPT starterDir, Vector2Int underMousePos, DirectionHexPT underMouseDir) _pathLastUsedParameters;// = (null, DirectionHexPT.None, null, DirectionHexPT.None);
        private Coroutine _drawCoroutine = null;
        private List<(Vector2Int, int)> _path = new List<(Vector2Int, int)>();
        private (Vector2Int, DirectionHexPT[])[] _correctedPath;
        private (Vector2Int, MG_HexRiverBetweenCellsType)[] _finalPath;
        private Vector3 _lastMousePos = new Vector3(0, 0, -1);
        private List<(Vector2Int, MG_HexCellType)> _replacedCellTypes = new List<(Vector2Int, MG_HexCellType)>();
        #endregion Поля

        #region Методы UNITY
        private void Awake()
        {
            _map = _map ?? MG_GameManager.GlobalHexMap;
            //_hexRiverBetweenCellsLibrary = _hexRiverBetweenCellsLibrary ?? MG_GameManager.HexAdvancedRiverLibrary;
            _multiThreadPathExecuter = _multiThreadPathExecuter ?? MG_GameManager.MultiThreadPathExecuter;

            if (_instance == null)
                _instance = this;
            else
                Debug.Log(("<color=red>MG_HexRiverBetweenCellsBuilder Awake(): найден лишний MG_HexRiverBetweenCellsBuilder!</color>"), this);
        }
        #endregion Методы UNITY

        #region Публичные методы

        public void GenerateRivers(List<Vector2Int> path, DirectionHexPT chosenStarterDir, DirectionHexPT closestDirToMousePos, LiquidType liquidType)
        {
            _chosenStarterPos = path.First();
            _currentUnderMouseCellPos = path.Last();
            _chosenLiquidType = liquidType;
            _chosenStarterDir = chosenStarterDir;
            _closestDirToMousePos = closestDirToMousePos;


            List<(Vector2Int, int)> fixedPath = new List<(Vector2Int, int)>();

            foreach (var item in path)
            {
                fixedPath.Add((item, 1));
            }

            _correctedPath = ProcessPath(fixedPath, _chosenStarterPos, chosenStarterDir, _currentUnderMouseCellPos, closestDirToMousePos, liquidType);
            _finalPath = ConvertPathToFinalView(_correctedPath);
            PlaceRivers(_finalPath, liquidType);
        }

        public void GenerateRivers(Vector2Int starterPosition, Vector2Int endPosition, DirectionHexPT chosenStarterDir, DirectionHexPT closestDirToMousePos, LiquidType liquidType)
        {
            _chosenStarterPos = starterPosition;
            _currentUnderMouseCellPos = endPosition;
            _chosenLiquidType = liquidType;
            _chosenStarterDir = chosenStarterDir;
            _closestDirToMousePos = closestDirToMousePos;

            List<(Vector2Int, int)> path = MG_AStarPathfinding.FindPathWithCosts_MapTools(starterPosition, endPosition, _bannedGroundTypes);
            path.Add((starterPosition, 0));

            if (path.Any() && path.Count > 1)
            {
                _correctedPath = ProcessPath(path, starterPosition, chosenStarterDir, endPosition, closestDirToMousePos, liquidType);
                _finalPath = ConvertPathToFinalView(_correctedPath);
                PlaceRivers(_finalPath, liquidType);
                //Debug.Log("<color=orange>path = </color>" + path.Count + " | _correctedPath = " + _correctedPath.Length + " | _finalPath = " + _finalPath.Length, this);
            }
            else
            {
                Debug.Log("<color=orange>MG_HexRiverBuilder GenerateRivers</color>: Путь реки получился пустым! Выбранные точки недосягаемы!", this);
            }
        }

        public void PlaceBeginPoint(Vector3 currentMousePos, LiquidType liquidType)
        {
            _isCreatingStarted = true;
            _chosenStarterPos = _map.WorldToCellPos(currentMousePos);
            _chosenStarterDir = MG_HexRiverBetweenCellsFunction.GetClosestSidePoint(currentMousePos, _chosenStarterPos);
            _chosenLiquidType = liquidType;
            _lastMousePos = new Vector3(0, 0, -1);

            //Debug.Log("<color=green>PlaceBeginPoint!</color>", this);
        }

        public void CancelPlacement()
        {
            if (_isCreatingStarted)
            {
                Debug.Log("CREATING CANCELLED!");
                _isCreatingStarted = false;
                _chosenStarterPos = new Vector2Int(-1, -1);
                _chosenStarterDir = DirectionHexPT.None;

                StopDrawing();
                ClearGhostTileMap();
            }
        }

        public void UpdateInfoForBuilder(Vector3 mousePos)
        {
            if (!_isCreatingStarted)
                return;

            _currentUnderMouseCellPos = _map.GetCellPosByWorldPos(mousePos);

            UpdateClosestDirToMousePos(mousePos, _currentUnderMouseCellPos);

            if (_lastMousePos.Equals(mousePos))
                return;

            _lastMousePos = mousePos;
            StartOrRestartPathfinding();
        }

        public void ShowPathWhenReady(LiquidType type)
        {
            if (!_isCreatingStarted)
                return;

            bool isReady = _multiThreadPathExecuter.IsReady;

            if (!isReady)
                return;

            _path = _multiThreadPathExecuter.GetResult();

            if (_path.First().Item1.Equals(_currentUnderMouseCellPos) == false)
            {
                //Debug.Log("RESTART PATH!!!!");
                StartOrRestartPathfinding();
                return;
            }

            _correctedPath = ProcessPath(_path, _chosenStarterPos, _chosenStarterDir, _currentUnderMouseCellPos, _closestDirToMousePos, type);
            _finalPath = ConvertPathToFinalView(_correctedPath);

            ShowGhostPath(_finalPath);
        }

        public void FinishPlacement(LiquidType type)
        {
            if (_isCreatingStarted)
            {
                _isCreatingStarted = false;

                ClearGhostTileMap();
                PlaceRivers(_finalPath, type);
            }
            else
            {
                Debug.Log("<color=red>PlaceEndPoint(): Создание не начиналось!</color>", this);
            }
        }

        public void PutRiver(Vector2Int pos, DirectionHexPT dir, LiquidType type)
        {
            PlaceRiver(pos, dir, type);
        }

        public void RemoveAllRivers(Vector2Int pos)
        {
            _map.RemoveAllRiversBetweenCells();
        }

        public void RemoveRiverByDir(Vector2Int pos, DirectionHexPT dir, LiquidType type)
        {
            if (type == LiquidType.None)
            {
                LiquidType[] liquidTypesArray = new LiquidType[] { LiquidType.Water, LiquidType.Toxic, LiquidType.Lava };

                foreach (var currentLiquidType in liquidTypesArray)
                {
                    if (_map.HasAnyRiverBetweenCells(pos, currentLiquidType))
                    {
                        HashSet<DirectionHexPT> dirs = MG_HexRiverBetweenCellsFunction.ExtractDirections(pos, currentLiquidType);

                        if (!dirs.Contains(dir))
                        {
                            continue;
                        }

                        dirs.Remove(dir);
                        MG_HexRiverBetweenCellsType riverType = MG_HexRiverBetweenCellsFunction.ConvertDirsToType(dirs.ToArray(), currentLiquidType);
                        PlaceRiver((pos, riverType), currentLiquidType, true);
                    }
                }
            }
            else
            {
                HashSet<DirectionHexPT> dirs = MG_HexRiverBetweenCellsFunction.ExtractDirections(pos, type);

                if (!dirs.Contains(dir))
                {
                    return;
                }

                dirs.Remove(dir);
                MG_HexRiverBetweenCellsType riverType = MG_HexRiverBetweenCellsFunction.ConvertDirsToType(dirs.ToArray(), type);
                PlaceRiver((pos, riverType), type, true);
            }
        }
        #endregion Публичные методы

        #region Личные методы
        private (Vector2Int, DirectionHexPT[])[] ProcessPath(List<(Vector2Int, int)> path, Vector2Int chosenStarterCellPos, DirectionHexPT chosenStarterDir, Vector2Int currentUnderMouseCellPos, DirectionHexPT closestDirToMousePos, LiquidType type)
        {
            if (chosenStarterDir == DirectionHexPT.None)
            {
                Debug.Log("<color=red>MG_HexRiverBetweenCellsBuilder ProcessPath: </color> DIRECTION NOT SET FOR chosenStarterDir!", this);
            }

            if (closestDirToMousePos == DirectionHexPT.None)
            {
                Debug.Log("<color=red>MG_HexRiverBetweenCellsBuilder ProcessPath: </color> DIRECTION NOT SET FOR closestDirToMousePos!", this);
            }

            (Vector2Int, DirectionHexPT[])[] result;

            if (chosenStarterCellPos == currentUnderMouseCellPos)
            {
                result = new (Vector2Int, DirectionHexPT[])[1];
                //HashSet<DirectionHexPT> dirs = _hexAdvancedRiverFunction.ExtractDirections(chosenStarterCellPos);
                HashSet<DirectionHexPT> dirs = new HashSet<DirectionHexPT>();

                if (chosenStarterDir.Equals(closestDirToMousePos))
                {
                    dirs.Add(chosenStarterDir);
                }
                else
                {
                    var cirlce = MG_HexRiverBetweenCellsFunction.GenerateCircle(_chosenStarterDir, closestDirToMousePos);
                    dirs.AddRange(cirlce);
                }

                result[0] = (chosenStarterCellPos, dirs.ToArray());

            }
            else
            {
                int i = 0;
                int size = path.Count - 1;
                Vector2Int nextCellPos;
                Vector2Int previousCellPos;
                Vector2Int currentCellPos;
                List<DirectionHexPT> cirlce;
                result = new (Vector2Int, DirectionHexPT[])[path.Count];

                foreach (var tuple in path)
                {
                    currentCellPos = tuple.Item1;
                    if (i == 0)
                    {
                        nextCellPos = path[1].Item1;
                        DirectionHexPT dirN = _map.GetDirectionOfNeighbour(currentCellPos, nextCellPos);
                        cirlce = MG_HexRiverBetweenCellsFunction.GenerateCircle(closestDirToMousePos, dirN);
                    }
                    else if (i == size)
                    {
                        previousCellPos = path[i - 1].Item1;
                        DirectionHexPT dirN = _map.GetDirectionOfNeighbour(currentCellPos, previousCellPos);
                        cirlce = MG_HexRiverBetweenCellsFunction.GenerateCircle(dirN, _chosenStarterDir);
                    }
                    else
                    {
                        nextCellPos = path[i + 1].Item1;
                        previousCellPos = path[i - 1].Item1;
                        DirectionHexPT dirN_p = _map.GetDirectionOfNeighbour(currentCellPos, previousCellPos);
                        DirectionHexPT dirN_n = _map.GetDirectionOfNeighbour(currentCellPos, nextCellPos);

                        cirlce = MG_HexRiverBetweenCellsFunction.GenerateCircle(dirN_p, dirN_n);
                    }

                    result[i] = (currentCellPos, cirlce.ToArray());
                    i++;
                };

                if (result.Length > 2)
                    RemoveSticks(result);
                else if (result.Length == 2)
                    RemoveSticks_ShortPath(result);
                else
                    Debug.Log("<color=red>MG_HexRiverBetweenCellsBuilder ProcessPath: Error path is empty!</color>", this);
            }

            RemoveRiversOnWater(result);
            AddExistingRivers(result, type);
            return result;
        }

        private (Vector2Int, MG_HexRiverBetweenCellsType)[] ConvertPathToFinalView((Vector2Int, DirectionHexPT[])[] correctedPath_V2)
        {

            int lenght = correctedPath_V2.Length;
            (Vector2Int, MG_HexRiverBetweenCellsType)[] result = new (Vector2Int, MG_HexRiverBetweenCellsType)[lenght];

            for (int i = 0; i < lenght; i++)
            {
                Vector2Int pos = correctedPath_V2[i].Item1;
                DirectionHexPT[] dirs = correctedPath_V2[i].Item2;

                MG_HexRiverBetweenCellsType type = MG_HexRiverBetweenCellsFunction.ConvertDirsToType(dirs, _chosenLiquidType);

                result[i] = (pos, type);
            }
            return result;
        }

        private void StartOrRestartPathfinding()
        {

            ///MG_Faction currentSide = MG_GameManager.TurnManager.GetCurrentFactionTurn();
            ///if (currentSide.IsCellDiscovered(_currentUnderMousePos))
            ///{
            MG_HexCellType cellType = _map.GetCellType(_currentUnderMouseCellPos);
            if (_bannedGroundTypes.Contains(cellType.Terrain) == false)
            {
                if (
                    _chosenStarterPos != _pathLastUsedParameters.Item1 ||
                    _chosenStarterDir != _pathLastUsedParameters.Item2 ||
                    _currentUnderMouseCellPos != _pathLastUsedParameters.Item3 ||
                    _closestDirToMousePos != _pathLastUsedParameters.Item4
                    )
                {
                    bool isRunning = _multiThreadPathExecuter.IsRunning;
                    if (isRunning == false)
                    {
                        _pathLastUsedParameters = (_chosenStarterPos, _chosenStarterDir, _currentUnderMouseCellPos, _closestDirToMousePos);
                        StopDrawing();
                        ClearGhostTileMap();
                        _multiThreadPathExecuter.Execute(_chosenStarterPos, _currentUnderMouseCellPos, _bannedGroundTypes);
                    }
                }
            }
            ///}         
        }

        private void PlaceRivers((Vector2Int, MG_HexRiverBetweenCellsType)[] path, LiquidType type)
        {
            if (path.Any())
            {
                for (int i = 0; i < path.Length; i++)
                {
                    PlaceRiver(path[i], type, true);
                }

                if (_replaceBiomes)
                {
                    FixRiverTailBiome(path[0].Item1);///---Исправить биом на хвостиках реки 
                    FixRiverTailBiome(path[path.Length - 1].Item1);///---Исправить биом на хвостиках реки 
                }
            }
            else
            {
                Debug.LogError("MG_HexRiverBetweenCellsBuilder CreateRivers(): Пустой путь!");
            }

        }

        private void PlaceRiver(Vector2Int pos, DirectionHexPT dir, LiquidType type)
        {

            HashSet<DirectionHexPT> dirs = MG_HexRiverBetweenCellsFunction.ExtractDirections(pos, type);
            if (dirs.Contains(dir))
            {
                return;
            }
            else
            {
                dirs.Add(dir);
                MG_HexRiverBetweenCellsType riverType = MG_HexRiverBetweenCellsFunction.ConvertDirsToType(dirs.ToArray(), type);
                PlaceRiver((pos, riverType), type, true);
            }
        }

        private void PlaceRiver((Vector2Int, MG_HexRiverBetweenCellsType) tuple, LiquidType type, bool mirrored)
        {
            Vector2Int pos = tuple.Item1;
            MG_HexRiverBetweenCellsType riverType = tuple.Item2;

            MG_HexRiverBetweenCellsData riverData;
            if (_map.HasAnyRiverBetweenCells(pos, type))
            {
                riverData = _map.GetRiversBetweenCellsData(pos, type);
                riverData.SetType(riverType);
            }
            else
            {
                ///riverData = new MG_HexRiverBetweenCellsData(pos, riverType);
                new MG_HexRiverBetweenCellsData(pos, riverType);///Автоматически занесется в базу данных!
            }

            //Vector2Int posN_confirmed = new Vector2Int(-9999, -9999);

            if (mirrored)
            {
                HashSet<DirectionHexPT> dirs = MG_HexRiverBetweenCellsFunction.ExtractDirections(pos, type);

                foreach (var dir in dirs)
                {
                    Vector2Int posN = _map.GetNeighbourByDirection(pos, dir);

                    if (posN != null)
                    {
                        DirectionHexPT dirReversed = MG_Direction.ReverseDir(dir);
                        HashSet<DirectionHexPT> dirsN = MG_HexRiverBetweenCellsFunction.ExtractDirections(posN, type);

                        if (dirsN.Contains(dirReversed))
                            continue;

                        dirsN.Add(dirReversed);
                        MG_HexRiverBetweenCellsType riverTypeN = MG_HexRiverBetweenCellsFunction.ConvertDirsToType(dirsN.ToArray(), _chosenLiquidType);
                        PlaceRiver((posN, riverTypeN), type, false);
                        //posN_confirmed = posN;

                        //break;///<----
                    }
                }
            }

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
                ReplaceBiomes(pos, _maxDistanceReplacer);

                ///---Исправить биом на хвостиках реки 
                /**
                if (mirrored && posN_confirmed != new Vector2Int(-9999, -9999))
                {
                    IReadOnlyCollection<Vector2Int> neighbours = _map.GetHexCellNeighborsPositions(pos);
                    IReadOnlyCollection<Vector2Int> neighboursN = _map.GetHexCellNeighborsPositions(posN_confirmed);
                    var commonNeighbours = neighbours.Intersect(neighboursN).ToList();
                    foreach (var posN in commonNeighbours)
                    {
                        ReplaceBiomes(posN, _maxDistanceReplacer - 1);
                    }
                }
                **/
                ///---Исправить биом на хвостиках реки
            }
        }

        private void ReplaceBiomes(Vector2Int pos, int iterationCount = 0)
        {
            var cellType = _map.GetCellType(pos);
            var terrain = cellType.Terrain;
            var biome = cellType.BiomeType;
            var feature = cellType.Feature;

            // Логика для каждого типа жидкости
            switch (_chosenLiquidType)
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

        private void StopDrawing()
        {
            if (_drawCoroutine != null)
                StopCoroutine(_drawCoroutine);
        }

        private void UpdateClosestDirToMousePos(Vector3 currentMousePos, Vector2Int currentCell)
        {
            _closestDirToMousePos = MG_HexRiverBetweenCellsFunction.GetClosestSidePoint(currentMousePos, currentCell);
        }

        private void RemoveRiversOnWater((Vector2Int, DirectionHexPT[])[] result)
        {
            if (result.Any() == false)
                return;

            for (int i = 0; i < result.Length; i++)
            {
                var pos = result[i].Item1;
                var dirs = result[i].Item2;
                if (dirs.Any())
                {
                    List<DirectionHexPT> newDirs = dirs.ToList();
                    foreach (var dir in dirs)
                    {
                        if (IsPlacingOnWater(pos, dir))
                            newDirs.Remove(dir);
                    }
                    result[i] = (pos, newDirs.ToArray());
                }
            }

        }

        private void AddExistingRivers((Vector2Int, DirectionHexPT[])[] path, LiquidType type)
        {
            for (int i = 0; i < path.Length; i++)
            {
                var currentPos = path[i].Item1;
                DirectionHexPT[] dirs = path[i].Item2;
                HashSet<DirectionHexPT> dirsExists = MG_HexRiverBetweenCellsFunction.ExtractDirections(currentPos, type);
                dirsExists.AddRange(dirs);
                path[i] = (currentPos, dirsExists.ToArray());
            }
        }

        private void RemoveSticks((Vector2Int, DirectionHexPT[])[] path)
        {
            int size = path.Length - 1;
            /////---BEGIN УДАЛЯЕМ НЕНУЖНУЮ РЕКУ МЕЖДУ КЛЕТКАМИ
            for (int i = 0; i < path.Length; i++)
            {
                var currentCell = path[i].Item1;
                DirectionHexPT[] dirs = path[i].Item2;

                if (i != 0 && i != size)
                {
                    //MG_Debug.ClearLog();

                    HashSet<DirectionHexPT> updatedList;

                    DirectionHexPT[] dirs_next = path[i + 1].Item2;
                    if (dirs_next.Length > 1 && dirs.Length > 1)
                    {
                        var nextCell = path[i + 1].Item1;

                        DirectionHexPT dirBetween_next = dirs.Last(); //currentPos.GetDirectionOfNeighbour(nextCell);// == dirs[LAST]
                        DirectionHexPT dirBetween_N_forNext = dirs_next[0];

                        DirectionHexPT dirStick_next = dirs[dirs.Length - 2];
                        DirectionHexPT dirStick_N_forNext = dirs_next[1];

                        //if (currentPos.GetDirectionOfNeighbour(nextCell).Equals(dirBetween_next) == false)
                        //    Debug.LogError("MG ERROR 1!!! " + currentPos.GetDirectionOfNeighbour(nextCell) + " VS " + dirBetween_next + " i= " + i + " currentPos= " + currentPos.Pos + " dirs = " + string.Join(", ", dirs));

                        //if (dirBetween_next.Equals(dirBetween_N_forNext) == false)
                        //    Debug.LogError("MG ERROR 3!!! " + dirBetween_next + " VS " + dirBetween_N_forNext + " i= " + i);

                        //Debug.Log(" currentPos= " + currentPos.Pos + " CellBetween= " + dirBetween_next + " dirStick= " + dirStick_next + " dirs = " + string.Join(", ", dirs));
                        //Debug.Log(" nextCell= " + nextCell.Pos + " CellBetween= " + dirBetween_N_forNext + " dirStick= " + dirStick_N_forNext + " dirs = " + string.Join(", ", dirs_next));

                        if (MG_HexRiverBetweenCellsFunction.IsInRuleBook(dirBetween_next, dirStick_next, dirStick_N_forNext))
                        {
                            //Debug.Log("DELETED! dirBetween_next - " + dirBetween_next + " dirBetween_N_forNext - " + dirBetween_N_forNext);
                            updatedList = dirs_next.ToHashSet();
                            updatedList.Remove(dirBetween_N_forNext);
                            dirs_next = updatedList.ToArray();
                            path[i + 1] = (nextCell, dirs_next);

                            updatedList = dirs.ToHashSet();
                            updatedList.Remove(dirBetween_next);
                            dirs = updatedList.ToArray();
                            path[i] = (currentCell, dirs);
                        }
                    }

                    //Debug.Log("--------------------------------");

                    DirectionHexPT[] dirs_previous = path[i - 1].Item2;
                    if (dirs_previous.Length > 1 && dirs.Length > 1)
                    {
                        var previousPos = path[i - 1].Item1;

                        DirectionHexPT dirBetween_previous = dirs[0]; //currentPos.GetDirectionOfNeighbour(previousPos);// == dirs[0]
                        DirectionHexPT dirBetween_N_forPrevious = dirs_previous.Last();

                        DirectionHexPT dirStick_previous;
                        if (dirs.Length > 1)
                            dirStick_previous = dirs[1];
                        else
                            dirStick_previous = dirs[0];

                        DirectionHexPT dirStick_N_forPrevious = dirs_previous[dirs_previous.Length - 2];

                        //if (currentPos.GetDirectionOfNeighbour(previousPos).Equals(dirBetween_previous) == false)
                        //    Debug.LogError("MG ERROR 2!!! " + currentPos.GetDirectionOfNeighbour(previousPos) + " VS " + dirBetween_previous + " i= " + i + " currentPos= " + currentPos.Pos + " dirs = " + string.Join(", ", dirs));

                        //if (dirBetween_previous.Equals(dirBetween_N_forPrevious) == false)
                        //    Debug.LogError("MG ERROR 4!!! " + dirBetween_previous + " VS " + dirBetween_N_forPrevious + " i= " + i);

                        //Debug.Log(" currentPos= " + currentPos.Pos + " CellBetween= " + dirBetween_previous + " dirStick= " + dirStick_previous + " dirs = " + string.Join(", ", dirs));
                        //Debug.Log(" previousPos= " + previousPos.Pos + " CellBetween= " + dirBetween_N_forPrevious + " dirStick= " + dirStick_N_forPrevious + " dirs = " + string.Join(", ", dirs_previous));

                        if (MG_HexRiverBetweenCellsFunction.IsInRuleBook(dirBetween_previous, dirStick_previous, dirStick_N_forPrevious))
                        {
                            //Debug.Log("DELETED! dirBetween_previous - " + dirBetween_previous + " dirBetween_N_forPrevious - " + dirBetween_N_forPrevious);
                            updatedList = dirs_previous.ToHashSet();
                            updatedList.Remove(dirBetween_N_forPrevious);
                            dirs_previous = updatedList.ToArray();
                            path[i - 1] = (previousPos, dirs_previous);

                            updatedList = dirs.ToHashSet();
                            updatedList.Remove(dirBetween_previous);
                            dirs = updatedList.ToArray();
                            path[i] = (currentCell, dirs);
                        }
                    }
                }
            }
            /////---END УДАЛЯЕМ НЕНУЖНУЮ РЕКУ МЕЖДУ КЛЕТКАМИ
        }

        private void RemoveSticks_ShortPath((Vector2Int, DirectionHexPT[])[] path)
        {
            var currentCell = path[0].Item1;
            DirectionHexPT[] dirs = path[0].Item2;

            HashSet<DirectionHexPT> updatedList;

            DirectionHexPT[] dirs_next = path[1].Item2;
            if (dirs_next.Length > 1 && dirs.Length > 1)
            {
                var nextCell = path[1].Item1;

                DirectionHexPT dirBetween_next = dirs.Last();
                DirectionHexPT dirBetween_N_forNext = dirs_next[0];

                DirectionHexPT dirStick_next = dirs[dirs.Length - 2];
                DirectionHexPT dirStick_N_forNext = dirs_next[1];

                //if (currentPos.GetDirectionOfNeighbour(nextCell).Equals(dirBetween_next) == false)
                //    Debug.LogError("MG ERROR 1!!! " + currentPos.GetDirectionOfNeighbour(nextCell) + " VS " + dirBetween_next + " currentPos= " + currentPos.Pos + " dirs = " + string.Join(", ", dirs));

                //if (dirBetween_next.Equals(dirBetween_N_forNext) == false)
                //    Debug.LogError("MG ERROR 3!!! " + dirBetween_next + " VS " + dirBetween_N_forNext);

                //Debug.Log(" currentPos= " + currentPos.Pos + " CellBetween= " + dirBetween_next + " dirStick= " + dirStick_next + " dirs = " + string.Join(", ", dirs));
                //Debug.Log(" nextCell= " + nextCell.Pos + " CellBetween= " + dirBetween_N_forNext + " dirStick= " + dirStick_N_forNext + " dirs = " + string.Join(", ", dirs_next));

                if (MG_HexRiverBetweenCellsFunction.IsInRuleBook(dirBetween_next, dirStick_next, dirStick_N_forNext))
                {
                    //Debug.Log("DELETED! dirBetween_next - " + dirBetween_next + " dirBetween_N_forNext - " + dirBetween_N_forNext);
                    updatedList = dirs_next.ToHashSet();
                    updatedList.Remove(dirBetween_N_forNext);
                    dirs_next = updatedList.ToArray();
                    path[1] = (nextCell, dirs_next);

                    updatedList = dirs.ToHashSet();
                    updatedList.Remove(dirBetween_next);
                    dirs = updatedList.ToArray();
                    path[0] = (currentCell, dirs);
                }
            }
        }

        private void ShowGhostPath((Vector2Int, MG_HexRiverBetweenCellsType)[] finalPath)
        {
            _drawCoroutine = StartCoroutine(DrawGhostRivers(finalPath));
        }

        private IEnumerator DrawGhostRivers((Vector2Int, MG_HexRiverBetweenCellsType)[] path)
        {
            //yield return new WaitForSeconds(.1f);
            if (path.Any())
            {
                foreach (var tuple in path.ToArray())
                {
                    DrawGhostRiver(tuple.Item2, tuple.Item1);

                    ///---Begin DRAW FOR NEIGHBOURS
                    var extractedDirs = MG_HexRiverBetweenCellsFunction.ExtractDirections(tuple.Item2.Direction);
                    foreach (var dir in extractedDirs)
                    {
                        var posN = _map.GetNeighbourByDirection(tuple.Item1, dir);
                        var dir_Inversed = MG_Direction.ReverseDir(dir);

                        HashSet<DirectionHexPT> extractedDirsN = new HashSet<DirectionHexPT>();

                        var path_temp = path.ToList();

                        foreach (var tuple2 in path.ToArray())
                        {
                            if (posN == tuple2.Item1)
                            {
                                extractedDirsN = MG_HexRiverBetweenCellsFunction.ExtractDirections(tuple2.Item2.Direction);
                                path_temp.Remove(tuple2);

                                break;
                            }
                        }

                        extractedDirsN.Add(dir_Inversed);

                        MG_HexRiverBetweenCellsType riverTypeN = MG_HexRiverBetweenCellsFunction.ConvertDirsToType(extractedDirsN.ToArray(), _chosenLiquidType);

                        path_temp.Add((posN, riverTypeN));
                        path = path_temp.ToArray();

                        DrawGhostRiver(riverTypeN, posN);
                    }
                    ///---End DRAW FOR NEIGHBOURS

                    //-----------yield return 0f;
                }
                //yield break;
            }
            yield break;
        }

        private void DrawGhostRiver(MG_HexRiverBetweenCellsType riverType, Vector2Int pos)
        {
            //Debug.Log("DrawGhostRiver pos= " + pos + " id= " + riverType.Id);
            _map.GhostTileMap1.SetTile((Vector3Int)pos, riverType.Tile);//устанавливаем тайл
            _map.GhostTileMap1.SetTileFlags((Vector3Int)pos, TileFlags.None);//сбрасываем флаги тайла
        }


        private bool IsPlacingOnWater(Vector2Int pos, DirectionHexPT dir)
        {
            var cellType = _map.GetCellType(pos);

            bool isOnWater = cellType.Terrain == Map.Terrain.Lake || cellType.Terrain == Map.Terrain.Ocean;
            if (isOnWater == false)
            {
                var cellN = _map.GetNeighbourByDirection(pos, dir);
                if (_map.IsValidCell(cellN))
                {
                    var cellTypeN = _map.GetCellType(cellN);
                    isOnWater = cellTypeN.Terrain == Map.Terrain.Lake || cellTypeN.Terrain == Map.Terrain.Ocean;
                }
            }

            return isOnWater;
        }


        private void ClearGhostTileMap()
        {
            _map.GhostTileMap1.ClearAllTiles();
        }


        private void FixRiverTailBiome(Vector2Int pos)
        {
            ///---Исправить биом на хвостиках реки 
            HashSet<DirectionHexPT> dirs = MG_HexRiverBetweenCellsFunction.ExtractDirections(pos, _chosenLiquidType);
            foreach (var dir in dirs)
            {
                Vector2Int posN = _map.GetNeighbourByDirection(pos, dir);

                if (posN != null)
                {
                    IReadOnlyCollection<Vector2Int> neighbours = _map.GetHexCellNeighborsPositions(pos);
                    IReadOnlyCollection<Vector2Int> neighboursN = _map.GetHexCellNeighborsPositions(posN);
                    var commonNeighbours = neighbours.Intersect(neighboursN).ToList();
                    foreach (var posNN in commonNeighbours)
                    {
                        ReplaceBiomes(posNN, _maxDistanceReplacer + 1);
                    }
                }
            }
            ///---Исправить биом на хвостиках реки
        }
        #endregion Личные методы   

        [Button]
        private void TEST()
        {
            //Vector2Int pos = _finalMap.GetCellData(new Vector3Int(1, 1, 0));
            //Vector2Int cellN = _finalMap.GetCellData(new Vector3Int(2, 2, 0));
            //--ConnectAdvancedRiversInsideCell(pos, DirectionHexPT.SW, pos.AdvancedRiverData.GetRiverBetweenCellsType(), cellN);
        }
    }
}
