// НАЗНАЧЕНИЕ: Часть класса MG_GlobalHexMap, отвечающая за управление данными всех клеток (гексов) на карте. Содержит логику создания, получения, изменения и валидации клеток.
// ОСНОВНЫЕ ЗАВИСИМОСТИ: MG_HexCellData (структура данных клетки), Tilemap (для отрисовки).
// ПРИМЕЧАНИЕ: Является частичным классом (partial), отделяя логику управления клетками от основной логики карты.
using MG_Base.Map;
using MG_HexGameTBS.Building;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.River;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;

namespace MG_HexGameTBS.Map
{
    public partial class MG_GlobalHexMap
    {
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        private MG_HexCellData[,] _cellDataList = new MG_HexCellData[0, 0];
        private HashSet<Vector2Int> _cellPosList = new HashSet<Vector2Int>();

        public IReadOnlyCollection<Vector2Int> CellsPosList { get => _cellPosList; }

        #region Публичные методы
        public MG_HexCellData[,] GetAllCells()
        {
            return (MG_HexCellData[,])_cellDataList.Clone();
        }

        public MG_HexCellData[,] GetAllCells_UNPROTECTED()
        {
            return _cellDataList;
        }

        public void SetMapSize(int width, int height)
        {
            if (width < 0)
            {
                width = 0;
            }

            if (height < 0)
            {
                height = 0;
            }

            _size = new Vector2Int(width, height);
            _cellDataList = new MG_HexCellData[width, height];
            _cellPosList = new HashSet<Vector2Int>();
            _rivers = new Dictionary<Vector2Int, MG_HexRiverData>();
            for (int x = 0; x < _size.x; x++)
            {
                for (int y = 0; y < _size.y; y++)
                {
                    var newPos = new Vector2Int(x, y);
                    SetCellType(newPos);
                    _cellPosList.Add(newPos);
                }
            }

            _grid.DrawTiles(_size);
            OnSizeSet?.Invoke(_size);
        }

        public void SetCellType(Vector2Int pos, MG_HexCellType cellType, Tile tile, Tile tile_Object)
        {
            if (!IsValidCell(pos))
            {
                return;
            }

            _cellDataList[pos.x, pos.y] = new MG_HexCellData(pos, _tileMap.CellToWorld(new Vector3Int(pos.x, pos.y, 0)), cellType, tile, tile_Object, (pos.y % 2) == 0);
            _cellDataList[pos.x, pos.y] = _cellDataList[pos.x, pos.y].DefineNeighboursPositions(_size);

            if (!HasAnyResources(pos))
            {
                SetTile(pos, tile, tile_Object);
            }

            OnCellTypeChanged?.Invoke(pos);
        }

        public void SetCellType(Vector2Int pos, MG_HexCellType cellType)
        {
            SetCellType(pos, cellType, cellType.GetRandomGroundVariant(), cellType.GetRandomObjectVariant());
        }

        public void SetCellType(Vector2Int pos)
        {

            SetCellType(pos, MG_HexCellType.GetDefault());
        }

        public void CreateOrReplaceCell_EditorCondition(Vector2Int pos, MG_HexCellType cellType)
        {
            if (IsCellOccupied(pos))
            {
                var units = GetOccupyingUnits(pos);
                foreach (var unit in units)
                {
                    if (unit.Type.UnwalkableGroundTypes.Contains(cellType.Terrain))
                    {
                        return;
                    }
                }
            }
            SetCellType(pos, cellType, cellType.GetRandomGroundVariant(), cellType.GetRandomObjectVariant());
        }

        public MG_HexCellType GetCellType(Vector2Int cellPos)
        {
            return _cellDataList[cellPos.x, cellPos.y].cellType;
        }

        public bool IsWater(Vector2Int cellPos)
        {
            var cellType = GetCellType(cellPos);
            return cellType.Terrain == Terrain.Ocean || cellType.Terrain == Terrain.Lake;
        }

