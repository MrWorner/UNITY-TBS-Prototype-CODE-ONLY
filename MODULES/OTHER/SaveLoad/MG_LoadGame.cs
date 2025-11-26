/////////////////////////////////////////////////////////////////////////////////
//
//	MG_LoadGame.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Загрузчик сохранненой карты в формате JSON				
//
/////////////////////////////////////////////////////////////////////////////////

using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.FogOfWar;
using MG_HexGameTBS.Road;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.MapGenerator;
using MG_HexGameTBS.RiverBetweenCells;
using System;
using Obvious.Soap;
using System.IO.Compression;
using System.Text;
using MG_HexGameTBS.River;
using MG_HexGameTBS.Cliffs;
using MG_HexGameTBS.EarthquakeTrench;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.Building;

namespace MG_HexGameTBS.SaveLoad
{
    public class MG_LoadGame : MonoBehaviour
    {
        private static MG_LoadGame _instance;

        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_GlobalHexMap _map;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_MapGenerator _mapGenerator;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_HexCellTypeLibrary _hexCellTypeLibrary;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_HexRoadBuilder _roadBuilderSimCity;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_HexRoadLibrary _roadTileLibrary;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_HexRiverBetweenCellsBuilder _hexAdvancedRiverManager;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_HexResourceManager _resourceManager;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_HexResourceLibrary _resourceLibrary;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_FogOfWar _fogOfWar;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_HexDivisionTypeLibrary _hexUnitTypeLibrary;

        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private StringVariable _saveDirectory;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        private HashSet<Vector2Int> _resourceList;
        #endregion Поля

        #region Методы UNITY
        private void Awake()
        {
            _map = _map ?? MG_GameManager.GlobalHexMap;
            _mapGenerator = _mapGenerator ?? MG_GameManager.MapGenerator;
            //_hexCellTypeLibrary = _hexCellTypeLibrary ?? MG_GameManager.HexCellTypeLibrary;
            _roadBuilderSimCity = _roadBuilderSimCity ?? MG_GameManager.HexRoadBuilder;
            _roadTileLibrary = _roadTileLibrary ?? MG_GameManager.HexRoadLibrary;
            _hexAdvancedRiverManager = _hexAdvancedRiverManager ?? MG_GameManager.HexRiverBetweenCellsBuilder;
            _resourceManager = _resourceManager ?? MG_GameManager.ResourceManager;
            _resourceLibrary = _resourceLibrary ?? MG_GameManager.ResourceLibrary;
            _fogOfWar = _fogOfWar ?? MG_GameManager.FogOfWar;
            _hexUnitTypeLibrary = _hexUnitTypeLibrary ?? MG_GameManager.HexUnitTypeLibrary;

            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_LoadGame Awake(): найден лишний MG_LoadGame!</color>", this);




        }
        #endregion Методы UNITY

        #region Публичные методы
        [Button]
        public void Load()
        {
            Debug.Log("LOADING!");

            string directory = Path.Combine(Application.dataPath, _saveDirectory.Value);
            string dataPath = Path.Combine(directory, "SavedMap.txt");

            if (!File.Exists(dataPath))
            {
                Debug.LogWarning($"File not found: {dataPath}");
                return;
            }

            // Чтение из файла
            string[] lines = File.ReadAllLines(dataPath);

            // Шаг 1: Получение размера карты
            Vector2Int mapSize = ParseMapSize(lines[0]);
            if (mapSize == Vector2Int.zero)
            {
                Debug.LogWarning("Failed to parse map size");
                return;
            }

            // Генерация пустой карты
            MG_GameManager.MapGenerator.GenerateEmptyMap(mapSize);

            // Шаг 1: Загрузка типов клеток
            LoadCellTypes(mapSize, lines);

            // Шаг 2: Загрузка высоты клеток
            LoadHeights(lines);

            // Шаг 3: Загрузка рек
            LoadRivers(lines);

            // Шаг 4: Загрузка рек между клетками
            LoadRiversBetweenCells(lines);

            // Шаг 5: 
            LoadCliffs(lines);

            // Шаг 6: 
            LoadEarthquakeTrench(lines);

            // Шаг 7: 
            LoadResources(lines);

            // Шаг 8: Загрузка дорог
            LoadRoads(lines);

            // Шаг 9:
            LoadPlayerStarts(lines);

            LoadPlayerUnits(lines);
            LoadPlayerBorders(lines);
            LoadPlayerAllVisitedCells(lines);
            LoadBuildings(lines);
        }
        #endregion Публичные методы

