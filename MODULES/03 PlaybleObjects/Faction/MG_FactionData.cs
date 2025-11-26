/////////////////////////////////////////////////////////////////////////////////
//
//	MG_FactionData.cs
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
    public struct MG_FactionData : IEquatableUID<MG_FactionData>
    {
        private static uint _uidCounter = 0;
        private uint _uid;

        private Vector2Int _pos;
        private MG_FactionType _type;
        private int _amount;

        private Tile _tile;
        private Tile _tile_obj;

        #region Конструктор
        public MG_FactionData(Vector2Int pos, MG_FactionType type)
        {
            this._pos = pos;
            this._type = type;
            this._amount = type.Amount;

            _tile = type.GroundVariants[0];
            _tile_obj = type.ObjectVariants[0];

            _uid = 0;

            GenerateUID();
            DrawOnMap(type);
        }

        public MG_FactionData(Vector2Int pos, MG_FactionType type, int amount)
        {
            this._pos = pos;
            this._type = type;
            this._amount = amount;

            _tile = type.GroundVariants[0];
            _tile_obj = type.ObjectVariants[0];

            _uid = 0;

            GenerateUID();
            DrawOnMap(type);
            UpdateSource();
        }
        #endregion Конструктор

        #region Публичные методы
        public void SetType(MG_FactionType type)
        {
            _type = type;
            DrawOnMap(type);
            UpdateSource();
        }

        public MG_FactionType GetFactionType()
        {
            return _type;
        }

        public int GetAmount()
        {
            return _amount;
        }
        #endregion Публичные методы

        #region Личные методы 
        private void DrawOnMap(MG_FactionType type)
        {
            var tileMap = MG_GameManager.GlobalHexMap.TileMap;
            var tileMapObjects = MG_GameManager.GlobalHexMap.TileMap_objects;

            if (type != null)
            {
                tileMap.SetTile((Vector3Int)_pos, _tile);
                tileMapObjects.SetTile((Vector3Int)_pos, _tile_obj);
            }
            else
            {
                MG_GameManager.GlobalHexMap.ReDrawTiles(_pos);
            }

            tileMap.SetTileFlags((Vector3Int)_pos, TileFlags.None);
        }

        private void UpdateSource()
        {
            /**
            if (_type != null)
            {
                MG_GameManager.GlobalHexMap.Factions_UNSAFE[_pos] = this;
            }
            else
            {
                MG_GameManager.GlobalHexMap.Factions_UNSAFE.Remove(_pos);
            }
            **/
        }
        #endregion Личные методы

        #region МЕТОДЫ ИНТЕРФЕЙСА "IEquatableUID"
        public bool EqualsUID(MG_FactionData other)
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
}
