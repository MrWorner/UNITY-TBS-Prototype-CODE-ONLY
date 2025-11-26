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
    public class MG_MapGenerator_LandPattern : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_HexCellTypeLibrary _hexCellTypeLibrary;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GameCleaner _gameCleaner;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MiniMap _miniMap;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_RestrictionCameraArea _restrictionCameraArea;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private IntVariable _randomSeed_Land;
        #endregion Поля: Необходимые модули/компоненты

        [OnValueChanged("UpdateFinalSize"), ReadOnly] private Vector2Int _initialMapSize;
        [OnValueChanged("UpdateFinalSize"), SerializeField] private int _iterations = 4;
        [BoxGroup("Settings"), SerializeField] private bool _cutBoringWater = false;
        [BoxGroup("Settings"), SerializeField] private int _cutBoringWater_waterBorderSize = 5;
        [BoxGroup("Settings"), SerializeField] private bool _randomizeSeed = true;
        [SerializeField, ReadOnly] private Vector2Int _finalSize;
        [BoxGroup("Результат"), SerializeField, ReadOnly] private Sprite _result;

        [BoxGroup("Debug"), SerializeField, ReadOnly] private Color[,] _finalMap;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private Color[,] _initialMap;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private Color[,] _lastGeneratedMap;

        System.Random _random = new System.Random();

        private Action<Sprite> _onResultDone;
        private Action _onUpdatedFinalSize;

        public Sprite Result { get => _result; }
        public Vector2Int FinalSize { get => _finalSize; }
        public Color[,] FinalMap { get => _finalMap; }
        public Action<Sprite> OnResultDone { get => _onResultDone; set => _onResultDone = value; }
        public bool CutBoringWater { get => _cutBoringWater; set => _cutBoringWater = value; }
        public int CutBoringWater_waterBorderSize { get => _cutBoringWater_waterBorderSize; set => _cutBoringWater_waterBorderSize = value; }
        public Vector2Int InitialMapSize { get => _initialMapSize; }
        public Action OnUpdatedFinalSize { get => _onUpdatedFinalSize; set => _onUpdatedFinalSize = value; }
        public bool RandomizeSeed { get => _randomizeSeed; set => _randomizeSeed = value; }

        private void Awake()
        {
            if (_hexCellTypeLibrary == null) Debug.Log("<color=red>MG_MapGenerator_LandPattern Awake(): '_hexCellTypeLibrary' не задан!</color>", this);
            if (_map == null) Debug.Log("<color=red>MG_MapGenerator_LandPattern Awake(): '_map' не задан!</color>", this);
            if (_gameCleaner == null) Debug.Log("<color=red>MG_MapGenerator_LandPattern Awake(): '_gameCleaner' не задан!</color>", this);
            if (_miniMap == null) Debug.Log("<color=red>MG_MapGenerator_LandPattern Awake(): '_miniMap' не задан!</color>", this);
            if (_restrictionCameraArea == null) Debug.Log("<color=red>MG_MapGenerator_LandPattern Awake(): '_restrictionCameraArea' не задан!</color>", this);
            if (_randomSeed_Land == null) Debug.Log("<color=red>MG_MapGenerator_LandPattern Awake(): '_randomSeed_Land' не задан!</color>", this);
        }

        public void GenerateMap()
        {
            if (AreArraysEqual(_lastGeneratedMap, _finalMap))
            {
                Debug.Log("<color=green>AreArraysEqual: TRUE!!</color>", this);
                return;
            }

            var cellType_Field = MG_HexCellTypeLibrary.FindAndGetElement("forest_field");
            var cellType_Ocean = MG_HexCellTypeLibrary.FindAndGetElement("forest_ocean");

            int width = _finalMap.GetLength(0);
            int height = _finalMap.GetLength(1);

            _gameCleaner.Execute(true);
            _map.DestroyAllCells();
            _map.SetMapSize(width, height);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2Int pos = new Vector2Int(x, y);
                    if (_finalMap[x,y] == Color.green)
                    {
                        _map.SetCellType(pos, cellType_Field);
                    }
                    else
                    {
                        _map.SetCellType(pos, cellType_Ocean);
                    }
                }
            }

            _lastGeneratedMap = _finalMap;

            ///---Подправить видимость мини-карты
            _miniMap.Init();

            ///---Подправить ограничение карты
            _restrictionCameraArea.Init();
        }

        public void SetInitialSize(int x, int y)
        {
            _initialMapSize = new Vector2Int(x, y);
            UpdateFinalSize();
        }

        public void SetIterationAmount(int value)
        {
            _iterations = value;
            UpdateFinalSize();
        }


        public void StartGeneration(Color[,] pattern)
        {
            if (_randomizeSeed)
            {
                _randomSeed_Land.Value = UnityEngine.Random.Range(Int32.MinValue, Int32.MaxValue);
            }

            InitArray(pattern);
            GenerateLand();

            if (_cutBoringWater)
            {
                _finalMap = TrimWater(_finalMap, _cutBoringWater_waterBorderSize);
                int width = _finalMap.GetLength(0); // Получить ширину newMap
                int height = _finalMap.GetLength(1); // Получить высоту newMap

                _finalSize = new Vector2Int(width, height);
            }

            var texture = new Texture2D(_finalSize.x, _finalSize.y);
            texture.filterMode = FilterMode.Point;
            texture.anisoLevel = 1;
            texture.mipMapBias = -0.5f;

            for (int i = 0; i < _finalSize.x; i++)
            {
                for (int j = 0; j < _finalSize.y; j++)
                {
                    texture.SetPixel(i, j, _finalMap[i, j]);
                }
            }

            texture.Apply();
            _result = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);

            _onResultDone?.Invoke(_result);
            _onUpdatedFinalSize?.Invoke();
        }

        private void InitArray(Color[,] pattern)
        {
            int xSize = pattern.GetLength(0); // размер по первому измерению
            int ySize = pattern.GetLength(1); // размер по второму измерению

            _initialMapSize = new Vector2Int(xSize, ySize);

            _finalSize = new Vector2Int(_initialMapSize.x * (int)Mathf.Pow(2, _iterations) - (int)Mathf.Pow(2, _iterations) + 1,
                                       _initialMapSize.y * (int)Mathf.Pow(2, _iterations) - (int)Mathf.Pow(2, _iterations) + 1);
            _finalMap = new Color[_finalSize.x, _finalSize.y];

            _initialMap = pattern;
        }

        private void GenerateLand()
        {          
            _random = new System.Random(_randomSeed_Land);

            Color[,] currentMap = _initialMap;
            for (int iteration = 0; iteration < _iterations; iteration++)
            {
                Vector2Int newSize = new Vector2Int(currentMap.GetLength(0) * 2 - 1, currentMap.GetLength(1) * 2 - 1);

                //RealFinalSize = new Vector2Int(newSize.x, newSize.y);

                Color[,] newMap = new Color[newSize.x, newSize.y];

                for (int i = 0; i < currentMap.GetLength(0) - 1; i++)
                {
                    for (int j = 0; j < currentMap.GetLength(1) - 1; j++)
                    {
                        Color a = currentMap[i, j];
                        Color b = currentMap[i, j + 1];
                        Color c = currentMap[i + 1, j];
                        Color d = currentMap[i + 1, j + 1];

                        newMap[i * 2, j * 2] = a;
                        newMap[i * 2, j * 2 + 1] = _random.Next(2) == 0 ? a : b;
                        newMap[i * 2 + 1, j * 2] = _random.Next(2) == 0 ? a : c;
                        int randomChoice = _random.Next(4);
                        if (randomChoice == 0)
                        {
                            newMap[i * 2 + 1, j * 2 + 1] = a;
                        }
                        else if (randomChoice == 1)
                        {
                            newMap[i * 2 + 1, j * 2 + 1] = b;
                        }
                        else if (randomChoice == 2)
                        {
                            newMap[i * 2 + 1, j * 2 + 1] = c;
                        }
                        else
                        {
                            newMap[i * 2 + 1, j * 2 + 1] = d;
                        }
                    }
                }

                // Handle the last row and column
                int lastRow = currentMap.GetLength(0) - 1;
                int lastCol = currentMap.GetLength(1) - 1;

                for (int i = 0; i < lastRow; i++)
                {
                    newMap[i * 2, newSize.y - 1] = currentMap[i, lastCol];
                    newMap[i * 2 + 1, newSize.y - 1] = currentMap[i + 1, lastCol];
                }

                for (int j = 0; j < lastCol; j++)
                {
                    newMap[newSize.x - 1, j * 2] = currentMap[lastRow, j];
                    newMap[newSize.x - 1, j * 2 + 1] = currentMap[lastRow, j + 1];
                }

                newMap[newSize.x - 1, newSize.y - 1] = currentMap[lastRow, lastCol];

                currentMap = newMap;
            }

            _finalMap = currentMap;
        }

        /// <summary>
        /// Для удаления скучной слоя воды
        /// </summary>
        /// <param name="initialMap"></param>
        /// <param name="borderSize"></param>
        /// <returns></returns>
        private Color[,] TrimWater(Color[,] initialMap, int borderSize)
        {
            int width = initialMap.GetLength(0);
            int height = initialMap.GetLength(1);

            int minX = width;
            int minY = height;
            int maxX = 0;
            int maxY = 0;

            // Найти границы острова
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (initialMap[x, y] != Color.blue)
                    {
                        minX = Math.Min(minX, x);
                        minY = Math.Min(minY, y);
                        maxX = Math.Max(maxX, x);
                        maxY = Math.Max(maxY, y);
                    }
                }
            }

            int trimmedWidth = maxX - minX + 1;
            int trimmedHeight = maxY - minY + 1;

            // Создать новый массив с учетом найденных границ и добавления границы размером borderSize
            int newWidth = trimmedWidth + 2 * borderSize;
            int newHeight = trimmedHeight + 2 * borderSize;

            Color[,] newMap = new Color[newWidth, newHeight];

            for (int y = 0; y < newHeight; y++)
            {
                for (int x = 0; x < newWidth; x++)
                {
                    if (x >= borderSize && x < newWidth - borderSize && y >= borderSize && y < newHeight - borderSize)
                    {
                        newMap[x, y] = initialMap[minX + x - borderSize, minY + y - borderSize];
                    }
                    else
                    {
                        newMap[x, y] = Color.blue;
                    }
                }
            }

            return newMap;
        }

        private void UpdateFinalSize()
        {
            _finalSize = new Vector2Int(_initialMapSize.x * (int)Mathf.Pow(2, _iterations) - (int)Mathf.Pow(2, _iterations) + 1, _initialMapSize.y * (int)Mathf.Pow(2, _iterations) - (int)Mathf.Pow(2, _iterations) + 1);
            _onUpdatedFinalSize?.Invoke();
        }

        private bool AreArraysEqual(Color[,] array1, Color[,] array2)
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
    }
}