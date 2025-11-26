/////////////////////////////////////////////////////////////////////////////////
//
//	MG_MiniMap.cs (ИСПРАВЛЕННАЯ ВЕРСИЯ)
//	Автор: MaximGodyna (оптимизировано и исправлено AI)
//
/////////////////////////////////////////////////////////////////////////////////

using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MG_HexGameTBS.Map;
using UnityEngine.Tilemaps;
using MG_HexGameTBS.TurnControl;
using System;
using MG_HexGameTBS.FogOfWar;

namespace MG_HexGameTBS.Minimap
{
    public class MG_MiniMap : MonoBehaviour
    {
        private static MG_MiniMap _instance;
        public static MG_MiniMap Instance => _instance;

        #region Поля: Необходимые модули
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_MultipleTargetCamera _multipleTargetCamera;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private SpriteRenderer _minimapSpriteRenderer;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _groundTilemap;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_TurnManager _turnManager;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_FogOfWar _fogOfWar;
        #endregion

        #region Поля: Настройки
        [BoxGroup("Настройки Обновления"), SerializeField] bool _isEnabledUpdateMinimapEveryFrame = true;
        [BoxGroup("Настройки Обновления"), SerializeField] private int _pixelsPerFrame = 2000;
        [BoxGroup("Настройки Обновления"), SerializeField] private float _updateInterval = 0.1f;
        [BoxGroup("Настройки Обновления"), SerializeField] private bool _useIncrementalUpdates = true;
        [BoxGroup("Настройки Обновления"), SerializeField] private bool _useCaching = true;
        [BoxGroup("Настройки Обновления"), SerializeField] private bool _autoDetectChanges = true; // НОВОЕ: автоматическое обнаружение изменений
        [BoxGroup("Настройки Обновления"), SerializeField] private bool _forcePeriodicRefresh = false; // НОВОЕ: принудительное периодическое обновление
        [BoxGroup("Настройки Обновления"), SerializeField] private float _periodicRefreshInterval = 5f; // НОВОЕ: интервал принудительного обновления
        #endregion

        #region Поля: Цвета
        [BoxGroup("Настройки Цвета"), SerializeField] Color _pixelColor_grassland = Color.green;
        [BoxGroup("Настройки Цвета"), SerializeField] Color _pixelColor_Hill = Color.gray;
        [BoxGroup("Настройки Цвета"), SerializeField] Color _pixelColor_Mountains = Color.white;
        [BoxGroup("Настройки Цвета"), SerializeField] Color _pixelColor_Forest = Color.green;
        [BoxGroup("Настройки Цвета"), SerializeField] Color _pixelColor_HeavyForest = Color.green;
        [BoxGroup("Настройки Цвета"), SerializeField] Color _pixelColor_Desert = Color.yellow;
        [BoxGroup("Настройки Цвета"), SerializeField] Color _pixelColor_Swamp = Color.cyan;
        [BoxGroup("Настройки Цвета"), SerializeField] Color _pixelColor_Water = Color.blue;
        [BoxGroup("Настройки Цвета"), SerializeField] Color _pixelColor_Lava = Color.red;
        [BoxGroup("Настройки Цвета"), SerializeField] Color _pixelColor_Urban = Color.gray;
        [BoxGroup("Настройки Цвета"), SerializeField] Color _pixelColor_NotFound = Color.magenta;
        #endregion

        #region Поля: Кэширование и оптимизация
        private Dictionary<Vector3Int, MG_HexCellData> _cellDataCache;
        private Dictionary<Vector3Int, bool> _fogCache;
        private Dictionary<Vector3Int, Color> _colorCache;
        private HashSet<Vector3Int> _dirtyPixels = new HashSet<Vector3Int>();
        private bool _cacheInitialized = false;
        private bool _fullRefreshNeeded = true;
        private float _lastUpdateTime = 0f;
        private float _lastPeriodicRefresh = 0f; // НОВОЕ
        private Coroutine _currentUpdateCoroutine;

        // НОВОЕ: для отслеживания изменений
        private Dictionary<Vector3Int, bool> _lastFogState;
        private bool _fogStateChanged = false;
        #endregion

