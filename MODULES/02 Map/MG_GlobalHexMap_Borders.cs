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
using UnityEngine.Events;

namespace MG_HexGameTBS.Map
{
    public partial class MG_GlobalHexMap
    {
        private Dictionary<Vector2Int, MG_HexBorderData> _borders = new Dictionary<Vector2Int, MG_HexBorderData>();

        public UnityAction<(Vector2Int pos, MG_Faction faction)> OnBorderCreated;
        public UnityAction<(Vector2Int pos, MG_Faction faction)> OnBorderLost;

        public Dictionary<Vector2Int, MG_HexBorderData> Borders_UNSAFE { get => _borders; }

        public BorderDirection GetBordersDirection(Vector2Int pos)
        {
            return _borders[pos].GetDirection();
        }

        public MG_HexBorderData GetBorderData(Vector2Int pos)
        {
            return _borders[pos];
        }

        public void CreateBorder(Vector2Int pos, MG_Faction faction)
        {
            if (IsValidCell(pos))
            {
                BorderDirection borderType = MG_HexBorderFunction.DefineBorderType(pos, faction);
                MG_HexBorder type = MG_HexBorderLibrary.GetBorder(borderType);

                var data = new MG_HexBorderData(type, faction);
                if (HasAnyBorder(pos))
                {
                    OnBorderLost?.Invoke((pos, GetBorderOwner(pos)));
                    _borders[pos] = data;
                }
                else
                {
                    _borders.Add(pos, data);

                }

                SetTileOwnerColor(pos, faction.Color);
                OnBorderCreated?.Invoke((pos, faction));
                DrawBorders(pos, type, faction.Color);
                UpdateNeighbourBorders(pos);
            }
        }

        public void GrowBorders(Vector2Int pos, int amount, MG_Faction faction)
        {
            if (amount <= 0)
            {
                return;
            }

            CreateBorder(pos, faction);

            var positionsToGrow = new Queue<Vector2Int>();
            var visitedPositions = new HashSet<Vector2Int>();

            positionsToGrow.Enqueue(pos);
            visitedPositions.Add(pos);

            for (int i = 0; i < amount && positionsToGrow.Count > 0; i++)
            {
                int levelSize = positionsToGrow.Count;
                var nextLevelPositions = new HashSet<Vector2Int>();

                for (int j = 0; j < levelSize; j++)
                {
                    Vector2Int currentPos = positionsToGrow.Dequeue();

                    foreach (var neighborPos in GetHexCellNeighborsPositions(currentPos))
                    {
                        if (IsValidCell(neighborPos) && !visitedPositions.Contains(neighborPos))
                        {
                            var neighborCellData = GetCellData(neighborPos);

                            // Проверяем, что соседняя клетка не имеет владельца и подходит для расширения
                            if (GetBorderOwner(neighborPos) == null)/// && !IsWater(neighborPos))
                            {
                                CreateBorder(neighborPos, faction);
                                nextLevelPositions.Add(neighborPos);
                                visitedPositions.Add(neighborPos);
                            }
                        }
                    }
                }

                // Добавляем новые клетки, которые будут расширены на следующем шаге
                foreach (var posN in nextLevelPositions)
                {
                    positionsToGrow.Enqueue(posN);
                }
            }
        }



