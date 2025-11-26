using MG_HexGameTBS.Map;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.MapGeneratorEXPERIMENTAL
{
    public class MG_MapDividerChatGPT : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты 
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_HexCellTypeLibrary _hexCellTypeLibrary;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private SpriteRenderer _spriteRenderer;
        #endregion Поля: Необходимые модули/компоненты 

        [ShowInInspector] public List<RegionColorAndPower> _colorRegions = new List<RegionColorAndPower>();
        [BoxGroup("Настройки"), SerializeField] private int _regionDublicates = 1;
        private List<RegionColorAndPower> _colorRegions_result;
        private Color[,] _mapCellsDividedByRegion;

        private Dictionary<string, HashSet<Vector2Int>> _ownedRegions = new Dictionary<string, HashSet<Vector2Int>>();

        [System.Serializable]
        public struct RegionColorAndPower
        {
            public Color Color;//Any color
            public int SpawnPoints;//Min 1
            public float ProbabilityOfCapturingNewCellEveryTurn;//Min 0.0f, Max 1.0f
            public int SkipTurnAfterCaptureNewCell;//Min 0, Max 1000
            public int MinimumBonusToCaptureCellsAfterSpawn;//Min 0, Max 10000

            public RegionColorAndPower(Color color, int spawnPoints, float probabilityOfCapturingNewCellEveryTurn, int skipTurnAfterCaptureNewCell, int minimumBonusToCaptureCellsAfterSpawn)
            {
                Color = color;

                ProbabilityOfCapturingNewCellEveryTurn = Mathf.Clamp(probabilityOfCapturingNewCellEveryTurn, 0.1f, 1f);

                SpawnPoints = Mathf.Clamp(spawnPoints, 1, 100);

                SkipTurnAfterCaptureNewCell = Mathf.Clamp(skipTurnAfterCaptureNewCell, 0, 1000);

                MinimumBonusToCaptureCellsAfterSpawn = Mathf.Clamp(minimumBonusToCaptureCellsAfterSpawn, 0, 1000);
            }
        }

        public void DivideMapIntoRegions_v2()
        {
            _ownedRegions = new Dictionary<string, HashSet<Vector2Int>>();
            _mapCellsDividedByRegion = new Color[_map.Size.x, _map.Size.y];

            for (int i = 0; i < _map.Size.x; i++)
            {
                for (int ii = 0; ii < _map.Size.y; ii++)
                {
                    _mapCellsDividedByRegion[i, ii] = Color.clear;

                }
            }

            if (_regionDublicates < 1)
            {
                _regionDublicates = 1;
            }

            _colorRegions_result = new List<RegionColorAndPower>();
            int newRegionIndex = 0;
            foreach (var regionColor in _colorRegions)
            {
                for (int ii = 0; ii < _regionDublicates; ii++)
                {
                    _colorRegions_result.Add(regionColor);

                    _ownedRegions.Add("Region_" + newRegionIndex, new HashSet<Vector2Int>());
                    newRegionIndex++;
                }
            }

            System.Random random = new System.Random();
            List<(Vector2Int, int)> spawnPoints = new List<(Vector2Int, int)>();

            for (int index = 0; index < _colorRegions_result.Count; index++)
            {
                RegionColorAndPower region = _colorRegions_result[index];
                for (int i = 0; i < region.SpawnPoints; i++)
                {
                    int randomX = random.Next(_map.Size.x);
                    int randomY = random.Next(_map.Size.y);
                    Vector2Int spawnPoint = new Vector2Int(randomX, randomY);

                    _mapCellsDividedByRegion[randomX, randomY] = region.Color;
                    spawnPoints.Add((spawnPoint, index));
   
                    _ownedRegions["Region_" + index].Add(spawnPoint);

                    Queue<Vector2Int> bonusQueue = new Queue<Vector2Int>();
                    bonusQueue.Enqueue(spawnPoint);

                    while (region.MinimumBonusToCaptureCellsAfterSpawn > 0 && bonusQueue.Count > 0)
                    {
                        Vector2Int currentPoint = bonusQueue.Dequeue();
                        Vector2Int[] hexNeighbors = GetHexNeighbors(currentPoint);
                        List<Vector2Int> validNeighbors = new List<Vector2Int>();

                        for (int ii = 0; ii < hexNeighbors.Length; ii++)
                        {
                            int newX = hexNeighbors[ii].x;
                            int newY = hexNeighbors[ii].y;

                            if (newX >= 0 && newX < _map.Size.x && newY >= 0 && newY < _map.Size.y && _mapCellsDividedByRegion[newX, newY] == Color.clear)
                            {
                                validNeighbors.Add(new Vector2Int(newX, newY));
                            }
                        }

                        int bonusCaptures = Math.Min(region.MinimumBonusToCaptureCellsAfterSpawn, validNeighbors.Count);
                        region.MinimumBonusToCaptureCellsAfterSpawn -= bonusCaptures;

                        for (int ii = 0; ii < bonusCaptures; ii++)
                        {
                            int selectedNeighborIndex = random.Next(validNeighbors.Count);
                            Vector2Int selectedNeighbor = validNeighbors[selectedNeighborIndex];
                            validNeighbors.RemoveAt(selectedNeighborIndex);

                            _mapCellsDividedByRegion[selectedNeighbor.x, selectedNeighbor.y] = region.Color;
                            spawnPoints.Add((selectedNeighbor, index));
                            //emptyCells--;

                            _ownedRegions["Region_" + index].Add(selectedNeighbor);

                            bonusQueue.Enqueue(selectedNeighbor);
                        }
                    }
                }
            }

            List<int> skipTurnsLeft = new List<int>(_colorRegions_result.Count);
            for (int i = 0; i < _colorRegions_result.Count; i++)
            {
                skipTurnsLeft.Add(0);
            }

            int emptyCells = _map.Size.x * _map.Size.y - spawnPoints.Count;

            while (emptyCells > 0)
            {
                int randomIndex = random.Next(spawnPoints.Count);
                var (spawnPoint, regionIndex) = spawnPoints[randomIndex];
                RegionColorAndPower region = _colorRegions_result[regionIndex];

                if (skipTurnsLeft[regionIndex] > 0)
                {
                    skipTurnsLeft[regionIndex]--;
                    continue;
                }

                if (random.NextDouble() <= region.ProbabilityOfCapturingNewCellEveryTurn)
                {
                    Vector2Int[] hexNeighbors = GetHexNeighbors(spawnPoint);
                    List<Vector2Int> validNeighbors = new List<Vector2Int>();

                    for (int i = 0; i < hexNeighbors.Length; i++)
                    {
                        int newX = hexNeighbors[i].x;
                        int newY = hexNeighbors[i].y;

                        if (newX >= 0 && newX < _map.Size.x && newY >= 0 && newY < _map.Size.y && _mapCellsDividedByRegion[newX, newY] == Color.clear)
                        {
                            validNeighbors.Add(new Vector2Int(newX, newY));
                        }
                    }

                    if (validNeighbors.Count > 0)
                    {
                        int selectedNeighborIndex = random.Next(validNeighbors.Count);
                        Vector2Int selectedNeighbor = validNeighbors[selectedNeighborIndex];

                        _mapCellsDividedByRegion[selectedNeighbor.x, selectedNeighbor.y] = region.Color;
                        spawnPoints.Add((selectedNeighbor, regionIndex));
                        emptyCells--;

                        _ownedRegions["Region_" + regionIndex].Add(selectedNeighbor);

                        skipTurnsLeft[regionIndex] = region.SkipTurnAfterCaptureNewCell;
                    }
                    else
                    {
                        spawnPoints.RemoveAt(randomIndex);
                    }
                }
            }

            int currentRegion = 0;
            foreach (var item in _ownedRegions)
            {
                string htmlColor = ColorUtility.ToHtmlStringRGBA(_colorRegions_result[currentRegion].Color);
                Debug.Log($"<color=green>Region = </color>{item.Key} total: {item.Value.Count} <color=#{htmlColor}>Color= {_colorRegions_result[currentRegion].Color}</color>", this);
                currentRegion++;
            }

        }

        private Vector2Int[] GetHexNeighbors(Vector2Int point)
        {
            Vector2Int[] neighbors = new Vector2Int[6];
            bool isOddRow = point.y % 2 == 0;

            neighbors[0] = new Vector2Int(point.x - 1, point.y);
            neighbors[1] = new Vector2Int(point.x + 1, point.y);
            neighbors[2] = new Vector2Int(point.x + (isOddRow ? 0 : 1), point.y - 1);
            neighbors[3] = new Vector2Int(point.x + (isOddRow ? -1 : 0), point.y - 1);
            neighbors[4] = new Vector2Int(point.x + (isOddRow ? -1 : 0), point.y + 1);
            neighbors[5] = new Vector2Int(point.x + (isOddRow ? 0 : 1), point.y + 1);

            return neighbors;
        }

        [Button]
        void PreviewRegionsAsSprite_v2()
        {
            DivideMapIntoRegions_v2();

            _spriteRenderer.gameObject.SetActive(true);
            //var texture = new Texture2D(_map.Size.x, _map.Size.y, TextureFormat.ARGB32, false);
            var texture = new Texture2D(_map.Size.x, _map.Size.y);
            texture.filterMode = FilterMode.Point;
            texture.anisoLevel = 1;
            texture.mipMapBias = -0.5f;

            for (int y = 0; y < _map.Size.y; y++)
            {
                for (int x = 0; x < _map.Size.x; x++)
                {
                    texture.SetPixel(x, y, _mapCellsDividedByRegion[x, y]);
                }
            }
            texture.Apply();

            _spriteRenderer.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
        }

        [Button]
        void HidePreview()
        {
            _spriteRenderer.gameObject.SetActive(false);
        }

    }
}