        #region Debug поля
        [BoxGroup("Debug"), SerializeField, ReadOnly] private Texture2D _texture;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private int _mapWidthFromTilemap;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private int _mapHeightFromTilemap;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private bool _isCoroutineStarted = false;
        [BoxGroup("Debug"), ReadOnly, SerializeField] GameObject _NE_obj;
        [BoxGroup("Debug"), ReadOnly, SerializeField] GameObject _SE_obj;
        [BoxGroup("Debug"), ReadOnly, SerializeField] GameObject _SW_obj;
        [BoxGroup("Debug"), ReadOnly, SerializeField] GameObject _NW_obj;
        [BoxGroup("Debug"), ReadOnly, SerializeField] bool initializated = false;
        [BoxGroup("Debug"), ReadOnly, SerializeField] Vector2 _mapHeightAndWidthInPixels;
        [BoxGroup("Debug"), ReadOnly, SerializeField] int _cachedPixelsCount = 0;
        [BoxGroup("Debug"), ReadOnly, SerializeField] int _dirtyPixelsCount = 0;
        [BoxGroup("Debug"), ReadOnly, SerializeField] bool _hasChangesToProcess = false; // НОВОЕ
        #endregion

        #region Методы UNITY
        void Awake()
        {
            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_MiniMap Awake(): найден лишний MG_MiniMap!</color>");

            ValidateComponents();
        }

        private void Update()
        {
            if (!_isEnabledUpdateMinimapEveryFrame)
                return;

            // Обновляем debug информацию
            _dirtyPixelsCount = _dirtyPixels.Count;
            _hasChangesToProcess = _fullRefreshNeeded || _dirtyPixels.Count > 0 || _fogStateChanged;

            // НОВОЕ: Автоматическое обнаружение изменений
            if (_autoDetectChanges && _cacheInitialized)
            {
                DetectFogChanges();
            }

            // НОВОЕ: Принудительное периодическое обновление
            if (_forcePeriodicRefresh && Time.time - _lastPeriodicRefresh > _periodicRefreshInterval)
            {
                ///Debug.Log("[MG_MiniMap] Принудительное периодическое обновление");
                ForceFullRefresh();
                _lastPeriodicRefresh = Time.time;
            }

            // Проверяем интервал обновления
            if (Time.time - _lastUpdateTime < _updateInterval)
                return;

            if (!_isCoroutineStarted)
            {
                if (_groundTilemap.cellBounds.size.x > 0 && _groundTilemap.cellBounds.size.y > 0)
                {
                    // Проверяем, есть ли что-то для обновления
                    if (_fullRefreshNeeded || _dirtyPixels.Count > 0 || _fogStateChanged)
                    {
                        _lastUpdateTime = Time.time;

                        if (_currentUpdateCoroutine != null)
                            StopCoroutine(_currentUpdateCoroutine);

                        _currentUpdateCoroutine = StartCoroutine(UpdateMinimap());
                    }
                }
                else
                {
                    ClearMinimap();
                }
            }
        }

        private void OnDestroy()
        {
            if (_texture != null)
                DestroyImmediate(_texture);

            ClearCache();
        }
        #endregion

        #region Публичные методы
        public void Init()
        {
            CreateBoundsPositions();
            SetBoundsPosition();
            AddBoundsObjectsToCameraWatcher();
            _multipleTargetCamera.MoveAndZoomBounds();

            if (!initializated)
                initializated = true;

            ForceFullRefresh();
        }

        /// <summary>
        /// Принудительно обновить всю мини-карту
        /// </summary>
        public void ForceFullRefresh()
        {
            ///Debug.Log("[MG_MiniMap] ForceFullRefresh вызван");
            _fullRefreshNeeded = true;
            _cacheInitialized = false;
            ClearCache();
        }

        /// <summary>
        /// Пометить конкретный пиксель как "грязный" для обновления
        /// </summary>
        public void MarkPixelDirty(Vector3Int position)
        {
            if (_useIncrementalUpdates)
            {
                _dirtyPixels.Add(position);
                ///Debug.Log($"[MG_MiniMap] Пиксель {position} помечен как грязный");
            }
        }

