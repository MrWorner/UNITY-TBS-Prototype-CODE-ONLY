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

namespace MG_HexGameTBS.Cliffs
{

    public struct MG_HexCliffsData : IVisibility, IMarkable
    {
        private Vector2Int _pos;
        private MG_HexCliffsType _type;

        public Vector2Int Pos { get => _pos; }
        public MG_HexCliffsType Type { get => _type; }

        public MG_HexCliffsData(Vector2Int pos, MG_HexCliffsType type)
        {
            _pos = pos;
            _type = type;
            DrawCliffs(_type);
            UpdateSource(_type);
        }

        #region Публичные методы
        public void SetType(MG_HexCliffsType type)
        {
            DrawCliffs(type);
            UpdateSource(type);
            ///_type = type; <--- Обновляется в UpdateSource
        }

        public bool IsEmpty()
        {
            return _type.Direction == CliffsDirection.None;
        }

        public CliffsDirection GetDirection()
        {
            return _type.Direction;
        }

        public MG_HexCliffsType GetCliffsType()
        {
            return _type;
        }

        public void Remove()
        {
            SetType(null);
        }

        #endregion Публичные методы

        #region Личные методы
        private void UpdateSource(MG_HexCliffsType type)
        {
            if (type != null)
            {
                _type = type;
                MG_GameManager.GlobalHexMap.Cliffs_UNSAFE[_pos] = this;
            }
            else
            {
                MG_GameManager.GlobalHexMap.Cliffs_UNSAFE.Remove(_pos);
            }
        }

        private void DrawCliffs(MG_HexCliffsType cliffsType)
        {
            var tileMap = MG_GameManager.GlobalHexMap.CliffsTileMap;
            if (cliffsType != null)
            {
                tileMap.SetTile((Vector3Int)_pos, cliffsType.Tile);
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
                    Debug.Log("<color=orange>MG_HexCliffsData SetVisibility(): switch DEFAULT.</color>");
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
            MG_GameManager.GlobalHexMap.CliffsTileMap.SetColor((Vector3Int)_pos, color);
        }

        public void UnMark()
        {
            MG_GameManager.GlobalHexMap.CliffsTileMap.SetColor((Vector3Int)_pos, Color.white);
        }
        #endregion МЕТОДЫ ИНТЕРФЕЙСА "IMarkable"
    }

}