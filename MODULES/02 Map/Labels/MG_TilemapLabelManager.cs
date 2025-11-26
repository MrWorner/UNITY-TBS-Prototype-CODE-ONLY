using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using UnityRandom = UnityEngine.Random;

namespace MG_HexGameTBS
{
    public class MG_TilemapLabelManager : MonoBehaviour
    {
        private enum Mode
        {
            None, Coordinates, Height
        }

        [SerializeField] private MG_GameStarter _gameStarter;
        [SerializeField] private Mode _currentMode = Mode.Coordinates;
        [SerializeField] private MG_GlobalHexMap _map;
        private Tilemap _tilemap; // Tilemap, для которого нужно создавать метки
        [SerializeField] private GameObject _labelPrefab; // Префаб метки (с TextMeshPro или UI Text компонентом)
        [SerializeField] private Canvas _canvasTilemapLabel; // Canvas для размещения меток, если это UI Text

        private Camera _mainCamera;
        private List<GameObject> _labelPool = new List<GameObject>(); // Пул объектов для переиспользования меток
        private bool _isLabelsEnabled = false;

        // Параметры для настройки размера текста
        [SerializeField] private float _maxCameraSize = 35f; // Максимальный размер камеры
        [SerializeField] private float _minCameraSize = 3f; // Минимальный размер камеры
        [SerializeField] private float _maxTextSize = 20f; // Максимальный размер текста
        [SerializeField] private float _minTextSize = 8f; // Минимальный размер текста

        private void Awake()
        {
            _mainCamera = Camera.main;
            _tilemap = _map.TileMap;
            _gameStarter.OnInitialized += EnableLabels;
        }

        private void EnableLabels()
        {
            _isLabelsEnabled = true;
        }

        private void Update()
        {
            if (_isLabelsEnabled) UpdateVisibleLabels();
        }

        private void UpdateVisibleLabels()
        {

            if (_currentMode == Mode.None)
            {
                foreach (var item in _labelPool)
                {
                    item.SetActive(false);
                }

                this.gameObject.SetActive(false);
                return;
            }


            // Получаем текущий размер камеры
            float cameraSize = _mainCamera.orthographicSize;

            // Рассчитываем размер текста на основе размера камеры
            float textSize = Mathf.Lerp(_maxTextSize, _minTextSize, (cameraSize - _minCameraSize) / (_maxCameraSize - _minCameraSize));

            // Получаем границы видимой части экрана
            Vector3 bottomLeft = _mainCamera.ScreenToWorldPoint(new Vector3(0, 0, _mainCamera.nearClipPlane));
            Vector3 topRight = _mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, _mainCamera.nearClipPlane));

            // Преобразуем границы в координаты Tilemap
            Vector3Int bottomLeftTile = _tilemap.WorldToCell(bottomLeft);
            Vector3Int topRightTile = _tilemap.WorldToCell(topRight);

            int labelIndex = 0; // Индекс для доступа к объектам пула

            // Проходим по всем видимым клеткам Tilemap
            for (int x = bottomLeftTile.x; x <= topRightTile.x; x++)
            {
                for (int y = bottomLeftTile.y; y <= topRightTile.y; y++)
                {
                    Vector3Int tilePosition = new Vector3Int(x, y, 0);

                    // Проверяем, есть ли клетка в Tilemap
                    if (_map.IsValidCell(tilePosition))
                    {
                        // Получаем позицию клетки в мировых координатах
                        Vector3 worldPos = _tilemap.GetCellCenterWorld(tilePosition);

                        // Получаем метку из пула или создаем новую
                        GameObject label;
                        if (labelIndex < _labelPool.Count)
                        {
                            label = _labelPool[labelIndex];
                            label.SetActive(true);
                        }
                        else
                        {
                            label = Instantiate(_labelPrefab, _canvasTilemapLabel.transform);
                            _labelPool.Add(label);
                        }

                        // Обновляем текст метки и применяем размер текста
                        TextMeshProUGUI textComponent = label.GetComponent<TextMeshProUGUI>();
                        var pos = (Vector2Int)tilePosition;

                        switch (_currentMode)
                        {
                            case Mode.None:
                                break;
                            case Mode.Coordinates:
                                textComponent.text = $"{x},{y}";
                                break;
                            case Mode.Height:
                                if (_map.HasAnyHeight(pos))
                                {
                                    var heightData = _map.GetHeightData(pos);
                                    if (heightData.height == 0)
                                    {
                                        textComponent.text = $"";
                                    }
                                    else
                                    {
                                        textComponent.text = $"{heightData.height}";
                                    }
                                }
                                else
                                {
                                    textComponent.text = $"";
                                }
                                break;
                            default:
                                break;
                        }

                        textComponent.fontSize = textSize; // Устанавливаем размер текста

                        // Если ваш Canvas в режиме Screen Space - Overlay
                        if (_canvasTilemapLabel.renderMode == RenderMode.ScreenSpaceOverlay)
                        {
                            // Позиционируем метку в соответствующем месте на Canvas
                            Vector2 screenPos = _mainCamera.WorldToScreenPoint(worldPos);
                            label.GetComponent<RectTransform>().position = screenPos;
                        }
                        // Если ваш Canvas в режиме World Space
                        else if (_canvasTilemapLabel.renderMode == RenderMode.WorldSpace)
                        {
                            // Преобразуем мировые координаты непосредственно в позиции метки
                            label.GetComponent<RectTransform>().position = worldPos;
                        }

                        labelIndex++;
                    }
                }
            }

            // Деактивируем оставшиеся объекты из пула
            for (int i = labelIndex; i < _labelPool.Count; i++)
            {
                _labelPool[i].SetActive(false);
            }
        }
    }
}