        /// <summary>
        /// Пометить область как "грязную" для обновления
        /// </summary>
        public void MarkAreaDirty(Vector3Int center, int radius)
        {
            if (!_useIncrementalUpdates) return;

            int markedCount = 0;
            for (int x = center.x - radius; x <= center.x + radius; x++)
            {
                for (int y = center.y - radius; y <= center.y + radius; y++)
                {
                    Vector3Int pos = new Vector3Int(x, y, 0);
                    if (IsValidPosition(pos))
                    {
                        _dirtyPixels.Add(pos);
                        markedCount++;
                    }
                }
            }
            ///Debug.Log($"[MG_MiniMap] Область вокруг {center} радиусом {radius} помечена как грязная ({markedCount} пикселей)");
        }

        /// <summary>
        /// НОВОЕ: Вызывайте этот метод когда юнит перемещается
        /// </summary>
        public void OnUnitMoved(Vector3Int fromPosition, Vector3Int toPosition)
        {
            ///Debug.Log($"[MG_MiniMap] Юнит переместился с {fromPosition} на {toPosition}");
            MarkPixelDirty(fromPosition);
            MarkPixelDirty(toPosition);

            // Также помечаем соседние клетки (для тумана войны)
            MarkAreaDirty(fromPosition, 2);
            MarkAreaDirty(toPosition, 2);
        }

        /// <summary>
        /// НОВОЕ: Вызывайте когда начинается новый ход
        /// </summary>
        public void OnTurnChanged()
        {
           /// Debug.Log("[MG_MiniMap] Смена хода - принудительное обновление");
            _fogStateChanged = true;
            ForceFullRefresh(); // На всякий случай делаем полное обновление при смене хода
        }

        /// <summary>
        /// НОВОЕ: Вызывайте когда область становится видимой/невидимой
        /// </summary>
        public void OnVisibilityChanged(Vector3Int position, int radius = 3)
        {
            ///Debug.Log($"[MG_MiniMap] Изменилась видимость в области {position} радиусом {radius}");
            MarkAreaDirty(position, radius);
            _fogStateChanged = true;
        }
        #endregion

        #region НОВОЕ: Автоматическое обнаружение изменений
        private void DetectFogChanges()
        {
            if (_lastFogState == null)
            {
                _lastFogState = new Dictionary<Vector3Int, bool>();
                // Инициализируем состояние тумана
                for (int x = 0; x < _mapWidthFromTilemap; x++)
                {
                    for (int y = 0; y < _mapHeightFromTilemap; y++)
                    {
                        Vector3Int pos = new Vector3Int(x, y, 0);
                        _lastFogState[pos] = _turnManager.CurrentPlayer.IsCellBlackFog((Vector2Int)pos) && !_fogOfWar.IsEditorMode;
                    }
                }
                return;
            }

            // Проверяем изменения тумана войны (только рандомную выборку для производительности)
            int checksPerFrame = 50; // Проверяем только 50 случайных клеток за кадр
            for (int i = 0; i < checksPerFrame; i++)
            {
                int randomX = UnityEngine.Random.Range(0, _mapWidthFromTilemap);
                int randomY = UnityEngine.Random.Range(0, _mapHeightFromTilemap);
                Vector3Int pos = new Vector3Int(randomX, randomY, 0);

                bool currentFogState = _turnManager.CurrentPlayer.IsCellBlackFog((Vector2Int)pos) && !_fogOfWar.IsEditorMode;
                if (_lastFogState.ContainsKey(pos) && _lastFogState[pos] != currentFogState)
                {
                    _lastFogState[pos] = currentFogState;
                    MarkAreaDirty(pos, 1); // Помечаем область вокруг изменившейся клетки
                    _fogStateChanged = true;
                }
            }
        }
        #endregion

