using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace MG_HexGameTBS.DebugTools
{
    public class MG_DebugMapResourcePlacer : MonoBehaviour
    {
        public int[,] _map;
        public int _mapWidth = 20; // Ширина карты
        public int _mapHeight = 20; // Высота карты
        public int _regionSize = 5; // Количество ресурсов для размещения
        public int _borderSize = 1; // Количество ресурсов для размещения
        private int _resourceNumber = 1;

        [Button]
        void StartGeneration()
        {
            _resourceNumber = 1;
            _map = CreateMap(_mapWidth, _mapHeight); // Создаем карту заданных размеров
            ///PrintMap(map, "Original Map:"); // Выводим изначальное состояние карты

            PlaceResources(_map); // Размещаем ресурсы на карте
            PrintMap(_map, "Modified Map:"); // Выводим измененное состояние карты
        }
        [Button]
        void StartGeneration_CONTINUE()
        {
            _resourceNumber++;
            PlaceResources(_map); // Размещаем ресурсы на карте
            PrintMap(_map, "CONTINUE Map:"); // Выводим измененное состояние карты
        }

        // Метод для создания карты заданного размера и заполнения ее нулями
        private int[,] CreateMap(int width, int height)
        {
            _map = new int[width, height];
            return _map;
        }

        // Метод для размещения ресурсов на карте
        private void PlaceResources(int[,] map)
        {
            int mapWidth = map.GetLength(0);
            int mapHeight = map.GetLength(1);
            int resourceSpacing = _regionSize; // Расстояние между ресурсами

            for (int x = 0; x < mapWidth; x += resourceSpacing)
            {
                for (int y = 0; y < mapHeight; y += resourceSpacing)
                {
                    // Находим случайную пустую клетку в текущей области
                    List<Vector2Int> emptyCells = new List<Vector2Int>();
                    for (int i = x + _borderSize; i < Mathf.Min(x + resourceSpacing - _borderSize, mapWidth); i++)
                    {
                        for (int j = y + _borderSize; j < Mathf.Min(y + resourceSpacing - _borderSize, mapHeight); j++)
                        {
                            if (map[i, j] == 0)
                            {
                                emptyCells.Add(new Vector2Int(i, j));
                            }
                        }
                    }

                    // Если в области нет пустых клеток, пропускаем эту область
                    if (emptyCells.Count == 0)
                    {
                        continue;
                    }

                    // Выбираем случайную пустую клетку из списка и размещаем ресурс в ней
                    Vector2Int randomEmptyCell = emptyCells[Random.Range(0, emptyCells.Count)];
                    map[randomEmptyCell.x, randomEmptyCell.y] = _resourceNumber;
                }
            }
        }

        // Метод для проверки, является ли размещение ресурса допустимым
        private bool IsResourcePlacementValid(int[,] map, int resourceX, int resourceY, List<Vector2Int> placedResourcePositions, int minSpacing)
        {
            int mapWidth = map.GetLength(0);
            int mapHeight = map.GetLength(1);

            // Проверяем, что позиция ресурса находится в пределах карты
            if (resourceX < 0 || resourceX >= mapWidth || resourceY < 0 || resourceY >= mapHeight)
            {
                return false;
            }

            // Проверяем, что ресурс находится на достаточном расстоянии от других ресурсов
            foreach (Vector2Int placedResourcePosition in placedResourcePositions)
            {
                if (Vector2Int.Distance(placedResourcePosition, new Vector2Int(resourceX, resourceY)) < minSpacing)
                {
                    return false;
                }
            }

            return true;
        }

        private void PrintMap(int[,] map, string label)
        {
            string mapString = "<color=white>" + label + "</color>\n";
            for (int y = 0; y < map.GetLength(1); y++)
            {
                for (int x = 0; x < map.GetLength(0); x++)
                {
                    // Определяем цвет для каждой области 5 на 5
                    string colorTag = GetColorTagForRegion(x, y);

                    // Добавляем текущее значение карты с применением цветового тега
                    mapString += colorTag + map[x, y] + "</color> ";
                }
                mapString += "\n";
            }
            Debug.Log(mapString);
        }

        private string GetColorTagForRegion(int x, int y)
        {
            // Определяем цвет для каждой области 5 на 5
            // В этом примере используем 20 различных цветов для каждой строки области
            // Вы можете настроить цвета по вашему усмотрению
            string[] colors = {
        "red", "green", "blue", "yellow", "orange",
        "cyan", "magenta", "purple", "lime", "pink",
        "teal", "lavender", "brown", "beige", "maroon",
        "mint", "olive", "coral", "navy", "grey"
    };
            int regionX = x / _regionSize;
            int regionY = y / _regionSize;
            int colorIndex = (regionX + regionY) % colors.Length;
            return "<color=" + colors[colorIndex] + ">";
        }
    }
}
