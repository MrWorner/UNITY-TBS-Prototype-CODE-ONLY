using MG_HexGameTBS;
using MG_HexGameTBS.Map;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MG_HexGameTBS.MapGenerator
{

    public class MG_BiomePatterns
    {
        private static MG_HexCellType[,] _map;
        private static int _maxNorthPolarSize = 20;
        private static int _maxSouthPolarSize = 20;

        private static System.Random _random = new System.Random();

        public static int MaxNorthPolarSize { get => _maxNorthPolarSize; set => _maxNorthPolarSize = value; }
        public static int MaxSouthPolarSize { get => _maxSouthPolarSize; set => _maxSouthPolarSize = value; }

        public static void SetSeed(int randomSeed)
        {
            _random = new System.Random(randomSeed);
        }

        public static void ApplyBiomePattern(MG_HexCellType[,] map)
        {
            _map = map;

            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int ii = 0; ii < map.GetLength(1); ii++)
                {
                    MG_HexCellType cellType = map[i, ii];
                    Vector2Int pos = new Vector2Int(i, ii);

                    switch (cellType.BiomeType)
                    {
                        case Biome.NotSet:
                            break;
                        case Biome.Forest:
                            break;
                        case Biome.Desert:
                            ApplyDesertPattern(cellType, pos);
                            break;
                        case Biome.Arid:
                            break;
                        case Biome.Jungle:
                            break;
                        case Biome.Alpine:
                            break;
                        case Biome.Arctic:
                            ApplyArcticPattern(cellType, pos);
                            break;
                        case Biome.Savanna:
                            break;
                        case Biome.Tundra:
                            break;
                        case Biome.Grassland:
                            ApplyGrasslandPattern(cellType, pos);
                            break;
                        case Biome.Steppe:
                            ApplySteppePattern(cellType, pos);
                            break;
                        case Biome.Barren:
                            break;
                        case Biome.Taiga:
                            break;
                        case Biome.Sea:
                            break;
                        case Biome.Lagoon:
                            break;
                        case Biome.Wasteland:
                            break;
                        case Biome.Mutated:
                            break;
                        case Biome.Burnt:
                            break;
                        case Biome.Lava:
                            break;
                        default:
                            break;
                    }
                }
            }

            ApplyPolarBiome_NEW();
        }

        private static void ApplyDesertPattern(MG_HexCellType cellType, Vector2Int pos)
        {
            if (cellType.Feature != Feature.Woods)
            {
                return;
            }

            for (int radius = 2; radius < 4; radius++)
            {
                HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(pos.x, pos.y, 0)), radius);

                foreach (Vector3Int hexCellPos in ringCells)
                {
                    int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                    int row = hexCellPos.z;
                    Vector2Int correctedPos = new Vector2Int(col, -row);

                    // Проверяем, что координаты находятся в пределах массива
                    if (correctedPos.x >= 0 && correctedPos.x < _map.GetLength(0) &&
                        correctedPos.y >= 0 && correctedPos.y < _map.GetLength(1))
                    {
                        if (_map[correctedPos.x, correctedPos.y].BiomeType != Biome.Desert)
                        {
                            continue;
                        }

                        _map[correctedPos.x, correctedPos.y] = MG_HexCellTypeLibrary.GetCellTypeByParameters(_map[correctedPos.x, correctedPos.y].Terrain, Feature.None, cellType.BiomeType);
                    }
                }
            }
        }

        private static void ApplyGrasslandPattern(MG_HexCellType cellType, Vector2Int pos)
        {
            if (cellType.Feature != Feature.Woods)
            {
                return;
            }

            var maxRadius = _random.Next(3, 4);
            for (int radius = 2; radius < maxRadius; radius++)
            {
                HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(pos.x, pos.y, 0)), radius);

                foreach (Vector3Int hexCellPos in ringCells)
                {
                    int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                    int row = hexCellPos.z;
                    Vector2Int correctedPos = new Vector2Int(col, -row);

                    // Проверяем, что координаты находятся в пределах массива
                    if (correctedPos.x >= 0 && correctedPos.x < _map.GetLength(0) &&
                        correctedPos.y >= 0 && correctedPos.y < _map.GetLength(1))
                    {
                        if (_map[correctedPos.x, correctedPos.y].BiomeType != Biome.Grassland)
                        {
                            continue;
                        }

                        _map[correctedPos.x, correctedPos.y] = MG_HexCellTypeLibrary.GetCellTypeByParameters(_map[correctedPos.x, correctedPos.y].Terrain, Feature.None, cellType.BiomeType);
                    }
                }
            }
        }

        private static void ApplySteppePattern(MG_HexCellType cellType, Vector2Int pos)
        {
            if (cellType.Feature != Feature.Woods)
            {
                return;
            }

            var maxRadius = _random.Next(3, 5);
            for (int radius = 2; radius < maxRadius; radius++)
            {
                HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(pos.x, pos.y, 0)), radius);

                foreach (Vector3Int hexCellPos in ringCells)
                {
                    int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                    int row = hexCellPos.z;
                    Vector2Int correctedPos = new Vector2Int(col, -row);

                    // Проверяем, что координаты находятся в пределах массива
                    if (correctedPos.x >= 0 && correctedPos.x < _map.GetLength(0) &&
                        correctedPos.y >= 0 && correctedPos.y < _map.GetLength(1))
                    {
                        if (_map[correctedPos.x, correctedPos.y].BiomeType != Biome.Steppe)
                        {
                            continue;
                        }

                        _map[correctedPos.x, correctedPos.y] = MG_HexCellTypeLibrary.GetCellTypeByParameters(_map[correctedPos.x, correctedPos.y].Terrain, Feature.None, cellType.BiomeType);
                    }
                }
            }
        }

        private static void ApplyArcticPattern(MG_HexCellType cellType, Vector2Int pos)
        {
            _map[pos.x, pos.y] = MG_HexCellTypeLibrary.GetCellTypeByParameters(cellType.Terrain, Feature.None, Biome.Arctic);
        }

        private static void ApplyPolarBiome_NEW()
        {
            ///ЮЖНЫЙ ПОЛЮС
            int southPolarSize = _maxSouthPolarSize;
            for (int y = 0; y < southPolarSize; y++)
            {
                for (int x = 0; x < _map.GetLength(1); x++)
                {
                    _map[x, y] = MG_HexCellTypeLibrary.GetCellTypeByParameters(_map[x, y].Terrain, Feature.None, Biome.Arctic);
                }
            }

            bool isInWork = true;
            int currentCell = 0;
            while (isInWork)
            {
                int maxRadius = _random.Next(1, 10);
                currentCell += maxRadius;

                if (currentCell >= _map.GetLength(0))
                {
                    isInWork = false;
                }

                if (currentCell >= 0 && currentCell < _map.GetLength(0) && southPolarSize >= 0 && southPolarSize < _map.GetLength(1))
                    _map[currentCell, southPolarSize] = MG_HexCellTypeLibrary.GetCellTypeByParameters(_map[currentCell, southPolarSize].Terrain, Feature.None, Biome.Arctic);

                for (int radius = 1; radius < maxRadius; radius++)
                {
                    HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(currentCell, southPolarSize, 0)), radius);

                    foreach (Vector3Int hexCellPos in ringCells)
                    {
                        int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                        int row = hexCellPos.z;
                        Vector2Int correctedPos = new Vector2Int(col, -row);

                        // Проверяем, что координаты находятся в пределах массива
                        if (correctedPos.x >= 0 && correctedPos.x < _map.GetLength(0) &&
                            correctedPos.y >= 0 && correctedPos.y < _map.GetLength(1))
                        {
                            _map[correctedPos.x, correctedPos.y] = MG_HexCellTypeLibrary.GetCellTypeByParameters(_map[correctedPos.x, correctedPos.y].Terrain, Feature.None, Biome.Arctic);
                        }
                    }
                }
            }

            /// СЕВЕРНЫЙ ПОЛЮС
            int northPolarSize = _map.GetLength(1) - _maxNorthPolarSize; // Размер северного полюса
            for (int y = _map.GetLength(1) - 1; y >= northPolarSize; y--)
            {
                for (int x = 0; x < _map.GetLength(0); x++)
                {
                    _map[x, y] = MG_HexCellTypeLibrary.GetCellTypeByParameters(_map[x, y].Terrain, Feature.None, Biome.Arctic);
                }
            }

            isInWork = true;
            currentCell = 0;
            while (isInWork)
            {
                int maxRadius = _random.Next(1, 10);
                currentCell += maxRadius;

                if (currentCell >= _map.GetLength(0))
                {
                    isInWork = false;
                }

                if (currentCell >= 0 && currentCell < _map.GetLength(0) && northPolarSize >= 0 && northPolarSize < _map.GetLength(1))
                {
                    _map[currentCell, northPolarSize] = MG_HexCellTypeLibrary.GetCellTypeByParameters(_map[currentCell, northPolarSize].Terrain, Feature.None, Biome.Arctic);
                }

                for (int radius = 1; radius < maxRadius; radius++)
                {
                    HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(new Vector3Int(currentCell, northPolarSize, 0)), radius);

                    foreach (Vector3Int hexCellPos in ringCells)
                    {
                        int col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                        int row = hexCellPos.z;
                        Vector2Int correctedPos = new Vector2Int(col, -row);

                        // Проверяем, что координаты находятся в пределах массива
                        if (correctedPos.x >= 0 && correctedPos.x < _map.GetLength(0) &&
                            correctedPos.y >= 0 && correctedPos.y < _map.GetLength(1))
                        {
                            _map[correctedPos.x, correctedPos.y] = MG_HexCellTypeLibrary.GetCellTypeByParameters(_map[correctedPos.x, correctedPos.y].Terrain, Feature.None, Biome.Arctic);
                        }
                    }
                }
            }
        }
    }
}