        #region Инициализация и кэширование
        private void ValidateComponents()
        {
            if (_map == null) Debug.Log("<color=red>MG_MiniMap Awake(): 'map' не прикреплен!</color>");
            if (_multipleTargetCamera == null) Debug.Log("<color=red>MG_MiniMap Awake(): '_multipleTargetCamera' не прикреплен!</color>");
            if (_groundTilemap == null) Debug.Log("<color=red>MG_MiniMap Awake(): '_groundTilemap' не прикреплен!</color>");
            if (_minimapSpriteRenderer == null) Debug.Log("<color=red>MG_MiniMap Awake(): '_minimapSpriteRenderer' не прикреплен!</color>");
            if (_turnManager == null) Debug.Log("<color=red>MG_MiniMap Awake(): '_turnManager' не прикреплен!</color>");
            if (_fogOfWar == null) Debug.Log("<color=red>MG_MiniMap Awake(): '_fogOfWar' не прикреплен!</color>");
        }

        private void InitializeCache()
        {
            if (_cacheInitialized || !_useCaching) return;

            ///Debug.Log("[MG_MiniMap] Инициализация кэша...");

            _mapWidthFromTilemap = _groundTilemap.cellBounds.size.x;
            _mapHeightFromTilemap = _groundTilemap.cellBounds.size.y;

            _cellDataCache = new Dictionary<Vector3Int, MG_HexCellData>(_mapWidthFromTilemap * _mapHeightFromTilemap);
            _fogCache = new Dictionary<Vector3Int, bool>(_mapWidthFromTilemap * _mapHeightFromTilemap);
            _colorCache = new Dictionary<Vector3Int, Color>(_mapWidthFromTilemap * _mapHeightFromTilemap);

            // Предварительно заполняем кэш
            for (int x = 0; x < _mapWidthFromTilemap; x++)
            {
                for (int y = 0; y < _mapHeightFromTilemap; y++)
                {
                    Vector3Int pos = new Vector3Int(x, y, 0);

                    try
                    {
                        _cellDataCache[pos] = _map.GetCellData(pos);
                        _fogCache[pos] = _turnManager.CurrentPlayer.IsCellBlackFog((Vector2Int)pos) && !_fogOfWar.IsEditorMode;
                        _colorCache[pos] = GetPixelColorForCell(_cellDataCache[pos]);
                    }
                    catch (System.Exception e)
                    {
                        ///Debug.LogError($"[MG_MiniMap] Ошибка при кэшировании позиции {pos}: {e.Message}");
                        _colorCache[pos] = _pixelColor_NotFound;
                    }
                }
            }

            _cachedPixelsCount = _colorCache.Count;
            _cacheInitialized = true;

            ///Debug.Log($"[MG_MiniMap] Кэш инициализирован: {_cachedPixelsCount} пикселей");
        }

        private void ClearCache()
        {
            _cellDataCache?.Clear();
            _fogCache?.Clear();
            _colorCache?.Clear();
            _dirtyPixels.Clear();
            _lastFogState?.Clear(); // НОВОЕ
            _cacheInitialized = false;
            _cachedPixelsCount = 0;
            _fogStateChanged = false; // НОВОЕ
        }

        private void InitializeTexture()
        {
            if (_texture == null || _texture.width != _mapWidthFromTilemap || _texture.height != _mapHeightFromTilemap)
            {
                if (_texture != null)
                    DestroyImmediate(_texture);

                _texture = new Texture2D(_mapWidthFromTilemap, _mapHeightFromTilemap, TextureFormat.RGB24, false);
                _texture.filterMode = FilterMode.Point;
                _texture.anisoLevel = 1;
                _texture.mipMapBias = -0.5f;

                ///Debug.Log($"[MG_MiniMap] Создана новая текстура {_mapWidthFromTilemap}x{_mapHeightFromTilemap}");
            }
        }
        #endregion

        #region Обновление мини-карты
        private IEnumerator UpdateMinimap()
        {
            _isCoroutineStarted = true;

            // Инициализируем кэш и текстуру
            InitializeCache();
            InitializeTexture();

            if (_fullRefreshNeeded)
            {
                yield return StartCoroutine(GenerateFullMinimap());
                _fullRefreshNeeded = false;
                _fogStateChanged = false; // Сбрасываем флаг после полного обновления
            }
            else if (_useIncrementalUpdates && (_dirtyPixels.Count > 0 || _fogStateChanged))
            {
                yield return StartCoroutine(UpdateDirtyPixels());
                _fogStateChanged = false; // Сбрасываем флаг после инкрементального обновления
            }

            _isCoroutineStarted = false;
        }

