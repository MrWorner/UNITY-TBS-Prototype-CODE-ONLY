using MG_HexGameTBS;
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
    public class MG_MapGenerator_TerrainCreator : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты 
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MiniMap _miniMap;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GameCleaner _gameCleaner;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_RestrictionCameraArea _restrictionCameraArea;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private SpriteRenderer _spriteRendererForPreview;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private IntVariable _randomSeed_Terrain;
        #endregion Поля: Необходимые модули/компоненты 

        #region Поля
        [BoxGroup("Settings"), SerializeField] private bool _randomizeSeed = true;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private Color[,] _mapLands;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private MG_HexCellType[,] _resultMap;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private MG_HexCellType[,] _lastGeneratedMap;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField] private float _detailiation = 3.33f;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private float _seed = 0f;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private float _xOffset = 0;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private float _yOffset = 0;

        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Field;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Field_Woods;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Field_HeavyWoods;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Hills;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Hills_Woods;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Hills_HeavyWoods;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Mountains;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Mountains_Woods;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Mountains_HeavyWoods;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Lake;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Ocean;

        [BoxGroup("Debug"), SerializeField, ReadOnly] private Sprite _result;
        #endregion Поля

        System.Random _random = new System.Random();

        private Action<Sprite> _onResultDone;

        public Action<Sprite> OnResultDone { get => _onResultDone; set => _onResultDone = value; }
        public MG_HexCellType[,] ResultMap { get => _resultMap; }
        public bool RandomizeSeed { get => _randomizeSeed; set => _randomizeSeed = value; }

        private void Awake()
        {
            if (_map == null) Debug.Log("<color=red>MG_MapGenerator_TerrainCreator Awake(): '_map' не задан!</color>", this);
            if (_gameCleaner == null) Debug.Log("<color=red>MG_MapGenerator_TerrainCreator Awake(): '_gameCleaner' не задан!</color>", this);
            if (_miniMap == null) Debug.Log("<color=red>MG_MapGenerator_TerrainCreator Awake(): '_miniMap' не задан!</color>", this);
            if (_restrictionCameraArea == null) Debug.Log("<color=red>MG_MapGenerator_TerrainCreator Awake(): '_restrictionCameraArea' не задан!</color>", this);
            if (_spriteRendererForPreview == null) Debug.Log("<color=red>MG_MapGenerator_TerrainCreator Awake(): '_spriteRendererForPreview' не задан!</color>", this);
            if (_randomSeed_Terrain == null) Debug.Log("<color=red>MG_MapGenerator_TerrainCreator Awake(): '_randomSeed_Terrain' не задан!</color>", this);
        }

        private void Start()
        {
            _cellType_Field = MG_HexCellTypeLibrary.FindAndGetElement("forest_field");
            _cellType_Field_Woods = MG_HexCellTypeLibrary.FindAndGetElement("forest_field_woods");
            _cellType_Field_HeavyWoods = MG_HexCellTypeLibrary.FindAndGetElement("forest_field_heavywoods");
            _cellType_Hills = MG_HexCellTypeLibrary.FindAndGetElement("forest_hills");
            _cellType_Hills_Woods = MG_HexCellTypeLibrary.FindAndGetElement("forest_hills_woods");
            _cellType_Hills_HeavyWoods = MG_HexCellTypeLibrary.FindAndGetElement("forest_hills_heavywoods");
            _cellType_Mountains = MG_HexCellTypeLibrary.FindAndGetElement("forest_mountains");
            _cellType_Mountains_Woods = MG_HexCellTypeLibrary.FindAndGetElement("forest_mountains_woods");
            _cellType_Mountains_HeavyWoods = MG_HexCellTypeLibrary.FindAndGetElement("forest_mountains_heavywoods");
            _cellType_Lake = MG_HexCellTypeLibrary.FindAndGetElement("forest_lake");
            _cellType_Ocean = MG_HexCellTypeLibrary.FindAndGetElement("forest_ocean");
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
        public void GenerateAndShowSpriteCurrentSize()
        {
            var size = _map.Size;
            _mapLands = new Color[size.x, size.y];

            StartGeneration();
            GenerateSprite();
            ShowSprite();
        }

        [Button]
        public void GenerateAndShowSpriteCurrentSize_EXPERIMENTAL()
        {
            var size = _map.Size;
            _mapLands = new Color[size.x, size.y];

            StartGeneration_Experimental();
            GenerateSprite();
            ShowSprite();
        }

        [Button]
        public void GenerateAndShowSpriteCurrentMapShape()
        {
            var size = _map.Size;
            _mapLands = new Color[size.x, size.y];

            for (int x = 0; x < size.x; x++)
            {
                for (int y = 0; y < size.y; y++)
                {
                    Map.Terrain terrainType = _map.GetCellType(new Vector2Int(x, y)).Terrain;
                    _mapLands[x, y] = terrainType == Map.Terrain.Ocean ? Color.blue : Color.green;
                }
            }

            //StartGeneration();
            GenerateTerrainMap(_mapLands);
            GenerateSprite();
            ShowSprite();
        }

        [Button]
        public void Apply()
        {
            ApplyCompleteResultToMap();
        }

        public void GenerateTerrainMap(Color[,] mapLands)
        {
            _mapLands = mapLands;

            StartGeneration();
            //ShowSprite();
        }

        public void GeneratePreview()
        {
            GenerateSprite();
        }

        public void ApplyCompleteResultToMap()
        {
            if (AreArraysEqual(_lastGeneratedMap, _resultMap))
            {
                return;
            }

            int width = _resultMap.GetLength(0);
            int height = _resultMap.GetLength(1);

            _gameCleaner.Execute(true);
            _map.DestroyAllCells();
            _map.SetMapSize(width, height);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2Int pos = new Vector2Int(x, y);

                    _map.SetCellType(pos, _resultMap[x, y]);
                }
            }

            _lastGeneratedMap = _resultMap;

            ///---Подправить видимость мини-карты
            _miniMap.Init();

            ///---Подправить ограничение карты
            _restrictionCameraArea.Init();
        }
        #endregion Публичные методы

        #region Личные методы
        private void StartGeneration()
        {
            if (_mapLands == null)
            {
                return;
            }

            RandomSeed();
            RandomOffset();

            int height = _mapLands.GetLength(1);
            int width = _mapLands.GetLength(0);
            _resultMap = new MG_HexCellType[width, height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (_mapLands[x, y] == Color.blue)
                    {
                        _resultMap[x, y] = _cellType_Ocean;
                        continue;
                    }

                    ///Vector2 uv = (2.0f * new Vector2(x, y) - new Vector2(Width, Height)) / Height;
                    Vector2 uv = (2.0f * new Vector2(x, y) - new Vector2(_xOffset, _yOffset)) / 75f;

                    var part1 = new Vector3(uv.x * 5.0f, uv.y * 5.0f, _seed) * 0.02f;
                    var part2 = Heightmap(part1) - new Vector3(1.0f, 1.0f, 1.0f);
                    var part3 = new Vector4(part2.x, part2.y, part2.z, 1.0f);

                    float color = Mathf.Clamp(part3.x, 0.0f, 1.0f);

                    if (color < 0.1f)
                    {
                        //_resultMap[x, y] = _cellType_Lake;
                        //_resultMap[x, y] = _cellType_Hills;
                        _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Field, _cellType_Hills, 25);
                    }
                    else if (color < 0.2f)
                    {
                        _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Field, _cellType_Field_Woods, 10);
                    }
                    else if (color < 0.3f)
                    {
                        _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Field, _cellType_Field_Woods, 20);
                    }
                    else if (color < 0.55f)
                    {
                        _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Field, _cellType_Field_Woods, 30);
                        if (_resultMap[x, y] == _cellType_Field_Woods)
                        {
                            _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Field_Woods, _cellType_Field_HeavyWoods, 10);
                        }
                    }
                    else if (color < 0.65f)
                    {
                        _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Field, _cellType_Field_Woods, 40);
                        if (_resultMap[x, y] == _cellType_Field_Woods)
                        {
                            _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Field_Woods, _cellType_Field_HeavyWoods, 15);
                        }
                    }
                    else if (color < 0.75f)
                    {
                        _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Field, _cellType_Field_Woods, 80);
                        if (_resultMap[x, y] == _cellType_Field_Woods)
                        {
                            _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Field_Woods, _cellType_Field_HeavyWoods, 20);
                        }
                    }
                    else if (color < 0.85f)
                    {
                        _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Hills, _cellType_Hills_Woods, 40);
                    }
                    else if (color < 0.90f)
                    {
                        _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Hills, _cellType_Hills_Woods, 40);
                        if (_resultMap[x, y] == _cellType_Hills_Woods)
                        {
                            _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Hills_Woods, _cellType_Hills_HeavyWoods, 10);
                        }
                    }
                    else if (color < 0.95f)
                    {
                        _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Hills, _cellType_Hills_Woods, 75);
                        if (_resultMap[x, y] == _cellType_Hills_Woods)
                        {
                            _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Hills_Woods, _cellType_Hills_HeavyWoods, 20);
                        }
                    }
                    else if (color < 0.99f)
                    {
                        _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Hills, _cellType_Mountains, 50);

                        if (_resultMap[x, y] == _cellType_Mountains)
                        {
                            _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Mountains, _cellType_Mountains_Woods, 70);
                            if (_resultMap[x, y] == _cellType_Mountains_Woods)
                            {
                                _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Mountains_Woods, _cellType_Mountains_HeavyWoods, 15);
                            }
                        }
                        else
                        {
                            _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Hills, _cellType_Hills_Woods, 50);
                            if (_resultMap[x, y] == _cellType_Hills_Woods)
                            {
                                _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Hills_Woods, _cellType_Hills_HeavyWoods, 20);
                            }
                        }
                    }
                    else
                    {
                        _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Hills, _cellType_Mountains, 80);

                        if (_resultMap[x, y] == _cellType_Mountains)
                        {
                            _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Mountains, _cellType_Mountains_Woods, 70);
                            if (_resultMap[x, y] == _cellType_Mountains_Woods)
                            {
                                _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Mountains_Woods, _cellType_Mountains_HeavyWoods, 30);
                            }
                        }
                        else
                        {
                            _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Hills, _cellType_Hills_Woods, 50);
                            if (_resultMap[x, y] == _cellType_Hills_Woods)
                            {
                                _resultMap[x, y] = GetCellTypeBetweenChoices(_cellType_Hills_Woods, _cellType_Hills_HeavyWoods, 20);
                            }
                        }
                    }
                }
            }

            AddCoastBetweenOceanAndLand();
        }

        private void StartGeneration_Experimental()
        {
            if (_mapLands == null)
            {
                return;
            }

            RandomSeed();
            RandomOffset();

            int height = _mapLands.GetLength(1);
            int width = _mapLands.GetLength(0);
            _resultMap = new MG_HexCellType[width, height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (_mapLands[x, y] == Color.blue)
                    {
                        _resultMap[x, y] = _cellType_Ocean;
                        continue;
                    }

                    ///Vector2 uv = (2.0f * new Vector2(x, y) - new Vector2(Width, Height)) / Height;
                    Vector2 uv = (2.0f * new Vector2(x, y) - new Vector2(_xOffset, _yOffset)) / 75f;

                    var part1 = new Vector3(uv.x * 5.0f, uv.y * 5.0f, _seed) * 0.02f;
                    var part2 = Heightmap(part1) - new Vector3(1.0f, 1.0f, 1.0f);
                    var part3 = new Vector4(part2.x, part2.y, part2.z, 1.0f);

                    float color = Mathf.Clamp(part3.x, 0.0f, 1.0f);

                    if (color < 0.45f)
                    {
                        _resultMap[x, y] = _cellType_Field;
                    }
                    else if (color < 0.55f)
                    {
                        _resultMap[x, y] = _cellType_Field_Woods;
                    }
                    else
                    {
                        _resultMap[x, y] = _cellType_Field;
                    }
                }
            }
        }

        private void GenerateSprite()
        {
            int width = _mapLands.GetLength(0);
            int height = _mapLands.GetLength(1);

            var texture = new Texture2D(width, height);
            texture.filterMode = FilterMode.Point;
            texture.anisoLevel = 1;
            texture.mipMapBias = -0.5f;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    texture.SetPixel(x, y, _resultMap[x, y].ColorOnMinimap);
                }
            }

            texture.Apply();
            _result = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);

            _onResultDone?.Invoke(_result);
        }

        private MG_HexCellType GetCellTypeBetweenChoices(MG_HexCellType A, MG_HexCellType B, int chanceForB)
        {
            return _random.Next(0, 101) > chanceForB ? A : B;
        }

        private void RandomSeed()
        {
            if (_randomizeSeed)
            {
                _randomSeed_Terrain.Value = UnityEngine.Random.Range(Int32.MinValue, Int32.MaxValue);
            }

            _random = new System.Random(_randomSeed_Terrain);
        }

        private void RandomOffset()
        {
            _xOffset = _random.Next(-9999, 9999);
            _xOffset = _random.Next(-9999, 9999);
            _yOffset = _random.Next(-9999, 9999);
        }

        private Vector3 Heightmap(Vector3 n)
        {
            Vector3 x1 = (5.0f * n);
            Vector3 x2 = (5.0f * n * 3.0f);

            return new Vector3(FBM(x1 + new Vector3(FBM(x2), FBM(x2), FBM(x2)) * 0.05f), 0.0f, 0.0f);
        }

        private float GenerateNoise(Vector3 n)
        {
            return Mathf.Repeat(Mathf.Sin(Vector3.Dot(n, new Vector3(95.43583f, 93.323197f, 94.993431f))) * 65536.32f, 1.0f);
        }

        private float Perlin_a(Vector3 n)
        {
            Vector3 baseV = new Vector3(Mathf.Floor(n.x * 64.0f), Mathf.Floor(n.y * 64.0f), Mathf.Floor(n.z * 64.0f)) * 0.015625f;
            float a = GenerateNoise(baseV);
            float b = GenerateNoise(baseV + new Vector3(0.015625f, 0.0f, 0.0f));
            float c = GenerateNoise(baseV + new Vector3(0.0f, 0.015625f, 0.0f));
            float d = GenerateNoise(baseV + new Vector3(0.015625f, 0.015625f, 0.0f));
            Vector3 p = (n - baseV) * 64.0f;
            float t = Mathf.Lerp(a, b, p.x);
            float tt = Mathf.Lerp(c, d, p.x);
            return Mathf.Lerp(t, tt, p.y);
        }

        private float Perlin_b(Vector3 n)
        {
            Vector3 baseV = new Vector3(n.x, n.y, Mathf.Floor(n.z * 64.0f) * 0.015625f);
            Vector3 p = (n - baseV) * 64.0f;
            float front = Perlin_a(baseV + new Vector3(0.0f, 0.0f, 0.0f));
            float back = Perlin_a(baseV + new Vector3(0.0f, 0.0f, 0.015625f));
            return Mathf.Lerp(front, back, p.z);
        }

        private float FBM(Vector3 n)
        {
            float total = 0.0f;
            float m1 = _detailiation;///<---ДЕТАЛИЗАЦИЯ КАРТЫ 1.0f
            float m2 = 0.1f;
            for (int i = 0; i < 5; i++)
            {
                total += Perlin_b(n * m1) * m2;
                m2 *= 2.0f;
                m1 *= 0.5f;
            }
            return total;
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

        private void AddCoastBetweenOceanAndLand()
        {
            int height = _mapLands.GetLength(1);
            int width = _mapLands.GetLength(0);

            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    if (_resultMap[i, j] == _cellType_Ocean || _resultMap[i, j] == _cellType_Lake)
                    {
                        continue;
                    }

                    var pos = new Vector3Int(i, j, 0);
                    var radius = _random.Next(2, 4);

                    for (int r = 1; r < radius; r++)
                    {
                        HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(pos), r);

                        foreach (Vector3Int hexCellPos in ringCells)
                        {
                            int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                            int row = hexCellPos.z;
                            Vector2Int correctedPos = new Vector2Int(col, -row);

                            // Проверяем, что координаты находятся в пределах массива
                            if (correctedPos.x >= 0 && correctedPos.x < _resultMap.GetLength(0) && correctedPos.y >= 0 && correctedPos.y < _resultMap.GetLength(1))
                            {
                                if (_resultMap[correctedPos.x, correctedPos.y] != _cellType_Ocean)
                                {
                                    continue;
                                }

                                _resultMap[correctedPos.x, correctedPos.y] = _cellType_Lake;
                            }
                        }
                    }
                }
            }
        }
        #endregion Личные методы
    }
}