        public void DestroyAllCells()
        {
            _cellDataList = new MG_HexCellData[0, 0];
            _tileMap.ClearAllTiles();
            _tileMap.ResizeBounds();

            _tileMap_objects.ClearAllTiles();
            _tileMap_objects.ResizeBounds();
        }

        public void SetTile(Vector2Int pos, Tile tile, Tile tile_Object)
        {
            Vector3Int posFixed = new Vector3Int(pos.x, pos.y, 0);
            _tileMap.SetTile(posFixed, tile);
            _tileMap_objects.SetTile(posFixed, tile_Object);
            _tileMap.SetTileFlags(posFixed, TileFlags.None);
            _tileMap_objects.SetTileFlags(posFixed, TileFlags.None);
        }

        public void ReDrawTiles(Vector2Int pos)
        {
            SetTile(pos, _cellDataList[pos.x, pos.y].cellType.GetRandomGroundVariant(), _cellDataList[pos.x, pos.y].cellType.GetRandomObjectVariant());
        }

        public MG_HexCellData TryGetCell(Vector3 pos)
        {
            Vector2Int cellPos = (Vector2Int)_tileMap.WorldToCell(pos);
            if (IsValidCell(cellPos))
            {
                return GetCellData(cellPos);
            }
            else
            {
                return new MG_HexCellData();
            }
        }

        public bool IsValidWordPos(Vector3 pos)
        {

            Vector3Int cellPos = _tileMap.WorldToCell(pos);
            return IsValidCell(cellPos);
        }

        public MG_HexCellData GetCellData(Vector3Int pos)
        {
            return _cellDataList[pos.x, pos.y];
        }

        public MG_HexCellData GetCellData(Vector2Int pos)
        {
            return _cellDataList[pos.x, pos.y];
        }

        public Vector2Int WorldToCellPos(Vector3 pos)
        {
            return (Vector2Int)_tileMap.WorldToCell(pos);
        }

        public Vector2Int WorldToCellPos(Vector2 pos)
        {
            return (Vector2Int)_tileMap.WorldToCell(pos);
        }

        public Vector3 CellPosToWorld(Vector3Int pos)
        {
            return CellPosToWorld((Vector2Int)pos);
        }

        public Vector3 CellPosToWorld(Vector2Int pos)
        {
            return _tileMap.CellToWorld((Vector3Int)pos);
        }

        public bool IsValidCell(Vector3Int pos)
        {
            return IsValidCell((Vector2Int)pos);
        }

        public bool IsValidCell(Vector3 worldPos)
        {
            Vector2Int pos = (Vector2Int)WorldToCellPos(worldPos);
            return IsValidCell(pos);
        }

        public bool IsValidCell(Vector2Int pos)
        {
            if (_size.x < pos.x + 1 || pos.x < 0 || _size.y < pos.y + 1 || pos.y < 0)
            {
                return false;
            }

            return true;
        }

        public IReadOnlyCollection<Vector2Int> GetHexCellNeighborsPositions(Vector2Int pos)
        {
            MG_HexCellData cell = GetCellData((Vector3Int)pos);
            return cell.GetNeighboursPositions();
        }

        public MG_HexCellData GetRandomCell(List<Terrain> ExceptionType, bool ignoreResource = false, bool ignoreSettlement = false, bool ignoreUnit = false)
        {

            List<MG_HexCellData> cellsList = _cellDataList.Cast<MG_HexCellData>().ToList();
            cellsList = cellsList.Where(cell =>
                 ((ignoreUnit == true && !cell.IsTaken()) || (ignoreUnit && cell.IsTaken())) ||
                 (!ExceptionType.Contains(cell.cellType.Terrain))).ToList();
            if (cellsList.Count == 0)
                return new MG_HexCellData();
            if (cellsList.Count == 1)
                return cellsList[0];
            MG_HexCellData randomCell = cellsList[UnityEngine.Random.Range(0, cellsList.Count)];
            return randomCell;
        }