        private IEnumerator GenerateFullMinimap()
        {
            ///Debug.Log($"[MG_MiniMap] Полное обновление мини-карты {_mapWidthFromTilemap}x{_mapHeightFromTilemap}");

            int processedPixels = 0;
            int totalPixels = _mapWidthFromTilemap * _mapHeightFromTilemap;

            for (int x = 0; x < _mapWidthFromTilemap; x++)
            {
                for (int y = 0; y < _mapHeightFromTilemap; y++)
                {
                    UpdateSinglePixel(x, y, false); // false = не использовать кэш, получать свежие данные
                    processedPixels++;

                    // Делаем паузу только после обработки большого количества пикселей
                    if (processedPixels >= _pixelsPerFrame)
                    {
                        processedPixels = 0;
                        yield return null;
                    }
                }
            }

            _texture.Apply();
            UpdateSprite();

            ///Debug.Log($"[MG_MiniMap] Полное обновление завершено: {totalPixels} пикселей");
        }

        private IEnumerator UpdateDirtyPixels()
        {
            if (_dirtyPixels.Count == 0 && !_fogStateChanged) yield break;

            ///Debug.Log($"[MG_MiniMap] Инкрементальное обновление: {_dirtyPixels.Count} пикселей, fogChanged: {_fogStateChanged}");

            int processed = 0;
            var pixelsToUpdate = new List<Vector3Int>(_dirtyPixels);

            foreach (var pos in pixelsToUpdate)
            {
                if (IsValidPosition(pos))
                {
                    UpdateSinglePixel(pos.x, pos.y, false); // Получаем свежие данные
                    processed++;

                    if (processed >= _pixelsPerFrame)
                    {
                        processed = 0;
                        yield return null;
                    }
                }
            }

            _texture.Apply();
            _dirtyPixels.Clear();

            ///Debug.Log($"[MG_MiniMap] Инкрементальное обновление завершено");
        }

