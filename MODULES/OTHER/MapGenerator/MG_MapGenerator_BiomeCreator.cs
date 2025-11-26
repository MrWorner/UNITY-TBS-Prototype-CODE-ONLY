using MG_HexGameTBS.Cleaner;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.Minimap;
using MG_HexGameTBS.RestrictionCameraArea;
using Obvious.Soap;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MG_HexGameTBS.MapGenerator
{
    public class MG_MapGenerator_BiomeCreator : MonoBehaviour
    {
        #region RegionColorAndPower
        [System.Serializable]
        public struct BiomeData
        {
            public MG_HexBiomeInfo BiomeInfo;
            public Color Color;
            public Biome Biome;
            public int SpawnPoints;///Min 1
            public float ProbabilityOfCapturingNewCellEveryTurn;///Min 0.0f, Max 1.0f
            public int SkipTurnAfterCaptureNewCell;///Min 0, Max 1000
            public int MinimumBonusToCaptureCellsAfterSpawn;///Min 0, Max 10000

            public BiomeData(MG_HexBiomeInfo biomeInfo, int spawnPoints, float probabilityOfCapturingNewCellEveryTurn, int skipTurnAfterCaptureNewCell, int minimumBonusToCaptureCellsAfterSpawn)
            {
                BiomeInfo = biomeInfo;
                Color = biomeInfo.Color;
                Biome = biomeInfo.BiomeType;
                ProbabilityOfCapturingNewCellEveryTurn = Mathf.Clamp(probabilityOfCapturingNewCellEveryTurn, 0.1f, 1f);
                SpawnPoints = Mathf.Clamp(spawnPoints, 1, 100);
                SkipTurnAfterCaptureNewCell = Mathf.Clamp(skipTurnAfterCaptureNewCell, 0, 1000);
                MinimumBonusToCaptureCellsAfterSpawn = Mathf.Clamp(minimumBonusToCaptureCellsAfterSpawn, 0, 1000);
            }

            [Button]
            public void ReInit()
            {
                Biome = BiomeInfo.BiomeType;
                Color = BiomeInfo.Color;
                ProbabilityOfCapturingNewCellEveryTurn = 1;
                SpawnPoints = 1;
            }
        }
        #endregion RegionColorAndPower

        #region Поля: Необходимые модули/компоненты 
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MiniMap _miniMap;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GameCleaner _gameCleaner;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_RestrictionCameraArea _restrictionCameraArea;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private SpriteRenderer _spriteRendererForPreview;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private List<MG_HexBiomeInfo> _biomes;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private IntVariable _randomSeed_Biomes;
        #endregion Поля: Необходимые модули/компоненты 

        #region Поля
        [BoxGroup("Settings"), SerializeField] private bool _randomizeSeed = true;
        [BoxGroup("Settings"), SerializeField] private int _regionDublicates = 1;
        [BoxGroup("Settings"), Required(InfoMessageType.Error), SerializeField] private int _minCellsByBiome = 500;/// 225
        [BoxGroup("Settings"), SerializeField] private int _spawnPoints = 1;
        [BoxGroup("Settings"), SerializeField] private float _probabilityOfCapturingNewCellEveryTurn = 1;
        [BoxGroup("Settings"), SerializeField] private int _skipTurnAfterCaptureNewCell = 0;
        [BoxGroup("Settings"), SerializeField] private int _minimumBonusToCaptureCellsAfterSpawn = 0;
        [BoxGroup("Settings"), SerializeField] private int _northPolarSize = 20;
        [BoxGroup("Settings"), SerializeField] private int _southPolarSize = 20;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private int _BiomeAmount = 0;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private Vector2Int _mapSize;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private Color[,] _mapLands;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private MG_HexCellType[,] _completedResultMap;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private MG_HexCellType[,] _lastGeneratedMap;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private Sprite _result;

        [ShowInInspector] public List<BiomeData> _biomeDataList = new List<BiomeData>();

        [BoxGroup("Debug"), SerializeField, ReadOnly] List<BiomeData> _colorRegions_result;
        [BoxGroup("Debug"), SerializeField, ReadOnly] MG_HexBiomeInfo[,] _mapDividedByRegions;
        private Dictionary<string, HashSet<Vector2Int>> _ownedRegions = new Dictionary<string, HashSet<Vector2Int>>();
        #endregion Поля

        System.Random _random = new System.Random();

        private Action<Sprite> _onResultDone;

        public Action<Sprite> OnResultDone { get => _onResultDone; set => _onResultDone = value; }
        public bool RandomizeSeed { get => _randomizeSeed; set => _randomizeSeed = value; }

        private void Awake()
        {
            if (_map == null) Debug.Log("<color=red>MG_MapGenerator_TerrainCreator Awake(): '_map' не задан!</color>", this);
            if (_gameCleaner == null) Debug.Log("<color=red>MG_MapGenerator_TerrainCreator Awake(): '_gameCleaner' не задан!</color>", this);
            if (_miniMap == null) Debug.Log("<color=red>MG_MapGenerator_TerrainCreator Awake(): '_miniMap' не задан!</color>", this);
            if (_restrictionCameraArea == null) Debug.Log("<color=red>MG_MapGenerator_TerrainCreator Awake(): '_restrictionCameraArea' не задан!</color>", this);
            if (_spriteRendererForPreview == null) Debug.Log("<color=red>MG_MapGenerator_TerrainCreator Awake(): '_spriteRendererForPreview' не задан!</color>", this);
            if (_randomSeed_Biomes == null) Debug.Log("<color=red>MG_MapGenerator_TerrainCreator Awake(): '_randomSeed_Biomes' не задан!</color>", this);
            if (_biomes.Any() == false) Debug.Log("<color=red>MG_MapGenerator_BiomeCreator Awake(): '_biomes' не задан!</color>", this);
        }

        #region Публичные методы
        [Button]
        public void ShowSprite()
        {
            _spriteRendererForPreview.gameObject.SetActive(true);
            _spriteRendererForPreview.sprite = _result;

        }

        [Button]
        public void HideSprite()
        {
            _spriteRendererForPreview.gameObject.SetActive(false);
        }

        [Button]
        public void GenerateBiomeMapCurrentMapRandomBiomeList()
        {
            _biomeDataList = new List<BiomeData>();
            _mapSize = _map.Size;

            CalculateMinBiomesByMapSize();
            FillBiomeList();
            AddRandomWastelandToBiomeList();

            StartGeneration(_map.Size);
            CreateSpriteFromBiomeColorMap();

            ShowSprite();
        }

        [Button]
        public void GenerateBiomeMapCurrentMapCurrentBiomeList()
        {
            _mapSize = _map.Size;
            _BiomeAmount = _biomeDataList.Count;

            StartGeneration(_map.Size);
            CreateSpriteFromBiomeColorMap();
            ShowSprite();
        }

        [Button]
        public void ApplyBiomeMapToTerrainCurrentMap()
        {
            if (_mapSize != _map.Size)
            {
                Debug.Log("<color=red>Размеры не совпадают!</color>", this);
                return;
            }

            var allCells = _map.GetAllCells();
            MG_HexCellType[,] terrainMap = new MG_HexCellType[_mapSize.x, _mapSize.y];

            foreach (var cell in allCells)
            {
                terrainMap[cell.pos.x, cell.pos.y] = cell.cellType;
            }

            foreach (var cellType in terrainMap)
            {
                if (cellType == null)
                {
                    Debug.Log("<color=red>Error to fil terrainMap! CellType is empty!</color>", this);
                    return;
                }
            }

            ApplyBiomeMapToTerrain(terrainMap);
            ApplyMapByCompletedResults();
            CreateSpriteByCompletedResult();
            //ShowSprite();
        }

        [Button]
        public void GenerateBiomeMap(Vector2Int mapSize)
        {
            if (_randomizeSeed)
            {
                _randomSeed_Biomes.Value = UnityEngine.Random.Range(Int32.MinValue, Int32.MaxValue);
            }

            _random = new System.Random(_randomSeed_Biomes);

            _biomeDataList = new List<BiomeData>();
            _mapSize = mapSize;

            CalculateMinBiomesByMapSize();
            FillBiomeList();
            AddRandomWastelandToBiomeList();

            StartGeneration(_mapSize);
            CreateSpriteFromBiomeColorMap();
            //ShowSprite();
        }

        public void ApplyMapByCompletedResults()
        {
            if (AreArraysEqual(_lastGeneratedMap, _completedResultMap))
            {
                return;
            }

            _gameCleaner.Execute(true);
            _map.DestroyAllCells();
            _map.SetMapSize(_mapSize.x, _mapSize.y);

            for (int y = 0; y < _mapSize.y; y++)
            {
                for (int x = 0; x < _mapSize.x; x++)
                {
                    Vector2Int pos = new Vector2Int(x, y);
                    _map.SetCellType(pos, _completedResultMap[x, y]);
                }
            }

            _lastGeneratedMap = _completedResultMap;

            ///---Подправить видимость мини-карты
            _miniMap.Init();

            ///---Подправить ограничение карты
            _restrictionCameraArea.Init();
        }

        public void ApplyBiomeMapToTerrain(MG_HexCellType[,] terrainMap)
        {
            _completedResultMap = new MG_HexCellType[_mapSize.x, _mapSize.y];

            for (int x = 0; x < _mapSize.x; x++)
            {
                for (int y = 0; y < _mapSize.y; y++)
                {
                    MG_HexCellType cellType = terrainMap[x, y];

                    Biome biome = Biome.Forest;
                    if (_mapDividedByRegions[x, y] != null)
                    {
                        biome = _mapDividedByRegions[x, y].BiomeType;
                    }
                    else
                    {
                        Debug.Log("<color=red>ApplyTerrainToBiomeMap(): Biome.NotSet! не задан!</color>pos= " + x + " " + y, this);
                    }

                    _completedResultMap[x, y] = MG_HexCellTypeLibrary.GetCellTypeByParameters(cellType.Terrain, cellType.Feature, biome);
                }
            }

            MG_BiomePatterns.MaxNorthPolarSize = _northPolarSize;
            MG_BiomePatterns.MaxSouthPolarSize = _southPolarSize;
            MG_BiomePatterns.SetSeed(_random.Next(int.MinValue, int.MaxValue));
            MG_BiomePatterns.ApplyBiomePattern(_completedResultMap);

            Debug.Log("<color=green>COMPLETED!</color>", this);
        }

        public void CreateSpriteByCompletedResult()
        {
            //var texture = new Texture2D(_mapSize.x, _mapSize.y, TextureFormat.ARGB32, false);
            var texture = new Texture2D(_mapSize.x, _mapSize.y);
            texture.filterMode = FilterMode.Point;
            texture.anisoLevel = 1;
            texture.mipMapBias = -0.5f;

            for (int y = 0; y < _mapSize.y; y++)
            {
                for (int x = 0; x < _mapSize.x; x++)
                {
                    texture.SetPixel(x, y, _completedResultMap[x, y].ColorOnMinimap);
                }
            }
            texture.Apply();

            _result = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
            _onResultDone?.Invoke(_result);
        }
        #endregion Публичные методы

        #region Личные методы
        public void StartGeneration(Vector2Int mapSize)
        {
            _ownedRegions = new Dictionary<string, HashSet<Vector2Int>>();
            _mapDividedByRegions = new MG_HexBiomeInfo[mapSize.x, mapSize.y];

            /*
            for (int i = 0; i < mapSize.x; i++)
            {
                for (int ii = 0; ii < mapSize.y; ii++)
                {
                    _mapDividedByRegions[i, ii] = null;
                }
            }
            */

            if (_regionDublicates < 1)
            {
                _regionDublicates = 1;
            }

            _colorRegions_result = new List<BiomeData>();
            int newRegionIndex = 0;
            foreach (var regionColor in _biomeDataList)
            {
                for (int ii = 0; ii < _regionDublicates; ii++)
                {
                    _colorRegions_result.Add(regionColor);

                    _ownedRegions.Add("Region_" + newRegionIndex, new HashSet<Vector2Int>());
                    newRegionIndex++;
                }
            }

            List<(Vector2Int, int)> spawnPoints = new List<(Vector2Int, int)>();

            for (int index = 0; index < _colorRegions_result.Count; index++)
            {
                BiomeData region = _colorRegions_result[index];
                for (int i = 0; i < region.SpawnPoints; i++)
                {
                    int randomX = _random.Next(mapSize.x);
                    int randomY = _random.Next(mapSize.y);
                    Vector2Int spawnPoint = new Vector2Int(randomX, randomY);

                    _mapDividedByRegions[randomX, randomY] = region.BiomeInfo;
                    spawnPoints.Add((spawnPoint, index));

                    _ownedRegions["Region_" + index].Add(spawnPoint);

                    Queue<Vector2Int> bonusQueue = new Queue<Vector2Int>();
                    bonusQueue.Enqueue(spawnPoint);

                    while (region.MinimumBonusToCaptureCellsAfterSpawn > 0 && bonusQueue.Count > 0)
                    {
                        Vector2Int currentPoint = bonusQueue.Dequeue();
                        Vector2Int[] hexNeighbors = GetHexNeighbors(currentPoint);
                        List<Vector2Int> validNeighbors = new List<Vector2Int>();

                        for (int ii = 0; ii < hexNeighbors.Length; ii++)
                        {
                            int newX = hexNeighbors[ii].x;
                            int newY = hexNeighbors[ii].y;

                            if (newX >= 0 && newX < mapSize.x && newY >= 0 && newY < mapSize.y && _mapDividedByRegions[newX, newY] == null)
                            {
                                validNeighbors.Add(new Vector2Int(newX, newY));
                            }
                        }

                        int bonusCaptures = Math.Min(region.MinimumBonusToCaptureCellsAfterSpawn, validNeighbors.Count);
                        region.MinimumBonusToCaptureCellsAfterSpawn -= bonusCaptures;

                        for (int ii = 0; ii < bonusCaptures; ii++)
                        {
                            int selectedNeighborIndex = _random.Next(validNeighbors.Count);
                            Vector2Int selectedNeighbor = validNeighbors[selectedNeighborIndex];
                            validNeighbors.RemoveAt(selectedNeighborIndex);

                            _mapDividedByRegions[selectedNeighbor.x, selectedNeighbor.y] = region.BiomeInfo;
                            spawnPoints.Add((selectedNeighbor, index));
                            //emptyCells--;

                            _ownedRegions["Region_" + index].Add(selectedNeighbor);

                            bonusQueue.Enqueue(selectedNeighbor);
                        }
                    }
                }
            }

            List<int> skipTurnsLeft = new List<int>(_colorRegions_result.Count);
            for (int i = 0; i < _colorRegions_result.Count; i++)
            {
                skipTurnsLeft.Add(0);
            }

            int emptyCells = mapSize.x * mapSize.y - spawnPoints.Count;

            while (emptyCells > 0)
            {
                int randomIndex = _random.Next(spawnPoints.Count);
                var (spawnPoint, regionIndex) = spawnPoints[randomIndex];
                BiomeData region = _colorRegions_result[regionIndex];

                if (skipTurnsLeft[regionIndex] > 0)
                {
                    skipTurnsLeft[regionIndex]--;
                    continue;
                }

                if (_random.NextDouble() <= region.ProbabilityOfCapturingNewCellEveryTurn)
                {
                    Vector2Int[] hexNeighbors = GetHexNeighbors(spawnPoint);
                    List<Vector2Int> validNeighbors = new List<Vector2Int>();

                    for (int i = 0; i < hexNeighbors.Length; i++)
                    {
                        int newX = hexNeighbors[i].x;
                        int newY = hexNeighbors[i].y;

                        if (newX >= 0 && newX < mapSize.x && newY >= 0 && newY < mapSize.y && _mapDividedByRegions[newX, newY] == null)
                        {
                            validNeighbors.Add(new Vector2Int(newX, newY));
                        }
                    }

                    if (validNeighbors.Count > 0)
                    {
                        int selectedNeighborIndex = _random.Next(validNeighbors.Count);
                        Vector2Int selectedNeighbor = validNeighbors[selectedNeighborIndex];

                        _mapDividedByRegions[selectedNeighbor.x, selectedNeighbor.y] = region.BiomeInfo;
                        spawnPoints.Add((selectedNeighbor, regionIndex));
                        emptyCells--;

                        _ownedRegions["Region_" + regionIndex].Add(selectedNeighbor);

                        skipTurnsLeft[regionIndex] = region.SkipTurnAfterCaptureNewCell;
                    }
                    else
                    {
                        spawnPoints.RemoveAt(randomIndex);
                    }
                }
            }

            /**
            int currentRegion = 0;
            foreach (var item in _ownedRegions)
            {
                string htmlColor = ColorUtility.ToHtmlStringRGBA(_colorRegions_result[currentRegion].Color);
                Debug.Log($"<color=green>Region = </color>{item.Key} total: {item.Value.Count} <color=#{htmlColor}>Color= {_colorRegions_result[currentRegion].Color}</color>", this);
                currentRegion++;
            }
            **/
        }

        private void CalculateMinBiomesByMapSize()
        {
            int cellAmount = _mapSize.x * _mapSize.y;

            if (cellAmount > 0)
            {
                _BiomeAmount = cellAmount / _minCellsByBiome;
            }
            else
            {
                Debug.Log("<color=red>MG_MapGenerator_TerrainCreator CalculateMinBiomesByMapSize(): 0 клеток!</color>", this);
            }

            if (_BiomeAmount == 0)
            {
                _BiomeAmount = 1;
            }
        }

        private void CreateSpriteFromBiomeColorMap()
        {
            var texture = new Texture2D(_mapSize.x, _mapSize.y);
            texture.filterMode = FilterMode.Point;
            texture.anisoLevel = 1;
            texture.mipMapBias = -0.5f;

            for (int y = 0; y < _mapSize.y; y++)
            {
                for (int x = 0; x < _mapSize.x; x++)
                {
                    if (_mapDividedByRegions[x, y] != null)
                    {
                        texture.SetPixel(x, y, _mapDividedByRegions[x, y].Color);
                    }
                    else
                    {
                        texture.SetPixel(x, y, Color.black);
                        Debug.Log("<color=red>Error: Empty Biome info</color> x= " + x + " | y= " + y, this);
                    }
                }
            }
            texture.Apply();

            _result = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
            _onResultDone?.Invoke(_result);
        }

        private void FillBiomeList()
        {
            ///IReadOnlyList<MG_HexBiomeInfo> biomes = MG_HexBiomeInfoLibrary.Instance.Items;

            for (int i = 0; i < _BiomeAmount; i++)
            {
                int randomIndex = _random.Next(0, _biomes.Count);
                MG_HexBiomeInfo randomBiome = _biomes[randomIndex];

                BiomeData data = new BiomeData(randomBiome, _spawnPoints, _probabilityOfCapturingNewCellEveryTurn, _skipTurnAfterCaptureNewCell, _minimumBonusToCaptureCellsAfterSpawn);
                _biomeDataList.Add(data);
            }
        }

        private void AddRandomWastelandToBiomeList()
        {
            IReadOnlyList<MG_HexBiomeInfo> biomes = MG_HexBiomeInfoLibrary.Instance.Items;

            foreach (var biome in biomes)
            {
                if (biome.BiomeType == Biome.Wasteland)
                {
                    for (int i = 0; i < _BiomeAmount; i++)
                    {
                        float probabilityOfCapturingNewCellEveryTurn = _random.Next(5, 20)/100f;
                        int skipTurnAfterCaptureNewCell = _random.Next(0, 3);
                        int minimumBonusToCaptureCellsAfterSpawn = _random.Next(3, 35);

                        BiomeData data = new BiomeData(biome, 1, probabilityOfCapturingNewCellEveryTurn, skipTurnAfterCaptureNewCell, minimumBonusToCaptureCellsAfterSpawn);
                        _biomeDataList.Add(data);
                    }
                    return;
                }
            }
        }
        private Vector2Int[] GetHexNeighbors(Vector2Int point)
        {
            Vector2Int[] neighbors = new Vector2Int[6];
            bool isOddRow = point.y % 2 == 0;

            neighbors[0] = new Vector2Int(point.x - 1, point.y);
            neighbors[1] = new Vector2Int(point.x + 1, point.y);
            neighbors[2] = new Vector2Int(point.x + (isOddRow ? 0 : 1), point.y - 1);
            neighbors[3] = new Vector2Int(point.x + (isOddRow ? -1 : 0), point.y - 1);
            neighbors[4] = new Vector2Int(point.x + (isOddRow ? -1 : 0), point.y + 1);
            neighbors[5] = new Vector2Int(point.x + (isOddRow ? 0 : 1), point.y + 1);

            return neighbors;
        }


        private bool AreArraysEqual(MG_HexCellType[,] array1, MG_HexCellType[,] array2)
        {
            if (array1 == null || array2 == null)
            {
                return false;
            }

            int width = array1.GetLength(0);
            int height = array1.GetLength(1);

            // Проверяем, что размеры массивов совпадают
            if (width != array2.GetLength(0) || height != array2.GetLength(1))
            {
                return false;
            }

            // Сравниваем каждый элемент массива
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    if (array1[i, j] != array2[i, j])
                    {
                        return false; // Если хоть один элемент отличается, возвращаем false
                    }
                }
            }

            return true; // Все элементы совпадают
        }
        #endregion Личные методы
    }
}