        #region Личные методы
        private Vector2Int ParseMapSize(string line)
        {
            string[] sizeString = line.Split('x');
            if (sizeString.Length != 2 || !int.TryParse(sizeString[0], out int width) || !int.TryParse(sizeString[1], out int height))
            {
                return Vector2Int.zero;
            }
            return new Vector2Int(width, height);
        }

        private string DecompressString(string compressedText)
        {
            byte[] gZipBuffer = Convert.FromBase64String(compressedText);
            using (var memoryStream = new MemoryStream())
            {
                int dataLength = BitConverter.ToInt32(gZipBuffer, 0);
                memoryStream.Write(gZipBuffer, 4, gZipBuffer.Length - 4);

                var buffer = new byte[dataLength];

                memoryStream.Position = 0;
                using (var gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress))
                {
                    gZipStream.Read(buffer, 0, buffer.Length);
                }

                return Encoding.UTF8.GetString(buffer);
            }
        }

        // Метод для загрузки типов местности клеток
        private void LoadCellTypes(Vector2Int mapSize, string[] lines)
        {
            // Создание нового массива для хранения типов клеток
            string[,] cellTypeArray = new string[mapSize.x, mapSize.y];
            Dictionary<string, string> codeDictionary = new Dictionary<string, string>();

            // Шаг 1: Заполнение словаря кодов клеток
            int startIndex = 1; // Индекс первой строки с кодами клеток
            for (int i = startIndex; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrEmpty(line))
                {
                    // Достигнут конец списка кодов клеток
                    break;
                }

                string[] parts = line.Split(':');
                if (parts.Length != 2)
                {
                    Debug.LogWarning($"Invalid format in line {i}: {line}");
                    return;
                }

                string cellTypeId = parts[0];
                string code = parts[1];
                codeDictionary.Add(cellTypeId, code);
                startIndex++;
            }

            // Шаг 2: Заполнение массива типов клеток
            startIndex++;
            cellTypeArray = new string[mapSize.x, mapSize.y]; // Пересоздаем массив, чтобы не остался пустым
            for (int i = startIndex; i < lines.Length; i++)
            {
                string line = lines[i];

                if (string.IsNullOrEmpty(line))
                {
                    // Достигнут конец списка кодов клеток
                    break;
                }

                line = DecompressString(lines[i]);

                int row = i - startIndex;
                for (int j = 0; j < line.Length; j += 2) // Увеличиваем шаг до 2, чтобы считывать пары символов
                {
                    if (j + 1 >= line.Length)
                    {
                        Debug.LogWarning($"Incomplete pair at index {i}, column {j}");
                        break;
                    }
                    int col = j / 2; // Делим индекс на 2, так как каждая ячейка состоит из двух символов
                    cellTypeArray[row, col] = line.Substring(j, 2); // Считываем пару символов
                }
            }

            //Debug.Log("Map cell types loaded successfully");

            // Конвертация кодов клеток в их типы
            Dictionary<string, MG_HexCellType> codeDictionaryType = new Dictionary<string, MG_HexCellType>();
            foreach (var item in codeDictionary)
            {
                var cellType = MG_HexCellTypeLibrary.GetCellTypeById(item.Key);
                codeDictionaryType.Add(item.Value, cellType);
            }