        public MG_HexCellData GetCell(Vector2Int pos)
        {
            if (IsValidCell(pos))
            {
                return _cellDataList[pos.x, pos.y];
            }
            else
            {
                return new MG_HexCellData();
            }
        }

        public MG_HexCellData GetCell(Vector3 pos)
        {
            Vector2Int cellPos = (Vector2Int)_tileMap.WorldToCell(pos);
            return GetCell(cellPos);
        }

        public IReadOnlyCollection<Vector2Int> GetCellNeighbourPositions(Vector2Int pos)
        {
            if (IsValidCell(pos))
            {
                return _cellDataList[pos.x, pos.y].GetNeighboursPositions();
            }

            return new HashSet<Vector2Int>();
        }

        public bool DoesCellHaveNeighbour(Vector2Int targetCellPos, Vector2Int posN)
        {
            return _cellDataList[targetCellPos.x, targetCellPos.y].GetNeighboursPositions().Contains(posN);
        }

        public DirectionHexPT GetDirectionOfNeighbour(Vector2Int pos, Vector2Int posN)
        {
            bool isEvenRow = (pos.y & 1) == 0;
            int[][] coord = isEvenRow ? MG_Direction.Coord_EvenRow : MG_Direction.Coord_OddRow;

            for (int i = 0; i < coord.Length; i++)
            {
                int dirX = coord[i][0];
                int dirY = coord[i][1];
                int xn = pos.x + dirX;
                int yn = pos.y + dirY;
                if (xn == posN.x && yn == posN.y)
                {
                    return (DirectionHexPT)i;
                }
            }
            return DirectionHexPT.None;
        }

        public Dictionary<DirectionHexPT, Vector2Int> GetNeighboursWithDirection(Vector2Int pos)
        {
            Dictionary<DirectionHexPT, Vector2Int> result = new Dictionary<DirectionHexPT, Vector2Int>();
            IReadOnlyCollection<Vector2Int> neighbours = GetCellNeighbourPositions(pos);

            foreach (var posN in neighbours)
            {
                DirectionHexPT dirN = GetDirectionOfNeighbour(pos, posN);
                result.Add(dirN, posN);
            }

            return result;
        }

        public Vector2Int GetNeighbourByDirection(Vector2Int pos, DirectionHexPT dir)
        {
            bool isEvenRow = (pos.y & 1) == 0;
            int[][] coord = isEvenRow ? MG_Direction.Coord_EvenRow : MG_Direction.Coord_OddRow;

            switch (dir)
            {
                case DirectionHexPT.NE:
                    return new Vector2Int(pos.x + coord[0][0], pos.y + coord[0][1]);
                case DirectionHexPT.E:
                    return new Vector2Int(pos.x + coord[1][0], pos.y + coord[1][1]);
                case DirectionHexPT.SE:
                    return new Vector2Int(pos.x + coord[2][0], pos.y + coord[2][1]);
                case DirectionHexPT.SW:
                    return new Vector2Int(pos.x + coord[3][0], pos.y + coord[3][1]);
                case DirectionHexPT.W:
                    return new Vector2Int(pos.x + coord[4][0], pos.y + coord[4][1]);
                case DirectionHexPT.NW:
                    return new Vector2Int(pos.x + coord[5][0], pos.y + coord[5][1]);
                case DirectionHexPT.None:
                    return new Vector2Int(pos.x, pos.y);
                default:
                    Debug.Log("<color=red>MG_GlobalHexMap GetNeighbourByDirection(): ERROR: 'dir' = </color>" + dir, this);
                    return new Vector2Int(pos.x + coord[0][0], pos.y + coord[0][1]);
            }
        }

        public Vector2Int GetCellByHexPos(Vector3Int pos)
        {
            return MG_GeometryHexFunctions.Cube_to_oddr(pos);
        }

        public Vector2Int GetCellPosByWorldPos(Vector3 mousePos)
        {
            return (Vector2Int)_tileMap.WorldToCell(mousePos);
        }

        public bool IsCellEvenRow(Vector2Int pos)
        {
            return (pos.y % 2) == 0;
        }

