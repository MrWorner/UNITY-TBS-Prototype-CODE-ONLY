using MG_Base.UI;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityRandom = UnityEngine.Random;

namespace MG_HexGameTBS.Cliffs
{
    public class MG_CliffsCreatorHelper : MonoBehaviour
    {
        //public Action<SideData> OnSideCorrectChosen;
        //public Action<SideData> OnSideIncorrectChosen;

        public enum Mode
        {
            Off, On
        }

        public enum BuilderHelperMode
        {
            None, WaitingToChooseSide, GeneratingGhostCliffs
        }

        public enum FamilySide
        {
            NotSet, X, Y
        }

        [Serializable]
        public struct SideData
        {
            public Vector2Int Pos;
            public DirectionHexPT Side;
            public int IterationNumber;
            public FamilySide Family;

            public Vector3 WorldPos;

            public SideData(Vector2Int pos, DirectionHexPT side, int iterationNumber, FamilySide family, Vector3 worldPos)
            {
                Pos = pos;
                Side = side;
                IterationNumber = iterationNumber;
                Family = family;
                WorldPos = worldPos;
            }

            public override string ToString()
            {
                return $"CellPos: {Pos}, Side: {Side}, Iteration: {IterationNumber}";
            }
        }

        public struct AvailableCliffsSidesData
        {
            public Vector2Int Pos { get; set; }
            public DirectionHexPT[] Sides { get; set; }

            public AvailableCliffsSidesData(Vector2Int pos, DirectionHexPT[] sides)
            {
                //CliffsType = cliffsType;
                Pos = pos;
                Sides = sides;
            }

            public override string ToString()
            {
                return $"Cell: {Pos}";
            }
        }

        [SerializeField] private MG_GameStarter _gameStarter;
        [SerializeField] private Mode _currentMode = Mode.Off;
        [SerializeField] private MG_GlobalHexMap _map;
        [SerializeField, ReadOnly] private List<SideData> _sideDataList_CurrentSide = new List<SideData>();
        [SerializeField, ReadOnly] private List<AvailableCliffsSidesData> _availableSidesDataList = new List<AvailableCliffsSidesData>();
        [SerializeField, ReadOnly] Vector2Int _lastCorrectedNeighbourPos;
        [SerializeField, ReadOnly] int _heightX;
        [SerializeField, ReadOnly] int _heightY;
        [SerializeField, ReadOnly] private Vector3 _lastCameraPosition;
        [SerializeField, ReadOnly] private float _lastCameraSize;
        [SerializeField, ReadOnly] private int _iterationCount = 0;
        [SerializeField, ReadOnly] private Camera _mainCamera;
        [SerializeField, ReadOnly] private HashSet<Vector2Int> _previousVisibleCells = new HashSet<Vector2Int>();
        [SerializeField, ReadOnly] private HashSet<Vector2Int> _currentVisibleCells = new HashSet<Vector2Int>();
        [SerializeField, ReadOnly] private BuilderHelperMode _currentMouseMode = BuilderHelperMode.WaitingToChooseSide;
        [SerializeField, ReadOnly] Vector2Int _starterPos;
        [SerializeField, ReadOnly] DirectionHexPT _starterSide;
        [SerializeField, ReadOnly] private Tilemap _cliffsTilemap;
        [SerializeField, ReadOnly] private Tilemap _ghostTilemap;
        [SerializeField, ReadOnly] private Tilemap _ghostTilemap_Cliffs;

        [SerializeField, ReadOnly] Vector3 _currentMousePos;
        [SerializeField, ReadOnly] Vector2Int _currentMouseCellPos;
        [SerializeField, ReadOnly] DirectionHexPT _currentMouseSide;
        [SerializeField, ReadOnly] int _starterHeight_X;
        [SerializeField, ReadOnly] int _starterHeight_Y;

