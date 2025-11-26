using MG_Base.Common;
using MG_Base.LineOfSight;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityRandom = UnityEngine.Random;

namespace MG_HexGameTBS.EarthquakeTrench
{

    public struct MG_HexEarthquakeTrenchData : IVisibility, IMarkable
    {
        private Vector2Int _pos;
        private MG_HexEarthquakeTrenchType _type;

        public Vector2Int Pos { get => _pos; }
        public MG_HexEarthquakeTrenchType Type { get => _type; }

        public MG_HexEarthquakeTrenchData(Vector2Int pos, MG_HexEarthquakeTrenchType type)
        {
            _pos = pos;
            _type = type;
            DrawEarthquakeTrench(_type);
            UpdateSource(_type);
        }

        #region Публичные методы
        public void SetType(MG_HexEarthquakeTrenchType type)
        {
            DrawEarthquakeTrench(type);
            UpdateSource(type);
            ///_type = type; <--- Обновляется в UpdateSource
        }

        public bool IsEmpty()
        {
            return _type.Direction == EarthquakeTrenchDirection.None;
        }

        public EarthquakeTrenchDirection GetDirection()
        {
            return _type.Direction;
        }

        public MG_HexEarthquakeTrenchType GetEarthquakeTrenchType()
        {
            return _type;
        }

        public void Remove()
        {
            SetType(null);
        }

        public void Remove(DirectionHexPT dir)
        {
            MG_GameManager.HexEarthquakeTrenchBuilder.RemoveEarthquakeTrenchByDir(_pos, dir);
        }

        public void Add(DirectionHexPT dir)
        {
            MG_GameManager.HexEarthquakeTrenchBuilder.PutEarthquakeTrench(_pos, dir);
        }
        #endregion Публичные методы

        #region Личные методы
        private void UpdateSource(MG_HexEarthquakeTrenchType type)
        {
            if (type != null)
            {
                _type = type;
                MG_GameManager.GlobalHexMap.EarthquakeTrench_UNSAFE[_pos] = this;
            }
            else
            {
                MG_GameManager.GlobalHexMap.EarthquakeTrench_UNSAFE.Remove(_pos);
            }
        }

        private void DrawEarthquakeTrench(MG_HexEarthquakeTrenchType EarthquakeTrenchType)
        {
            var tileMap = MG_GameManager.GlobalHexMap.EarthquakeTrenchTileMap;
            if (EarthquakeTrenchType != null)
            {
                tileMap.SetTile((Vector3Int)_pos, EarthquakeTrenchType.Tile);
            }
            else
            {
                tileMap.SetTile((Vector3Int)_pos, null);
            }

            ///if (_cell.IsVisible() == false)
            ///    SetVisibility(_cell.CurrentVisibility);
        }
        #endregion Личные методы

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
                    Debug.Log("<color=orange>MG_HexEarthquakeTrenchData SetVisibility(): switch DEFAULT.</color>");
                    break;
            }
            **/
        }

        public bool IsVisible()
        {
            //return _cell.IsVisible();
            return false;
        }

        public bool IsGreyFog()
        {
            /// return _cell.IsGreyFog();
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
            MG_GameManager.GlobalHexMap.EarthquakeTrenchTileMap.SetColor((Vector3Int)_pos, color);
        }

        public void UnMark()
        {
            MG_GameManager.GlobalHexMap.EarthquakeTrenchTileMap.SetColor((Vector3Int)_pos, Color.white);
        }
        #endregion МЕТОДЫ ИНТЕРФЕЙСА "IMarkable"
    }

}