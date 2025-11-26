using MG_HexGameTBS;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.River;
using Obvious.Soap;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.MapGenerator
{
    public class MG_MapGenerator_RiverCreator : MonoBehaviour
    {
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private IntVariable _randomSeed;
        [BoxGroup("Settings"), SerializeField] private bool _randomizeSeed = true;
        [BoxGroup("Settings"), SerializeField] private bool _replaceDryBiomes = true;
        System.Random _random = new System.Random();

        private bool[,] _map;

        public int RegionSize = 20;
        public List<Map.Terrain> IgnoredTerrains;
        public List<Map.Biome> IgnoredBiomes;
        public List<Map.Biome> DryBiomeToReplaceList;
        public Map.Biome BiomeReplacer = Biome.Steppe;
        private List<(Vector2Int, MG_HexCellType)> _oldCellTypes = new List<(Vector2Int, MG_HexCellType)>();

        public bool RandomizeSeed { get => _randomizeSeed; set => _randomizeSeed = value; }

        [Button]
        void StartGeneration()
        {
            if (_randomizeSeed)
            {
                _randomSeed.Value = UnityEngine.Random.Range(Int32.MinValue, Int32.MaxValue);
            }

            _random = new System.Random(_randomSeed);

            var map = MG_GameManager.GlobalHexMap;
            _map = new bool[map.Size.x, map.Size.y];

            //UnmarkAllCells();
            PrepareSpawnPoints();
            PlaceSpawnPoints();
            StartRiversCreation();
        }

        [Button]
        private void ClearAllRivers()
        {
            var map = MG_GameManager.GlobalHexMap;
            map.RemoveAllRivers();

            _oldCellTypes.Reverse();
            foreach (var item in _oldCellTypes)
            {
                map.SetCellType(item.Item1, item.Item2);
            }
            _oldCellTypes.Clear();
        }

        // Метод для размещения точек спавна на карте
        private void PrepareSpawnPoints()
        {
            var map = MG_GameManager.GlobalHexMap;
            int mapWidth = _map.GetLength(0);
            int mapHeight = _map.GetLength(1);
            int resourceSpacing = RegionSize;

            for (int x = 0; x < mapWidth; x += resourceSpacing)
            {
                for (int y = 0; y < mapHeight; y += resourceSpacing)
                {
                    List<Vector2Int> emptyCells = new List<Vector2Int>();
                    for (int i = x; i < Mathf.Min(x + resourceSpacing, mapWidth); i++)
                    {
                        for (int j = y; j < Mathf.Min(y + resourceSpacing, mapHeight); j++)
                        {
                            var terrain = map.GetCellType(new Vector2Int(i, j)).Terrain;
                            var biome = map.GetCellType(new Vector2Int(i, j)).BiomeType;

                            if (_map[i, j] == false && IgnoredTerrains.Contains(terrain) == false && IgnoredBiomes.Contains(biome) == false)
                            {
                                bool ignore = false;
                                for (int v = 1; v < 5; v++)
                                {
                                    HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector2Int(i, j)), v);

                                    ///Не спавнить у берега!
                                    foreach (Vector3Int hexCellPos in ringCells)
                                    {
                                        int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                                        int row = hexCellPos.z;
                                        Vector2Int correctedPos = new Vector2Int(col, -row);

                                        /// Проверяем, что координаты находятся в пределах массива
                                        if (correctedPos.x >= 0 && correctedPos.x < map.Size.x && correctedPos.y >= 0 && correctedPos.y < map.Size.y)
                                        {
                                            var terrainN = map.GetCellType(correctedPos).Terrain;

                                            if (terrainN == Map.Terrain.Lake || terrainN == Map.Terrain.Ocean)
                                            {
                                                ignore = true;
                                                break;
                                            }
                                        }
                                    }

                                    if (ignore)
                                    {
                                        break;
                                    }
                                }

                                if (ignore == false)
                                {
                                    emptyCells.Add(new Vector2Int(i, j));
                                }
                            }
                        }
                    }

                    if (emptyCells.Count == 0)
                    {
                        continue;
                    }

                    Vector2Int randomEmptyCell = emptyCells[_random.Next(0, emptyCells.Count)];
                    _map[randomEmptyCell.x, randomEmptyCell.y] = true;
                }
            }
        }

        private void PlaceSpawnPoints()
        {
            var map = MG_GameManager.GlobalHexMap;
            for (int i = 0; i < _map.GetLength(0); i++)
            {
                for (int j = 0; j < _map.GetLength(1); j++)
                {
                    if (_map[i, j] == true)
                    {
                        //map.TileMap.SetColor(new Vector3Int(i, j, 0), Color.blue);
                        //map.TileMap_objects.SetColor(new Vector3Int(i, j, 0), Color.blue);
                    }
                }
            }
        }

        private void StartRiversCreation()
        {
            var map = MG_GameManager.GlobalHexMap;
            map.RemoveAllRivers();

            _oldCellTypes.Reverse();
            foreach (var item in _oldCellTypes)
            {
                map.SetCellType(item.Item1, item.Item2);
            }
            _oldCellTypes.Clear();

            List<Vector2Int> posList = new List<Vector2Int>();

            for (int i = 0; i < _map.GetLength(0); i++)
            {
                for (int j = 0; j < _map.GetLength(1); j++)
                {
                    if (_map[i, j] == true)
                    {
                        var pos = new Vector2Int(i, j);
                        posList.Add(pos);
                    }
                }
            }

            Shuffle<Vector2Int>(posList);

            foreach (var pos in posList)
            {
                CreateRiverInRandomWays(pos);
            }
        }

        private void CreateRiverInRandomWays(Vector2Int pos)
        {
            var starterPos = pos;

            var RiverBuilder = MG_GameManager.HexRiverBuilder;
            var directions = new DirectionHexPT[6] { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };
            var currentDirectionIndex = _random.Next(0, 6);
            var starterDirectionIndex = currentDirectionIndex;
            River.LiquidType liquidType = River.LiquidType.Water;
            var map = MG_GameManager.GlobalHexMap;

            bool isDone = false;
            int iterationCount = 0;
            int maxIterations = 300;
            while (!isDone && iterationCount < maxIterations)
            {
                var direction = directions[currentDirectionIndex % directions.Length];
                var posN = map.GetNeighbourByDirection(pos, direction);

                if (!map.IsValidCell(posN))
                {
                    break;
                }

                var cellTypeN = map.GetCellType(posN);
                var terrainN = cellTypeN.Terrain;
                var biomeN = cellTypeN.BiomeType;
                var featureN = cellTypeN.Feature;

                if (IgnoredBiomes.Contains(biomeN))
                {
                    break;
                }

                if (IgnoredTerrains.Contains(terrainN))
                {
                    break;
                }

                _oldCellTypes.Add((posN, cellTypeN));

                if (DryBiomeToReplaceList.Contains(biomeN))
                {

                    var newCellType = MG_HexCellTypeLibrary.GetCellTypeByParameters(Map.Terrain.Field, Feature.None, BiomeReplacer);
                    map.SetCellType(posN, newCellType);

                    var neighbours = map.GetHexCellNeighborsPositions(posN);
                    foreach (var posNN in neighbours)
                    {
                        var cellTypeNN = map.GetCellType(posNN);
                        var terrainNN = cellTypeNN.Terrain;
                        var biomeNN = cellTypeNN.BiomeType;
                        var featureNN = cellTypeNN.Feature;

                        if (terrainNN == Map.Terrain.Lake || terrainNN == Map.Terrain.Ocean || DryBiomeToReplaceList.Contains(biomeNN) == false)
                        {
                            continue;
                        }

                        var newCellTypeNN = MG_HexCellTypeLibrary.GetCellTypeByParameters(terrainNN, featureNN, BiomeReplacer);
                        _oldCellTypes.Add((posNN, cellTypeNN));
                        map.SetCellType(posNN, newCellTypeNN);
                    }
                }
                else
                {
                    var newCellType = MG_HexCellTypeLibrary.GetCellTypeByParameters(Map.Terrain.Field, Feature.None, biomeN);
                    map.SetCellType(posN, newCellType);
                }

                currentDirectionIndex += _random.Next(-1, 2);
                currentDirectionIndex = Mathf.Clamp(currentDirectionIndex, starterDirectionIndex - 1, starterDirectionIndex + 1);
                currentDirectionIndex = (currentDirectionIndex + directions.Length) % directions.Length; // Обработка выхода за границы диапазона

                RiverBuilder.GenerateRivers(pos, posN, liquidType);
                iterationCount++;
                pos = posN;
            }

            ///Reverse same river
            pos = starterPos;
            starterDirectionIndex = starterDirectionIndex - 3;
            starterDirectionIndex = (starterDirectionIndex + directions.Length) % directions.Length;
            currentDirectionIndex = starterDirectionIndex;
            iterationCount = 0;
            while (!isDone && iterationCount < maxIterations)
            {
                var direction = directions[currentDirectionIndex % directions.Length];
                var posN = map.GetNeighbourByDirection(pos, direction);

                if (!map.IsValidCell(posN))
                {
                    break;
                }

                var cellTypeN = map.GetCellType(posN);
                var terrainN = cellTypeN.Terrain;
                var biomeN = cellTypeN.BiomeType;
                var featureN = cellTypeN.Feature;

                if (IgnoredBiomes.Contains(biomeN))
                {
                    break;
                }

                if (IgnoredTerrains.Contains(terrainN))
                {
                    break;
                }

                _oldCellTypes.Add((posN, cellTypeN));

                if (DryBiomeToReplaceList.Contains(biomeN))
                {

                    var newCellType = MG_HexCellTypeLibrary.GetCellTypeByParameters(Map.Terrain.Field, Feature.None, BiomeReplacer);
                    map.SetCellType(posN, newCellType);

                    var neighbours = map.GetHexCellNeighborsPositions(posN);
                    foreach (var posNN in neighbours)
                    {
                        var cellTypeNN = map.GetCellType(posNN);
                        var terrainNN = cellTypeNN.Terrain;
                        var biomeNN = cellTypeNN.BiomeType;
                        var featureNN = cellTypeNN.Feature;

                        if (terrainNN == Map.Terrain.Lake || terrainNN == Map.Terrain.Ocean || DryBiomeToReplaceList.Contains(biomeNN) == false)
                        {
                            continue;
                        }

                        var newCellTypeNN = MG_HexCellTypeLibrary.GetCellTypeByParameters(terrainNN, featureNN, BiomeReplacer);
                        _oldCellTypes.Add((posNN, cellTypeNN));
                        map.SetCellType(posNN, newCellTypeNN);
                    }
                }
                else
                {
                    var newCellType = MG_HexCellTypeLibrary.GetCellTypeByParameters(Map.Terrain.Field, Feature.None, biomeN);
                    map.SetCellType(posN, newCellType);
                }

                currentDirectionIndex += _random.Next(-1, 2);
                currentDirectionIndex = Mathf.Clamp(currentDirectionIndex, starterDirectionIndex - 1, starterDirectionIndex + 1);
                currentDirectionIndex = (currentDirectionIndex + directions.Length) % directions.Length; // Обработка выхода за границы диапазона

                RiverBuilder.GenerateRivers(pos, posN, liquidType);
                iterationCount++;
                pos = posN;
            }
        }

        /*
        [Button]
        private void UnmarkAllCells()
        {
            var map = MG_GameManager.GlobalHexMap;
            for (int i = 0; i < _map.GetLength(0); i++)
            {
                for (int j = 0; j < _map.GetLength(1); j++)
                {
                    map.TileMap.SetColor(new Vector3Int(i, j, 0), Color.white);
                    map.TileMap_objects.SetColor(new Vector3Int(i, j, 0), Color.white);
                }
            }
        }
        */

        private void Shuffle<T>(List<T> list)
        {
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = _random.Next(n + 1);
                T value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }
    }
}
