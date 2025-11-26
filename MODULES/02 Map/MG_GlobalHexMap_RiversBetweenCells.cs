using MG_Base.Map;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.River;
using MG_HexGameTBS.RiverBetweenCells;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace MG_HexGameTBS.Map
{
    public partial class MG_GlobalHexMap
    {
        ///private Dictionary<Vector2Int, MG_HexRiverBetweenCellsData> _riversBetweenCells = new Dictionary<Vector2Int, MG_HexRiverBetweenCellsData>();

        #region Необходимые модули/компоненты     
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _riverBetweenCellsTileMap_Water;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _riverBetweenCellsTileMap_Toxic;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _riverBetweenCellsTileMap_Lava;
        #endregion Необходимые модули/компоненты     

        #region поля
        private Dictionary<LiquidType, Dictionary<Vector2Int, MG_HexRiverBetweenCellsData>> _riverBetweenCellsLayers = new Dictionary<LiquidType, Dictionary<Vector2Int, MG_HexRiverBetweenCellsData>>();
        private Dictionary<Vector2Int, RiverBetweenCellsDirection> _riverBetweenCellsLayers_Directions = new Dictionary<Vector2Int, RiverBetweenCellsDirection>();
        #endregion поля

        #region Свойства
        public Dictionary<LiquidType, Dictionary<Vector2Int, MG_HexRiverBetweenCellsData>> RiverBetweenCellsLayers_UNSAFE { get => _riverBetweenCellsLayers; }
        public Dictionary<Vector2Int, RiverBetweenCellsDirection> RiverBetweenCellsLayers_Directions_UNSAFE { get => _riverBetweenCellsLayers_Directions; }
        #endregion Свойства


        private void InitRiverBetweenCellsMapLayers()
        {
            _riverBetweenCellsLayers.Add(LiquidType.Water, new Dictionary<Vector2Int, MG_HexRiverBetweenCellsData>());
            _riverBetweenCellsLayers.Add(LiquidType.Toxic, new Dictionary<Vector2Int, MG_HexRiverBetweenCellsData>());
            _riverBetweenCellsLayers.Add(LiquidType.Lava, new Dictionary<Vector2Int, MG_HexRiverBetweenCellsData>());
        }

        #region Публичные методы
        public RiverBetweenCellsDirection GetRiverBetweenCellsDirection(Vector2Int pos, LiquidType liquidType)
        {
            if (liquidType == LiquidType.None)
            {
                return _riverBetweenCellsLayers_Directions[pos];
            }
            else
            {
                if (_riverBetweenCellsLayers[liquidType].ContainsKey(pos))
                {
                    return _riverBetweenCellsLayers[liquidType][pos].GetDirection();
                }
                else
                {
                    return RiverBetweenCellsDirection.None;
                }
            }
        }

        public void CreateRiverBetweenCells(Vector2Int pos, RiverBetweenCellsDirection direction, LiquidType liquidType)
        {
            if (direction == RiverBetweenCellsDirection.None)
            {
                if (_riverBetweenCellsLayers[liquidType].ContainsKey(pos))
                {
                    _riverBetweenCellsLayers[liquidType][pos].SetType(null);
                }
                return;
            }

            MG_HexRiverBetweenCellsType type = MG_HexRiverBetweenCellsLibrary.GetRiverType(direction, liquidType);

            CreateRiverBetweenCells(pos, type, liquidType);
        }

        public void CreateRiverBetweenCells(Vector2Int pos, MG_HexRiverBetweenCellsType type, LiquidType liquidType)
        {
            if (_riverBetweenCellsLayers[liquidType].ContainsKey(pos) == false)
            {
                MG_HexRiverBetweenCellsData riverData = new MG_HexRiverBetweenCellsData(pos, type);
                ///---------_riverBetweenCellsLayers[liquidType].Add(pos, riverData);
            }
            else
            {
                _riverBetweenCellsLayers[liquidType][pos].SetType(type);
            }
        }

        public bool HasAnyRiverBetweenCells(Vector2Int pos, LiquidType liquidType)
        {
            if (liquidType == LiquidType.None)
            {
                return _riverBetweenCellsLayers_Directions.ContainsKey(pos);
            }
            else
            {
                return _riverBetweenCellsLayers[liquidType].ContainsKey(pos);
            }
        }

        public bool HasRiverBetweenCellsByDir(Vector2Int pos, DirectionHexPT chosenDir, LiquidType liquidType)
        {
            if (_riverBetweenCellsLayers_Directions.ContainsKey(pos))
            {
                return MG_HexRiverBetweenCellsFunction.ExtractDirections(pos, liquidType).Contains(chosenDir);
            }
            else
            {
                return false;
            }
        }

        public bool HasRiverBetweenCellsByDir(Vector2Int pos, DirectionHexPT chosenDir)
        {
            return HasRiverBetweenCellsByDir(pos, chosenDir, LiquidType.Lava) ||
           HasRiverBetweenCellsByDir(pos, chosenDir, LiquidType.Toxic) ||
           HasRiverBetweenCellsByDir(pos, chosenDir, LiquidType.Water);
        }

        public MG_HexRiverBetweenCellsData GetRiversBetweenCellsData(Vector2Int pos, LiquidType type)
        {
            return _riverBetweenCellsLayers[type][pos];
        }

        public Tilemap GetRiverBetweenCellsTilemap(LiquidType liquidType)
        {
            switch (liquidType)
            {
                case LiquidType.None:
                    return _riverBetweenCellsTileMap_Water;
                case LiquidType.Water:
                    return _riverBetweenCellsTileMap_Water;
                case LiquidType.Toxic:
                    return _riverBetweenCellsTileMap_Toxic;
                case LiquidType.Lava:
                    return _riverBetweenCellsTileMap_Lava;
                default:
                    return _riverBetweenCellsTileMap_Water;
            }
        }

        public void RedrawRiverBetweenCells(Vector2Int cellPos)
        {
            if (HasAnyRiverBetweenCells(cellPos, LiquidType.Water))
            {
                var tile = _riverBetweenCellsLayers[LiquidType.Water][cellPos].GetRiverBetweenCellsType().Tile;
                _riverBetweenCellsTileMap_Water.SetTile((Vector3Int)cellPos, tile);
                _riverBetweenCellsTileMap_Water.SetTileFlags((Vector3Int)cellPos, TileFlags.None);
            }

            if (HasAnyRiverBetweenCells(cellPos, LiquidType.Toxic))
            {
                var tile = _riverBetweenCellsLayers[LiquidType.Toxic][cellPos].GetRiverBetweenCellsType().Tile;
                _riverBetweenCellsTileMap_Toxic.SetTile((Vector3Int)cellPos, tile);
                _riverBetweenCellsTileMap_Toxic.SetTileFlags((Vector3Int)cellPos, TileFlags.None);
            }

            if (HasAnyRiverBetweenCells(cellPos, LiquidType.Lava))
            {
                var tile = _riverBetweenCellsLayers[LiquidType.Lava][cellPos].GetRiverBetweenCellsType().Tile;
                _riverBetweenCellsTileMap_Lava.SetTile((Vector3Int)cellPos, tile);
                _riverBetweenCellsTileMap_Lava.SetTileFlags((Vector3Int)cellPos, TileFlags.None);
            }
        }

        public void RemoveAllRiversBetweenCells()
        {
            ///Debug.Log("<color=orange>Removed all Rivers_UNSAFE between cells!</color>", this);

            foreach (var layer in _riverBetweenCellsLayers)
            {
                layer.Value.Clear();
            }
            _riverBetweenCellsLayers_Directions.Clear();
            _riverBetweenCellsTileMap_Lava.ClearAllTiles();
            _riverBetweenCellsTileMap_Toxic.ClearAllTiles();
            _riverBetweenCellsTileMap_Water.ClearAllTiles();
        }

        public int GetRiverBetweenCellsCostOnCell(Vector2Int cellPos, DirectionHexPT chosenDir)
        {
            if (HasRiverBetweenCellsByDir(cellPos, chosenDir, LiquidType.Lava))
            {
                return _riverCost_Water;
            }
            else if (HasRiverBetweenCellsByDir(cellPos, chosenDir, LiquidType.Toxic))
            {
                return _riverCost_Toxic;
            }
            else if (HasRiverBetweenCellsByDir(cellPos, chosenDir, LiquidType.Water))
            {
                return _riverCost_Lava;
            }

            return 0;
        }
        #endregion Публичные методы
    }
}