        private void UpdateSinglePixel(int x, int y, bool useCache = true)
        {
            Vector3Int pos = new Vector3Int(x, y, 0);
            Color pixelColor = Color.black;

            try
            {
                if (_useCaching && _cacheInitialized && useCache)
                {
                    // Используем кэшированные данные
                    if (_fogCache.ContainsKey(pos) && !_fogCache[pos])
                    {
                        if (_groundTilemap.GetTile(pos) != null)
                        {
                            pixelColor = _colorCache.ContainsKey(pos) ? _colorCache[pos] : _pixelColor_NotFound;
                        }
                        else
                        {
                            pixelColor = Color.white;
                        }
                    }
                }
                else
                {
                    // Получаем свежие данные
                    MG_HexCellData cell = _map.GetCellData(pos);
                    bool isInFog = _turnManager.CurrentPlayer.IsCellBlackFog(cell.pos) && !_fogOfWar.IsEditorMode;

                    // Обновляем кэш свежими данными
                    if (_useCaching && _cacheInitialized)
                    {
                        _cellDataCache[pos] = cell;
                        _fogCache[pos] = isInFog;
                        _colorCache[pos] = GetPixelColorForCell(cell);
                    }

                    if (!isInFog)
                    {
                        if (_groundTilemap.GetTile(pos) != null)
                        {
                            pixelColor = GetPixelColorForCell(cell);
                        }
                        else
                        {
                            pixelColor = Color.white;
                        }
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[MG_MiniMap] Ошибка при обновлении пикселя {pos}: {e.Message}");
                pixelColor = _pixelColor_NotFound;
            }

            _texture.SetPixel(x, y, pixelColor);
        }

        private Color GetPixelColorForCell(MG_HexCellData cell)
        {
            if (cell.cellType?.ColorOnMinimap != null && cell.cellType.ColorOnMinimap != Color.clear)
            {
                return cell.cellType.ColorOnMinimap;
            }

            // Fallback на старую систему цветов по terrain
            switch (cell.cellType.Terrain)
            {
                case Map.Terrain.Field:
                    return _pixelColor_grassland;
                case Map.Terrain.Hills:
                    return _pixelColor_Hill;
                case Map.Terrain.Mountains:
                    return _pixelColor_Mountains;
                case Map.Terrain.Ocean:
                case Map.Terrain.Lake:
                    return _pixelColor_Water;
                default:
                    return _pixelColor_NotFound;
            }
        }

        private bool IsValidPosition(Vector3Int pos)
        {
            return pos.x >= 0 && pos.x < _mapWidthFromTilemap &&
                   pos.y >= 0 && pos.y < _mapHeightFromTilemap;
        }
        #endregion

        #region Остальные методы (без изменений)
        private void ClearMinimap()
        {
            if (_minimapSpriteRenderer.sprite != null)
            {
                _minimapSpriteRenderer.sprite = null;
            }
        }

        private void UpdateSprite()
        {
            if (_texture == null) return;

            _minimapSpriteRenderer.sprite = Sprite.Create(_texture,
                new Rect(0, 0, _mapWidthFromTilemap, _mapHeightFromTilemap),
                Vector2.zero);

            SetSpriteScaleAndMoveCamera();
        }

        private void CreateBoundsPositions()
        {
            if (initializated) return;

            _NE_obj = new GameObject("NE (dynamically created)");
            _SE_obj = new GameObject("SE (dynamically created)");
            _SW_obj = new GameObject("SW (dynamically created)");
            _NW_obj = new GameObject("NW (dynamically created)");

            _NE_obj.transform.SetParent(this.transform);
            _SE_obj.transform.SetParent(this.transform);
            _SW_obj.transform.SetParent(this.transform);
            _NW_obj.transform.SetParent(this.transform);

            _NE_obj.SetActive(false);
            _SE_obj.SetActive(false);
            _SW_obj.SetActive(false);
            _NW_obj.SetActive(false);
        }

        private void SetBoundsPosition()
        {
            MG_HexCellData cell;

            cell = _map.GetCellData(new Vector3Int(0, 0, 0));
            _SW_obj.transform.position = cell.worldPos;

            cell = _map.GetCellData(new Vector3Int(_map.Size.x - 1, _map.Size.y - 1, 0));
            _NE_obj.transform.position = cell.worldPos;

            cell = _map.GetCellData(new Vector3Int(_map.Size.x - 1, 0, 0));
            _SE_obj.transform.position = cell.worldPos;

            cell = _map.GetCellData(new Vector3Int(0, _map.Size.y - 1, 0));
            _NW_obj.transform.position = cell.worldPos;

            _mapHeightAndWidthInPixels = new Vector2(_SE_obj.transform.position.x, _NW_obj.transform.position.y);
        }

        private void AddBoundsObjectsToCameraWatcher()
        {
            if (initializated) return;

            _multipleTargetCamera.AddWatcher(_SW_obj);
            _multipleTargetCamera.AddWatcher(_NE_obj);
            _multipleTargetCamera.AddWatcher(_SE_obj);
            _multipleTargetCamera.AddWatcher(_NW_obj);
        }

        private void SetSpriteScaleAndMoveCamera()
        {
            Vector2 mapHeightAndWidthInPixels = _mapHeightAndWidthInPixels;

            float unitySize_x = _mapWidthFromTilemap * 0.01f;
            float unitySize_y = _mapHeightFromTilemap * 0.01f;

            float x = mapHeightAndWidthInPixels.x / unitySize_x;
            float y = mapHeightAndWidthInPixels.y / unitySize_y;

            _minimapSpriteRenderer.transform.localScale = new Vector3(x, y, 1);
        }
        #endregion

        #region Debug методы
        [Button("Принудительное обновление")]
        private void DebugForceRefresh()
        {
            ForceFullRefresh();
        }

        [Button("Очистить кэш")]
        private void DebugClearCache()
        {
            ClearCache();
        }

        [Button("Симуляция движения юнита")]
        private void DebugSimulateUnitMove()
        {
            Vector3Int from = new Vector3Int(10, 10, 0);
            Vector3Int to = new Vector3Int(15, 15, 0);
            OnUnitMoved(from, to);
        }

        [Button("Симуляция смены хода")]
        private void DebugSimulateTurnChange()
        {
            OnTurnChanged();
        }
        #endregion
    }
}
