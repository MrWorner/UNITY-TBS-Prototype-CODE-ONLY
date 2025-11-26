using MG_Base.Map;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.PlaybleObjects;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using MG_HexGameTBS.PlayerBorder;
using MG_HexGameTBS.Height;

namespace MG_HexGameTBS.Map
{
    public partial class MG_GlobalHexMap
    {

        private Dictionary<Vector2Int, MG_HexHeightData> _height = new Dictionary<Vector2Int, MG_HexHeightData>();

        public Dictionary<Vector2Int, MG_HexHeightData> Height_UNSAFE { get => _height; }

        public HeightDirection GetHeightDirection(Vector2Int pos)
        {
            return _height[pos].type.Direction;
        }

        public MG_HexHeightData GetHeightData(Vector2Int pos)
        {
            if (_height.ContainsKey(pos))
            {
                return _height[pos];
            }
            else
            {
                MG_HexHeightData height = new MG_HexHeightData(null, 0);
                return height;
            }
        }

        public int GetHeight(Vector2Int pos)
        {
            if (_height.ContainsKey(pos))
            {
                return _height[pos].height;
            }
            else
            {
                return 0;
            }
        }

        public void CreateHeight(Vector2Int pos, int height)
        {
            /// Ограничиваем высоту, чтобы она не выходила за пределы допустимых значений
            height = Mathf.Clamp(height, _minHeight, _maxHeight);  // Диапазон высот от -5 до 5

            if (IsValidCell(pos))
            {
                /// Определяем тип высоты
                var heightDirection = MG_HexHeightFunction.DefineHeightType(pos, height);
                MG_HexHeight heightType = MG_HexHeightLibrary.GetHeight(heightDirection);

                var data = new MG_HexHeightData(heightType, height);

                /// Если высота уже есть на клетке - обновляем, если нет - добавляем
                if (HasAnyHeight(pos))
                {
                    _height[pos] = data;
                }
                else
                {
                    _height.Add(pos, data);
                }

                /// Обновляем высоту соседних клеток
                UpdateNeighbourHeight(pos, height);
                SetColorByHeight(pos, height);
                DrawHeight(pos, heightType);

                UpdateNeighboursVisual(pos);
            }
        }

        private void UpdateNeighboursVisual(Vector2Int pos)
        {
            foreach (var posN in GetHexCellNeighborsPositions(pos))
            {
                if (IsValidCell(posN))
                {
                    int height = 0;
                    if (HasAnyHeight(posN))
                    {
                        height = _height[posN].height;
                    }
                    var heightDirection = MG_HexHeightFunction.DefineHeightType(posN, height);
                    MG_HexHeight heightType = MG_HexHeightLibrary.GetHeight(heightDirection);
                    DrawHeight(posN, heightType);
                }
            }
        }