            // Применение типов клеток на карту
            var map = MG_GameManager.GlobalHexMap;
            for (int i = 0; i < cellTypeArray.GetLength(0); i++)
            {
                for (int ii = 0; ii < cellTypeArray.GetLength(1); ii++)
                {
                    map.SetCellType(new Vector2Int(i, ii), codeDictionaryType[cellTypeArray[i, ii]]);
                }
            }
        }

        // Метод для загрузки высоты клеток
        private void LoadHeights(string[] lines)
        {
            // Найдем строку, с которой начинаются данные о высоте
            int heightSectionIndex = Array.FindIndex(lines, line => line == "Высоты клеток:");
            if (heightSectionIndex == -1)
            {
                Debug.LogWarning("Height section not found in save file.");
                return;
            }

            // Обрабатываем строки ниже заголовка "Высоты клеток:"
            var map = MG_GameManager.GlobalHexMap;
            for (int i = heightSectionIndex + 1; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrEmpty(line))
                    continue;

                // Формат строки: "Height x,y|x,y|x,y..."
                string[] parts = line.Split(' ');
                if (parts.Length != 2)
                {
                    Debug.LogWarning($"Invalid height line format in line {i}: {line}");
                    continue;
                }

                // Попытка получить высоту
                if (!int.TryParse(parts[0], out int height))
                {
                    Debug.LogWarning($"Invalid height value in line {i}: {line}");
                    continue;
                }

                // Разбираем координаты, разделённые символом '|'
                string[] coordinates = parts[1].Split('|');
                foreach (var coord in coordinates)
                {
                    string[] coords = coord.Split(',');
                    if (coords.Length != 2 || !int.TryParse(coords[0], out int x) || !int.TryParse(coords[1], out int y))
                    {
                        Debug.LogWarning($"Invalid coordinates format in line {i}: {coord}");
                        continue;
                    }

                    // Теперь вы можете вставить свой код для создания/применения высоты для клетки
                    var position = new Vector2Int(x, y);
                    map.CreateHeight(position, height);

                    // Лог или другой код для применения высоты
                    //Debug.Log($"Loaded height {height} for cell ({x},{y})");

                    map.TileMap.SetTileFlags((Vector3Int)position, TileFlags.None);
                    map.TileMap.SetColor((Vector3Int)position, Color.red);
                    map.TileMap_objects.SetTileFlags((Vector3Int)position, TileFlags.None);
                    map.TileMap_objects.SetColor((Vector3Int)position, Color.red);
                }
            }
        }

        // Метод для загрузки высоты клеток
        private void LoadRivers(string[] lines)
        {
            // Найдём строку, с которой начинаются данные о реках
            int riverSectionIndex = Array.FindIndex(lines, line => line == "Реки:");
            if (riverSectionIndex == -1 || riverSectionIndex + 1 >= lines.Length)
            {
                Debug.Log("River section not found or empty in save file.");
                return;
            }

            // Получаем строку с данными о реках
            string riverDataLine = lines[riverSectionIndex + 1];

            // Разбиваем строку на отдельные записи рек (разделитель - "|")
            string[] riverEntries = riverDataLine.Split('|', StringSplitOptions.RemoveEmptyEntries);

            //Debug.Log("<color=green>IT WORKS! riverEntries.Length= </color>" + riverEntries.Length, this);

            foreach (string entry in riverEntries)
            {
                // Разбиваем запись на координаты и ID типа реки
                string[] parts = entry.Split(' ');
                if (parts.Length != 3)
                {
                    Debug.Log($"Invalid river entry format: {entry}");
                    continue;
                }

                // Фильтрация чисел: убираем запятые и пробелы
                string xStr = new string(parts[0].Where(char.IsDigit).ToArray());
                string yStr = new string(parts[1].Where(char.IsDigit).ToArray());

                // Парсим координаты
                if (!int.TryParse(xStr, out int x) || !int.TryParse(yStr, out int y))
                {
                    Debug.Log($"Invalid river coordinates: {parts[0]} {parts[1]}");
                    continue;
                }

                Vector2Int pos = new Vector2Int(x, y);
                string riverTypeId = parts[2];
                //Debug.Log("<color=green>riverTypeId= </color>" + riverTypeId + " pos= " + pos, this);

                var riverType = MG_HexRiverLibrary.GetRiverTypeById(riverTypeId);
                if (riverType == null)
                {
                    Debug.Log($"Unknown river type ID: {riverTypeId}");
                    continue;
                }

                var map = MG_GameManager.GlobalHexMap;
                map.CreateRiver(pos, riverType);
            }
        }

        // Метод для загрузки высоты клеток
        private void LoadRiversBetweenCells(string[] lines)
        {
            // Найдём строку, с которой начинаются данные о реках
            int riverSectionIndex = Array.FindIndex(lines, line => line == "Реки между клетками:");
            if (riverSectionIndex == -1 || riverSectionIndex + 1 >= lines.Length)
            {
                Debug.Log("River Between Cells section not found or empty in save file.");
                return;
            }

            // Получаем строку с данными о реках
            string riverDataLine = lines[riverSectionIndex + 1];

            // Разбиваем строку на отдельные записи рек (разделитель - "|")
            string[] riverEntries = riverDataLine.Split('|', StringSplitOptions.RemoveEmptyEntries);

            //Debug.Log("<color=green>IT WORKS! riverEntries.Length= </color>" + riverEntries.Length, this);

            foreach (string entry in riverEntries)
            {
                // Разбиваем запись на координаты и ID типа реки
                string[] parts = entry.Split(' ');
                if (parts.Length != 3)
                {
                    Debug.Log($"Invalid River Between Cells entry format: {entry}");
                    continue;
                }

                // Фильтрация чисел: убираем запятые и пробелы
                string xStr = new string(parts[0].Where(char.IsDigit).ToArray());
                string yStr = new string(parts[1].Where(char.IsDigit).ToArray());

                // Парсим координаты
                if (!int.TryParse(xStr, out int x) || !int.TryParse(yStr, out int y))
                {
                    Debug.Log($"Invalid River Between Cells coordinates: {parts[0]} {parts[1]}");
                    continue;
                }

                Vector2Int pos = new Vector2Int(x, y);
                string riverTypeId = parts[2];
                //Debug.Log("<color=green>riverTypeId= </color>" + riverTypeId + " pos= " + pos, this);

                var riverType = MG_HexRiverBetweenCellsLibrary.GetRiverTypeById(riverTypeId);
                if (riverType == null)
                {
                    Debug.Log($"Unknown  River Between Cells type ID: {riverTypeId}");
                    continue;
                }

                var map = MG_GameManager.GlobalHexMap;
                map.CreateRiverBetweenCells(pos, riverType, riverType.LiquidType);
            }
        }

        // Метод для загрузки высоты клеток
        private void LoadCliffs(string[] lines)
        {
            // Найдём строку, с которой начинаются данные о Cliffs
            int sectionIndex = Array.FindIndex(lines, line => line == "Скалы:");
            if (sectionIndex == -1 || sectionIndex + 1 >= lines.Length)
            {
                Debug.Log("Cliffs section not found or empty in save file.");
                return;
            }

            // Получаем строку с данными о Cliffs
            string cliffsDataLine = lines[sectionIndex + 1];

            // Разбиваем строку на отдельные записи Cliffs (разделитель - "|")
            string[] cliffsEntries = cliffsDataLine.Split('|', StringSplitOptions.RemoveEmptyEntries);

            foreach (string entry in cliffsEntries)
            {
                // Разбиваем запись на координаты и ID типа
                string[] parts = entry.Split(' ');
                if (parts.Length != 3)
                {
                    Debug.Log($"Invalid Cliffs entry format: {entry}");
                    continue;
                }

                // Фильтрация чисел: убираем запятые и пробелы
                string xStr = new string(parts[0].Where(char.IsDigit).ToArray());
                string yStr = new string(parts[1].Where(char.IsDigit).ToArray());

                // Парсим координаты
                if (!int.TryParse(xStr, out int x) || !int.TryParse(yStr, out int y))
                {
                    Debug.Log($"Invalid Cliffs coordinates: {parts[0]} {parts[1]}");
                    continue;
                }

                Vector2Int pos = new Vector2Int(x, y);
                string riverTypeId = parts[2];

                var cliffsType = MG_HexCliffsLibrary.GetCliffsTypeById(riverTypeId);
                if (cliffsType == null)
                {
                    Debug.Log($"Unknown  River Between Cells type ID: {riverTypeId}");
                    continue;
                }

                var map = MG_GameManager.GlobalHexMap;
                map.CreateCliffs(pos, cliffsType);
            }
        }

        // Метод для загрузки высоты клеток
        private void LoadEarthquakeTrench(string[] lines)
        {
            // Найдём строку, с которой начинаются данные о EarthquakeTrench
            int riverSectionIndex = Array.FindIndex(lines, line => line == "Разломы:");
            if (riverSectionIndex == -1 || riverSectionIndex + 1 >= lines.Length)
            {
                Debug.Log("EarthquakeTrench section not found or empty in save file.");
                return;
            }

            // Получаем строку с данными о EarthquakeTrench
            string trenchDataLine = lines[riverSectionIndex + 1];

            // Разбиваем строку на отдельные записи EarthquakeTrench (разделитель - "|")
            string[] trenchEntries = trenchDataLine.Split('|', StringSplitOptions.RemoveEmptyEntries);

            foreach (string entry in trenchEntries)
            {
                // Разбиваем запись на координаты и ID типа EarthquakeTrench
                string[] parts = entry.Split(' ');
                if (parts.Length != 3)
                {
                    Debug.Log($"Invalid EarthquakeTrench entry format: {entry}");
                    continue;
                }

                // Фильтрация чисел: убираем запятые и пробелы
                string xStr = new string(parts[0].Where(char.IsDigit).ToArray());
                string yStr = new string(parts[1].Where(char.IsDigit).ToArray());

                // Парсим координаты
                if (!int.TryParse(xStr, out int x) || !int.TryParse(yStr, out int y))
                {
                    Debug.Log($"Invalid EarthquakeTrench coordinates: {parts[0]} {parts[1]}");
                    continue;
                }

                Vector2Int pos = new Vector2Int(x, y);
                string trenchTypeId = parts[2];

                var trenchType = MG_HexEarthquakeTrenchLibrary.GetxEarthquakeTrenchTypeById(trenchTypeId);
                if (trenchType == null)
                {
                    Debug.Log($"Unknown EarthquakeTrench type ID: {trenchTypeId}");
                    continue;
                }

                var map = MG_GameManager.GlobalHexMap;
                map.CreateEarthquakeTrench(pos, trenchType);
            }
        }

        // Метод для загрузки высоты клеток
        private void LoadResources(string[] lines)
        {
            int resourceSectionIndex = Array.FindIndex(lines, line => line == "Ресурсы:");
            if (resourceSectionIndex == -1 || resourceSectionIndex + 1 >= lines.Length)
            {
                Debug.Log("Resources section not found or empty in save file.");
                return;
            }

            string resourceDataLine = lines[resourceSectionIndex + 1];

            string[] roadEntries = resourceDataLine.Split('|', StringSplitOptions.RemoveEmptyEntries);

            foreach (string entry in roadEntries)
            {
                string[] parts = entry.Split(' ');
                if (parts.Length != 4)
                {
                    Debug.Log($"Invalid Resources entry format: {entry} " + parts.Length);
                    continue;
                }

                string xStr = new string(parts[0].Where(char.IsDigit).ToArray());
                string yStr = new string(parts[1].Where(char.IsDigit).ToArray());

                if (!int.TryParse(xStr, out int x) || !int.TryParse(yStr, out int y))
                {
                    Debug.Log($"Invalid Resources coordinates: {parts[0]} {parts[1]}");
                    continue;
                }

                Vector2Int pos = new Vector2Int(x, y);
                string typeId = parts[2];
                int amount = int.Parse(parts[3]);

                var resourceType = MG_HexResourceLibrary.GetElementById(typeId);
                if (resourceType == null)
                {
                    Debug.Log($"Unknown resource type ID: {typeId}");
                    continue;
                }

                var map = MG_GameManager.GlobalHexMap;
                map.CreateResource(pos, resourceType, amount);
            }
        }

        // Метод для загрузки высоты клеток
        private void LoadRoads(string[] lines)
        {
            // Найдём строку, с которой начинаются данные о реках
            int roadSectionIndex = Array.FindIndex(lines, line => line == "Дороги:");
            if (roadSectionIndex == -1 || roadSectionIndex + 1 >= lines.Length)
            {
                Debug.Log("Road section not found or empty in save file.");
                return;
            }

            // Получаем строку с данными о реках
            string roadDataLine = lines[roadSectionIndex + 1];

            // Разбиваем строку на отдельные записи рек (разделитель - "|")
            string[] roadEntries = roadDataLine.Split('|', StringSplitOptions.RemoveEmptyEntries);

            //Debug.Log("<color=green>IT WORKS! roadEntries.Length= </color>" + roadEntries.Length, this);

            foreach (string entry in roadEntries)
            {
                // Разбиваем запись на координаты и ID типа реки
                string[] parts = entry.Split(' ');
                if (parts.Length != 3)
                {
                    Debug.Log($"Invalid road entry format: {entry}");
                    continue;
                }

                // Фильтрация чисел: убираем запятые и пробелы
                string xStr = new string(parts[0].Where(char.IsDigit).ToArray());
                string yStr = new string(parts[1].Where(char.IsDigit).ToArray());

                // Парсим координаты
                if (!int.TryParse(xStr, out int x) || !int.TryParse(yStr, out int y))
                {
                    Debug.Log($"Invalid road coordinates: {parts[0]} {parts[1]}");
                    continue;
                }

                Vector2Int pos = new Vector2Int(x, y);
                string roadTypeId = parts[2];
                //Debug.Log("<color=green>roadTypeId= </color>" + roadTypeId + " pos= " + pos, this);

                var roadType = MG_HexRoadLibrary.GetRoadTypeById(roadTypeId);
                if (roadType == null)
                {
                    Debug.Log($"Unknown road type ID: {roadTypeId}");
                    continue;
                }

                var map = MG_GameManager.GlobalHexMap;
                map.CreateRoad(pos, roadType, roadType.RoadCategory);
            }
        }

        private void LoadPlayerStarts(string[] lines)
        {
            int sectionIndex = Array.FindIndex(lines, line => line == "Начальный спавн игроков:");

            if (sectionIndex == -1 || sectionIndex + 1 >= lines.Length)
            {
                Debug.Log("Начальный спавн игроков section not found or empty in save file.");
                return;
            }

            string dataLine = lines[sectionIndex + 1];

            MG_GlobalHexMap map = MG_GameManager.GlobalHexMap;
            if (map == null)
            {
                Debug.LogError("MG_GlobalHexMap not found in scene.");
                return;
            }
            map.ClearPlayerSpawnList();

            string[] positions = dataLine.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string posString in positions)
            {
                string cleanString = posString.Trim().Replace("(", "").Replace(")", "");
                string[] coords = cleanString.Split(',');

                if (coords.Length == 2)
                {
                    if (int.TryParse(coords[0].Trim(), out int x) && int.TryParse(coords[1].Trim(), out int y))
                    {
                        map.AddPlayerSpawn(new Vector2Int(x, y));
                    }
                    else
                    {
                        Debug.LogError($"Failed to parse coordinates from string: {posString}");
                    }
                }
            }
        }

        private void LoadPlayerUnits(string[] lines)
        {
            // Находим раздел с юнитами в файле сохранения
            int sectionIndex = Array.FindIndex(lines, line => line == "Юниты фракций:");
            if (sectionIndex == -1 || sectionIndex + 1 >= lines.Length)
            {
                Debug.Log("Раздел 'Юниты фракций' не найден или пуст в файле сохранения.");
                return;
            }

            // Получаем строку с данными о юнитах
            string dataLine = lines[sectionIndex + 1];
            // Разбиваем строку на отдельные записи юнитов (разделитель - "|")
            string[] unitEntries = dataLine.Split('|', StringSplitOptions.RemoveEmptyEntries);

            var map = MG_GameManager.GlobalHexMap;

            foreach (string entry in unitEntries)
            {
                // Разбиваем запись на позицию, ID типа юнита и ID фракции
                string[] parts = entry.Split(' ');
                if (parts.Length != 3)
                {
                    Debug.Log($"Неверный формат записи юнита: {entry}");
                    continue;
                }

                // Парсим координаты
                string[] coords = parts[0].Split(',');
                if (coords.Length != 2 || !int.TryParse(coords[0], out int x) || !int.TryParse(coords[1], out int y))
                {
                    Debug.Log($"Неверные координаты юнита: {parts[0]}");
                    continue;
                }
                Vector2Int pos = new Vector2Int(x, y);

                // Получаем ID типа и фракции
                string unitTypeId = parts[1];
                if (!int.TryParse(parts[2], out int factionId))
                {
                    Debug.Log($"Неверный ID фракции: {parts[2]}");
                    continue;
                }

                // Находим тип юнита и фракцию по их ID
                // ПРИМЕЧАНИЕ: Предполагается, что у вас есть библиотека для получения типов юнитов по ID.
                // Если ее нет, вам нужно будет ее создать по аналогии с MG_HexCellTypeLibrary.
                var unitType = _hexUnitTypeLibrary.GetElement(unitTypeId);
                var faction = MG_Faction.GetSideByID(factionId);

                if (unitType == null)
                {
                    Debug.Log($"Неизвестный тип юнита с ID: {unitTypeId}");
                    continue;
                }

                if (faction == null || faction.IsEmptySide())
                {
                    Debug.Log($"Не найдена фракция с ID: {factionId}");
                    continue;
                }

                // Создаем дивизию на карте
                map.CreateDivision(pos, unitType, faction);
            }
        }

        private void LoadPlayerBorders(string[] lines)
        {
            // Находим раздел с границами в файле сохранения
            int sectionIndex = Array.FindIndex(lines, line => line == "Территория фракций:");
            if (sectionIndex == -1 || sectionIndex + 1 >= lines.Length)
            {
                Debug.Log("Раздел 'Территория фракций' не найден или пуст в файле сохранения.");
                return;
            }

            // Получаем строку с данными о границах
            string dataLine = lines[sectionIndex + 1];
            // Разбиваем строку на отдельные записи (разделитель - "|")
            string[] borderEntries = dataLine.Split('|', StringSplitOptions.RemoveEmptyEntries);

            var map = MG_GameManager.GlobalHexMap;

            foreach (string entry in borderEntries)
            {
                // Разбиваем запись на позицию и ID фракции
                string[] parts = entry.Split(' ');
                if (parts.Length != 2)
                {
                    Debug.Log($"Неверный формат записи границы: {entry}");
                    continue;
                }

                // Парсим координаты
                string[] coords = parts[0].Split(',');
                if (coords.Length != 2 || !int.TryParse(coords[0], out int x) || !int.TryParse(coords[1], out int y))
                {
                    Debug.Log($"Неверные координаты для границы: {parts[0]}");
                    continue;
                }
                Vector2Int pos = new Vector2Int(x, y);

                // Парсим ID фракции
                if (!int.TryParse(parts[1], out int factionId))
                {
                    Debug.Log($"Неверный ID фракции для границы: {parts[1]}");
                    continue;
                }

                // Находим фракцию по ID
                var faction = MG_Faction.GetSideByID(factionId);
                if (faction == null || faction.IsEmptySide())
                {
                    Debug.Log($"Не найдена фракция для границы с ID: {factionId}");
                    continue;
                }

                // Создаем границу на карте
                map.CreateBorder(pos, faction);
            }
        }

        private void LoadPlayerAllVisitedCells(string[] lines)
        {
            // Находим раздел с посещенными клетками
            int sectionIndex = Array.FindIndex(lines, line => line == "Все посещенные клетки фракциями:");
            if (sectionIndex == -1)
            {
                Debug.Log("Раздел 'Все посещенные клетки фракциями' не найден в файле сохранения.");
                return;
            }

            // Обрабатываем каждую строку после заголовка
            for (int i = sectionIndex + 1; i < lines.Length; i++)
            {
                string line = lines[i];
                // Прекращаем обработку, если дошли до следующего раздела или пустоты
                if (string.IsNullOrEmpty(line) || line.Contains(": N") || line.StartsWith("\n")) break;

                // Разделяем строку на ID фракции и данные о клетках
                string[] parts = line.Split(':');
                if (parts.Length != 2)
                {
                    Debug.Log($"Неверный формат строки для посещенных клеток: {line}");
                    continue;
                }

                // Парсим ID фракции
                if (!int.TryParse(parts[0], out int factionId))
                {
                    Debug.Log($"Неверный ID фракции для посещенных клеток: {parts[0]}");
                    continue;
                }

                // Находим фракцию по ID
                var faction = MG_Faction.GetSideByID(factionId);
                if (faction == null || faction.IsEmptySide())
                {
                    Debug.Log($"Не найдена фракция для посещенных клеток с ID: {factionId}");
                    continue;
                }

                // Получаем массив посещенных клеток этой фракции
                var visitedCellsArray = faction.AllVisitedCells;

                // ИЗМЕНЕНИЕ: Разбиваем строку с координатами по разделителю ';', а не '|'
                string[] cellEntries = parts[1].Split(';', StringSplitOptions.RemoveEmptyEntries);

                foreach (string cellEntry in cellEntries)
                {
                    // Парсим координаты
                    string[] coords = cellEntry.Split(',');
                    if (coords.Length == 2 && int.TryParse(coords[0], out int x) && int.TryParse(coords[1], out int y))
                    {
                        // Проверяем, что координаты находятся в пределах карты
                        if (x >= 0 && x < visitedCellsArray.GetLength(0) && y >= 0 && y < visitedCellsArray.GetLength(1))
                        {
                            // Отмечаем клетку как посещенную
                            visitedCellsArray[x, y] = true;
                        }
                    }
                }
            }
        }

        private void LoadBuildings(string[] lines)
        {
            int sectionIndex = Array.FindIndex(lines, line => line == "Постройки:");
            if (sectionIndex == -1 || sectionIndex + 1 >= lines.Length)
            {
                Debug.Log("Раздел 'Постройки' не найден или пуст в файле сохранения.");
                return;
            }

            string dataLine = lines[sectionIndex + 1];
            string[] buildingEntries = dataLine.Split('|', StringSplitOptions.RemoveEmptyEntries);
            var map = MG_GameManager.GlobalHexMap;

            foreach (string entry in buildingEntries)
            {
                string[] parts = entry.Split(' ');
                // Для обратной совместимости проверяем, что частей минимум 3
                if (parts.Length < 3)
                {
                    Debug.Log($"Неверный формат записи постройки: {entry}");
                    continue;
                }

                string[] coords = parts[0].Split(',');
                if (coords.Length != 2 || !int.TryParse(coords[0], out int x) || !int.TryParse(coords[1], out int y))
                {
                    Debug.Log($"Неверные координаты постройки: {parts[0]}");
                    continue;
                }
                Vector2Int pos = new Vector2Int(x, y);

                if (!int.TryParse(parts[1], out int factionId))
                {
                    Debug.Log($"Неверный ID фракции для постройки: {parts[1]}");
                    continue;
                }
                string buildingTypeId = parts[2];

                var faction = MG_Faction.GetSideByID(factionId);
                var buildingType = MG_BuildingLibrary.Instance.GetElement(buildingTypeId);

                if (faction == null || faction.IsEmptySide() || buildingType == null)
                {
                    // ... обработка ошибок
                    continue;
                }

                // НОВАЯ ЧАСТЬ: Загрузка данных имени
                GeneratedNameData nameData = null;
                if (parts.Length == 4 && !string.IsNullOrEmpty(parts[3]))
                {
                    nameData = GeneratedNameData.FromString(parts[3]);
                }

                ///Debug.Log("<color=green>IT WORKS! nameData= </color>" + nameData.ToString(), this);

                // Передаем nameData при создании здания
                map.CreateBuilding(pos, buildingType, faction, null, nameData);
            }
        }
        #endregion Личные методы
    }
}
