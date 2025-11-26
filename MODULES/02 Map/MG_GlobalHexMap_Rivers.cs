using MG_Base.Map;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.River;
using Obvious.Soap;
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
        private Dictionary<Vector2Int, MG_HexRiverData> _rivers = new Dictionary<Vector2Int, MG_HexRiverData>();

        public Dictionary<Vector2Int, MG_HexRiverData> Rivers_UNSAFE { get => _rivers; }

        public RiverDirection GetRiverDirection(Vector2Int pos)
        {
            if (HasRiver(pos))
            {
                return _rivers[pos].GetDirection();
            }

            return RiverDirection.None;
        }

        public void CreateRiver(Vector2Int pos, RiverDirection direction, LiquidType liquidType)
        {
            if (direction == RiverDirection.None || direction == RiverDirection.Circle)
            {
                if (_rivers.ContainsKey(pos))
                {
                    _rivers[pos].SetType(null);
                }
                return;
            }

            MG_HexRiverType type = MG_HexRiverLibrary.GetRiverType(direction, liquidType);
            CreateRiver(pos, type);
        }

        public void CreateRiver(Vector2Int pos, MG_HexRiverType type)
        {
            if (_rivers.ContainsKey(pos) == false)
            {
                MG_HexRiverData riverData = new MG_HexRiverData(pos, type);
                _rivers.Add(pos, riverData);
            }
            else
            {
                _rivers[pos].SetType(type);
            }
        }

        public bool HasRiver(Vector2Int cellPos)
        {
            if (_rivers.ContainsKey(cellPos))
            {
                return !_rivers[cellPos].GetRiverType().IsEmpty();
            }
            else
            {
                return false;
            }
        }

        public void RedrawRiver(Vector2Int cellPos)
        {
            if (HasRiver(cellPos))
            {
                var tile = _rivers[cellPos].GetRiverType().Tile;
                _riverTileMap.SetTile((Vector3Int)cellPos, tile);
                _riverTileMap.SetTileFlags((Vector3Int)cellPos, TileFlags.None);
            }
        }

        public int GetRiverCostOnCell(Vector2Int cellPos)
        {
            if (HasRiver(cellPos))
            {
                var liquidType = _rivers[cellPos].GetRiverType().LiquidType;

                switch (liquidType)
                {
                    case LiquidType.None:
                        return 0;
                    case LiquidType.Water:
                        return _riverCost_Water;
                    case LiquidType.Toxic:
                        return _riverCost_Toxic;
                    case LiquidType.Lava:
                        return _riverCost_Lava;
                    default:
                        return 0;
                }
            }

            return 0;
        }

        public void RemoveAllRivers()
        {
            ///Debug.Log("<color=orange>All rivers are removed!</color>", this);
            _rivers.Clear();
            _riverTileMap.ClearAllTiles();
        }
    }
}
