/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexRiverBetweenCellsData.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Данные продвинутой реки	    				
//			    
/////////////////////////////////////////////////////////////////////////////////

using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.River;
using MG_Base.Common;
using MG_Base.LineOfSight;

namespace MG_HexGameTBS.RiverBetweenCells
{
    public struct MG_HexRiverBetweenCellsData : IVisibility, IMarkable
    {
        private Vector2Int _pos;
        private MG_HexRiverBetweenCellsType _type;

        public Vector2Int Pos { get => _pos; }
        public MG_HexRiverBetweenCellsType Type { get => _type;  }

        public MG_HexRiverBetweenCellsData(Vector2Int pos, MG_HexRiverBetweenCellsType type)
        {
            _pos = pos;
            _type = type;
            DrawRiver(_type);
            UpdateSource(_type);
        }

        #region Публичные методы
        public void SetType(MG_HexRiverBetweenCellsType type)
        {
            DrawRiver(type);
            UpdateSource(type);
            ///_type = type; <--- Обновляется в UpdateSource
        }

        public bool IsEmptyRiver()
        {
            return _type.Direction == RiverBetweenCellsDirection.None;
        }

        public RiverBetweenCellsDirection GetDirection()
        {
            return _type.Direction;
        }

        public MG_HexRiverBetweenCellsType GetRiverBetweenCellsType()
        {
            return _type;
        }

        public void Remove()
        {
            SetType(null);
        }

        public void Remove(DirectionHexPT dir)
        {
            MG_GameManager.HexRiverBetweenCellsBuilder.RemoveRiverByDir(_pos, dir, _type.LiquidType);
        }

        public void Add(DirectionHexPT dir)
        {
            MG_GameManager.HexRiverBetweenCellsBuilder.PutRiver(_pos, dir, _type.LiquidType);
        }
        #endregion Публичные методы

        #region Личные методы
        private void UpdateSource(MG_HexRiverBetweenCellsType type)
        {
            if (type != null)
            {
                _type = type;
                MG_GameManager.GlobalHexMap.RiverBetweenCellsLayers_UNSAFE[type.LiquidType][_pos] = this;
            }
            else
            {
                MG_GameManager.GlobalHexMap.RiverBetweenCellsLayers_UNSAFE[_type.LiquidType].Remove(_pos);
            }

            UpdateDirectionLibrary();
        }

        private void DrawRiver(MG_HexRiverBetweenCellsType riverType)
        {
            if (riverType != null)
            {
                var tileMap = MG_GameManager.GlobalHexMap.GetRiverBetweenCellsTilemap(riverType.LiquidType);
                tileMap.SetTile((Vector3Int)_pos, riverType.Tile);
            }
            else
            {
                var tileMap = MG_GameManager.GlobalHexMap.GetRiverBetweenCellsTilemap(_type.LiquidType);
                tileMap.SetTile((Vector3Int)_pos, null);
            }

            ///if (_cell.IsVisible() == false)
            ///    SetVisibility(_cell.CurrentVisibility);
        }

        private void UpdateDirectionLibrary()
        {
            ///BEGIN DEFINE riverBetweenCellsDirectionCombined
            HashSet<DirectionHexPT> directions = new HashSet<DirectionHexPT>();
            LiquidType[] liquidTypesArray = new LiquidType[] { LiquidType.Water, LiquidType.Toxic, LiquidType.Lava };

            foreach (var currentLiquidType in liquidTypesArray)
            {
                RiverBetweenCellsDirection dir;
                if (MG_GameManager.GlobalHexMap.HasAnyRiverBetweenCells(_pos, currentLiquidType))
                {
                    dir = MG_GameManager.GlobalHexMap.GetRiverBetweenCellsDirection(_pos, currentLiquidType);
                }
                else
                {
                    dir = RiverBetweenCellsDirection.None;
                }

                HashSet<DirectionHexPT> temp_Directions = MG_HexRiverBetweenCellsFunction.ExtractDirections(dir);
                foreach (var direction in temp_Directions)
                {
                    directions.Add(direction);
                }
            }

            RiverBetweenCellsDirection riverBetweenCellsDirectionCombined = MG_HexRiverBetweenCellsFunction.DefineRiverDirection(directions);
            ///END DEFINE riverBetweenCellsDirectionCombined


            var riverBetweenCellsLayersDirection = MG_GameManager.GlobalHexMap.RiverBetweenCellsLayers_Directions_UNSAFE;

            if (riverBetweenCellsDirectionCombined != RiverBetweenCellsDirection.None && riverBetweenCellsDirectionCombined != RiverBetweenCellsDirection.ABCDEF)
            {
                if (riverBetweenCellsLayersDirection.ContainsKey(_pos))
                {
                    riverBetweenCellsLayersDirection[_pos] = riverBetweenCellsDirectionCombined;
                }
                else
                {
                    riverBetweenCellsLayersDirection.Add(_pos, riverBetweenCellsDirectionCombined);
                }
            }
            else
            {
                if (riverBetweenCellsLayersDirection.ContainsKey(_pos))
                {
                    riverBetweenCellsLayersDirection.Remove(_pos);
                }
            }
        }

