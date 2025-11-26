/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexResourceData.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Ресурс 
//			    
/////////////////////////////////////////////////////////////////////////////////

using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using MG_HexGameTBS.Map;
using MG_Base.Common;
using MG_HexGameTBS.GameManager;

namespace MG_HexGameTBS
{
    public struct MG_HexResourceData : IEquatableUID<MG_HexResourceData>
    {
        private static uint _uidCounter = 0;
        private uint _uid;

        private Vector2Int _pos;
        private MG_HexResourceSO _type;
        private int _amount;

        private Tile _tile;
        private Tile _tile_obj;

        public MG_HexResourceSO ResourceType { get => _type; }
        public int Amount { get => _amount; }

        #region Конструктор
        public MG_HexResourceData(Vector2Int pos, MG_HexResourceSO type)
        {
            this._pos = pos;
            this._type = type;
            this._amount = type.DefaultInitialAmount;

            _tile = type.GroundVariant;
            _tile_obj = type.ObjectVariant;

            _uid = 0;

            GenerateUID();
            DrawOnMap(type);
        }

        public MG_HexResourceData(Vector2Int pos, MG_HexResourceSO type, int amount)
        {
            this._pos = pos;
            this._type = type;
            this._amount = amount;

            _tile = type.GroundVariant;
            _tile_obj = type.ObjectVariant;

            _uid = 0;

            GenerateUID();
            DrawOnMap(type);
            UpdateSource();
        }
        #endregion Конструктор

        #region Публичные методы
        public void SetType(MG_HexResourceSO type)
        {
            _type = type;
            DrawOnMap(type);
            UpdateSource();
        }

        public MG_HexResourceSO GetResourceType()
        {
            return _type;
        }

        public int GetAmount()
        {
            return _amount;
        }
        #endregion Публичные методы

        #region Личные методы 
        private void DrawOnMap(MG_HexResourceSO type)
        {
            //var tileMap = MG_GameManager.GlobalHexMap.TileMap;
            //var tileMapObjects = MG_GameManager.GlobalHexMap.TileMap_objects;
            var resourceTileMap = MG_GameManager.GlobalHexMap.ResourceTileMap;

            if (type != null)
            {
                //tileMap.SetTile((Vector3Int)_pos, _tile);
                //tileMapObjects.SetTile((Vector3Int)_pos, _tile_obj);
                resourceTileMap.SetTile((Vector3Int)_pos, _tile_obj);
            }
            else
            {
                resourceTileMap.SetTile((Vector3Int)_pos, null);
            }

            //tileMap.SetTileFlags((Vector3Int)_pos, TileFlags.None);
            resourceTileMap.SetTileFlags((Vector3Int)_pos, TileFlags.None);
        }

        private void UpdateSource()
        {
            if (_type != null)
            {
                MG_GameManager.GlobalHexMap.Resources_UNSAFE[_pos] = this;
            }
            else
            {
                MG_GameManager.GlobalHexMap.Resources_UNSAFE.Remove(_pos);
            }
        }
        #endregion Личные методы

        #region МЕТОДЫ ИНТЕРФЕЙСА "IEquatableUID"
        public bool EqualsUID(MG_HexResourceData other)
        {
            return _uid == other._uid;
        }

        public void GenerateUID()
        {
            _uidCounter++;
            _uid = _uidCounter;

            //Debug.Log("<color=green>_uid= </color>" + _uid);
        }


        #endregion МЕТОДЫ ИНТЕРФЕЙСА "IEquatableUID"
    }

    [Serializable]
    public class JSON_Resource
    {
        public Vector2Int pos;
        public int amount;
        public string type;

        public int tile;
        public int tile_Object;
    }
}
