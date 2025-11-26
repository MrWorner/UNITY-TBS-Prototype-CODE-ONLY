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
    public class MG_CliffsCreatorHelper_ForDebugging_FourthVersion : MonoBehaviour
    {
        public Action<SideData> OnSideCorrectChosen;
        public Action<SideData> OnSideIncorrectChosen;

        public enum Mode
        {
            Off, On
        }

        public enum Group
        {
            NotSet, X, Y
        }

        [Serializable]
        public struct SideData
        {
            public Vector2Int CellPos;
            public DirectionHexPT Side;
            public Group Family;
            public int IterationNumber;

            public SideData(Vector2Int cellPos, DirectionHexPT side, Group family, int iterationNumber)
            {
                CellPos = cellPos;
                Side = side;
                Family = family;
                IterationNumber = iterationNumber;
            }

            public override string ToString()
            {
                return $"CellPos: {CellPos}, Side: {Side}, Family: {Family}, Iteration: {IterationNumber}";
            }
        }

        public struct MarkerData
        {
            public Vector2 SideWorldPos { get; set; }  // Мировая позиция стороны
            public DirectionHexPT Side { get; set; }  // Направление стороны хексагона
            public Vector2Int CellPos { get; set; } // Позиция клетки
            public GameObject Marker { get; set; } // Позиция клетки

            // Конструктор для инициализации
            public MarkerData(Vector3 sideWorldPos, DirectionHexPT side, Vector2Int cellPos, GameObject marker)
            {
                SideWorldPos = sideWorldPos;
                Side = side;
                CellPos = cellPos;
                Marker = marker;
            }

            // Переопределим метод ToString для удобного вывода информации
            public override string ToString()
            {
                return $"WorldPos: {SideWorldPos}, Side: {Side}, Cell: {CellPos}";
            }
        }

        [SerializeField] private MG_GameStarter _gameStarter;
        [SerializeField] private Mode _currentMode = Mode.Off;
        [SerializeField] private GameObject _CliffsMarkerPrefab;
        [SerializeField] private SideData _starterSideData;
        [SerializeField] private MG_GlobalHexMap _map;
        [SerializeField, ReadOnly] private int _maxIterations = 9999;
        [SerializeField, ReadOnly] private Tilemap _tilemap;
        [SerializeField, ReadOnly] private List<SideData> _sideDataList = new List<SideData>();
        [SerializeField, ReadOnly] private List<MarkerData> _sideMarkerList = new List<MarkerData>();
        [SerializeField, ReadOnly] Vector2Int _starterPos;
        [SerializeField, ReadOnly] Vector2Int _starterNeighbourPos;
        [SerializeField, ReadOnly] int _heightX;
        [SerializeField, ReadOnly] int _heightY;
        [SerializeField, ReadOnly] private Vector3 _lastCameraPosition;
        [SerializeField, ReadOnly] private float _lastCameraSize;
        [SerializeField, ReadOnly] private int _iterationCount = 0;
        [SerializeField, ReadOnly] private Camera _mainCamera;
        [SerializeField, ReadOnly] private List<GameObject> _markerPool = new List<GameObject>();
        [SerializeField, ReadOnly] private List<GameObject> _markerPool_Active = new List<GameObject>();
        [SerializeField, ReadOnly] private List<GameObject> _markerPool_NotInWay = new List<GameObject>();
        [SerializeField] private float _minDistanceClosestMarker = 1.0f; //Если зумить, то там дистанция другая становиться для курсора
        [SerializeField, ReadOnly] private GameObject _currentHighlightedMarker; // Хранит текущий перекрашенный маркер (Sprite)
        [SerializeField, ReadOnly] private MarkerData _currentMarkerData;

        private void Awake()
        {
            _mainCamera = Camera.main;
            _tilemap = _map.TileMap;
            ///_gameStarter.OnInitialized += StartTheLogic;

            // Инициализация предыдущей позиции и размера камеры
            _lastCameraPosition = _mainCamera.transform.position;
            _lastCameraSize = _mainCamera.orthographicSize;
        }

        public void SwitchMode(Mode newMode)
        {
            _currentMode = newMode;
            if (newMode == Mode.On)
            {
                this.gameObject.SetActive(true);
            }
        }

        private void Update()
        {
            if (_currentMode == Mode.On)
            {
                if (HasCameraMoved())
                {
                    DefineAvailablePlaces();
                    _lastCameraPosition = _mainCamera.transform.position;
                    _lastCameraSize = _mainCamera.orthographicSize;
                }

                CheckCursorAndHighLightSide();
                HighlightChosenWay();
            }
        }

        private void DefineAvailablePlaces()
        {
            foreach (var item in _markerPool_Active)
            {
                item.SetActive(false);
            }
            _markerPool_Active.Clear();

            if (_currentMode == Mode.Off)
            {
                this.gameObject.SetActive(false);
                return;
            }

            // Получаем границы видимой части экрана
            Vector3 bottomLeft = _mainCamera.ScreenToWorldPoint(new Vector3(0, 0, _mainCamera.nearClipPlane));
            Vector3 topRight = _mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, _mainCamera.nearClipPlane));

            // Преобразуем границы в координаты Tilemap
            Vector3Int bottomLeftTile = _tilemap.WorldToCell(bottomLeft);
            Vector3Int topRightTile = _tilemap.WorldToCell(topRight);

            int markersCount = 0; // Индекс для доступа к объектам пула
            _sideMarkerList.Clear();

            for (int x = bottomLeftTile.x; x <= topRightTile.x; x++)
            {
                for (int y = bottomLeftTile.y; y <= topRightTile.y; y++)
                {
                    Vector2Int pos = new Vector2Int(x, y);

                    if (_map.IsValidCell(pos) == false)
                    {
                        continue;
                    }

                    if (_map.HasNeighboursDifferentHeight(pos) == false)
                    {
                        continue;
                    }

                    var availableSidesForCliffs = _map.GetAvailableSidesForCliffsCreating(pos);
                    if (availableSidesForCliffs.Any() == false)
                    {
                        continue;
                    }

                    var cellSidePosList = MG_HexCliffsFunction.GetSidesPos(pos);
                    if (cellSidePosList.Any() == false)
                    {
                        Debug.Log("<color=red>MG_CliffsCreatorHelper DefineAvailablePlaces(): ERROR! cellSidePosList is empty!</color>", this);
                        continue;
                    }

                    foreach (var availableSide in availableSidesForCliffs)
                    {
                        if (cellSidePosList.ContainsKey(availableSide) == false)
                        {
                            Debug.Log("<color=red>MG_CliffsCreatorHelper UpdateVisibleMarkers(): ERROR! cellSides_List не содержит availableSide! </color> " + availableSide, this);
                            continue;
                        }

                        bool exists = _sideMarkerList.Any(sd => sd.CellPos == pos && sd.Side == availableSide);
                        if (exists)
                        {
                            continue;
                        }

                        Vector3 worldPos = cellSidePosList[availableSide];

                        // Получаем маркер из пула или создаем новый
                        GameObject marker;
                        if (markersCount < _markerPool.Count)
                        {
                            marker = _markerPool[markersCount];
                            marker.SetActive(true);
                            _markerPool_Active.Add(marker);
                        }
                        else
                        {
                            marker = Instantiate(_CliffsMarkerPrefab, worldPos, Quaternion.identity, this.transform);
                            _markerPool.Add(marker);
                            _markerPool_Active.Add(marker);
                        }

                        // Перемещаем маркер в центр клетки
                        marker.transform.position = worldPos;
                        markersCount++;
                        //marker.name = "WHITE";

                        var availableSideN = MG_Direction.ReverseDir(availableSide);
                        var posN = _map.GetNeighbourByDirection(pos, availableSide);

                        _sideMarkerList.Add(new MarkerData(worldPos, availableSide, pos, marker));
                        _sideMarkerList.Add(new MarkerData(worldPos, availableSideN, posN, marker));
                    }
                }
            }
        }

        private void CheckCursorAndHighLightSide()
        {
            ///MGUI_HintPanelController.ShowHint("", 80);

            // Получаем позицию курсора в мировых координатах
            Vector3 cursorWorldPos = _mainCamera.ScreenToWorldPoint(Input.mousePosition);
            Vector2Int cursorCellPos = (Vector2Int)_tilemap.WorldToCell(cursorWorldPos);

            if (_map.IsValidCell(cursorCellPos) == false)
            {
                ResetHighlightedMarker();
                return;
            }

            if (_map.HasNeighboursDifferentHeight(cursorCellPos) == false)
            {
                ResetHighlightedMarker();
                return;
            }

            var foundMarkerDataList = new List<MarkerData>();//Лист содержит доступные стороны для создания Cliffs на клетке где остановился курсор
            foreach (var sideData in _sideMarkerList)
            {
                if (sideData.CellPos == cursorCellPos)
                {
                    foundMarkerDataList.Add(sideData);
                }
            }

            if (foundMarkerDataList.Any() == false)
            {
                ResetHighlightedMarker();
                return;
            }


            float closestDistance = float.MaxValue;
            MarkerData closestMarkerData = new MarkerData();

            foreach (var sideData in foundMarkerDataList)
            {
                Vector2 sideWorldPos = sideData.SideWorldPos;
                float distance = Vector2.Distance(cursorWorldPos, sideWorldPos);

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestMarkerData = sideData;
                }
            }


            GameObject closestMarker = closestMarkerData.Marker;

            if (closestMarker == null)
            {
                Debug.Log("<color=red>MG_CliffsCreatorHelper CheckCursorAndHighLightWay(): ERROR! closestMarker is NULL! </color> ", this);
                return;
            }

            SpriteRenderer spriteRenderer = closestMarker.GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                Debug.Log("<color=red>MG_CliffsCreatorHelper CheckCursorAndHighLightWay(): ERROR! spriteRenderer is NULL! </color> ", this);
                return;
            }

            ResetHighlightedMarker();

            float cursorDistance = Vector2.Distance(cursorWorldPos, closestMarkerData.SideWorldPos);
            if (cursorDistance <= _minDistanceClosestMarker)
            {
                //Debug.Log("<color=orange>IT WORKS!</color> " + distance, this);
                _currentHighlightedMarker = closestMarker;
                _currentMarkerData = closestMarkerData;
                ChangeMarkerColor(closestMarker, Color.green);
                ///MGUI_HintPanelController.ShowHint("cursorWorldPos= " + cursorWorldPos + " | closestDistance = " + closestDistance + " | SideWorldPos = " + ((Vector2)closestMarkerData.SideWorldPos + " | Side = " + closestMarkerData.Side + " | CellPos = " + closestMarkerData.CellPos), 50);
                closestMarker.name = "GREEN";
                ///HideUnreachableSides();
            }
            else
            {
                ResetHighlightedMarker();
            }
        }

        private bool HasCameraMoved()
        {
            // Сравниваем текущие и предыдущие позиции и размеры камеры
            return _mainCamera.transform.position != _lastCameraPosition || _mainCamera.orthographicSize != _lastCameraSize;
        }


        private void ResetChosenWay()
        {
            _sideDataList.Clear();

            foreach (var marker in _markerPool)
            {
                ChangeMarkerColor(marker, Color.white);
            }

            foreach (var marker in _markerPool_NotInWay)
            {
                marker.SetActive(true);
            }

            _markerPool_NotInWay.Clear();

            _iterationCount = 0;
        }



















        private void HighlightChosenWay()
        {
            if (_currentMarkerData.CellPos != _starterSideData.CellPos || _currentMarkerData.Side != _starterSideData.Side)
            {
                ResetChosenWay();
                _starterSideData = new SideData(_currentMarkerData.CellPos, _currentMarkerData.Side, Group.X, 0);
            }
            else
            {
                return;//Уже подсвечено!
            }

            if (_starterSideData.Side == DirectionHexPT.None)
            {
                OnSideIncorrectChosen?.Invoke(_starterSideData);
                return;//Пустая сторона
            }

            _starterPos = _starterSideData.CellPos;
            _starterNeighbourPos = _map.GetNeighbourByDirection(_starterPos, _starterSideData.Side);

            //_map.ChangeCellColor(_starterPos, Color.red);
            //_map.ChangeCellColor(_starterNeighbourPos, Color.blue);

            _sideDataList.Add(new SideData(_starterPos, _starterSideData.Side, Group.X, 0));
            _sideDataList.Add(new SideData(_starterNeighbourPos, MG_Direction.ReverseDir(_starterSideData.Side), Group.Y, 0));

            _heightX = _map.GetHeight(_starterPos);
            _heightY = _map.GetHeight(_starterNeighbourPos);

            //Debug.Log("<color=orange>_starterPos= </color> " + _starterPos + " " + _starterSideData.Side + " _sideDataList.count= " + _sideDataList.Count, this);

            var nextSide = MG_Direction.GetNextDirection(_starterSideData.Side);
            NextIterationProcess(_starterPos, nextSide);

            foreach (var sideData in _sideMarkerList)
            {
                if (_sideDataList.Any(sd => sd.CellPos == sideData.CellPos && sd.Side == sideData.Side))
                {
                    ChangeMarkerColor(sideData.Marker, Color.yellow);
                }
                else
                {
                    sideData.Marker.SetActive(false);
                    _markerPool_Active.Remove(sideData.Marker);
                    _markerPool_NotInWay.Add(sideData.Marker);
                }
            }

            OnSideCorrectChosen?.Invoke(_starterSideData);
        }

        private void NextIterationProcess(Vector2Int cell, DirectionHexPT side)
        {
            _iterationCount++;

            if (_sideDataList.Any(sd => sd.CellPos == cell && sd.Side == side) || _iterationCount >= _maxIterations)
            {
                if (_sideDataList.Any(sd => sd.CellPos == cell && sd.Side == side))
                {
                    //Debug.Log("<color=red>ENDED by same Cell and Side! cell= </color> " + cell + " " + side + " | iterationCount= " + _iterationCount + "/" + _maxIterations, this);
                }
                else
                {
                    //Debug.Log("<color=red>ENDED by IteraionLimit! cell= </color> " + cell + " " + side + " | iterationCount= " + _iterationCount + "/" + _maxIterations, this);
                }

                return;
            }

            Vector2Int cellN = _map.GetNeighbourByDirection(cell, side);
            int heightN = _map.GetHeight(cellN);

            if (heightN == _heightY)
            {
                //Debug.Log("<color=green>SUCCESS! cell= </color> " + cell + " " + side + " | iterationCount= " + _iterationCount, this);
                //_map.ChangeCellColor(cell, Color.red);
                //_map.ChangeCellColor(cellN, Color.blue);

                _sideDataList.Add(new SideData(cell, side, Group.X, _iterationCount));
                _sideDataList.Add(new SideData(cellN, MG_Direction.ReverseDir(side), Group.Y, _iterationCount));

                var nextSide = MG_Direction.GetNextDirection(side);
                NextIterationProcess(cell, nextSide);
            }
            else
            {
                //Debug.Log("<color=orange>NEXT CELL! cell= </color> " + cell + " " + side + " | iterationCount= " + _iterationCount, this);
                var previousSide = MG_Direction.GetPreviousDirection(side);
                var previousSidex2 = MG_Direction.GetPreviousDirection(previousSide);
                NextIterationProcess(cellN, previousSidex2);
            }
        }

        private void ChangeMarkerColor(GameObject marker, Color color)
        {
            if (marker != null)
            {
                SpriteRenderer spriteRenderer = marker.GetComponent<SpriteRenderer>();
                if (spriteRenderer != null)
                {
                    spriteRenderer.color = color;
                }
            }
        }

        // Метод для сброса цвета текущего выделенного маркера
        private void ResetHighlightedMarker()
        {
            if (_currentHighlightedMarker != null)
            {
                ChangeMarkerColor(_currentHighlightedMarker, Color.white);
                _currentHighlightedMarker = null;
                _currentMarkerData = new MarkerData();
                _currentMarkerData.Side = DirectionHexPT.None;
                ///UpdateVisibleMarkers();
            }
        }
    }
}