        /**
         private void FillCentersOfSidesDictionary()
         {
             Tilemap tileMap = MG_GameManager.GlobalHexMap.TileMap;
             Vector3 posCenter = MG_GameManager.GlobalHexMap.CellPosToWorld(_pos);//Центральная клетка

             int x = _pos.x;
             int y = _pos.y;

             //--Находим глобальную позицию хекс клеток соседей
             Vector3 posN_1;//Сосед по направлению: DirectionHexPT.NE
             Vector3 posN_2;//Сосед по направлению: DirectionHexPT.E
             Vector3 posN_3;//Сосед по направлению: DirectionHexPT.SE
             Vector3 posN_4;//Сосед по направлению: DirectionHexPT.SW
             Vector3 posN_5;//Сосед по направлению: DirectionHexPT.W
             Vector3 posN_6;//Сосед по направлению: DirectionHexPT.NW


             bool isEvenRow = MG_GameManager.GlobalHexMap.IsCellEvenRow(_pos);
             if (isEvenRow)
             {
                 posN_1 = tileMap.CellToWorld(new Vector3Int(x, y + 1, 0));//Сосед по направлению: DirectionHexPT.NE
                 posN_2 = tileMap.CellToWorld(new Vector3Int(x + 1, y, 0));//Сосед по направлению: DirectionHexPT.E
                 posN_3 = tileMap.CellToWorld(new Vector3Int(x, y - 1, 0));//Сосед по направлению: DirectionHexPT.SE
                 posN_4 = tileMap.CellToWorld(new Vector3Int(x - 1, y - 1, 0));//Сосед по направлению: DirectionHexPT.SW
                 posN_5 = tileMap.CellToWorld(new Vector3Int(x - 1, y, 0));//Сосед по направлению: DirectionHexPT.W
                 posN_6 = tileMap.CellToWorld(new Vector3Int(x - 1, y + 1, 0));//Сосед по направлению: DirectionHexPT.NW
             }
             else
             {
                 posN_1 = tileMap.CellToWorld(new Vector3Int(x + 1, y + 1, 0));//Сосед по направлению: DirectionHexPT.NE
                 posN_2 = tileMap.CellToWorld(new Vector3Int(x + 1, y, 0));//Сосед по направлению: DirectionHexPT.E
                 posN_3 = tileMap.CellToWorld(new Vector3Int(x + 1, y - 1, 0));//Сосед по направлению: DirectionHexPT.SE
                 posN_4 = tileMap.CellToWorld(new Vector3Int(x, y - 1, 0));//Сосед по направлению: DirectionHexPT.SW
                 posN_5 = tileMap.CellToWorld(new Vector3Int(x - 1, y, 0));//Сосед по направлению: DirectionHexPT.W
                 posN_6 = tileMap.CellToWorld(new Vector3Int(x, y + 1, 0));//Сосед по направлению: DirectionHexPT.NW
             }
             //--Находим глобальную позицию центров (сторон) хекс клеток соседей
             Vector3 pos_NE = (posCenter + posN_1) / 2;//Позиция на ребре по направлению: DirectionHexPT.NE
             Vector3 pos_E = (posCenter + posN_2) / 2;//Позиция на ребре по направлению: DirectionHexPT.E
             Vector3 pos_SE = (posCenter + posN_3) / 2;//Позиция на ребре по направлению: DirectionHexPT.SE
             Vector3 pos_SW = (posCenter + posN_4) / 2;//Позиция на ребре по направлению: DirectionHexPT.SW
             Vector3 pos_W = (posCenter + posN_5) / 2;//Позиция на ребре по направлению: DirectionHexPT.W
             Vector3 pos_NW = (posCenter + posN_6) / 2;//Позиция на ребре по направлению: DirectionHexPT.NW

             //--Добавляем данные в справочник
             _centersOfSides.Add(DirectionHexPT.NE, pos_NE);
             _centersOfSides.Add(DirectionHexPT.E, pos_E);
             _centersOfSides.Add(DirectionHexPT.SE, pos_SE);
             _centersOfSides.Add(DirectionHexPT.SW, pos_SW);
             _centersOfSides.Add(DirectionHexPT.W, pos_W);
             _centersOfSides.Add(DirectionHexPT.NW, pos_NW);

             //--Test
             //MG_HexRiverBetweenCellsGrid.CreateCursorMarker(pos_NE);
             //MG_HexRiverBetweenCellsGrid.CreateCursorMarker(pos_E);
             //MG_HexRiverBetweenCellsGrid.CreateCursorMarker(pos_SE);
             //MG_HexRiverBetweenCellsGrid.CreateCursorMarker(pos_SW);
             //MG_HexRiverBetweenCellsGrid.CreateCursorMarker(pos_W);
             //MG_HexRiverBetweenCellsGrid.CreateCursorMarker(pos_NW);
         }
         **/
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
                    Debug.Log("<color=orange>MG_HexRiverBetweenCellsData SetVisibility(): switch DEFAULT.</color>");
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
            MG_GameManager.GlobalHexMap.GetRiverBetweenCellsTilemap(_type.LiquidType).SetColor((Vector3Int)_pos, color);
        }

        public void UnMark()
        {
            MG_GameManager.GlobalHexMap.GetRiverBetweenCellsTilemap(_type.LiquidType).SetColor((Vector3Int)_pos, Color.white);
        }
        #endregion МЕТОДЫ ИНТЕРФЕЙСА "IMarkable"
    }
}