        public DirectionHexPT GetClosestNeighbourSideToMousePos(Vector2Int pos)
        {
            Vector3 cellWorldPos = CellPosToWorld(pos);
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorldPos.z = 0;
            Vector3 delta = mouseWorldPos - cellWorldPos;
            DirectionHexPT closestDirection = DirectionHexPT.None;
            float closestDistance = float.MaxValue;

            Dictionary<DirectionHexPT, Vector2Int> neighbours = GetNeighboursWithDirection(pos);
            foreach (var neighbour in neighbours)
            {
                Vector3 neighbourWorldPos = CellPosToWorld(neighbour.Value);
                float distance = Vector3.Distance(mouseWorldPos, neighbourWorldPos);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestDirection = neighbour.Key;
                }
            }

            return closestDirection;
        }

        public DirectionHexPT GetCurrentClosestNeighbourSideToMousePos()
        {
            var mainCamera = Camera.main;
            Vector3 cursorWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            Vector2Int pos = (Vector2Int)_tileMap.WorldToCell(cursorWorldPos);

            return GetClosestNeighbourSideToMousePos(pos);
        }

        public Dictionary<DirectionHexPT, Vector3> GetSidesPos(Vector2Int pos)
        {
            Dictionary<DirectionHexPT, Vector3> result = new Dictionary<DirectionHexPT, Vector3>();
            Tilemap tileMap = MG_GameManager.GlobalHexMap.TileMap;
            Vector3 posCenter = MG_GameManager.GlobalHexMap.CellPosToWorld(pos);

            int x = pos.x;
            int y = pos.y;
            Vector3 posN_1;
            Vector3 posN_2;
            Vector3 posN_3;
            Vector3 posN_4;
            Vector3 posN_5;
            Vector3 posN_6;
            bool isEvenRow = MG_GameManager.GlobalHexMap.IsCellEvenRow(pos);
            if (isEvenRow)
            {
                posN_1 = tileMap.CellToWorld(new Vector3Int(x, y + 1, 0));
                posN_2 = tileMap.CellToWorld(new Vector3Int(x + 1, y, 0));
                posN_3 = tileMap.CellToWorld(new Vector3Int(x, y - 1, 0));
                posN_4 = tileMap.CellToWorld(new Vector3Int(x - 1, y - 1, 0));
                posN_5 = tileMap.CellToWorld(new Vector3Int(x - 1, y, 0));
                posN_6 = tileMap.CellToWorld(new Vector3Int(x - 1, y + 1, 0));
            }
            else
            {
                posN_1 = tileMap.CellToWorld(new Vector3Int(x + 1, y + 1, 0));
                posN_2 = tileMap.CellToWorld(new Vector3Int(x + 1, y, 0));
                posN_3 = tileMap.CellToWorld(new Vector3Int(x + 1, y - 1, 0));
                posN_4 = tileMap.CellToWorld(new Vector3Int(x, y - 1, 0));
                posN_5 = tileMap.CellToWorld(new Vector3Int(x - 1, y, 0));
                posN_6 = tileMap.CellToWorld(new Vector3Int(x, y + 1, 0));
            }
            Vector3 pos_NE = (posCenter + posN_1) / 2;
            Vector3 pos_E = (posCenter + posN_2) / 2;
            Vector3 pos_SE = (posCenter + posN_3) / 2;
            Vector3 pos_SW = (posCenter + posN_4) / 2;
            Vector3 pos_W = (posCenter + posN_5) / 2;
            Vector3 pos_NW = (posCenter + posN_6) / 2;

            result.Add(DirectionHexPT.NE, pos_NE);
            result.Add(DirectionHexPT.E, pos_E);
            result.Add(DirectionHexPT.SE, pos_SE);
            result.Add(DirectionHexPT.SW, pos_SW);
            result.Add(DirectionHexPT.W, pos_W);
            result.Add(DirectionHexPT.NW, pos_NW);

            return result;
        }

