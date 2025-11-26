using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using Debug = UnityEngine.Debug;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.GameManager;
using System.Linq;
using Sirenix.Utilities;
using System;
using Obvious.Soap;
using System.Text;
using System.IO.Compression;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.PlayerBorder;
using MG_HexGameTBS.Building;

namespace MG_HexGameTBS.SaveLoad
{
    public class MG_SaveGame : MonoBehaviour
    {
        private static MG_SaveGame _instance;

        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private StringVariable _saveDirectory;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [SerializeField] bool _openFolder;
        char[] _allChars95;
        [SerializeField] string[] _codes;
        #endregion Поля

        #region Методы UNITY
        private void Awake()
        {
            _map = _map ?? MG_GameManager.GlobalHexMap;

            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_SaveGame Awake(): найден лишний MG_SaveGame!</color>");

            GenerateSymbolArrays();
        }
        #endregion Методы UNITY

        [Button]
        public void Save()
        {
            var map = MG_GameManager.GlobalHexMap;
            if (map.Size.x == 0 || map.Size.y == 0)
            {
                Debug.Log("<color=red>MG_SaveGame: ERROR! Incorrect size of the map!</color>", this);
                return;
            }

            string directory = Path.Combine(Application.dataPath, _saveDirectory.Value);
            Debug.Log("<color=orange>directory=</color>" + directory, this);
            string dataPath = Path.Combine(directory, "SavedMap.txt");

            // Создание папки, если она не существует
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using (StreamWriter writer = new StreamWriter(dataPath))
            {
                // 1. Сохраняем типы клеток
                SaveCellTypes(map, writer);

                // 2. Сохраняем высоты
                SaveHeights(map, writer);

                // 3. Сохраняем реки
                SaveRivers(map, writer);

                // 4. Сохраняем реки между клетками
                SaveRiversBetweenCells(map, writer);

                // 5. Сохраняем скалы
                SaveCliffs(map, writer);

                // 6. Сохраняем разломы
                SaveEarthquakeTrench(map, writer);

                // 7. Сохраняем разломы
                SaveResources(map, writer);

                // 8. Сохраняем дороги
                SaveRoads(map, writer);

                // 9. Сохраняем спавн игроков
                SavePlayerStarts(map, writer);

                // 10. Сохраняем войска 
                SavePlayerUnits(map, writer);

                // 11. Сохраняем границы 
                SavePlayerBorders(map, writer);

                // 12. Сохраняем клетки которые были посещали
                SavePlayerAllVisitedCells(map, writer);

                // 13. Сохраняем постройки
                SaveBuildings(map, writer);
            }

            // Открытие файла с помощью процесса
            Process.Start(dataPath);
        }

        [Button]
        public void OpenSaveFile()
        {
            string directory = Path.Combine(Application.dataPath, _saveDirectory.Value);
            string dataPath = Path.Combine(directory, "SavedMap.txt");
            // Открытие файла с помощью процесса
            Process.Start(dataPath);
        }

        #region Личные методы

        private string CompressString(string text)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(text);
            var memoryStream = new MemoryStream();
            using (var gZipStream = new GZipStream(memoryStream, CompressionMode.Compress, true))
            {
                gZipStream.Write(buffer, 0, buffer.Length);
            }

            memoryStream.Position = 0;

            var compressedData = new byte[memoryStream.Length];
            memoryStream.Read(compressedData, 0, compressedData.Length);

            var gZipBuffer = new byte[compressedData.Length + 4];
            Buffer.BlockCopy(compressedData, 0, gZipBuffer, 4, compressedData.Length);
            Buffer.BlockCopy(BitConverter.GetBytes(buffer.Length), 0, gZipBuffer, 0, 4);
            return Convert.ToBase64String(gZipBuffer);
        }


        private void GenerateSymbolArrays()
        {
            // Создаем список всех доступных символов
            HashSet<char> availableChars = new HashSet<char>();

            // Добавляем буквы от 'a' до 'z'
            availableChars.AddRange(Enumerable.Range('a', 26).Select(i => (char)i));

            // Добавляем буквы от 'A' до 'Z'
            availableChars.AddRange(Enumerable.Range('A', 26).Select(i => (char)i));

            // Добавляем цифры от '0' до '9'
            availableChars.AddRange(Enumerable.Range('0', 10).Select(i => (char)i));

            _allChars95 = availableChars.ToArray();

            // Инициализируем массив _codes
            int totalCombinations = _allChars95.Length * _allChars95.Length;
            _codes = new string[totalCombinations];

            // Создаем строковые комбинации прямо в массиве _codes
            int index = 0;
            foreach (char firstChar in _allChars95)
            {
                foreach (char secondChar in _allChars95)
                {
                    _codes[index++] = $"{firstChar}{secondChar}";
                }
            }
        }

