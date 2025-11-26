using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.Pathfinding;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityRandom = UnityEngine.Random;

namespace MG_HexGameTBS.EarthquakeTrench
{
    public class MG_HexEarthquakeTrenchBuilder : MonoBehaviour
    {
        private static MG_HexEarthquakeTrenchBuilder _instance;

        #region Поля: Необходимые модули/компоненты
        //[PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_HexEarthquakeTrenchLibrary _HexEarthquakeTrenchLibrary;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MultiThreadPathExecuter _multiThreadPathExecuter;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [BoxGroup("Настройки"), Required(InfoMessageType.Error), SerializeField] private List<Map.Terrain> _bannedGroundTypes = new List<Map.Terrain> { Map.Terrain.Lake, Map.Terrain.Ocean };
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isCreatingStarted = false;

        private Vector2Int _chosenStarterPos;
        private Vector2Int _currentUnderMouseCellPos;
        private DirectionHexPT _chosenStarterDir = DirectionHexPT.None;
        private DirectionHexPT _closestDirToMousePos = DirectionHexPT.None;
        private (Vector2Int starterPos, DirectionHexPT starterDir, Vector2Int underMousePos, DirectionHexPT underMouseDir) _pathLastUsedParameters;// = (null, DirectionHexPT.None, null, DirectionHexPT.None);
        private Coroutine _drawCoroutine = null;
        private List<(Vector2Int, int)> _path = new List<(Vector2Int, int)>();
        private (Vector2Int, DirectionHexPT[])[] _correctedPath;
        private (Vector2Int, MG_HexEarthquakeTrenchType)[] _finalPath;
        private Vector3 _lastMousePos = new Vector3(0, 0, -1);
        #endregion Поля

        #region Методы UNITY
        private void Awake()
        {
            _map = _map ?? MG_GameManager.GlobalHexMap;
            //_HexEarthquakeTrenchLibrary = _HexEarthquakeTrenchLibrary ?? MG_GameManager.HexAdvancedEarthquakeTrenchLibrary;
            _multiThreadPathExecuter = _multiThreadPathExecuter ?? MG_GameManager.MultiThreadPathExecuter;

            if (_instance == null)
                _instance = this;
            else
                Debug.Log(("<color=red>MG_HexEarthquakeTrenchBuilder Awake(): найден лишний MG_HexEarthquakeTrenchBuilder!</color>"), this);
        }
        #endregion Методы UNITY

        #region Публичные методы

        public void GenerateEarthquakeTrench(List<Vector2Int> path, DirectionHexPT chosenStarterDir, DirectionHexPT closestDirToMousePos)
        {
            _chosenStarterPos = path.First();
            _currentUnderMouseCellPos = path.Last();
            _chosenStarterDir = chosenStarterDir;
            _closestDirToMousePos = closestDirToMousePos;

            List<(Vector2Int, int)> fixedPath = new List<(Vector2Int, int)>();

            foreach (var item in path)
            {
                fixedPath.Add((item, 1));
            }

            _correctedPath = ProcessPath(fixedPath, _chosenStarterPos, chosenStarterDir, _currentUnderMouseCellPos, closestDirToMousePos);
            _finalPath = ConvertPathToFinalView(_correctedPath);
            PlaceEarthquakeTrench(_finalPath);
        }

        public void GenerateEarthquakeTrench(Vector2Int starterPosition, Vector2Int endPosition, DirectionHexPT chosenStarterDir, DirectionHexPT closestDirToMousePos)
        {
            _chosenStarterPos = starterPosition;
            _currentUnderMouseCellPos = endPosition;
            _chosenStarterDir = chosenStarterDir;
            _closestDirToMousePos = closestDirToMousePos;

            List<(Vector2Int, int)> path = MG_AStarPathfinding.FindPathWithCosts_MapTools(starterPosition, endPosition, _bannedGroundTypes);
            path.Add((starterPosition, 0));

            if (path.Any() && path.Count > 1)
            {
                _correctedPath = ProcessPath(path, starterPosition, chosenStarterDir, endPosition, closestDirToMousePos);
                _finalPath = ConvertPathToFinalView(_correctedPath);
                PlaceEarthquakeTrench(_finalPath);
                //Debug.Log("<color=orange>path = </color>" + path.Count + " | _correctedPath = " + _correctedPath.Length + " | _finalPath = " + _finalPath.Length, this);
            }
            else
            {
                Debug.Log("<color=orange>MG_HexEarthquakeTrenchBuilder GenerateEarthquakeTrench</color>: Путь реки получился пустым! Выбранные точки недосягаемы!", this);
            }
        }

