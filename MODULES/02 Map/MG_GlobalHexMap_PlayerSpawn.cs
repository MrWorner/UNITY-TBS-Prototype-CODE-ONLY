using MG_Base.Map;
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
using UnityEngine.Tilemaps;


namespace MG_HexGameTBS.Map
{
    public partial class MG_GlobalHexMap
    {
        private HashSet<Vector2Int> _playerSpawns = new HashSet<Vector2Int>();

        public IReadOnlyCollection<Vector2Int> PlayerSpawns { get => _playerSpawns; }

        public void AddPlayerSpawn(Vector2Int pos)
        {
            _playerSpawns.Add(pos);
        }

        public void ClearPlayerSpawnList()
        {
            _playerSpawns.Clear();
            _playerSpawnTileMap.ClearAllTiles();

        }

        public void ShowPlayerSpawns()
        {
            foreach (var pos in _playerSpawns)
            {
                _playerSpawnTileMap.SetTile((Vector3Int)pos, MG_MapPlayerSpawnLibrary.Instance.PlayerSpawnTile);
            }
        }

        public void HidePlayerSpawns()
        {
            _playerSpawnTileMap.ClearAllTiles();
        }

        public Vector2Int GetRandomPlayerSpawnPoint()
        {
            if (_playerSpawns.Count == 0)
            {
                Debug.LogWarning("No player spawn points available.");
                return Vector2Int.zero;
            }

            int randomIndex = UnityEngine.Random.Range(0, _playerSpawns.Count);

            return _playerSpawns.ElementAt(randomIndex);
        }
    }
}