        [SerializeField, ReadOnly] private List<Vector2Int> _currentGeneratedPath = new List<Vector2Int>();
        [SerializeField, ReadOnly] private List<(Vector2Int, List<DirectionHexPT>)> _finalResultsDetailed = new List<(Vector2Int, List<DirectionHexPT>)>();

        Dictionary<Vector2Int, List<DirectionHexPT>> _resultBackwardDictionary = new Dictionary<Vector2Int, List<DirectionHexPT>>();
        Dictionary<Vector2Int, List<DirectionHexPT>> _resultForwardDictionary = new Dictionary<Vector2Int, List<DirectionHexPT>>();

        [SerializeField, ReadOnly] Vector2Int _lastTargetPos;
        [SerializeField, ReadOnly] DirectionHexPT _lastTargetDir;

        private bool _isChosenSidesDefined = false;

        public IReadOnlyList<AvailableCliffsSidesData> AvailableSidesDataList { get => _availableSidesDataList; }

        private void Awake()
        {
            _mainCamera = Camera.main;

            // Инициализация предыдущей позиции и размера камеры
            _lastCameraPosition = _mainCamera.transform.position;
            _lastCameraSize = _mainCamera.orthographicSize;

            _cliffsTilemap = _map.CliffsTileMap;
            _ghostTilemap = _map.GhostTileMap1;
            _ghostTilemap_Cliffs = _map.GhostTileMapCliffs;
        }

        private void Start()
        {
            _map.OnCliffsRemoved += OnCliffsRemoved;
        }

        public void SwitchMode(Mode newMode)
        {
            _currentMode = newMode;
            if (newMode == Mode.On)
            {
                this.gameObject.SetActive(true);
            }
        }

        public void SwitchCreatorMode(BuilderHelperMode newMode)
        {
            _currentMouseMode = newMode;
        }

        private void Update()
        {
            if (_currentMode == Mode.On)
            {
                if (HasCameraMoved())
                {
                    _lastCameraPosition = _mainCamera.transform.position;
                    _lastCameraSize = _mainCamera.orthographicSize;
                    if (BuilderHelperMode.WaitingToChooseSide == _currentMouseMode)
                    {
                        DefineAvailablePlaces();
                    }
                }

                if (BuilderHelperMode.GeneratingGhostCliffs == _currentMouseMode)
                {
                    _ghostTilemap_Cliffs.ClearAllTiles();
                    if (!_isChosenSidesDefined) DefinelAvaliableCellsOfChosenSide();
                    RegeneratePreview_GeneratingGhostCliffs();
                }
            }
        }

        public void SetStarterData(Vector2Int pos, DirectionHexPT dir)
        {
            _starterPos = pos;
            _starterSide = dir;

            var posN = _map.GetNeighbourByDirection(pos, dir);

            _starterHeight_X = _map.GetHeight(pos);
            _starterHeight_Y = _map.GetHeight(posN);

            SwitchCreatorMode(BuilderHelperMode.GeneratingGhostCliffs);
        }

        private bool HasCameraMoved()
        {
            // Сравниваем текущие и предыдущие позиции и размеры камеры
            return _mainCamera.transform.position != _lastCameraPosition || _mainCamera.orthographicSize != _lastCameraSize;
        }

        public void FullReset()
        {
            _availableSidesDataList.Clear();
            _sideDataList_CurrentSide.Clear();
            _previousVisibleCells.Clear();
            _currentVisibleCells.Clear();
            _currentGeneratedPath.Clear();
            _lastCameraSize = -1;

            _currentMouseMode = BuilderHelperMode.None;
            _ghostTilemap_Cliffs.ClearAllTiles();
            _ghostTilemap.ClearAllTiles();

            _iterationCount = 0;
        }

        #region Step1: ShowAvailablePlaces
        private void DefineAvailablePlaces()
        {
            if (_currentMode == Mode.Off)
            {
                this.gameObject.SetActive(false);
                return;
            }

            // Получаем границы видимой части экрана
            Vector3 bottomLeft = _mainCamera.ScreenToWorldPoint(new Vector3(0, 0, _mainCamera.nearClipPlane));
            Vector3 topRight = _mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, _mainCamera.nearClipPlane));