        public void PlaceBeginPoint(Vector3 currentMousePos)
        {
            _isCreatingStarted = true;
            _chosenStarterPos = _map.WorldToCellPos(currentMousePos);
            _chosenStarterDir = MG_HexEarthquakeTrenchFunction.GetClosestSidePoint(currentMousePos, _chosenStarterPos);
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

        public void ShowPathWhenReady()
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

            _correctedPath = ProcessPath(_path, _chosenStarterPos, _chosenStarterDir, _currentUnderMouseCellPos, _closestDirToMousePos);
            _finalPath = ConvertPathToFinalView(_correctedPath);

            ShowGhostPath(_finalPath);
        }

        public void FinishPlacement()
        {
            if (_isCreatingStarted)
            {
                _isCreatingStarted = false;

                ClearGhostTileMap();
                PlaceEarthquakeTrench(_finalPath);
            }
            else
            {
                Debug.Log("<color=red>PlaceEndPoint(): Создание не начиналось!</color>", this);
            }
        }

        public void PutEarthquakeTrench(Vector2Int pos, DirectionHexPT dir)
        {
            PlaceEarthquakeTrench(pos, dir);
        }

        public void RemoveAllEarthquakeTrench(Vector2Int pos)
        {
            _map.RemoveAllEarthquakeTrench();
        }

        public void RemoveEarthquakeTrenchByDir(Vector2Int pos, DirectionHexPT dir)
        {
            HashSet<DirectionHexPT> dirs = MG_HexEarthquakeTrenchFunction.ExtractDirections(pos);

            if (!dirs.Contains(dir))
            {
                return;
            }

            dirs.Remove(dir);
            MG_HexEarthquakeTrenchType EarthquakeTrenchType = MG_HexEarthquakeTrenchFunction.ConvertDirsToType(dirs.ToArray());
            PlaceEarthquakeTrench((pos, EarthquakeTrenchType), true);
        }
        #endregion Публичные методы

        #region Личные методы
        private (Vector2Int, DirectionHexPT[])[] ProcessPath(List<(Vector2Int, int)> path, Vector2Int chosenStarterCellPos, DirectionHexPT chosenStarterDir, Vector2Int currentUnderMouseCellPos, DirectionHexPT closestDirToMousePos)
        {
            if (chosenStarterDir == DirectionHexPT.None)
            {
                Debug.Log("<color=red>MG_HexEarthquakeTrenchBuilder ProcessPath: </color> DIRECTION NOT SET FOR chosenStarterDir!", this);
            }

            if (closestDirToMousePos == DirectionHexPT.None)
            {
                Debug.Log("<color=red>MG_HexEarthquakeTrenchBuilder ProcessPath: </color> DIRECTION NOT SET FOR closestDirToMousePos!", this);
            }

            (Vector2Int, DirectionHexPT[])[] result;

            if (chosenStarterCellPos == currentUnderMouseCellPos)
            {
                result = new (Vector2Int, DirectionHexPT[])[1];
                //HashSet<DirectionHexPT> dirs = _hexAdvancedEarthquakeTrenchFunction.ExtractDirections(chosenStarterCellPos);
                HashSet<DirectionHexPT> dirs = new HashSet<DirectionHexPT>();

                if (chosenStarterDir.Equals(closestDirToMousePos))
                {
                    dirs.Add(chosenStarterDir);
                }
                else
                {
                    var cirlce = MG_HexEarthquakeTrenchFunction.GenerateCircle(_chosenStarterDir, closestDirToMousePos);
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
                        cirlce = MG_HexEarthquakeTrenchFunction.GenerateCircle(closestDirToMousePos, dirN);
                    }
                    else if (i == size)
                    {
                        previousCellPos = path[i - 1].Item1;
                        DirectionHexPT dirN = _map.GetDirectionOfNeighbour(currentCellPos, previousCellPos);
                        cirlce = MG_HexEarthquakeTrenchFunction.GenerateCircle(dirN, _chosenStarterDir);
                    }
                    else
                    {
                        nextCellPos = path[i + 1].Item1;
                        previousCellPos = path[i - 1].Item1;
                        DirectionHexPT dirN_p = _map.GetDirectionOfNeighbour(currentCellPos, previousCellPos);
                        DirectionHexPT dirN_n = _map.GetDirectionOfNeighbour(currentCellPos, nextCellPos);

                        cirlce = MG_HexEarthquakeTrenchFunction.GenerateCircle(dirN_p, dirN_n);
                    }

                    result[i] = (currentCellPos, cirlce.ToArray());
                    i++;
                };

                if (result.Length > 2)
                    RemoveSticks(result);
                else if (result.Length == 2)
                    RemoveSticks_ShortPath(result);
                else
                    Debug.Log("<color=red>MG_HexEarthquakeTrenchBuilder ProcessPath: Error path is empty!</color>", this);
            }