        public bool HasAnyHeight(Vector2Int cellPos)
        {
            if (_height.ContainsKey(cellPos))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void RemoveHeight(Vector2Int pos)
        {
            /*
            if (_height.ContainsKey(pos))
            {
                _height.Remove(pos);
                EraseHeight(pos);
                ///UpdateNeighbourHeight(pos, 0);
            }
            */

            CreateHeight(pos, 0);
        }

        public void SetColorByHeight(Vector2Int pos)
        {
            if (HasAnyHeight(pos))
            {
                int height = GetHeightData(pos).height;
                SetColorByHeight(pos, height);
            }
        }

        public bool HasNeighboursDifferentHeight(Vector2Int pos)
        {
            int height = 0;
            if (HasAnyHeight(pos))
            {
                height = GetHeightData(pos).height;
            }

            var posNList = GetCellNeighbourPositions(pos);
            foreach (var posN in posNList)
            {
                int heightN = 0;
                if (HasAnyHeight(posN))
                {
                    heightN = GetHeightData(posN).height;
                }

                if (height != heightN)
                {
                    return true;
                }
            }
            return false;
        }

        public MG_HexDivision CreateDivisionOnFreeCell(Vector2Int startPos, MG_HexDivisionTypeSO type, MG_Faction side)
        {
            HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
            Queue<Vector2Int> queue = new Queue<Vector2Int>();

            queue.Enqueue(startPos);
            visited.Add(startPos);

            while (queue.Count > 0)
            {
                Vector2Int currentPos = queue.Dequeue();

                bool isCellOccupied = IsCellOccupied(currentPos);
                bool isAcceptableLandType = !type.UnwalkableGroundTypes.Contains(GetCellType(currentPos).Terrain);

                if (!isCellOccupied && isAcceptableLandType)
                {
                    return CreateDivision(currentPos, type, side);
                }

                // Добавляем соседей для проверки
                foreach (var neighbor in GetCellNeighbourPositions(currentPos))
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }

            Debug.Log("Нет подходящих клеток для создания дивизиона");
            return null;
        }

        public bool HasHeightDifferenceOfOne(Vector2Int cellPos1, Vector2Int cellPos2)
        {
            int height1 = GetHeight(cellPos1);
            int height2 = GetHeight(cellPos2);
            return Mathf.Abs(height1 - height2) == 1;
        }

        private void UpdateNeighbourHeight(Vector2Int pos, int parentHeight)
        {
            foreach (var posN in GetHexCellNeighborsPositions(pos))
            {
                var heightN = 0;

                // Если у соседа есть высота, то получаем её
                if (HasAnyHeight(posN))
                {
                    var heightDataN = GetHeightData(posN);
                    heightN = heightDataN.height;
                }

                // Проверяем, нужно ли обновлять соседа
                // Если высота у соседа уже корректная (разница не больше 1), пропускаем      
                if (Mathf.Abs(parentHeight - heightN) <= 1)
                {
                    SetColorByHeight(posN, heightN);

                    var heightDirection = MG_HexHeightFunction.DefineHeightType(posN, heightN);
                    MG_HexHeight heightTypeN = MG_HexHeightLibrary.GetHeight(heightDirection);
                    var data = new MG_HexHeightData(heightTypeN, heightN);
                    if (HasAnyHeight(posN))
                    {
                        _height[posN] = data;
                    }
                    else
                    {
                        _height.Add(posN, data);
                    }
                    continue;
                }

                // Если сосед на уровень выше или ниже родителя, тоже пропускаем
                if ((heightN + 1) == parentHeight || (heightN - 1) == parentHeight)
                {
                    SetColorByHeight(pos, heightN);
                    continue; // Высота в пределах нормы
                }

                // Определяем, нужно ли повышать или понижать высоту
                if (parentHeight > heightN)
                {
                    CreateHeight(posN, Mathf.Clamp(parentHeight - 1, _minHeight, _maxHeight));  // Ограничиваем минимальной и максимальной высотой _minHeight, _maxHeight
                }
                else if (parentHeight < heightN)
                {
                    CreateHeight(posN, Mathf.Clamp(parentHeight + 1, _minHeight, _maxHeight));  // Ограничиваем минимальной и максимальной высотой _minHeight, _maxHeight
                }
            }
        }

        private void DrawHeight(Vector2Int pos, MG_HexHeight type)
        {
            _heightTileMap.SetTile((Vector3Int)pos, type.Tile);
            _heightTileMap.SetTileFlags((Vector3Int)pos, TileFlags.None);
            //_heightTileMap.SetColor((Vector3Int)pos, color);
        }

        private void EraseHeight(Vector2Int pos)
        {
            _heightTileMap.SetTile((Vector3Int)pos, null);
        }

        private void SetColorByHeight(Vector2Int pos, int height)
        {
            Color color;

            // Нулевая высота - белый цвет
            if (height == 0)
            {
                color = Color.white;
            }
            else if (height < 0) // Если высота отрицательная, то от белого к серому
            {
                // Приводим высоту к диапазону от 0 до 1 для управления яркостью
                float normalizedHeight = Mathf.InverseLerp(_minHeight, 0, height);//_minHeight, _maxHeight
                color = Color.Lerp(Color.gray, Color.white, normalizedHeight); // Чем ниже, тем темнее серый

                //color = Color.black;
            }
            else //if (height > 0) // Если высота положительная, то от белого к желтому
            {
                // Приводим высоту к диапазону от 0 до 1 для управления интенсивностью желтого
                float normalizedHeight = Mathf.InverseLerp(0, _maxHeight, height);
                color = Color.Lerp(Color.white, Color.yellow, normalizedHeight); // Чем выше, тем более насыщенный желтый

                //color = Color.red;
            }

            /*
            // Нулевая высота - белый цвет
            if (height == 0)
            {
                color = Color.white;
            }
            else if (height < 0) // Если высота отрицательная, от белого к тёмно-синему (или голубому)
            {
                float normalizedHeight = Mathf.InverseLerp(-5, 0, height);
                color = Color.Lerp(Color.white, new Color(0.2f, 0.2f, 0.6f), normalizedHeight); // Переход к тёмно-синему
            }
            else if (height > 0) // Если высота положительная, от белого к светло-зелёному/бирюзовому
            {
                float normalizedHeight = Mathf.InverseLerp(0, 5, height);
                color = Color.Lerp(Color.white, new Color(0.6f, 1f, 0.6f), normalizedHeight); // Переход к светло-зелёному
            }

            // Для нулевой высоты - белый цвет
            if (height == 0)
            {
                color = Color.white;
            }
            else
            {
                // Изменение по "оттенку" (Hue): от синего к зелёному
                float hue = Mathf.InverseLerp(-5, 5, height); // Приведение высоты в диапазон от -5 до 5
                color = Color.HSVToRGB(hue * 0.6f, 0.8f, 0.9f); // Меняем оттенок (0.6f — максимальный диапазон синего к зелёному)
            }
            */

            // Устанавливаем цвет на Tilemap
            _tileMap.SetTileFlags((Vector3Int)pos, TileFlags.None);
            _tileMap.SetColor((Vector3Int)pos, color);

            _tileMap_objects.SetTileFlags((Vector3Int)pos, TileFlags.None);
            _tileMap_objects.SetColor((Vector3Int)pos, color);

        }

        public void RedrawHeight(Vector2Int cellPos)
        {
            if (HasAnyHeight(cellPos))
            {
                var tile = _height[cellPos].type.Tile;
                _heightTileMap.SetTile((Vector3Int)cellPos, tile);
                _heightTileMap.SetTileFlags((Vector3Int)cellPos, TileFlags.None);
            }
        }

        public void RemoveAllHeight()
        {
            ///Debug.Log("<color=orange>Removed all Heights!</color>", this);
            _height.Clear();
            _heightTileMap.ClearAllTiles();
        }
    }
}
