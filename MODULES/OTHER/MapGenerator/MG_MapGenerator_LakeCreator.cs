using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using Obvious.Soap;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MG_HexGameTBS.MapGenerator
{
    public class MG_MapGenerator_LakeCreator : MonoBehaviour
    {
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private IntVariable _randomSeed;
        [BoxGroup("Settings"), SerializeField] private bool _randomizeSeed = true;
        System.Random _random = new System.Random();
        public static bool[,] _map;
        public int _regionSize = 20;
        public List<Map.Terrain> _ignoredTerrains;
        public List<Map.Biome> _ignoredBiomes;
        public int _minLakeDistance = 5;
        public int _minBuferSizeBetweenOcean = 5;

        public bool RandomizeSeed { get => _randomizeSeed; set => _randomizeSeed = value; }

        private static HashSet<(Vector2Int, MG_HexCellType)> _temp_Lakes = new HashSet<(Vector2Int, MG_HexCellType)>();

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

            UnmarkAllCells();
            PrepareSpawnPoints();
            RemoveCloseSpawnPoints();
            PlaceLakes();
        }

        // Метод для размещения точек спавна на карте
        private void PrepareSpawnPoints()
        {
            var map = MG_GameManager.GlobalHexMap;
            int mapWidth = _map.GetLength(0);
            int mapHeight = _map.GetLength(1);
            int spacing = _regionSize;

            for (int x = 0; x < mapWidth; x += spacing)
            {
                for (int y = 0; y < mapHeight; y += spacing)
                {
                    List<Vector2Int> emptyCells = new List<Vector2Int>();
                    for (int i = x; i < Mathf.Min(x + spacing, mapWidth); i++)
                    {
                        for (int j = y; j < Mathf.Min(y + spacing, mapHeight); j++)
                        {
                            var newPos = new Vector2Int(i, j);
                            var terrain = map.GetCellType(newPos).Terrain;
                            var biome = map.GetCellType(newPos).BiomeType;

                            bool ignore = false;
                            if (_map[i, j] == false && _ignoredTerrains.Contains(terrain) == false && _ignoredBiomes.Contains(biome) == false)
                            {
                                for (int n = 1; n < _minBuferSizeBetweenOcean; n++)
                                {
                                    if (ignore == true)
                                    {
                                        break;
                                    }

                                    HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(newPos), n);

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
                                }

                                if (ignore == false)
                                {
                                    emptyCells.Add(newPos);
                                    //map.TileMap.SetColor((Vector3Int)newPos, Color.green);
                                    //map.TileMap_objects.SetColor((Vector3Int)newPos, Color.green);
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

        // Метод для удаления очень близких точек спавна игроков друг к другу
        private void RemoveCloseSpawnPoints()
        {
            //var map = MG_GameManager.GlobalHexMap;
            List<(int, int)> spawnPoints = new List<(int, int)>();

            for (int i = 0; i < _map.GetLength(0); i++)
            {
                for (int j = 0; j < _map.GetLength(1); j++)
                {
                    if (_map[i, j] == true)
                    {
                        spawnPoints.Add((i, j));
                    }
                }
            }

            foreach (var spawnPoint in spawnPoints)
            {
                foreach (var spawnPointN in spawnPoints)
                {
                    var pos = new Vector2Int(spawnPoint.Item1, spawnPoint.Item2);
                    var posN = new Vector2Int(spawnPointN.Item1, spawnPointN.Item2);
                    if (pos != posN)
                    {
                        if (_map[spawnPoint.Item1, spawnPoint.Item2] == false || _map[spawnPointN.Item1, spawnPointN.Item2] == false)
                        {
                            continue;
                        }

                        var cubePos = MG_GeometryHexFunctions.Oddr_to_cube(pos);
                        var cubePosN = MG_GeometryHexFunctions.Oddr_to_cube(posN);
                        var distance = MG_GeometryHexFunctions.Cube_distance(cubePos, cubePosN);

                        if (_minLakeDistance >= distance)
                        {
                            if (_random.Next(0, 100) > 50)
                            {
                                _map[spawnPoint.Item1, spawnPoint.Item2] = false;
                            }
                            else
                            {
                                _map[spawnPointN.Item1, spawnPointN.Item2] = false;
                            }
                        }
                    }
                }
            }
        }

        private void PlaceLakes()
        {
            var map = MG_GameManager.GlobalHexMap;
            for (int i = 0; i < _map.GetLength(0); i++)
            {
                for (int j = 0; j < _map.GetLength(1); j++)
                {
                    if (_map[i, j] == true)
                    {
                        //map.TileMap.SetColor(new Vector3Int(i, j, 0), Color.black);
                        //map.TileMap_objects.SetColor(new Vector3Int(i, j, 0), Color.black);

                        //Vector2Int pos, MG_HexCellType cellType
                        Vector2Int pos = new Vector2Int(i, j);

                        _temp_Lakes.Add((pos, map.GetCellType(pos)));

                        MG_HexCellType cellType = MG_HexCellTypeLibrary.GetCellTypeByParameters(Map.Terrain.Lake, Feature.None, map.GetCellType(pos).BiomeType);
                        map.SetCellType(pos, cellType);


                        IncreaseLakeStepByStep(pos);
                    }
                }
            }
        }

        [Button]
        private void UnmarkAllCells()
        {
            var map = MG_GameManager.GlobalHexMap;
            map.PlayerSpawnTileMap.ClearAllTiles();

            foreach (var item in _temp_Lakes)
            {
                map.SetCellType(item.Item1, item.Item2);
            }
        }

        private void IncreaseLakeStepByStep(Vector2Int pos)
        {
            List<Map.Terrain> bannedTerrain = new List<Map.Terrain>();
            bannedTerrain.Add(Map.Terrain.Ocean);
            bannedTerrain.Add(Map.Terrain.Lake);

            var posList = GenerateWaterInRing(pos, bannedTerrain, 33);
            bannedTerrain.Add(Map.Terrain.Hills);

            foreach (var posN in posList.ToArray())
            {
                posList = GenerateWaterInRing(posN, bannedTerrain, 55);

                foreach (var posNN in posList)
                {
                    GenerateWaterInRing(posNN, bannedTerrain, 75);
                }
            }
        }

        private List<Vector2Int> GenerateWaterInRing(Vector2Int pos, List<Map.Terrain> bannedTerrain, int chanceToSkip)
        {
            var map = MG_GameManager.GlobalHexMap;

            HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(pos), 1);
            List<Vector2Int> increasedLakePositions = new List<Vector2Int>();

            foreach (Vector3Int hexCellPos in ringCells)
            {
                int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                int row = hexCellPos.z;
                Vector2Int correctedPos = new Vector2Int(col, -row);

                // Проверяем, что координаты находятся в пределах массива
                if (correctedPos.x >= 0 && correctedPos.x < map.Size.x && correctedPos.y >= 0 && correctedPos.y < map.Size.y)
                {
                    var terrainN = map.GetCellType(correctedPos).Terrain;

                    if (bannedTerrain.Contains(terrainN))
                    {
                        continue;
                    }

                    if (_random.Next(0, 100) <= chanceToSkip)
                    {
                        continue;
                    }

                    _temp_Lakes.Add((correctedPos, map.GetCellType(correctedPos)));

                    MG_HexCellType cellType = MG_HexCellTypeLibrary.GetCellTypeByParameters(Map.Terrain.Lake, Feature.None, map.GetCellType(correctedPos).BiomeType);
                    map.SetCellType(correctedPos, cellType);
                    //_temp_Lakes.Add(correctedPos);

                    increasedLakePositions.Add(correctedPos);
                }
            }

            return increasedLakePositions;
        }

    }
}