            // Преобразуем границы в координаты Tilemap
            Vector3Int bottomLeftTile = _ghostTilemap_Cliffs.WorldToCell(bottomLeft);
            Vector3Int topRightTile = _ghostTilemap_Cliffs.WorldToCell(topRight);

            // Обновляем списки видимых клеток
            _previousVisibleCells = _currentVisibleCells.ToHashSet();
            _currentVisibleCells.Clear();

            // Перебор видимых клеток
            for (int x = bottomLeftTile.x; x <= topRightTile.x; x++)
            {
                for (int y = bottomLeftTile.y; y <= topRightTile.y; y++)
                {
                    Vector2Int pos = new Vector2Int(x, y);

                    _currentVisibleCells.Add(pos); // Сохраняем видимую клетку

                    // Если клетка уже видима, пропускаем дальнейшую обработку

                    if (_previousVisibleCells.Contains(pos))
                    {
                        continue;
                    }

                    // Проверяем валидность клетки и необходимость создания маркеров
                    if (!_map.IsValidCell(pos) || !_map.HasNeighboursDifferentHeight(pos))
                        continue;

                    var availableSidesForCliffs = _map.GetAvailableSidesForCliffsCreating(pos);
                    if (!availableSidesForCliffs.Any())
                    {
                        _ghostTilemap_Cliffs.SetTile((Vector3Int)pos, null);
                        //_ghostTilemap2.SetTileFlags((Vector3Int)pos, TileFlags.None);
                        //_ghostTilemap2.SetColor((Vector3Int)pos, Color.green);

                        continue;
                    }

                    var sides = availableSidesForCliffs.ToArray();
                    MG_HexCliffsType cliffsType = MG_HexCliffsFunction.ConvertDirsToType(sides);
                    var tile = cliffsType.Tile;
                    _ghostTilemap_Cliffs.SetTile((Vector3Int)pos, tile);

                    _availableSidesDataList.Add(new AvailableCliffsSidesData(pos, sides));

                }
            }

            // Определяем клетки, которые больше не видны
            var cellsNoLongerVisible = new HashSet<Vector2Int>(_previousVisibleCells);
            cellsNoLongerVisible.ExceptWith(_currentVisibleCells);

