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
    public class MG_CliffsCreatorHelper_ForDebugging_ThirdVersion : MonoBehaviour
    {
        public struct SideData
        {
            public Vector2 SideWorldPos { get; private set; }  // Мировая позиция стороны
            public DirectionHexPT Side { get; private set; }  // Направление стороны хексагона
            public Vector2Int CellPos { get; private set; } // Позиция клетки
            public GameObject Marker { get; private set; } // Позиция клетки

            // Конструктор для инициализации
            public SideData(Vector3 sideWorldPos, DirectionHexPT side, Vector2Int cellPos, GameObject marker)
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


        private enum Mode
        {
            None, On
        }

        [SerializeField] private MG_GameStarter _gameStarter;
        [SerializeField] private Mode _currentMode = Mode.None;
        [SerializeField] private MG_GlobalHexMap _map;
        [SerializeField, ReadOnly] private Tilemap _tilemap;
        [SerializeField] private GameObject _CliffsMarkerPrefab;
        [SerializeField] private float _minDistanceClosestMarker = 1.0f; ///Если зумить, то там дистанция другая становиться для курсора...
        [SerializeField, ReadOnly] private Camera _mainCamera;
        [SerializeField, ReadOnly] private List<GameObject> _markerPool = new List<GameObject>();
        [SerializeField, ReadOnly] private bool _areMarkersEnabled = false;
        [SerializeField, ReadOnly] private List<SideData> _sideDataList = new List<SideData>();
        [SerializeField, ReadOnly] private Vector3 _lastCameraPosition;
        [SerializeField, ReadOnly] private float _lastCameraSize;
        [SerializeField, ReadOnly] private GameObject _currentHighlightedMarker; // Хранит текущий перекрашенный маркер (Sprite)
        [SerializeField, ReadOnly] private SideData _currentSideData;
        [SerializeField, ReadOnly] private List<SideData> _sideDataList_Way = new List<SideData>();

        private void Awake()
        {
            _mainCamera = Camera.main;
            _tilemap = _map.TileMap;
            _gameStarter.OnInitialized += EnableMarkers;

            // Инициализация предыдущей позиции и размера камеры
            _lastCameraPosition = _mainCamera.transform.position;
            _lastCameraSize = _mainCamera.orthographicSize;
        }

        private void EnableMarkers()
        {
            _areMarkersEnabled = true;
        }

        private void Update()
        {
            if (_areMarkersEnabled)
            {
                if (HasCameraMoved())
                {
                    _lastCameraPosition = _mainCamera.transform.position;
                    _lastCameraSize = _mainCamera.orthographicSize;
                }
                DefineAvailablePlaces();
                CheckCursorAndHighLightSide();
                HighlightChosenWay();
            }
        }

        private bool HasCameraMoved()
        {
            // Сравниваем текущие и предыдущие позиции и размеры камеры
            return _mainCamera.transform.position != _lastCameraPosition || _mainCamera.orthographicSize != _lastCameraSize;
        }

        private void DefineAvailablePlaces()
        {
            foreach (var item in _markerPool)
            {
                item.SetActive(false);
            }

            if (_currentMode == Mode.None)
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
            _sideDataList.Clear();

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

                        bool exists = _sideDataList.Any(sd => sd.CellPos == pos && sd.Side == availableSide);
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
                        }
                        else
                        {
                            marker = Instantiate(_CliffsMarkerPrefab, worldPos, Quaternion.identity, this.transform);
                            _markerPool.Add(marker);
                        }

                        // Перемещаем маркер в центр клетки
                        marker.transform.position = worldPos;
                        markersCount++;
                        marker.name = "WHITE";

                        var availableSideN = MG_Direction.ReverseDir(availableSide);
                        var posN = _map.GetNeighbourByDirection(pos, availableSide);

                        _sideDataList.Add(new SideData(worldPos, availableSide, pos, marker));
                        _sideDataList.Add(new SideData(worldPos, availableSideN, posN, marker));
                    }
                }
            }
        }

        private void CheckCursorAndHighLightSide()
        {
            MGUI_HintPanelController.ShowHint("", 80);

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

            var foundSideDataList = new List<SideData>();//Лист содержит доступные стороны для создания Cliffs на клетке где остановился курсор
            foreach (var sideData in _sideDataList)
            {
                if (sideData.CellPos == cursorCellPos)
                {
                    foundSideDataList.Add(sideData);
                }
            }

            if (foundSideDataList.Any() == false)
            {
                ResetHighlightedMarker();
                return;
            }


            float closestDistance = float.MaxValue;
            SideData closestSideData = new SideData();

            foreach (var sideData in foundSideDataList)
            {
                Vector2 sideWorldPos = sideData.SideWorldPos;
                float distance = Vector2.Distance(cursorWorldPos, sideWorldPos);

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestSideData = sideData;
                }
            }


            GameObject closestMarker = closestSideData.Marker;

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

            float cursorDistance = Vector2.Distance(cursorWorldPos, closestSideData.SideWorldPos);
            if (cursorDistance <= _minDistanceClosestMarker)
            {
                //Debug.Log("<color=orange>IT WORKS!</color> " + distance, this);
                _currentHighlightedMarker = closestMarker;
                _currentSideData = closestSideData;
                ChangeMarkerColor(closestMarker, Color.green);
                MGUI_HintPanelController.ShowHint("cursorWorldPos= " + cursorWorldPos + " | closestDistance = " + closestDistance + " | SideWorldPos = " + ((Vector2)closestSideData.SideWorldPos + " | Side = " + closestSideData.Side + " | CellPos = " + closestSideData.CellPos), 50);
                closestMarker.name = "GREEN";
                ///HideUnreachableSides();
            }
            else
            {
                ResetHighlightedMarker();
            }
        }

        private void HighlightChosenWay()
        {
            // Очистка предыдущего пути, если он есть
            if (_sideDataList_Way.Any())
            {
                foreach (var sideData in _sideDataList_Way)
                {
                    _map.ChangeCellColor(sideData.CellPos, Color.white);
                }
                _sideDataList_Way.Clear();
            }

            if (_currentHighlightedMarker == null)
            {
                return;
            }

            // Инициализация начальной клетки (X) и её соседа (Y)
            var starterPos = _currentSideData.CellPos;
            var starterNeighbourPos = _map.GetNeighbourByDirection(starterPos, _currentSideData.Side);

            // Подсвечиваем стартовую клетку (X) красным и её соседа (Y) синим цветом
            _map.ChangeCellColor(starterPos, Color.red);
            _map.ChangeCellColor(starterNeighbourPos, Color.blue);

            // Добавляем стартовую клетку и её соседа в путь
            SideData starterSideData = _sideDataList.Find(sideData => sideData.CellPos == starterPos);
            SideData neighbourSideData = _sideDataList.Find(sideData => sideData.CellPos == starterNeighbourPos);
            _sideDataList_Way.Add(starterSideData);
            _sideDataList_Way.Add(neighbourSideData);

            // Рекурсивно расширяем путь
            ExpandPath(starterPos, true); // Начинаем с X (красный)
            ExpandPath(starterNeighbourPos, false); // Начинаем с Y (синий)
        }

        // Метод для рекурсивного расширения пути
        private void ExpandPath(Vector2Int currentPos, bool isRed)
        {
            var currentHeight = _map.GetHeight(currentPos);
            var neighborColor = isRed ? Color.blue : Color.red;
            var currentCellNeighbours = _map.GetCellNeighbourPositions(currentPos);

            foreach (var neighbourPos in currentCellNeighbours)
            {
                var neighbourHeight = _map.GetHeight(neighbourPos);

                // Проверяем, что клетка не была посещена и разница высот равна ±1
                if (_sideDataList_Way.Any(sd => sd.CellPos == neighbourPos) || Math.Abs(currentHeight - neighbourHeight) != 1)
                    continue;

                // Проверяем, что сосед имеет общих соседей с противоположной группой
                bool hasOppositeNeighbours = currentCellNeighbours.Any(n =>
                    _sideDataList_Way.Any(sd => sd.CellPos == n && _map.GetHeight(sd.CellPos) == neighbourHeight && sd.CellPos != currentPos));

                if (hasOppositeNeighbours)
                {
                    // Подсвечиваем клетку и добавляем в путь
                    _map.ChangeCellColor(neighbourPos, neighborColor);
                    SideData newSideData = _sideDataList.Find(sd => sd.CellPos == neighbourPos);
                    _sideDataList_Way.Add(newSideData);

                    // Рекурсивно вызываем метод для этой клетки
                    ExpandPath(neighbourPos, !isRed);
                }
            }
        }

        private void ChangeMarkerColor(GameObject marker, Color color)
        {
            if (marker != null)
            {
                SpriteRenderer spriteRenderer = marker.GetComponent<SpriteRenderer>();
                if (spriteRenderer != null)
                {
                    if (color == Color.green)
                    {
                        //Debug.Log("<color=green>IT WORKS!!!!!!!!!!</color>", this);
                    }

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
                _currentSideData = new SideData();
                ///UpdateVisibleMarkers();
            }
        }
    }
}