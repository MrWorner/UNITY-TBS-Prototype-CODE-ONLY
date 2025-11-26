/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexRiverData.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Данные о реке
//			    
/////////////////////////////////////////////////////////////////////////////////

using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using MG_HexGameTBS.GameManager;
using MG_Base.Common;
using MG_Base.LineOfSight;

namespace MG_HexGameTBS.River
{
    public struct MG_HexRiverData : IVisibility, IMarkable
    {
        private Vector2Int _pos;
        private MG_HexRiverType _type;

        public Vector2Int Pos { get => _pos; }
        public MG_HexRiverType Type { get => _type; }

        public MG_HexRiverData(Vector2Int pos, MG_HexRiverType type)
        {
            _pos = pos;
            _type = type;

            DrawRiver(type);
        }

        public void SetType(MG_HexRiverType type)
        {
            //if (type == null)
            //    type = MG_HexRiverLibrary.GetEmptyRiver();

            _type = type;
            DrawRiver(type);
            UpdateSource();
        }

        public MG_HexRiverType GetRiverType()
        {
            return _type;
        }

        public RiverDirection GetDirection()
        {
            return _type.Direction;
        }

        public bool IsEmptyRiver()
        {
            if (_type != null)
            {
                return _type.Direction == RiverDirection.None;
            }
            else
            {
                return true;
            }
            //return _type.EqualsUID(MG_HexRiverLibrary.GetEmptyRiver());
        }

        public void Remove()
        {
            SetType(null);
        }

        private void UpdateSource()
        {
            if (_type != null)
            {
                MG_GameManager.GlobalHexMap.Rivers_UNSAFE[_pos] = this;
            }
            else
            {
                MG_GameManager.GlobalHexMap.Rivers_UNSAFE.Remove(_pos);
            }
        }

        private void DrawRiver(MG_HexRiverType riverType)
        {
            var tileMap = MG_GameManager.GlobalHexMap.RiverTileMap;

            if (riverType != null)
            {
                tileMap.SetTile((Vector3Int)_pos, riverType.Tile);
            }
            else
            {
                tileMap.SetTile((Vector3Int)_pos, null);
            }

            tileMap.SetTileFlags((Vector3Int)_pos, TileFlags.None);

            ///if (_cell.IsVisible() == false)
            ///    SetVisibility(_cell.CurrentVisibility);
        }


        #region МЕТОДЫ ИНТЕРФЕЙСА "IVisibility"

        public void SetVisibility(Visibility visibility)
        {
            /**
            switch (visibility)
            {
                case Visibility.BlackFog:
                    Mark(Color.clear);
                    break;

                case Visibility.GreyFog:
                    Mark(MG_GameManager.LineOfSight.GreyFogOfWar);
                    break;

                case Visibility.Visible:
                    if (_cell.Settlement != null)
                    {
                        Mark(Color.clear);//прячем реку если на данной клетке есть поселение
                        break;
                    }
                    UnMark();
                    break;

                default:
                    Debug.Log("<color=orange>MG_HexRiverData SetVisibility(): switch DEFAULT.</color>");
                    break;
            }
            **/
        }

        public bool IsVisible()
        {
            ///return _cell.IsVisible();
            return false;
        }

        public bool IsGreyFog()
        {
            ///return _cell.IsGreyFog();
            return false;
        }

        public bool IsBlackFog()
        {
            ///return _cell.IsBlackFog();
            return false;
        }
        #endregion МЕТОДЫ ИНТЕРФЕЙСА "IVisibility"

        #region МЕТОДЫ ИНТЕРФЕЙСА "IMarkable"

        public void Mark(Color color)
        {
            MG_GameManager.GlobalHexMap.RiverTileMap.SetColor((Vector3Int)_pos, color);
        }

        public void UnMark()
        {
            MG_GameManager.GlobalHexMap.RiverTileMap.SetColor((Vector3Int)_pos, Color.white);
        }
        #endregion МЕТОДЫ ИНТЕРФЕЙСА "IMarkable"
    }
}