            RemoveEarthquakeTrenchOnWater(result);
            AddExistingEarthquakeTrench(result);
            return result;
        }

        private (Vector2Int, MG_HexEarthquakeTrenchType)[] ConvertPathToFinalView((Vector2Int, DirectionHexPT[])[] correctedPath_V2)
        {

            int lenght = correctedPath_V2.Length;
            (Vector2Int, MG_HexEarthquakeTrenchType)[] result = new (Vector2Int, MG_HexEarthquakeTrenchType)[lenght];

            for (int i = 0; i < lenght; i++)
            {
                Vector2Int pos = correctedPath_V2[i].Item1;
                DirectionHexPT[] dirs = correctedPath_V2[i].Item2;

                MG_HexEarthquakeTrenchType type = MG_HexEarthquakeTrenchFunction.ConvertDirsToType(dirs);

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

        private void PlaceEarthquakeTrench((Vector2Int, MG_HexEarthquakeTrenchType)[] path)
        {
            if (path.Any())
            {
                for (int i = 0; i < path.Length; i++)
                {
                    PlaceEarthquakeTrench(path[i], true);
                }
            }
            else
            {
                Debug.LogError("MG_HexEarthquakeTrenchBuilder CreateEarthquakeTrench(): Пустой путь!");
            }

        }

        private void PlaceEarthquakeTrench(Vector2Int pos, DirectionHexPT dir)
        {

            HashSet<DirectionHexPT> dirs = MG_HexEarthquakeTrenchFunction.ExtractDirections(pos);
            if (dirs.Contains(dir))
            {
                return;
            }
            else
            {
                dirs.Add(dir);
                MG_HexEarthquakeTrenchType EarthquakeTrenchType = MG_HexEarthquakeTrenchFunction.ConvertDirsToType(dirs.ToArray());
                PlaceEarthquakeTrench((pos, EarthquakeTrenchType), true);
            }
        }

        private void PlaceEarthquakeTrench((Vector2Int, MG_HexEarthquakeTrenchType) tuple, bool mirrored)
        {
            Vector2Int pos = tuple.Item1;
            MG_HexEarthquakeTrenchType EarthquakeTrenchType = tuple.Item2;

            MG_HexEarthquakeTrenchData EarthquakeTrenchData;
            if (_map.HasAnyEarthquakeTrench(pos))
            {
                EarthquakeTrenchData = _map.GetEarthquakeTrenchData(pos);
                EarthquakeTrenchData.SetType(EarthquakeTrenchType);
            }
            else
            {
                ///EarthquakeTrenchData = new MG_HexEarthquakeTrenchData(pos, EarthquakeTrenchType);
                new MG_HexEarthquakeTrenchData(pos, EarthquakeTrenchType);///Автоматически занесется в базу данных!
            }

            if (mirrored)
            {
                HashSet<DirectionHexPT> dirs = MG_HexEarthquakeTrenchFunction.ExtractDirections(pos);
                //HashSet<DirectionHexPT> dirs = MG_HexEarthquakeTrenchFunction.ExtractDirections(EarthquakeTrenchType.Direction);

                foreach (var dir in dirs)
                {
                    Vector2Int posN = _map.GetNeighbourByDirection(pos, dir);

                    if (posN != null)
                    {
                        DirectionHexPT dirReversed = MG_Direction.ReverseDir(dir);
                        HashSet<DirectionHexPT> dirsN = MG_HexEarthquakeTrenchFunction.ExtractDirections(posN);

                        if (dirsN.Contains(dirReversed))
                            continue;

                        dirsN.Add(dirReversed);
                        MG_HexEarthquakeTrenchType EarthquakeTrenchTypeN = MG_HexEarthquakeTrenchFunction.ConvertDirsToType(dirsN.ToArray());
                        PlaceEarthquakeTrench((posN, EarthquakeTrenchTypeN), false);
                    }
                }
            }
        }

        private void StopDrawing()
        {
            if (_drawCoroutine != null)
                StopCoroutine(_drawCoroutine);
        }

        private void UpdateClosestDirToMousePos(Vector3 currentMousePos, Vector2Int currentCell)
        {
            _closestDirToMousePos = MG_HexEarthquakeTrenchFunction.GetClosestSidePoint(currentMousePos, currentCell);
        }

        private void RemoveEarthquakeTrenchOnWater((Vector2Int, DirectionHexPT[])[] result)
        {
            /**
            if (result.Any() == false)
                return;

            for (int i = 0; i < result.Length; i++)
            {
                var cell = result[i].Item1;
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
            **/
        }

        private void AddExistingEarthquakeTrench((Vector2Int, DirectionHexPT[])[] path)
        {
            for (int i = 0; i < path.Length; i++)
            {
                var currentPos = path[i].Item1;
                DirectionHexPT[] dirs = path[i].Item2;
                HashSet<DirectionHexPT> dirsExists = MG_HexEarthquakeTrenchFunction.ExtractDirections(currentPos);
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

                        if (MG_HexEarthquakeTrenchFunction.IsInRuleBook(dirBetween_next, dirStick_next, dirStick_N_forNext))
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

                        if (MG_HexEarthquakeTrenchFunction.IsInRuleBook(dirBetween_previous, dirStick_previous, dirStick_N_forPrevious))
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

                if (MG_HexEarthquakeTrenchFunction.IsInRuleBook(dirBetween_next, dirStick_next, dirStick_N_forNext))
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

        private void ShowGhostPath((Vector2Int, MG_HexEarthquakeTrenchType)[] finalPath)
        {
            _drawCoroutine = StartCoroutine(DrawGhostEarthquakeTrench(finalPath));
        }

        private IEnumerator DrawGhostEarthquakeTrench((Vector2Int, MG_HexEarthquakeTrenchType)[] path)
        {
            //yield return new WaitForSeconds(.1f);
            if (path.Any())
            {
                foreach (var tuple in path.ToArray())
                {
                    DrawGhostEarthquakeTrench(tuple.Item2, tuple.Item1);

                    ///---Begin DRAW FOR NEIGHBOURS
                    var extractedDirs = MG_HexEarthquakeTrenchFunction.ExtractDirections(tuple.Item2.Direction);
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
                                extractedDirsN = MG_HexEarthquakeTrenchFunction.ExtractDirections(tuple2.Item2.Direction);
                                path_temp.Remove(tuple2);

                                break;
                            }
                        }

                        extractedDirsN.Add(dir_Inversed);

                        MG_HexEarthquakeTrenchType EarthquakeTrenchTypeN = MG_HexEarthquakeTrenchFunction.ConvertDirsToType(extractedDirsN.ToArray());

                        path_temp.Add((posN, EarthquakeTrenchTypeN));
                        path = path_temp.ToArray();

                        DrawGhostEarthquakeTrench(EarthquakeTrenchTypeN, posN);
                    }
                    ///---End DRAW FOR NEIGHBOURS

                    //-----------yield return 0f;
                }
                //yield break;
            }
            yield break;
        }

        private void DrawGhostEarthquakeTrench(MG_HexEarthquakeTrenchType EarthquakeTrenchType, Vector2Int pos)
        {
            //Debug.Log("DrawGhostEarthquakeTrench pos= " + pos + " id= " + EarthquakeTrenchType.Id);
            _map.GhostTileMap1.SetTile((Vector3Int)pos, EarthquakeTrenchType.Tile);//устанавливаем тайл
            _map.GhostTileMap1.SetTileFlags((Vector3Int)pos, TileFlags.None);//сбрасываем флаги тайла
        }

        /**
        private bool IsPlacingOnWater(Vector2Int pos, DirectionHexPT dir)
        {
            bool isOnWater = pos.IsWater();
            if (isOnWater == false)
            {
                var cellN = pos.GetNeighbourByDirection(dir);
                if (cellN != null)
                    isOnWater = cellN.IsWater();
            }
            return isOnWater;
        }
        **/

        private void ClearGhostTileMap()
        {
            _map.GhostTileMap1.ClearAllTiles();
        }
        #endregion Личные методы   

        [Button]
        private void TEST()
        {
            //Vector2Int pos = _finalMap.GetCellData(new Vector3Int(1, 1, 0));
            //Vector2Int cellN = _finalMap.GetCellData(new Vector3Int(2, 2, 0));
            //--ConnectAdvancedEarthquakeTrenchInsideCell(pos, DirectionHexPT.SW, pos.AdvancedEarthquakeTrenchData.GetEarthquakeTrenchType(), cellN);
        }
    }
}