        private void SaveCellTypes(MG_GlobalHexMap map, StreamWriter writer)
        {
            var cells = map.GetAllCells();
            string[,] cellTypeArray = new string[map.Size.x, map.Size.y];
            Dictionary<string, string> codeDictionary = new Dictionary<string, string>();

            // Счетчик кодов, чтобы назначить уникальные коды для типов клеток
            int codeIndex = 0;

            // Проходим по всем клеткам и назначаем им коды типов
            foreach (var cell in cells)
            {
                string cellTypeId = cell.cellType.Id;

                // Если этот тип клетки еще не был закодирован, добавляем новый код
                if (!codeDictionary.TryGetValue(cellTypeId, out string code))
                {
                    if (codeIndex < _codes.Length)
                    {
                        code = _codes[codeIndex++];
                        codeDictionary[cellTypeId] = code;
                    }
                    else
                    {
                        Debug.LogError("Not enough unique codes for cell types!");
                        return;
                    }
                }

                // Сохраняем код типа клетки в массиве
                cellTypeArray[cell.pos.x, cell.pos.y] = code;
            }

            // Записываем кодировки типов клеток в файл
            writer.WriteLine($"{map.Size.x}x{map.Size.y}");
            foreach (var kvp in codeDictionary)
            {
                writer.WriteLine($"{kvp.Key}:{kvp.Value}");
            }

            writer.WriteLine();

            // Сохраняем карту типов клеток построчно
            for (int i = 0; i < cellTypeArray.GetLength(0); i++)
            {
                string line = "";
                for (int j = 0; j < cellTypeArray.GetLength(1); j++)
                {
                    line += cellTypeArray[i, j];
                }

                // Сжимаем строку и записываем в файл
                line = CompressString(line);
                writer.WriteLine(line); // Обратите внимание на использование WriteLine для перехода на новую строку
            }
        }

        private void SaveHeights(MG_GlobalHexMap map, StreamWriter writer)
        {
            // Переходим к блоку сохранения высоты
            writer.WriteLine("\nВысоты клеток:");

            // Группируем клетки по высоте
            var groupedHeights = map.Height_UNSAFE
                .Where(kvp => kvp.Value.height != 0) // Игнорируем клетки с высотой 0
                .GroupBy(kvp => kvp.Value.height)
                .OrderByDescending(g => g.Key); // Сортируем по высоте от большей к меньшей

            // Проходим по каждой группе высот и записываем её в файл
            foreach (var group in groupedHeights)
            {
                string heightLine = $"{group.Key} " + string.Join("|", group.Select(kvp => $"{kvp.Key.x},{kvp.Key.y}"));
                writer.WriteLine(heightLine);
            }
        }

        private void SaveRivers(MG_GlobalHexMap map, StreamWriter writer)
        {
            writer.WriteLine("\nРеки:");

            string line = "";
            foreach (var data in map.Rivers_UNSAFE)
            {
                line += $"{data.Key} {data.Value.Type.Id}|";
            }
            writer.WriteLine(line);
        }

        private void SaveRiversBetweenCells(MG_GlobalHexMap map, StreamWriter writer)
        {
            writer.WriteLine("\nРеки между клетками:");

            string line = "";
            foreach (var layerDatas in map.RiverBetweenCellsLayers_UNSAFE)
            {
                foreach (var item in layerDatas.Value)
                {
                    line += $"{item.Key} {item.Value.Type.Id}|";
                }

            }
            writer.WriteLine(line);
        }

        private void SaveCliffs(MG_GlobalHexMap map, StreamWriter writer)
        {
            writer.WriteLine("\nСкалы:");

            string line = "";
            foreach (KeyValuePair<Vector2Int, Cliffs.MG_HexCliffsData> item in map.Cliffs_UNSAFE)
            {
                line += $"{item.Key} {item.Value.Type.Id}|";
            }
            writer.WriteLine(line);
        }

        private void SaveEarthquakeTrench(MG_GlobalHexMap map, StreamWriter writer)
        {
            writer.WriteLine("\nРазломы:");

            string line = "";
            foreach (var item in map.EarthquakeTrench_UNSAFE)
            {
                line += $"{item.Key} {item.Value.Type.Id}|";
            }
            writer.WriteLine(line);
        }

        private void SaveResources(MG_GlobalHexMap map, StreamWriter writer)
        {
            writer.WriteLine("\nРесурсы:");

            string line = "";
            foreach (KeyValuePair<Vector2Int, MG_HexResourceData> data in map.Resources_UNSAFE)
            {
                line += $"{data.Key} {data.Value.ResourceType.Id} {data.Value.ResourceType.DefaultInitialAmount}|";
            }
            writer.WriteLine(line);
        }

