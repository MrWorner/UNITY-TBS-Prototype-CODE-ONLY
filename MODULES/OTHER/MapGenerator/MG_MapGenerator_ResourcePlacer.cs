using MG_HexGameTBS;
using MG_HexGameTBS.GameManager;
using Obvious.Soap;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.MapGenerator
{
    public class MG_MapGenerator_ResourcePlacer : MonoBehaviour
    {
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private IntVariable _randomSeed;
        [BoxGroup("Settings"), SerializeField, GUIColor(1, 1, 1, 1f)] private bool _randomizeSeed = true;
        System.Random _random = new System.Random();

        private MG_HexResourceSO[,] _resourceMap;
        [ShowInInspector] public List<ResourceData> _resourceDataList = new List<ResourceData>();

        public bool RandomizeSeed { get => _randomizeSeed; set => _randomizeSeed = value; }

        [System.Serializable]
        public struct ResourceData
        {
            public MG_HexResourceSO ResourceType;
            public int RegionSize; 
            public int BorderSize;
            public List<Map.Terrain> IgnoredTerrains;
            public List<Map.Biome> IgnoredBiomes;
            public bool ForceSpawnOnAvailableCells;
            
            //public Color Color;

            public ResourceData(MG_HexResourceSO resourceType, int regionSize, int borderSize, List<Map.Terrain> ignoredTerrains, List<Map.Biome> ignoredBiomes, bool forceSpawnOnAvailableCells)
            {
                RegionSize = regionSize;
                BorderSize = borderSize;
                ResourceType = resourceType;
                IgnoredTerrains = ignoredTerrains;
                IgnoredBiomes = ignoredBiomes;
                ForceSpawnOnAvailableCells = forceSpawnOnAvailableCells;
            }
        }

        [Button, GUIColor(1, 0, 0, 1f)]
        public void StartGeneration()
        {
            if (_randomizeSeed)
            {
                _randomSeed.Value = UnityEngine.Random.Range(Int32.MinValue, Int32.MaxValue);
            }

            _random = new System.Random(_randomSeed);

            var map = MG_GameManager.GlobalHexMap;

            _resourceMap = new MG_HexResourceSO[map.Size.x, map.Size.y];

            map.ClearAllResources();

            foreach (var resourceData in _resourceDataList)
            {
                if (resourceData.ForceSpawnOnAvailableCells)
                {
                    PrepareResource_ForceSpawn(resourceData);
                }
                else
                {
                    PrepareResource(resourceData);
                }
                            
            }

            PlaceResources();
        }

        // Метод для размещения ресурсов на карте
        private void PrepareResource_ForceSpawn(ResourceData resourceData)
        {
            var map = MG_GameManager.GlobalHexMap;
            int mapWidth = _resourceMap.GetLength(0);
            int mapHeight = _resourceMap.GetLength(1);
            int spacing = resourceData.RegionSize;

            for (int x = 0; x < mapWidth; x += spacing)
            {
                for (int y = 0; y < mapHeight; y += spacing)
                {
                    List<Vector2Int> emptyCells = new List<Vector2Int>();
                    for (int i = x; i < Mathf.Min(x + spacing, mapWidth); i++)
                    {
                        for (int j = y; j < Mathf.Min(y + spacing, mapHeight); j++)
                        {
                            var terrain = map.GetCellType(new Vector2Int(i, j)).Terrain;
                            var biome = map.GetCellType(new Vector2Int(i, j)).BiomeType;
                            if (_resourceMap[i, j] == null && resourceData.IgnoredTerrains.Contains(terrain) == false && resourceData.IgnoredBiomes.Contains(biome) == false)
                            {
                                emptyCells.Add(new Vector2Int(i, j));
                            }
                        }
                    }

                    if (emptyCells.Count == 0)
                    {
                        continue;
                    }

                    Vector2Int randomEmptyCell = emptyCells[_random.Next(0, emptyCells.Count)];
                    _resourceMap[randomEmptyCell.x, randomEmptyCell.y] = resourceData.ResourceType;
                }
            }
        }

        // Метод для размещения ресурсов на карте
        private void PrepareResource(ResourceData resourceData)
        {
            var map = MG_GameManager.GlobalHexMap;
            int mapWidth = _resourceMap.GetLength(0);
            int mapHeight = _resourceMap.GetLength(1);
            int spacing = resourceData.RegionSize;
            int borderSize = resourceData.BorderSize;

            for (int x = 0; x < mapWidth; x += spacing)
            {
                for (int y = 0; y < mapHeight; y += spacing)
                {
                    List<Vector2Int> emptyCells = new List<Vector2Int>();
                    for (int i = x + borderSize; i < Mathf.Min(x + spacing - borderSize, mapWidth); i++)
                    {
                        for (int j = y + borderSize; j < Mathf.Min(y + spacing - borderSize, mapHeight); j++)
                        {
                            if (_resourceMap[i, j] == null)
                            {
                                emptyCells.Add(new Vector2Int(i, j));
                            }
                        }
                    }

                    if (emptyCells.Count == 0)
                    {
                        continue;
                    }

                    Vector2Int randomEmptyCell = emptyCells[_random.Next(0, emptyCells.Count)];


                    var terrain = map.GetCellType(randomEmptyCell).Terrain;
                    var biome = map.GetCellType(randomEmptyCell).BiomeType;
                    if (resourceData.IgnoredTerrains.Contains(terrain) == false && resourceData.IgnoredBiomes.Contains(biome) == false)
                    {
                        _resourceMap[randomEmptyCell.x, randomEmptyCell.y] = resourceData.ResourceType;
                    }
                }
            }
        }

        private void PlaceResources()
        {
            var map = MG_GameManager.GlobalHexMap;
            for (int i = 0; i < _resourceMap.GetLength(0); i++)
            {
                for (int ii = 0; ii < _resourceMap.GetLength(1); ii++)
                {
                    if (_resourceMap[i, ii] != null)
                    {
                        map.CreateResource(new Vector2Int(i, ii), _resourceMap[i, ii]);
                    }
                }
            }
        }
    }
}