            if (cellsNoLongerVisible.Any())
            {
                List<GameObject> markerPool_ToDisable = new List<GameObject>();

                foreach (var pos in cellsNoLongerVisible)
                {
                    if (_availableSidesDataList.Any(md => md.Pos == pos))
                    {
                        _ghostTilemap_Cliffs.SetTile((Vector3Int)pos, null);
                        _availableSidesDataList.RemoveAll(md => md.Pos == pos);
                    }
                }
            }
        }
        #endregion Step1: ShowAvailablePlaces

        #region Step2: Define available cells of chosen side
        private void DefinelAvaliableCellsOfChosenSide()
        {
            _lastCorrectedNeighbourPos = _map.GetNeighbourByDirection(_starterPos, _starterSide);

            Vector3 worldPosSide = GetSideWorldPos(_starterPos, _starterSide);
            Vector3 worldPosSideN = GetSideWorldPos(_lastCorrectedNeighbourPos, MG_Direction.ReverseDir(_starterSide));

            _sideDataList_CurrentSide.Add(new SideData(_starterPos, _starterSide, 0, FamilySide.X, worldPosSide));
            _sideDataList_CurrentSide.Add(new SideData(_lastCorrectedNeighbourPos, MG_Direction.ReverseDir(_starterSide), 0, FamilySide.Y, worldPosSideN));
            _heightX = _map.GetHeight(_starterPos);
            _heightY = _map.GetHeight(_lastCorrectedNeighbourPos);
            var nextSide = MG_Direction.GetNextDirection(_starterSide);
            NextIterationProcessOfAvailableCells(_starterPos, nextSide);

            _isChosenSidesDefined = true;
        }

        private void NextIterationProcessOfAvailableCells(Vector2Int pos, DirectionHexPT side)
        {
            _iterationCount++;

            if (_sideDataList_CurrentSide.Any(sd => sd.Pos == pos && sd.Side == side) || _iterationCount >= 9999)
            {
                if (_sideDataList_CurrentSide.Any(sd => sd.Pos == pos && sd.Side == side))
                {
                    ///Debug.Log("<color=red>ENDED by same Cell and Side! cell= </color> " + pos + " " + side + " | iterationCount= " + _iterationCount + "/" + _maxIterations, this);
                }
                else
                {
                    Debug.Log("<color=red>ENDED by IteraionLimit! cell= </color> " + pos + " " + side + " | iterationCount= " + _iterationCount + "/" + 9999, this);
                }

                return;
            }

            Vector2Int posN = _map.GetNeighbourByDirection(pos, side);
            int heightN = _map.GetHeight(posN);

            int currentheight = _map.GetHeight(pos);
            //Debug.Log("<color=blue>PROCESSING CELL! pos= </color> " + pos + " " + side + " | iterationCount= " + _iterationCount + " | Height= " + _heightX, this);

            var neighboursOfLastCorrectedN = _map.GetCellNeighbourPositions(_lastCorrectedNeighbourPos);

            if (heightN == _heightY && (neighboursOfLastCorrectedN.Contains(posN) || _lastCorrectedNeighbourPos == posN))
            {
                _lastCorrectedNeighbourPos = posN;
                //Debug.Log("<color=green>SUCCESS! pos= </color> " + pos + " " + side + " | iterationCount= " + _iterationCount + " | " + heightN + " == " + _heightY, this);
                //_map.ChangeCellColor(pos, Color.red);
                //_map.ChangeCellColor(posN, Color.blue);

                Vector3 worldPosSide = GetSideWorldPos(pos, side);
                Vector3 worldPosSideN = GetSideWorldPos(posN, MG_Direction.ReverseDir(side));

                _sideDataList_CurrentSide.Add(new SideData(pos, side, _iterationCount, FamilySide.X, worldPosSide));
                _sideDataList_CurrentSide.Add(new SideData(posN, MG_Direction.ReverseDir(side), _iterationCount, FamilySide.Y, worldPosSideN));

                var nextSide = MG_Direction.GetNextDirection(side);
                NextIterationProcessOfAvailableCells(pos, nextSide);
            }
            else
            {
                //Debug.Log("<color=orange>MOVING TO NEXT CELL! from </color> " + pos + " To " + posN + " | " + side + " | iterationCount= " + _iterationCount + " | " + heightN + " == " + _heightY, this);
                var previousSide = MG_Direction.GetPreviousDirection(side);
                var previousSidex2 = MG_Direction.GetPreviousDirection(previousSide);
                NextIterationProcessOfAvailableCells(posN, previousSidex2);
            }
        }

        public void DefinePath(Vector2Int starterPos, Vector2Int currentMousePos, List<Vector2Int> positions)
        {
            // Создаем сет для быстрого поиска допустимых позиций
            HashSet<Vector2Int> positionSet = new HashSet<Vector2Int>(positions);

            // Очередь для поиска пути (BFS)
            Queue<Vector2Int> queue = new Queue<Vector2Int>();
            queue.Enqueue(starterPos);

            // Словарь для отслеживания пути и "родительских" клеток
            Dictionary<Vector2Int, Vector2Int?> cameFrom = new Dictionary<Vector2Int, Vector2Int?>();
            cameFrom[starterPos] = null;

            // Найденная конечная позиция, которая ближе всего к currentMousePos
            Vector2Int? closestPos = null;
            float closestDistance = float.MaxValue;

            while (queue.Count > 0)
            {
                var currentPos = queue.Dequeue();

                // Если достигли currentMousePos или ближайшей к ней позиции, прерываем
                float distanceToEnd = Vector2Int.Distance(currentPos, currentMousePos);
                if (distanceToEnd < closestDistance)
                {
                    closestDistance = distanceToEnd;
                    closestPos = currentPos;
                }

                if (distanceToEnd == 0)
                {
                    break;
                }

                // Соседние позиции для гексагональной сетки
                foreach (var neighbor in GetHexNeighbors(currentPos))
                {
                    // Проверяем, чтобы сосед был в positions и его еще не посещали
                    if (positionSet.Contains(neighbor) && !cameFrom.ContainsKey(neighbor))
                    {
                        queue.Enqueue(neighbor);
                        cameFrom[neighbor] = currentPos;
                    }
                }
            }

            _currentGeneratedPath.Add(starterPos);
            if (closestPos.HasValue)
            {
                var pathPos = closestPos.Value;
                List<Vector2Int> path = new List<Vector2Int>();

                while (pathPos != starterPos)
                {
                    path.Add(pathPos);
                    pathPos = cameFrom[pathPos].Value;
                }
                path.Reverse();

                foreach (var pos in path)
                {
                    _currentGeneratedPath.Add(pos);
                }
            }

            ///Debug.Log("<color=red>positions= </color>" + positions.Count, this);
        }

        // Метод получения соседей для гексагональной сетки
        private IEnumerable<Vector2Int> GetHexNeighbors(Vector2Int pos)
        {
            // Предполагаем, что используем "четно-сдвинутую" гексагональную сетку
            // В зависимости от четности строки (или столбца) смещаем соседей

            if (pos.y % 2 == 0) // Четная строка
            {
                yield return new Vector2Int(pos.x + 1, pos.y);     // Правый сосед
                yield return new Vector2Int(pos.x - 1, pos.y);     // Левый сосед
                yield return new Vector2Int(pos.x, pos.y + 1);     // Верхний правый сосед
                yield return new Vector2Int(pos.x - 1, pos.y + 1); // Верхний левый сосед
                yield return new Vector2Int(pos.x, pos.y - 1);     // Нижний правый сосед
                yield return new Vector2Int(pos.x - 1, pos.y - 1); // Нижний левый сосед
            }
            else // Нечетная строка
            {
                yield return new Vector2Int(pos.x + 1, pos.y);     // Правый сосед
                yield return new Vector2Int(pos.x - 1, pos.y);     // Левый сосед
                yield return new Vector2Int(pos.x + 1, pos.y + 1); // Верхний правый сосед
                yield return new Vector2Int(pos.x, pos.y + 1);     // Верхний левый сосед
                yield return new Vector2Int(pos.x + 1, pos.y - 1); // Нижний правый сосед
                yield return new Vector2Int(pos.x, pos.y - 1);     // Нижний левый сосед
            }
        }
        #endregion Step2: Define available cells of chosen side

        #region Step3: Preview (GeneratingGhostCliffs)
        public void CancelPreview()
        {
            ResetPreview();
            _currentMouseMode = BuilderHelperMode.WaitingToChooseSide;

            _currentVisibleCells.Clear();
            DefineAvailablePlaces();
        }

        private void RegeneratePreview_GeneratingGhostCliffs()
        {
            _ghostTilemap.ClearAllTiles();
            _resultBackwardDictionary.Clear();
            _resultForwardDictionary.Clear();
            _finalResultsDetailed.Clear();

            if (_sideDataList_CurrentSide.Any() == false)
            {
                return;
            }

            _currentMousePos = _mainCamera.ScreenToWorldPoint(Input.mousePosition);

            // Находим элемент с ближайшей позицией
            var closestItem = _sideDataList_CurrentSide
                .OrderBy(item => Vector3.Distance(_currentMousePos, item.WorldPos))
                .FirstOrDefault();


            var targetCell = closestItem.Pos;
            DirectionHexPT targetDir = closestItem.Side;
            //_map.ChangeCellColor(targetCell, Color.blue);///DEL

            Vector2Int currentPos = _map.WorldToCellPos(_currentMousePos);
            Vector2Int currentPosN = _map.GetNeighbourByDirection(currentPos, targetDir);

            if (_starterSide == targetDir && (currentPos == targetCell || currentPosN == targetCell))
            {
                MG_HexCliffsType cliffsType = MG_HexCliffsFunction.ConvertDirsToType(new DirectionHexPT[1] { _starterSide });
                var tile = cliffsType.Tile;
                _ghostTilemap.SetTile((Vector3Int)_starterPos, tile);

                _finalResultsDetailed.Add((_starterPos, new List<DirectionHexPT>() { _starterSide }));
                return;
            }

            _resultBackwardDictionary.Add(_starterPos, new List<DirectionHexPT>() { _starterSide });
            _resultForwardDictionary.Add(_starterPos, new List<DirectionHexPT>() { _starterSide });

            ///Debug.Log("<color=red>IT WORKS!</color> " + _starterSide + " vs " + targetDir + " | " + _starterPos + " vs " +  targetCell + " | " + _currentGeneratedPath.Count, this);

            int count = 0;
            bool isBackwardWayCompleted = false;
            bool isForwardWayCompleted = false;

            (Vector2Int, DirectionHexPT) currentBackwardWay = (_starterPos, _starterSide);
            (Vector2Int, DirectionHexPT) currentForwardWay = (_starterPos, _starterSide);

            while (!isBackwardWayCompleted && !isForwardWayCompleted && count < 999)
            {
                count++;

                currentBackwardWay = NextBackwardWay(currentBackwardWay);
                currentForwardWay = NextForwardWay(currentForwardWay);

                AddToPreviewResults(currentBackwardWay, true);
                AddToPreviewResults(currentForwardWay, false);

                isBackwardWayCompleted = ((currentBackwardWay.Item1 == targetCell) && (currentBackwardWay.Item2 == targetDir));
                isForwardWayCompleted = ((currentForwardWay.Item1 == targetCell) && (currentForwardWay.Item2 == targetDir));
            }

            if (isBackwardWayCompleted)
            {
                foreach (var item in _resultBackwardDictionary)
                {
                    _finalResultsDetailed.Add((item.Key, item.Value));
                }
            }
            else
            {
                foreach (var item in _resultForwardDictionary)
                {
                    _finalResultsDetailed.Add((item.Key, item.Value));
                }
            }

            //Debug.Log("<color=orange>WIP_ApplyPreview done!</color> isBackwardWayCompleted = " + isBackwardWayCompleted + " | isForwardWayCompleted= " + isForwardWayCompleted, this);
            //Debug.Log("<color=orange>WIP_ApplyPreview done!</color> targetCell = " + targetCell + " | targetDir= " + targetDir, this);
            foreach (var item in _finalResultsDetailed)
            {
                MG_HexCliffsType cliffsType = MG_HexCliffsFunction.ConvertDirsToType(item.Item2.ToArray());
                var tile = cliffsType.Tile;
                _ghostTilemap.SetTile((Vector3Int)item.Item1, tile);
                //Debug.Log("<color=orange>item.Item1 = </color>" + item.Item1 + " | " + item.Item2.ToArray().Length, this);
            }
        }


        private (Vector2Int, DirectionHexPT) NextBackwardWay((Vector2Int, DirectionHexPT) source)
        {
            DirectionHexPT dir = source.Item2;
            Vector2Int pos = source.Item1;

            var dirNext = MG_Direction.GetPreviousDirection(dir);
            var posN = _map.GetNeighbourByDirection(pos, dirNext);
            var heightN = _map.GetHeight(posN);

            if (_starterHeight_Y == heightN)
            {
                //Debug.Log("<color=yellow>NextBackwardWay!</color> 1 | " + dirNext + " <- " + dir + " | " + pos, this);
                return (pos, dirNext);
            }
            else if (_starterHeight_X == heightN)
            {
                dirNext = MG_Direction.GetNextDirection(dirNext);
                dirNext = MG_Direction.GetNextDirection(dirNext);

                //Debug.Log("<color=orange>NextBackwardWay!</color> 2 | " + dirNext + " <- " + dir + " | " + pos + " <- " + posN, this);
                return (posN, dirNext);
            }

            //Debug.Log("<color=red>NextBackwardWay!</color> 3 | SAME! " + pos + " " + dirNext + " | " + posN + " " + dirNext + " " + heightN + " VS " + _starterHeight_X + " or " + _starterHeight_Y, this);
            return source;
        }

        private (Vector2Int, DirectionHexPT) NextForwardWay((Vector2Int, DirectionHexPT) source)
        {
            DirectionHexPT dir = source.Item2;
            Vector2Int pos = source.Item1;

            var dirNext = MG_Direction.GetNextDirection(dir);
            var posN = _map.GetNeighbourByDirection(pos, dirNext);
            var height = _map.GetHeight(posN);

            if (_starterHeight_Y == height)
            {
                return (pos, dirNext);
            }
            else if (_starterHeight_X == height)
            {
                pos = posN;
                dirNext = MG_Direction.GetPreviousDirection(dirNext);
                dirNext = MG_Direction.GetPreviousDirection(dirNext);
                return (pos, dirNext);
            }

            return source;
        }

        private void AddToPreviewResults((Vector2Int, DirectionHexPT) currentWay, bool useBackwardsDictionary)
        {
            Dictionary<Vector2Int, List<DirectionHexPT>> chosenDictionary;

            if (useBackwardsDictionary)
            {
                chosenDictionary = _resultBackwardDictionary;
            }
            else
            {
                chosenDictionary = _resultForwardDictionary;
            }

            if (chosenDictionary.ContainsKey(currentWay.Item1))
            {
                if (chosenDictionary[currentWay.Item1].Contains(currentWay.Item2) == false)
                {
                    chosenDictionary[currentWay.Item1].Add(currentWay.Item2);
                }
            }
            else
            {
                chosenDictionary.Add(currentWay.Item1, new List<DirectionHexPT>() { currentWay.Item2 });
            }
        }

        private void ResetPreview()
        {
            _ghostTilemap.ClearAllTiles();
            _resultBackwardDictionary.Clear();
            _resultForwardDictionary.Clear();
            _finalResultsDetailed.Clear();
            _sideDataList_CurrentSide.Clear();
        }
        #endregion Step3: Preview (GeneratingGhostCliffs)

        #region Step4: Apply new cliffs    
        public void ApplyCliffs()
        {
            foreach (var item in _finalResultsDetailed)
            {
                var cliffsType = MG_HexCliffsFunction.ConvertDirsToType(item.Item2.ToArray());
                _map.CreateCliffs(item.Item1, cliffsType);
            }

            _sideDataList_CurrentSide.Clear();
            _currentVisibleCells.Clear();
            _currentGeneratedPath.Clear();
            _sideDataList_CurrentSide.Clear();
            _finalResultsDetailed.Clear();

            _ghostTilemap.ClearAllTiles();

            DefineAvailablePlaces();
            SwitchCreatorMode(BuilderHelperMode.WaitingToChooseSide);

            _isChosenSidesDefined = false;
        }
        #endregion Step4: Apply new cliffs 

        private void OnCliffsRemoved()
        {
            if (BuilderHelperMode.WaitingToChooseSide != _currentMouseMode)
            {
                return;
            }

            _currentVisibleCells.Clear();
            DefineAvailablePlaces();
        }

        private Vector3 GetSideWorldPos(Vector2Int pos, DirectionHexPT side)
        {
            Vector2Int posN = _map.GetNeighbourByDirection(pos, side);
            Vector3 worldPos = _map.TileMap.GetCellCenterWorld((Vector3Int)pos);
            Vector3 worldPosN = _map.TileMap.GetCellCenterWorld((Vector3Int)posN);

            return (worldPos + worldPosN) / 2f;
        }
    }
}