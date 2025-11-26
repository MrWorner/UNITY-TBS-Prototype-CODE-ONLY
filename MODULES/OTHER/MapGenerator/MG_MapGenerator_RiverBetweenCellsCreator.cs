using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.RiverBetweenCells;
using Obvious.Soap;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = System.Random;

namespace MG_HexGameTBS.MapGenerator
{
    public class MG_MapGenerator_RiverBetweenCellsCreator : MonoBehaviour
    {
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private IntVariable _randomSeed;
        [BoxGroup("Settings"), SerializeField] private bool _randomizeSeed = true;
        System.Random _random = new System.Random();

        private bool[,] _map;
        public int RegionSize = 20;
        public List<Map.Terrain> IgnoredTerrains;
        public List<Map.Biome> IgnoredBiomes;
        public List<Map.Biome> RiverBiomes;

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

            ///UnmarkAllCells();
            PrepareSpawnPoints();
            ///PlaceSpawnPoints();
            StartRiversCreation();
        }

        [Button]
        private void ClearAllRivers()
        {
            var map = MG_GameManager.GlobalHexMap;
            map.RemoveAllRiversBetweenCells();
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

                                    //Не спавнить у берега!

                                    foreach (Vector3Int hexCellPos in ringCells)
                                    {
                                        int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                                        int row = hexCellPos.z;
                                        Vector2Int correctedPos = new Vector2Int(col, -row);

                                        // Проверяем, что координаты находятся в пределах массива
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

        /*
        private void PlaceSpawnPoints()
        {
            var map = MG_GameManager.GlobalHexMap;
            for (int i = 0; i < _map.GetLength(0); i++)
            {
                for (int j = 0; j < _map.GetLength(1); j++)
                {
                    if (_map[i, j] == true)
                    {
                        map.TileMap.SetColor(new Vector3Int(i, j, 0), Color.blue);
                        map.TileMap_objects.SetColor(new Vector3Int(i, j, 0), Color.blue);
                    }
                }
            }
        }
        */

        private void StartRiversCreation()
        {
            var map = MG_GameManager.GlobalHexMap;
            map.RemoveAllRiversBetweenCells();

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
            MG_HexRiverBetweenCellsFunction.SetSeed(_random.Next(Int32.MinValue, Int32.MaxValue));
            foreach (var pos in posList)
            {
                CreateRiverInRandomWays(pos);
            }
        }

        private void CreateRiverInRandomWays(Vector2Int pos)
        {
            
            var starterPos = pos;

            var RiverBuilder = MG_GameManager.HexRiverBetweenCellsBuilder;
            var directions = new DirectionHexPT[6] { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };
            var currentDirectionIndex = _random.Next(0, 6);
            var starterDirectionIndex = currentDirectionIndex;
            River.LiquidType liquidType = River.LiquidType.Water;
            var map = MG_GameManager.GlobalHexMap;

            bool isDone = false;
            int iterationCount = 0;
            int maxIterations = 300;

            List<Vector2Int> path = new List<Vector2Int>();
            path.Add(pos);

            while (!isDone && iterationCount < maxIterations)
            {
                var direction = directions[currentDirectionIndex % directions.Length];
                var posN = map.GetNeighbourByDirection(pos, direction);

                if (!map.IsValidCell(posN))
                {
                    break;
                }

                var terrainN = map.GetCellType(posN).Terrain;
                if (terrainN != Map.Terrain.Field && terrainN != Map.Terrain.Hills)
                {
                    break;
                }

                currentDirectionIndex += _random.Next(-1, 2);
                currentDirectionIndex = Mathf.Clamp(currentDirectionIndex, starterDirectionIndex - 1, starterDirectionIndex + 1);
                currentDirectionIndex = (currentDirectionIndex + directions.Length) % directions.Length; // Обработка выхода за границы диапазона

                iterationCount++;
                pos = posN;
                path.Add(posN);
            }


            DirectionHexPT firstDirection = directions.Where(d => d != DirectionHexPT.None).OrderBy(x => _random.Next()).First();
            DirectionHexPT secondDirection = directions.Where(d => d != firstDirection && d != DirectionHexPT.None).OrderBy(x => _random.Next()).First();

            RiverBuilder.GenerateRivers(path, firstDirection, secondDirection, liquidType);
            CreateForestBiomeOnRivers(path);

            pos = starterPos;
            starterDirectionIndex = starterDirectionIndex - 3;
            starterDirectionIndex = (starterDirectionIndex + directions.Length) % directions.Length;
            currentDirectionIndex = starterDirectionIndex;
            iterationCount = 0;

            path.Clear();
            path.Add(pos);

            while (!isDone && iterationCount < maxIterations)
            {
                var direction = directions[currentDirectionIndex % directions.Length];
                var posN = map.GetNeighbourByDirection(pos, direction);

                if (!map.IsValidCell(posN))
                {
                    break;
                }

                var terrainN = map.GetCellType(posN).Terrain;
                if (terrainN != Map.Terrain.Field && terrainN != Map.Terrain.Hills)
                {
                    break;
                }

                currentDirectionIndex += _random.Next(-1, 2);
                currentDirectionIndex = Mathf.Clamp(currentDirectionIndex, starterDirectionIndex - 1, starterDirectionIndex + 1);
                currentDirectionIndex = (currentDirectionIndex + directions.Length) % directions.Length; // Обработка выхода за границы диапазона

                iterationCount++;
                pos = posN;
                path.Add(posN);
            }

            firstDirection = directions.Where(d => d != DirectionHexPT.None).OrderBy(x => _random.Next()).First();
            secondDirection = directions.Where(d => d != firstDirection && d != DirectionHexPT.None).OrderBy(x => _random.Next()).First();

            RiverBuilder.GenerateRivers(path, firstDirection, secondDirection, liquidType);
            CreateForestBiomeOnRivers(path);
        }


        private void CreateForestBiomeOnRivers(List<Vector2Int> path)
        {
            if (RiverBiomes.Any() == false)
            {
                return;
            }

            var map = MG_GameManager.GlobalHexMap;
            foreach (var item in path)
            {
                //for (int i = 1; i < 3; i++)
                //{
                    HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(item.x, item.y, 0)), 1);

                    foreach (Vector3Int hexCellPos in ringCells)
                    {
                        int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                        int row = hexCellPos.z;
                        Vector2Int correctedPos = new Vector2Int(col, -row);

                        if (map.IsValidCell(correctedPos) == false)
                        {
                            continue;
                        }

                        Biome biome = map.GetCellType(correctedPos).BiomeType;

                        if (RiverBiomes.Contains(biome))
                        {
                            map.ChangeBiome(correctedPos, Biome.Forest);
                        }
                    }
                //}              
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
