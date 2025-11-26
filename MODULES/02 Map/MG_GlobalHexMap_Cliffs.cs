using MG_HexGameTBS.Cliffs;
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
        public Action OnCliffsRemoved;

        #region поля
        private Dictionary<Vector2Int, MG_HexCliffsData> _cliffs = new Dictionary<Vector2Int, MG_HexCliffsData>();
        #endregion поля

        #region Свойства
        public Dictionary<Vector2Int, MG_HexCliffsData> Cliffs_UNSAFE { get => _cliffs; }
        #endregion Свойства

        #region Публичные методы
        public CliffsDirection GetCliffsDirection(Vector2Int pos)
        {
            if (_cliffs.ContainsKey(pos))
            {
                return _cliffs[pos].GetDirection();
            }
            else
            {
                return CliffsDirection.None;
            }
        }

        public void CreateCliffs(Vector2Int pos, DirectionHexPT dir, bool mirror = true)
        {
            CliffsDirection direction = MG_HexCliffsFunction.DefineCliffsDirection(new HashSet<DirectionHexPT>() { dir });
            CreateCliffs(pos, direction, mirror);
        }

        public void CreateCliffs(Vector2Int pos, CliffsDirection direction, bool mirror = true)
        {
            MG_HexCliffsType type = MG_HexCliffsLibrary.GetItem(direction);
            CreateCliffs(pos, type, mirror);
        }

        public void CreateCliffs(Vector2Int pos, MG_HexCliffsType cliffsType, bool mirror = true)
        {
            if (cliffsType == null)
            {
                Debug.Log("<color=red>USE RemoveCliffs!</color>", this);
                return;
            }

            var currentCliffDir = cliffsType.Direction;
            var extractedCurrentCliffsDirs = MG_HexCliffsFunction.ExtractDirections(currentCliffDir);

            if (_cliffs.ContainsKey(pos))
            {
                var existingCliffDir = _cliffs[pos].GetDirection();


                var extractedExistingCliffsDirs = MG_HexCliffsFunction.ExtractDirections(existingCliffDir);

                foreach (var item in extractedCurrentCliffsDirs)
                {
                    extractedExistingCliffsDirs.Add(item);
                }

                var finalCliffsDir = MG_HexCliffsFunction.DefineCliffsDirection(extractedExistingCliffsDirs);///HashSet<DirectionHexPT> directions
                cliffsType = MG_HexCliffsLibrary.GetItem(finalCliffsDir);

                _cliffs[pos].SetType(cliffsType);

            }
            else
            {
                new MG_HexCliffsData(pos, cliffsType);
                ///_cliffs.Add(pos, data);
            }

            if (mirror)
            {
                foreach (var dir in extractedCurrentCliffsDirs)
                {
                    var posN = GetNeighbourByDirection(pos, dir);
                    var dirInversed = MG_Direction.ReverseDir(dir);
                    var cliffsDirN = MG_HexCliffsFunction.DefineCliffsDirection(new HashSet<DirectionHexPT>() { dirInversed });
                    CreateCliffs(posN, cliffsDirN, false);
                }
            }
        }


        public void RemoveCliffs(Vector2Int pos)
        {
            if (_cliffs.ContainsKey(pos))
            {
                _cliffs[pos].SetType(null);
            }
        }

        public void RemoveCliffsByDir(Vector2Int pos, DirectionHexPT dir, bool mirror = true)
        {
            HashSet<DirectionHexPT> dirs = MG_HexCliffsFunction.ExtractDirections(pos);

            if (!dirs.Contains(dir))
            {
                return;
            }

            dirs.Remove(dir);
            MG_HexCliffsType cliffsType = MG_HexCliffsFunction.ConvertDirsToType(dirs.ToArray());
            _cliffs[pos].SetType(cliffsType);

            if (mirror)
            {
                var posN = GetNeighbourByDirection(pos, dir);
                var dirInversed = MG_Direction.ReverseDir(dir);
                RemoveCliffsByDir(posN, dirInversed, false);
            }

            OnCliffsRemoved?.Invoke();

            ///Debug.Log("<color=green>IT WORKS!</color>", this);
        }

        public bool HasAnyCliffs(Vector2Int pos)
        {
            return _cliffs.ContainsKey(pos);
        }

        public bool HasCliffsByDir(Vector2Int pos, DirectionHexPT chosenDir)
        {
            if (_cliffs.ContainsKey(pos))
            {
                return MG_HexCliffsFunction.ExtractDirections(pos).Contains(chosenDir);
            }
            else
            {
                return false;
            }
        }

        public MG_HexCliffsData GetCliffsData(Vector2Int pos)
        {
            return _cliffs[pos];
        }

        public void RedrawCliffs(Vector2Int cellPos)
        {
            if (HasAnyCliffs(cellPos))
            {
                var tile = _cliffs[cellPos].GetCliffsType().Tile;
                _cliffsTileMap.SetTile((Vector3Int)cellPos, tile);
                _cliffsTileMap.SetTileFlags((Vector3Int)cellPos, TileFlags.None);
            }
        }

        public void RemoveAllCliffs()
        {
            ///Debug.Log("<color=orange>Removed all Cliffs!</color>", this);

            _cliffs.Clear();
            _cliffsTileMap.ClearAllTiles();
        }

        public HashSet<DirectionHexPT> GetAvailableSidesForCliffsCreating(Vector2Int pos, bool ignoreWithCliffs = true)
        {
            var result = new HashSet<DirectionHexPT>();

            if (!HasAnyHeight(pos))
            {
                return result;
            }

            int height = GetHeightData(pos).height;
            var posNList = GetCellNeighbourPositions(pos);

            foreach (var posN in posNList)
            {
                if (HasAnyHeight(posN))
                {
                    int heightN = GetHeightData(posN).height;
                    if (height != heightN)
                    {
                        var dirN = GetDirectionOfNeighbour(pos, posN);

                        if (ignoreWithCliffs)
                        {
                            if (HasCliffsByDir(pos, dirN) == false)
                            {
                                result.Add(dirN); // HashSet гарантирует уникальные направления
                            }
                        }
                        else
                        {
                            result.Add(dirN); // HashSet гарантирует уникальные направления
                        }

                    }
                }
            }

            return result;
        }

        public bool IsCorrectSideForCliffsCreating(Vector2Int pos, DirectionHexPT side)
        {
            HashSet<DirectionHexPT> sides = GetAvailableSidesForCliffsCreating(pos);
            return sides.Contains(side);
        }
        #endregion Публичные методы
    }
}
