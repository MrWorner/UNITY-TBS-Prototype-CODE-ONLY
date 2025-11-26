using MG_HexGameTBS.EarthquakeTrench;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityRandom = UnityEngine.Random;

namespace MG_HexGameTBS.Map
{

    public partial class MG_GlobalHexMap
    {
        #region поля
        private Dictionary<Vector2Int, MG_HexEarthquakeTrenchData> _EarthquakeTrench = new Dictionary<Vector2Int, MG_HexEarthquakeTrenchData>();
        #endregion поля

        #region Свойства
        public Dictionary<Vector2Int, MG_HexEarthquakeTrenchData> EarthquakeTrench_UNSAFE { get => _EarthquakeTrench; }
        #endregion Свойства

        #region Публичные методы
        public EarthquakeTrenchDirection GetEarthquakeTrenchDirection(Vector2Int pos)
        {
            if (_EarthquakeTrench.ContainsKey(pos))
            {
                return _EarthquakeTrench[pos].GetDirection();
            }
            else
            {
                return EarthquakeTrenchDirection.None;
            }
        }

        public void CreateEarthquakeTrench(Vector2Int pos, EarthquakeTrenchDirection direction)
        {
            if (direction == EarthquakeTrenchDirection.None)
            {
                if (_EarthquakeTrench.ContainsKey(pos))
                {
                    _EarthquakeTrench[pos].SetType(null);
                }
                return;
            }

            MG_HexEarthquakeTrenchType type = MG_HexEarthquakeTrenchLibrary.GetItem(direction);
            CreateEarthquakeTrench(pos, type);
        }

        public void CreateEarthquakeTrench(Vector2Int pos, MG_HexEarthquakeTrenchType type)
        {
            if (_EarthquakeTrench.ContainsKey(pos) == false)
            {
                MG_HexEarthquakeTrenchData data = new MG_HexEarthquakeTrenchData(pos, type);
                ///_EarthquakeTrench.Add(pos, data);
            }
            else
            {
                _EarthquakeTrench[pos].SetType(type);
            }
        }

        public bool HasAnyEarthquakeTrench(Vector2Int pos)
        {
            return _EarthquakeTrench.ContainsKey(pos);
        }

        public bool HasEarthquakeTrenchByDir(Vector2Int pos, DirectionHexPT chosenDir)
        {
            if (_EarthquakeTrench.ContainsKey(pos))
            {
                return MG_HexEarthquakeTrenchFunction.ExtractDirections(pos).Contains(chosenDir);
            }
            else
            {
                return false;
            }
        }

        public MG_HexEarthquakeTrenchData GetEarthquakeTrenchData(Vector2Int pos)
        {
            return _EarthquakeTrench[pos];
        }

        public void RedrawEarthquakeTrench(Vector2Int cellPos)
        {
            if (HasAnyEarthquakeTrench(cellPos))
            {
                var tile = _EarthquakeTrench[cellPos].GetEarthquakeTrenchType().Tile;
                _earthquakeTrenchTileMap.SetTile((Vector3Int)cellPos, tile);
                _earthquakeTrenchTileMap.SetTileFlags((Vector3Int)cellPos, TileFlags.None);
            }
        }

        public void RemoveAllEarthquakeTrench()
        {
            ///Debug.Log("<color=orange>Removed all EarthquakeTrench!</color>", this);

            _EarthquakeTrench.Clear();
            _earthquakeTrenchTileMap.ClearAllTiles();
        }
        #endregion Публичные методы
    }
}