        /// <summary>
        /// Находит ближайшую пустую и проходимую клетку в заданном радиусе для создания новой дивизии.
        /// </summary>
        /// <param name="startPos">Центральная позиция для поиска.</param>
        /// <param name="maxDistance">Максимальный радиус поиска в клетках.</param>
        /// <param name="foundPos">Найденная позиция.</param>
        /// <returns>True, если подходящая клетка найдена.</returns>
        public bool TryFindEmptyCellForNewDivision(Vector2Int startPos, int maxDistance, out Vector2Int foundPos)
        {
            Queue<Vector2Int> frontier = new Queue<Vector2Int>();
            frontier.Enqueue(startPos);
            Dictionary<Vector2Int, int> distance = new Dictionary<Vector2Int, int>();
            distance[startPos] = 0;

            Queue<Vector2Int> cellsToCheck = new Queue<Vector2Int>();
            cellsToCheck.Enqueue(startPos);

            while (cellsToCheck.Count > 0)
            {
                var current = cellsToCheck.Dequeue();
                int currentDist = distance[current];

                if (currentDist >= maxDistance) continue;

                foreach (var neighbor in GetCellNeighbourPositions(current))
                {
                    if (!distance.ContainsKey(neighbor))
                    {
                        distance[neighbor] = currentDist + 1;
                        cellsToCheck.Enqueue(neighbor);

                        if (!IsValidCell(neighbor)) continue;

                        var cellType = GetCellType(neighbor);
                        if (cellType.Terrain == Terrain.Ocean || cellType.Terrain == Terrain.Lake) continue;

                        if (!IsCellOccupied(neighbor))
                        {
                            ColoredDebug.CLog(gameObject, "<color=green>GlobalHexMap:</color> Найдена свободная клетка <color=yellow>{0}</color> для дивизии переполнения.", _ColoredDebug, neighbor);
                            foundPos = neighbor;
                            return true;
                        }
                    }
                }
            }

            ColoredDebug.CLog(gameObject, "<color=orange>GlobalHexMap:</color> Не найдено свободных клеток в радиусе <color=yellow>{0}</color> от <color=yellow>{1}</color>.", _ColoredDebug, maxDistance, startPos);
            foundPos = new Vector2Int(-1, -1);
            return false;
        }

        /// <summary>
        /// Находит все дружественные дивизии в указанном радиусе.
        /// </summary>
        /// <param name="startPos">Центральная позиция для поиска.</param>
        /// <param name="maxDistance">Максимальный радиус поиска в клетках.</param>
        /// <param name="faction">Фракция, дивизии которой нужно найти.</param>
        /// <returns>Список найденных дружественных дивизий.</returns>
        public List<MG_HexDivision> FindFriendlyDivisionsInRadius(Vector2Int startPos, int maxDistance, MG_Faction faction)
        {
            List<MG_HexDivision> foundDivisions = new List<MG_HexDivision>();
            if (faction == null) return foundDivisions;

            Queue<Vector2Int> frontier = new Queue<Vector2Int>();
            frontier.Enqueue(startPos);
            Dictionary<Vector2Int, int> distance = new Dictionary<Vector2Int, int>();
            distance[startPos] = 0;

            if (IsCellOccupied(startPos))
            {
                foundDivisions.AddRange(GetOccupyingUnits(startPos).Where(div => div.Side == faction));
            }

            while (frontier.Count > 0)
            {
                var current = frontier.Dequeue();
                int currentDist = distance[current];

                if (currentDist >= maxDistance) continue;

                foreach (var neighbor in GetCellNeighbourPositions(current))
                {
                    if (!distance.ContainsKey(neighbor))
                    {
                        distance[neighbor] = currentDist + 1;
                        frontier.Enqueue(neighbor);

                        if (IsCellOccupied(neighbor))
                        {
                            foundDivisions.AddRange(GetOccupyingUnits(neighbor).Where(div => div.Side == faction));
                        }
                    }
                }
            }
            return foundDivisions.Distinct().ToList();
        }
        #endregion Публичные методы
    }
}