using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MG_GrownBiomesGeneratorChatGPT : MonoBehaviour
{
    /// <summary>
    /// СДЕЛАНО ПО СТАТЬЕ http://cuberite.xoft.cz/docs/Generator.html
    /// </summary>

    [OnValueChanged("UpdateFinalSize")]
    public Vector2Int initialMapSize;
    [OnValueChanged("UpdateFinalSize")]
    public int iterations = 4;

    public bool _cutBoringWater = false;
    public int _cutBoringWater_waterBorderSize = 5;



    [SerializeField, ReadOnly] Vector2Int _finalSize;
    public int expand_X = 0;


    public SpriteRenderer _spriteRenderer;

    private Color[,] _map;
    private Color[,] _initialMap;

    public Color[] _colorBiomes_v3;

    private void Start()
    {
        UpdateFinalSize();
    }

    private void UpdateFinalSize()
    {
        _finalSize = new Vector2Int(initialMapSize.x * (int)Mathf.Pow(2, iterations) - (int)Mathf.Pow(2, iterations) + 1,
                                   initialMapSize.y * (int)Mathf.Pow(2, iterations) - (int)Mathf.Pow(2, iterations) + 1);
    }

    void Init()
    {
        _finalSize = new Vector2Int(initialMapSize.x * (int)Mathf.Pow(2, iterations) - (int)Mathf.Pow(2, iterations) + 1,
                                   initialMapSize.y * (int)Mathf.Pow(2, iterations) - (int)Mathf.Pow(2, iterations) + 1);

        ///finalSize = new Vector2Int(Mathf.Min(finalSize.x, _maximumSizeForResult.x), Mathf.Min(finalSize.y, _maximumSizeForResult.y));

        _map = new Color[_finalSize.x, _finalSize.y];

        _initialMap = new Color[initialMapSize.x, initialMapSize.y];
        System.Random random = new System.Random();


        for (int i = 0; i < initialMapSize.x; i++)
        {
            for (int j = 0; j < initialMapSize.y; j++)
            {
                float r = (float)random.NextDouble();
                float g = (float)random.NextDouble();
                float b = (float)random.NextDouble();

                Color randomColor = new Color(r, g, b);

                _initialMap[i, j] = randomColor;
            }
        }
    }

    #region Дополнительные методы
    void InitAsSource()
    {
        initialMapSize = new Vector2Int(3, 3);


        _finalSize = new Vector2Int(initialMapSize.x * (int)Mathf.Pow(2, iterations) - (int)Mathf.Pow(2, iterations) + 1,
                                   initialMapSize.y * (int)Mathf.Pow(2, iterations) - (int)Mathf.Pow(2, iterations) + 1);
        _map = new Color[_finalSize.x, _finalSize.y];

        _initialMap = new Color[initialMapSize.x, initialMapSize.y];

        Color pinkColor = new Color(1.0f, 0.7529412f, 0.7960784f);

        _initialMap[0, 0] = Color.blue;
        _initialMap[1, 0] = Color.blue;
        _initialMap[2, 0] = Color.yellow;


        _initialMap[0, 1] = Color.green;
        _initialMap[1, 1] = pinkColor;
        _initialMap[2, 1] = Color.black;


        _initialMap[0, 2] = Color.red;
        _initialMap[1, 2] = Color.green;
        _initialMap[2, 2] = Color.cyan;
    }

    void InitIsland_3x3()
    {
        initialMapSize = new Vector2Int(3, 3);


        _finalSize = new Vector2Int(initialMapSize.x * (int)Mathf.Pow(2, iterations) - (int)Mathf.Pow(2, iterations) + 1,
                                   initialMapSize.y * (int)Mathf.Pow(2, iterations) - (int)Mathf.Pow(2, iterations) + 1);
        _map = new Color[_finalSize.x, _finalSize.y];

        _initialMap = new Color[initialMapSize.x, initialMapSize.y];

        _initialMap[0, 0] = Color.blue;
        _initialMap[1, 0] = Color.blue;
        _initialMap[2, 0] = Color.blue;


        _initialMap[0, 1] = Color.blue;
        _initialMap[1, 1] = Color.green;
        _initialMap[2, 1] = Color.blue;


        _initialMap[0, 2] = Color.blue;
        _initialMap[1, 2] = Color.blue;
        _initialMap[2, 2] = Color.blue;
    }

    void InitIsland_4x4()
    {
        initialMapSize = new Vector2Int(4, 4);


        _finalSize = new Vector2Int(initialMapSize.x * (int)Mathf.Pow(2, iterations) - (int)Mathf.Pow(2, iterations) + 1,
                                   initialMapSize.y * (int)Mathf.Pow(2, iterations) - (int)Mathf.Pow(2, iterations) + 1);
        _map = new Color[_finalSize.x, _finalSize.y];

        _initialMap = new Color[initialMapSize.x, initialMapSize.y];

        _initialMap[0, 0] = Color.blue;
        _initialMap[1, 0] = Color.blue;
        _initialMap[2, 0] = Color.blue;
        _initialMap[3, 0] = Color.blue;


        _initialMap[0, 1] = Color.blue;
        _initialMap[1, 1] = Color.green;
        _initialMap[2, 1] = Color.yellow;
        _initialMap[3, 1] = Color.blue;


        _initialMap[0, 2] = Color.blue;
        _initialMap[1, 2] = Color.blue;
        _initialMap[2, 2] = Color.green;
        _initialMap[3, 2] = Color.blue;


        _initialMap[0, 3] = Color.blue;
        _initialMap[1, 3] = Color.blue;
        _initialMap[2, 3] = Color.blue;
        _initialMap[3, 3] = Color.blue;
    }

    void InitIsland_5x5()
    {
        initialMapSize = new Vector2Int(5, 5);


        _finalSize = new Vector2Int(initialMapSize.x * (int)Mathf.Pow(2, iterations) - (int)Mathf.Pow(2, iterations) + 1,
                                   initialMapSize.y * (int)Mathf.Pow(2, iterations) - (int)Mathf.Pow(2, iterations) + 1);
        _map = new Color[_finalSize.x, _finalSize.y];

        _initialMap = new Color[initialMapSize.x, initialMapSize.y];

        _initialMap[0, 0] = Color.blue;
        _initialMap[1, 0] = Color.blue;
        _initialMap[2, 0] = Color.blue;
        _initialMap[3, 0] = Color.blue;
        _initialMap[4, 0] = Color.blue;


        _initialMap[0, 1] = Color.blue;
        _initialMap[1, 1] = Color.green;
        _initialMap[2, 1] = Color.white;
        _initialMap[3, 1] = Color.green;
        _initialMap[4, 1] = Color.blue;


        _initialMap[0, 2] = Color.blue;
        _initialMap[1, 2] = Color.green;
        _initialMap[2, 2] = Color.blue;
        _initialMap[3, 2] = Color.green;
        _initialMap[4, 2] = Color.blue;


        _initialMap[0, 3] = Color.blue;
        _initialMap[1, 3] = Color.green;
        _initialMap[2, 3] = Color.yellow;
        _initialMap[3, 3] = Color.green;
        _initialMap[4, 3] = Color.blue;


        _initialMap[0, 4] = Color.blue;
        _initialMap[1, 4] = Color.blue;
        _initialMap[2, 4] = Color.blue;
        _initialMap[3, 4] = Color.blue;
        _initialMap[4, 4] = Color.blue;
    }

    void InitIsland2_3x3()
    {
        initialMapSize = new Vector2Int(5, 5);


        _finalSize = new Vector2Int(initialMapSize.x * (int)Mathf.Pow(2, iterations) - (int)Mathf.Pow(2, iterations) + 1,
                                   initialMapSize.y * (int)Mathf.Pow(2, iterations) - (int)Mathf.Pow(2, iterations) + 1);
        _map = new Color[_finalSize.x, _finalSize.y];

        _initialMap = new Color[initialMapSize.x, initialMapSize.y];

        _initialMap[0, 0] = Color.blue;
        _initialMap[1, 0] = Color.blue;
        _initialMap[2, 0] = Color.blue;
        _initialMap[3, 0] = Color.blue;
        _initialMap[4, 0] = Color.blue;

        _initialMap[0, 1] = Color.blue;
        _initialMap[1, 1] = Color.white;
        _initialMap[2, 1] = Color.white;
        _initialMap[3, 1] = Color.white;
        _initialMap[4, 1] = Color.blue;


        _initialMap[0, 2] = Color.blue;
        _initialMap[1, 2] = Color.green;
        _initialMap[2, 2] = Color.green;
        _initialMap[3, 2] = Color.green;
        _initialMap[4, 2] = Color.blue;

        _initialMap[0, 3] = Color.blue;
        _initialMap[1, 3] = Color.yellow;
        _initialMap[2, 3] = Color.yellow;
        _initialMap[3, 3] = Color.yellow;
        _initialMap[4, 3] = Color.blue;

        _initialMap[0, 4] = Color.blue;
        _initialMap[1, 4] = Color.blue;
        _initialMap[2, 4] = Color.blue;
        _initialMap[3, 4] = Color.blue;
        _initialMap[4, 4] = Color.blue;

    }

    void Init_ColorBiomes_v3_3x3()
    {
        _finalSize = new Vector2Int(initialMapSize.x * (int)Mathf.Pow(2, iterations) - (int)Mathf.Pow(2, iterations) + 1,
                                   initialMapSize.y * (int)Mathf.Pow(2, iterations) - (int)Mathf.Pow(2, iterations) + 1);

        ///finalSize = new Vector2Int(Mathf.Min(finalSize.x, _maximumSizeForResult.x), Mathf.Min(finalSize.y, _maximumSizeForResult.y));

        _map = new Color[_finalSize.x, _finalSize.y];

        _initialMap = new Color[initialMapSize.x, initialMapSize.y];
        System.Random random = new System.Random();


        for (int i = 0; i < initialMapSize.x; i++)
        {
            for (int j = 0; j < initialMapSize.y; j++)
            {
                int randomIndex = random.Next(_colorBiomes_v3.Length);
                Color randomColor = _colorBiomes_v3[randomIndex];

                _initialMap[i, j] = randomColor;
            }
        }
    }
    #endregion


    void GenerateBiomes()
    {
        System.Random random = new System.Random();

        Color[,] currentMap = _initialMap;
        for (int iteration = 0; iteration < iterations; iteration++)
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
                    newMap[i * 2, j * 2 + 1] = random.Next(2) == 0 ? a : b;
                    newMap[i * 2 + 1, j * 2] = random.Next(2) == 0 ? a : c;
                    int randomChoice = random.Next(4);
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

        _map = currentMap;
    }

    [Button]
    void ShowResult()
    {
        Init();
        GenerateBiomes();
        //ExpandTheMap(200, 180);
        for (int i = 0; i < expand_X; i++)
        {
            AddNewColumnInMiddleOfTheMap();
        }
        

        _spriteRenderer.gameObject.SetActive(true);

        var texture = new Texture2D(_finalSize.x, _finalSize.y);
        texture.filterMode = FilterMode.Point;
        texture.anisoLevel = 1;
        texture.mipMapBias = -0.5f;

        for (int i = 0; i < _finalSize.x; i++)
        {
            for (int j = 0; j < _finalSize.y; j++)
            {
                texture.SetPixel(i, j, _map[i, j]);
            }
        }

        texture.Apply();
        _spriteRenderer.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
    }

    /// <summary>
    /// Для удаления скучной слоя воды
    /// </summary>
    /// <param name="initialMap"></param>
    /// <param name="borderSize"></param>
    /// <returns></returns>
    public Color[,] TrimWater(Color[,] initialMap, int borderSize)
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

    #region Дополнительные методы
    [Button]
    void GenerateResultFromExample()
    {
        InitAsSource();
        GenerateBiomes();

        _spriteRenderer.gameObject.SetActive(true);

        var texture = new Texture2D(_finalSize.x, _finalSize.y);
        texture.filterMode = FilterMode.Point;
        texture.anisoLevel = 1;
        texture.mipMapBias = -0.5f;

        for (int i = 0; i < _finalSize.x; i++)
        {
            for (int j = 0; j < _finalSize.y; j++)
            {
                texture.SetPixel(i, j, _map[i, j]);
            }
        }

        texture.Apply();
        _spriteRenderer.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
    }

    [Button]
    void GeneratePangea_3x3()
    {
        InitIsland_3x3();
        GenerateBiomes();

        if (_cutBoringWater)
        {
            _map = TrimWater(_map, _cutBoringWater_waterBorderSize);
            int width = _map.GetLength(0); // Получить ширину newMap
            int height = _map.GetLength(1); // Получить высоту newMap

            _finalSize = new Vector2Int(width, height);
        }


        _spriteRenderer.gameObject.SetActive(true);

        var texture = new Texture2D(_finalSize.x, _finalSize.y);
        texture.filterMode = FilterMode.Point;
        texture.anisoLevel = 1;
        texture.mipMapBias = -0.5f;

        for (int i = 0; i < _finalSize.x; i++)
        {
            for (int j = 0; j < _finalSize.y; j++)
            {
                texture.SetPixel(i, j, _map[i, j]);
            }
        }

        texture.Apply();
        _spriteRenderer.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
    }

    [Button]
    void GeneratePangea_4x4()
    {
        InitIsland_4x4();
        GenerateBiomes();

        if (_cutBoringWater)
        {
            _map = TrimWater(_map, _cutBoringWater_waterBorderSize);
            int width = _map.GetLength(0); // Получить ширину newMap
            int height = _map.GetLength(1); // Получить высоту newMap

            _finalSize = new Vector2Int(width, height);
        }

        _spriteRenderer.gameObject.SetActive(true);

        var texture = new Texture2D(_finalSize.x, _finalSize.y);
        texture.filterMode = FilterMode.Point;
        texture.anisoLevel = 1;
        texture.mipMapBias = -0.5f;

        for (int i = 0; i < _finalSize.x; i++)
        {
            for (int j = 0; j < _finalSize.y; j++)
            {
                texture.SetPixel(i, j, _map[i, j]);
            }
        }

        texture.Apply();
        _spriteRenderer.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
    }

    [Button]
    void GeneratePangea_5x5()
    {
        InitIsland_5x5();
        GenerateBiomes();

        if (_cutBoringWater)
        {
            _map = TrimWater(_map, _cutBoringWater_waterBorderSize);
            int width = _map.GetLength(0); // Получить ширину newMap
            int height = _map.GetLength(1); // Получить высоту newMap

            _finalSize = new Vector2Int(width, height);
        }

        _spriteRenderer.gameObject.SetActive(true);

        var texture = new Texture2D(_finalSize.x, _finalSize.y);
        texture.filterMode = FilterMode.Point;
        texture.anisoLevel = 1;
        texture.mipMapBias = -0.5f;

        for (int i = 0; i < _finalSize.x; i++)
        {
            for (int j = 0; j < _finalSize.y; j++)
            {
                texture.SetPixel(i, j, _map[i, j]);
            }
        }

        texture.Apply();
        _spriteRenderer.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
    }

    [Button]
    void GeneratePangeaWithDesertSnowGrass_3x3()
    {
        InitIsland2_3x3();
        GenerateBiomes();

        if (_cutBoringWater)
        {
            _map = TrimWater(_map, _cutBoringWater_waterBorderSize);
            int width = _map.GetLength(0); // Получить ширину newMap
            int height = _map.GetLength(1); // Получить высоту newMap

            _finalSize = new Vector2Int(width, height);
        }

        _spriteRenderer.gameObject.SetActive(true);

        var texture = new Texture2D(_finalSize.x, _finalSize.y);
        texture.filterMode = FilterMode.Point;
        texture.anisoLevel = 1;
        texture.mipMapBias = -0.5f;

        for (int i = 0; i < _finalSize.x; i++)
        {
            for (int j = 0; j < _finalSize.y; j++)
            {
                texture.SetPixel(i, j, _map[i, j]);
            }
        }

        texture.Apply();
        _spriteRenderer.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
    }

    [Button]
    void GenerateColorBiomes_3x3()
    {
        Init_ColorBiomes_v3_3x3();
        GenerateBiomes();

        _spriteRenderer.gameObject.SetActive(true);

        var texture = new Texture2D(_finalSize.x, _finalSize.y);
        texture.filterMode = FilterMode.Point;
        texture.anisoLevel = 1;
        texture.mipMapBias = -0.5f;

        for (int i = 0; i < _finalSize.x; i++)
        {
            for (int j = 0; j < _finalSize.y; j++)
            {
                texture.SetPixel(i, j, _map[i, j]);
            }
        }

        texture.Apply();
        _spriteRenderer.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
    }
    #endregion

    void ExpandTheMap(int x, int y)
    {
        if (x <= _finalSize.x && y <= _finalSize.y) return;

        int newWidth = Math.Max(x, _finalSize.x);
        int newHeight = Math.Max(y, _finalSize.y);

        Color[,] expandedMap = new Color[newWidth, newHeight];

        int offsetX = (newWidth - _finalSize.x) / 2;
        int offsetY = (newHeight - _finalSize.y) / 2;

        // Copy the old map to the new map, keeping the old cells in the center
        for (int i = 0; i < _finalSize.x; i++)
        {
            for (int j = 0; j < _finalSize.y; j++)
            {
                expandedMap[i + offsetX, j + offsetY] = _map[i, j];
            }
        }

        // Fill the new cells with the "Zoom" logic
        System.Random random = new System.Random();
        for (int i = 0; i < newWidth - 1; i++)
        {
            for (int j = 0; j < newHeight - 1; j++)
            {
                if (i < offsetX || i >= offsetX + _finalSize.x || j < offsetY || j >= offsetY + _finalSize.y)
                {
                    Color a = expandedMap[Mathf.Clamp(i - 1, 0, newWidth - 1), Mathf.Clamp(j - 1, 0, newHeight - 1)];
                    Color b = expandedMap[Mathf.Clamp(i - 1, 0, newWidth - 1), Mathf.Clamp(j + 1, 0, newHeight - 1)];
                    Color c = expandedMap[Mathf.Clamp(i + 1, 0, newWidth - 1), Mathf.Clamp(j - 1, 0, newHeight - 1)];
                    Color d = expandedMap[Mathf.Clamp(i + 1, 0, newWidth - 1), Mathf.Clamp(j + 1, 0, newHeight - 1)];

                    int randomChoice = random.Next(4);
                    if (randomChoice == 0)
                    {
                        expandedMap[i, j] = a;
                    }
                    else if (randomChoice == 1)
                    {
                        expandedMap[i, j] = b;
                    }
                    else if (randomChoice == 2)
                    {
                        expandedMap[i, j] = c;
                    }
                    else
                    {
                        expandedMap[i, j] = d;
                    }
                }
            }
        }

        _map = expandedMap;
        _finalSize = new Vector2Int(newWidth, newHeight);
    }


    void AddNewColumnInMiddleOfTheMap()
    {
        System.Random random = new System.Random();
        int newWidth = _finalSize.x + 1;
        int newHeight = _finalSize.y;

        Color[,] expandedMap = new Color[newWidth, newHeight];

        int middle = _finalSize.x / 2;

        // Copy the old map to the new map, adding a new column in the middle
        for (int i = 0; i < newWidth; i++)
        {
            for (int j = 0; j < newHeight; j++)
            {
                if (i == middle)
                {
                    expandedMap[i, j] = Color.yellow;

                    int leftIndex = Mathf.Clamp(i - 1, 0, _finalSize.x - 1);
                    int rightIndex = Mathf.Clamp(i + 1, 0, _finalSize.x - 1);
                    int topIndex = Mathf.Clamp(j - 1, 0, _finalSize.y - 1);
                    int bottomIndex = Mathf.Clamp(j + 1, 0, _finalSize.y - 1);

                    Color a = _map[leftIndex, j];
                    Color b = _map[rightIndex, j];

                    int randomChoice = random.Next(2);
                    if (randomChoice == 0)
                    {
                        expandedMap[i, j] = a;
                    }
                    else
                    {
                        expandedMap[i, j] = b;
                    }

                    //Color a = map[leftIndex, topIndex];
                    //Color b = map[leftIndex, bottomIndex];
                    //Color c = map[rightIndex, topIndex];
                    //Color d = map[rightIndex, bottomIndex];

                    //int randomChoice = random.Next(4);
                    //if (randomChoice == 0)
                    //{
                    //    expandedMap[i, j] = a;
                    //}
                    //else if (randomChoice == 1)
                    //{
                    //    expandedMap[i, j] = b;
                    //}
                    //else if (randomChoice == 2)
                    //{
                    //    expandedMap[i, j] = c;
                    //}
                    //else
                    //{
                    //    expandedMap[i, j] = d;
                    //}

                }
                else
                {
                    int oldX = i < middle ? i : i - 1;
                    expandedMap[i, j] = _map[oldX, j];
                }
            }
        }

        _map = expandedMap;
        _finalSize = new Vector2Int(newWidth, newHeight);
    }
}