        public bool HasAnyBorder(Vector2Int cellPos)
        {
            if (_borders.ContainsKey(cellPos))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void RemoveBorder(Vector2Int pos)
        {
            if (_borders.ContainsKey(pos))
            {
                OnBorderLost?.Invoke((pos, GetBorderOwner(pos)));
                _borders.Remove(pos);
                EraseBorders(pos);

                UpdateNeighbourBorders(pos);

                SetTileOwnerColor(pos, Color.white);
            }
        }

        public MG_Faction GetBorderOwner(Vector2Int pos)
        {
            if (_borders.ContainsKey(pos))
            {
                return _borders[pos].Faction;
            }

            return null;
        }

        public void RemoveAllBorders()
        {
            ///Debug.Log("<color=orange>Removed all Borders!</color>", this);
            _borderTileMap.ClearAllTiles();
            _borderTileMap_Transparent.ClearAllTiles();

            foreach (var data in _borders)
            {
                OnBorderLost?.Invoke((data.Key, GetBorderOwner(data.Key)));
            }

            _borders.Clear();
        }

        public void RedrawBorders(Vector2Int cellPos)
        {
            if (HasAnyBorder(cellPos))
            {
                var type = _borders[cellPos].Type;
                var color = _borders[cellPos].Faction.Color;
                DrawBorders(cellPos, type, color);
                SetTileOwnerColor(cellPos, color);
            }
        }

        private bool CanGrowBorderTo(Vector2Int pos, MG_Faction faction)
        {
            // Здесь должна быть логика проверки, можно ли расширить границу на эту клетку.
            // Например, клетка не должна быть уже занята другой фракцией или быть непроходимой (вода, горы и т.д.).
            // Убедитесь, что `GetCellData(pos)` возвращает корректные данные.
            var cellData = GetCellData(pos);
            if (!cellData.IsValid())
            {
                return false;
            }

            // Проверяем, что клетка еще не имеет границы
            if (HasAnyBorder(pos))
            {
                return false;
            }

            // Проверяем, что клетка не занята другими объектами, если это важно для вашей логики
            if (IsCellOccupied(pos))
            {
                return false;
            }

            // Проверяем, что фракция может владеть этим типом клетки
            // Предполагается, что у MG_HexCellType есть Terrain
            if (cellData.cellType.Terrain == Terrain.Ocean || cellData.cellType.Terrain == Terrain.Lake)
            {
                return false; // Нельзя расширяться на воду
            }

            // Дополнительная логика: клетка должна быть соседом границы именно нашей фракции.
            // Это уже делается в цикле, но для надежности можно добавить и здесь.
            // var neighbors = GetHexCellNeighborsPositions(pos);
            // bool isNeighborOfFaction = false;
            // foreach (var neighborPos in neighbors)
            // {
            //    if (HasAnyBorder(neighborPos) && GetBorderOwner(neighborPos) == faction)
            //    {
            //        isNeighborOfFaction = true;
            //        break;
            //    }
            // }
            // return isNeighborOfFaction;

            return true;
        }

        private void UpdateNeighbourBorders(Vector2Int pos)
        {
            foreach (var posN in GetHexCellNeighborsPositions(pos))
            {
                if (HasAnyBorder(posN))
                {
                    MG_Faction factionN = GetBorderOwner(posN);
                    BorderDirection borderTypeN = MG_HexBorderFunction.DefineBorderType(posN, factionN);
                    MG_HexBorder typeN = MG_HexBorderLibrary.GetBorder(borderTypeN);
                    var dataN = new MG_HexBorderData(typeN, factionN);
                    _borders[posN] = dataN;

                    DrawBorders(posN, typeN, factionN.Color);
                }
            }
        }

        private void DrawBorders(Vector2Int pos, MG_HexBorder type, Color color)
        {
            _borderTileMap.SetTile((Vector3Int)pos, type.Tile);
            _borderTileMap.SetTileFlags((Vector3Int)pos, TileFlags.None);
            _borderTileMap.SetColor((Vector3Int)pos, color);
     
            _borderTileMap_Transparent.SetTile((Vector3Int)pos, type.Tile);
            _borderTileMap_Transparent.SetTileFlags((Vector3Int)pos, TileFlags.None);
            _borderTileMap_Transparent.SetColor((Vector3Int)pos, color);
        }

        private void EraseBorders(Vector2Int pos)
        {
            _borderTileMap.SetTile((Vector3Int)pos, null);
            _borderTileMap_Transparent.SetTile((Vector3Int)pos, null);
        }

        private void SetTileOwnerColor(Vector2Int position, Color factionColor)
        {
            // Смешиваем цвет фракции с белым
            Color mixedColor = Color.Lerp(factionColor, Color.white, 0.70f);

            // Преобразуем Vector2Int в Vector3Int, так как Tilemap работает с ним
            Vector3Int cellPosition = new Vector3Int(position.x, position.y, 0);

            // Устанавливаем цвет клетки на первой тайлмапе
            _tileMap.SetTileFlags(cellPosition, TileFlags.None); // Убираем флаги, чтобы можно было установить цвет
            _tileMap.SetColor(cellPosition, mixedColor);

            // Устанавливаем цвет клетки на второй тайлмапе
            // Важно: если на второй тайлмапе нет тайла, это не сработает.
            // Убедитесь, что там есть тайл, который вы хотите окрасить.
            _tileMap_objects.SetTileFlags(cellPosition, TileFlags.None);
            _tileMap_objects.SetColor(cellPosition, mixedColor);
        }
    }
}
