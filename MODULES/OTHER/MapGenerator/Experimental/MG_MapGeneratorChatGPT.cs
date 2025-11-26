using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.MapGeneratorEXPERIMENTAL
{
    public class MG_MapGeneratorChatGPT : MonoBehaviour
    {
        public enum GroundType { Grassland, Hill, Mountain, Forest, HeavyForest, Sand, Swamp, Water };
        public enum MapType { Pangaea, Continents, Lakes };
        private GroundType[,] _mapCells;
        private Vector2 _mapSize;


        public void GenerateRandomMap(Vector2 size, MapType type)
        {
            _mapSize = size;
            _mapCells = new GroundType[(int)_mapSize.x, (int)_mapSize.y];

            switch (type)
            {
                case MapType.Pangaea:
                    GeneratePangaea();
                    break;
                case MapType.Continents:
                    GenerateContinents();
                    break;
                case MapType.Lakes:
                    GenerateLakes();
                    break;
                default:
                    GeneratePangaea();
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void GenerateLakes()
        {
            // Generate small bodies of water (lakes) on the map using the algorithm described earlier
            for (int i = 0; i < 10; i++)
            {
                // Choose a random starting point for the lake
                int startX = Random.Range(0, (int)_mapSize.x);
                int startY = Random.Range(0, (int)_mapSize.y);
                _mapCells[startX, startY] = GroundType.Water;

                // Use flood fill to expand the lake
                ExpandLake(startX, startY);
            }

            // Replace cells adjacent to the lakes with grassland
            for (int x = 0; x < _mapSize.x; x++)
            {
                for (int y = 0; y < _mapSize.y; y++)
                {
                    if (_mapCells[x, y] == GroundType.Grassland)
                    {
                        if (IsAdjacentToLake(x, y))
                        {
                            _mapCells[x, y] = GroundType.Water;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void GeneratePangaea()
        {
            const float landPercentage = 0.4f; // процент земли на карте

            // Заполняем всю карту водой
            for (int x = 0; x < _mapSize.x; x++)
            {
                for (int y = 0; y < _mapSize.y; y++)
                {
                    _mapCells[x, y] = GroundType.Water;
                }
            }

            // Создаем случайную точку на карте и помечаем ее как землю
            Vector2 landPoint = new Vector2(Random.Range(0, _mapSize.x), Random.Range(0, _mapSize.y));
            _mapCells[(int)landPoint.x, (int)landPoint.y] = GroundType.Grassland;

            // Добавляем соседей и помечаем их как землю, повторяем пока не достигнем нужного процента земли
            int totalLandCells = 1;
            while (totalLandCells < landPercentage * _mapSize.x * _mapSize.y)
            {
                // Выбираем случайную землю на карте
                int landX = Random.Range(0, (int)_mapSize.x);
                int landY = Random.Range(0, (int)_mapSize.y);
                if (_mapCells[landX, landY] != GroundType.Water)
                {
                    // Добавляем соседей в случайном направлении
                    int dirX = Random.Range(-1, 2);
                    int dirY = Random.Range(-1, 2);
                    if (dirX == 0 && dirY == 0) continue; // игнорируем текущую ячейку
                    int neighborX = Mathf.Clamp(landX + dirX, 0, (int)_mapSize.x - 1);
                    int neighborY = Mathf.Clamp(landY + dirY, 0, (int)_mapSize.y - 1);
                    if (_mapCells[neighborX, neighborY] == GroundType.Water)
                    {
                        _mapCells[neighborX, neighborY] = GroundType.Grassland;
                        totalLandCells++;
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void GenerateContinents()
        {
            // Generate multiple continents on the map using the algorithm described earlier
            for (int i = 0; i < 5; i++)
            {
                // Choose a random starting point for the continent
                int startX = Random.Range(0, (int)_mapSize.x);
                int startY = Random.Range(0, (int)_mapSize.y);
                _mapCells[startX, startY] = GroundType.Grassland;

                // Use flood fill to expand the continent
                ExpandContinent(startX, startY);
            }

            // Replace cells adjacent to the continents with water
            for (int x = 0; x < _mapSize.x; x++)
            {
                for (int y = 0; y < _mapSize.y; y++)
                {
                    if (_mapCells[x, y] == GroundType.Water)
                    {
                        if (IsAdjacentToContinent(x, y))
                        {
                            _mapCells[x, y] = GroundType.Water;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public void GenerateContinentsALTERNATIVE()
        {
            float maxDist = Mathf.Min(_mapSize.x, _mapSize.y) / 4f;
            int numContinents = Random.Range(2, 6);

            // Generate random continent centers
            List<Vector2> continentCenters = new List<Vector2>();
            for (int i = 0; i < numContinents; i++)
            {
                Vector2 center = new Vector2(Random.Range(0, _mapSize.x), Random.Range(0, _mapSize.y));
                continentCenters.Add(center);
            }

            // Assign ground types to cells based on distance from continent centers
            for (int x = 0; x < _mapSize.x; x++)
            {
                for (int y = 0; y < _mapSize.y; y++)
                {
                    float minDist = float.MaxValue;
                    Vector2 closestContinentCenter = Vector2.zero;
                    foreach (Vector2 continentCenter in continentCenters)
                    {
                        float dist = Vector2.Distance(continentCenter, new Vector2(x, y));
                        if (dist < minDist)
                        {
                            minDist = dist;
                            closestContinentCenter = continentCenter;
                        }
                    }

                    if (minDist < maxDist)
                    {
                        _mapCells[x, y] = GroundType.Grassland;
                    }
                    else
                    {
                        _mapCells[x, y] = GroundType.Water;
                    }
                }
            }

            // Add some random noise to the continent edges
            for (int x = 0; x < _mapSize.x; x++)
            {
                for (int y = 0; y < _mapSize.y; y++)
                {
                    if (_mapCells[x, y] == GroundType.Water)
                    {
                        // Check adjacent cells for grassland
                        bool hasGrasslandNeighbor = false;
                        for (int i = x - 1; i <= x + 1; i++)
                        {
                            for (int j = y - 1; j <= y + 1; j++)
                            {
                                if (i >= 0 && i < _mapSize.x && j >= 0 && j < _mapSize.y && _mapCells[i, j] == GroundType.Grassland)
                                {
                                    hasGrasslandNeighbor = true;
                                    break;
                                }
                            }
                            if (hasGrasslandNeighbor)
                            {
                                break;
                            }
                        }

                        // Add some random chance to turn water cells to grassland
                        if (hasGrasslandNeighbor && Random.Range(0f, 1f) < 0.2f)
                        {
                            _mapCells[x, y] = GroundType.Grassland;
                        }
                    }
                }
            }
        }

        private void ExpandContinent(int x, int y)
        {
            // Create a list of cells to check
            List<Vector2> frontier = new List<Vector2>();
            frontier.Add(new Vector2(x, y));

            // Use flood fill to expand the continent
            while (frontier.Count > 0 && GetContinentPercentage() < 0.4f)
            {
                Vector2 current = frontier[0];
                frontier.RemoveAt(0);

                // Check neighbors
                for (int i = -1; i <= 1; i++)
                {
                    for (int j = -1; j <= 1; j++)
                    {
                        int neighborX = (int)current.x + i;
                        int neighborY = (int)current.y + j;

                        // Check if neighbor is within bounds and can be added to the continent
                        if (neighborX >= 0 && neighborX < _mapSize.x && neighborY >= 0 && neighborY < _mapSize.y
                            && _mapCells[neighborX, neighborY] != GroundType.Grassland)
                        {
                            _mapCells[neighborX, neighborY] = GroundType.Grassland;
                            frontier.Add(new Vector2(neighborX, neighborY));
                        }
                    }
                }
            }
        }

        private bool IsAdjacentToContinent(int x, int y)
        {
            // Check if a cell is adjacent to a continent
            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    int neighborX = x + i;
                    int neighborY = y + j;

                    if (neighborX >= 0 && neighborX < _mapSize.x && neighborY >= 0 && neighborY < _mapSize.y
                        && _mapCells[neighborX, neighborY] == GroundType.Grassland)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private float GetContinentPercentage()
        {
            // Calculate the percentage of cells that are part of continents
            float continentCount = 0f;

            for (int x = 0; x < _mapSize.x; x++)
            {
                for (int y = 0; y < _mapSize.y; y++)
                {
                    if (_mapCells[x, y] == GroundType.Grassland)
                    {
                        continentCount++;
                    }
                }
            }

            return continentCount / (_mapSize.x * _mapSize.y);
        }

        private void ExpandLake(int x, int y)
        {
            // Create a list of cells to check
            List<Vector2> frontier = new List<Vector2>();
            frontier.Add(new Vector2(x, y));

            // Use flood fill to expand the lake
            while (frontier.Count > 0 && GetLakePercentage() < 0.02f)
            {
                Vector2 current = frontier[0];
                frontier.RemoveAt(0);

                // Check neighbors
                for (int i = -1; i <= 1; i++)
                {
                    for (int j = -1; j <= 1; j++)
                    {
                        int neighborX = (int)current.x + i;
                        int neighborY = (int)current.y + j;

                        // Check if neighbor is within bounds and can be added to the lake
                        if (neighborX >= 0 && neighborX < _mapSize.x && neighborY >= 0 && neighborY < _mapSize.y
                            && _mapCells[neighborX, neighborY] != GroundType.Water)
                        {
                            _mapCells[neighborX, neighborY] = GroundType.Water;
                            frontier.Add(new Vector2(neighborX, neighborY));
                        }
                    }
                }
            }
        }

        private bool IsAdjacentToLake(int x, int y)
        {
            // Check if a cell is adjacent to a lake
            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    int neighborX = x + i;
                    int neighborY = y + j;

                    if (neighborX >= 0 && neighborX < _mapSize.x && neighborY >= 0 && neighborY < _mapSize.y
                        && _mapCells[neighborX, neighborY] == GroundType.Water)
                    {
                        return true;
                    }
                }
            }

            return false;
        }


        private float GetLakePercentage()
        {
            // Calculate the percentage of cells that are part of lakes
            float lakeCount = 0f;

            for (int x = 0; x < _mapSize.x; x++)
            {
                for (int y = 0; y < _mapSize.y; y++)
                {
                    if (_mapCells[x, y] == GroundType.Water)
                    {
                        lakeCount++;
                    }
                }
            }

            return lakeCount / (_mapSize.x * _mapSize.y);
        }
    }
}
