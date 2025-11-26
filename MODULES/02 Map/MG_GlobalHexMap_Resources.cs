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
        private Dictionary<Vector2Int, MG_HexResourceData> _resources = new Dictionary<Vector2Int, MG_HexResourceData>();

        public Dictionary<Vector2Int, MG_HexResourceData> Resources_UNSAFE { get => _resources;  }

        #region Публичные методы
        public bool HasAnyResources(Vector2Int pos)
        {
            return _resources.ContainsKey(pos);
        }

        public MG_HexResourceData GetResourceData(Vector2Int pos)
        {
            return _resources[pos];
        }

        public MG_HexResourceSO GetResourceType(Vector2Int pos)
        {
            if (HasAnyResources(pos))
            {
                return _resources[pos].GetResourceType();
            }
            else
            {
                return null;
            }
        }

        public void CreateResource(Vector2Int pos, MG_HexResourceSO type)
        {
            MG_HexResourceManager.Instance.CreateOrReplace(pos, type);
        }

        public void CreateResource(Vector2Int pos, MG_HexResourceSO type, int amount)
        {
            MG_HexResourceManager.Instance.CreateOrReplace(pos, type, amount);
        }

        public void RemoveResource(Vector2Int pos)
        {
            MG_HexResourceManager.Instance.Remove(pos);
        }

        public void RedrawResource(Vector2Int cellPos)
        {
            if (HasAnyResources(cellPos))
            {
                var tile = _resources[cellPos].ResourceType.ObjectVariant;
                _resourceTileMap.SetTile((Vector3Int)cellPos, tile);
                _resourceTileMap.SetTileFlags((Vector3Int)cellPos, TileFlags.None);
            }
        }

        public void ClearAllResources()
        {
            ///Debug.Log("<color=orange>Deleting resources... Total deleted resources: </color>" + MG_GameManager.GlobalHexMap.Resources_UNSAFE.Count);
            if (MG_GameManager.GlobalHexMap.Resources_UNSAFE.Any())
            {
                MG_GameManager.GlobalHexMap.Resources_UNSAFE.Clear();
                MG_GameManager.GlobalHexMap.ResourceTileMap.ClearAllTiles();

                //foreach (var resource in MG_GameManager.GlobalHexMap.Resources_UNSAFE.Values.ToArray())
                //{
                // resource.SetType(null);
                //}
            }
        }

        public void RemoveAllResources()
        {
            ///Debug.Log("<color=orange>Removed all resources!</color>", this);
            _resourceTileMap.ClearAllTiles();
            _resources.Clear();
        }

        #endregion Публичные методы
    }
}