        private void SaveRoads(MG_GlobalHexMap map, StreamWriter writer)
        {
            writer.WriteLine("\nДороги:");

            string line = "";
            foreach (var data in map.RoadLayers_UNSAFE)
            {
                var RoadDatas = data.Value;
                foreach (var item in RoadDatas)
                {
                    line += $"{item.Key} {item.Value.Type.Id}|";
                }

            }
            writer.WriteLine(line);
        }

        private void SavePlayerStarts(MG_GlobalHexMap map, StreamWriter writer)
        {
            writer.WriteLine("\nНачальный спавн игроков:");

            string line = "";
            foreach (Vector2Int pos in map.PlayerSpawns)
            {
                line += $"{pos}|";
            }
            writer.WriteLine(line);
        }

        private void SavePlayerUnits(MG_GlobalHexMap map, StreamWriter writer)
        {
            writer.WriteLine("\nЮниты фракций:");

            string line = "";
            foreach (MG_Faction faction in MG_Faction.AllSides)
            {
                foreach (MG_HexDivision division in faction.Divisions)
                {
                    line += $"{division.Pos.x},{division.Pos.y} {division.Type.Id} {faction.Id}|";
                }
            }
            writer.WriteLine(line);
        }

        private void SavePlayerBorders(MG_GlobalHexMap map, StreamWriter writer)
        {
            writer.WriteLine("\nТерритория фракций:");

            // Используем StringBuilder для эффективной конкатенации строк в цикле.
            StringBuilder lineBuilder = new StringBuilder();

            // Получаем доступ к словарю с данными о границах.
            foreach (KeyValuePair<Vector2Int, MG_HexBorderData> borderEntry in map.Borders_UNSAFE)
            {
                Vector2Int pos = borderEntry.Key;
                MG_HexBorderData data = borderEntry.Value;

                // Получаем ID направления границы и ID фракции.
                BorderDirection direction = data.GetDirection();
                int factionId = data.Faction.Id;

                // Добавляем отформатированные данные в StringBuilder.
                // Формат: "x,y id_направления id_фракции|"
                ///lineBuilder.Append($"{pos.x},{pos.y} {direction} {factionId}|");
                lineBuilder.Append($"{pos.x},{pos.y} {factionId}|");
            }

            writer.WriteLine(lineBuilder.ToString());
        }

        private void SavePlayerAllVisitedCells(MG_GlobalHexMap map, StreamWriter writer)
        {
            writer.WriteLine("\nВсе посещенные клетки фракциями:");

            // Проходим по всем фракциям в игре.
            foreach (MG_Faction faction in MG_Faction.AllSides)
            {
                // Пропускаем "пустую" фракцию, если для нее не нужно сохранять данные
                if (faction.IsEmptySide()) continue;

                // Временный список для хранения координат посещенных клеток в виде строк.
                var visitedCellPositions = new List<string>();
                bool[,] allVisitedCells = faction.AllVisitedCells;

                int width = allVisitedCells.GetLength(0);
                int height = allVisitedCells.GetLength(1);

                // Проходим по всей сетке для текущей фракции.
                for (int x = 0; x < width; x++)
                {
                    for (int y = 0; y < height; y++)
                    {
                        if (allVisitedCells[x, y])
                        {
                            // Если клетка была посещена, добавляем ее координаты в список.
                            visitedCellPositions.Add($"{x},{y}");
                        }
                    }
                }

                // ИЗМЕНЕНИЕ: Если у фракции есть посещенные клетки,
                // записываем их данные и сразу переходим к следующей фракции.
                if (visitedCellPositions.Any())
                {
                    // Формат записи: "IDфракции:x1,y1;x2,y2..."
                    // Используем ';' в качестве разделителя
                    string line = $"{faction.Id}:{string.Join(";", visitedCellPositions)}";
                    writer.WriteLine(line);
                }
            }
        }

        private void SaveBuildings(MG_GlobalHexMap map, StreamWriter writer)
        {
            writer.WriteLine("\nПостройки:");
            string line = "";
            foreach (var buildingKvp in map.BuildingsOnСells)
            {
                MG_Building building = buildingKvp.Value;
                // Получаем данные имени в виде строки
                string nameDataString = building.NameData?.ToString() ?? "";
                // Добавляем их в конец строки сохранения через пробел
                line += $"{building.Pos.x},{building.Pos.y} {building.Side.Id} {building.Type.Id} {nameDataString}|";
        }
            writer.WriteLine(line);
        }
        #endregion Личные методы
    }
}