/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexRoad.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Данные о дороге
//			    
/////////////////////////////////////////////////////////////////////////////////

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.LineOfSight;
using MG_HexGameTBS.GameManager;
using MG_Base.Common;
using MG_Base.LineOfSight;

namespace MG_HexGameTBS.Road
{
    public struct MG_HexRoadData : IVisibility, IMarkable
    {
        private Vector2Int _pos;
        private MG_HexRoad _type;

        public Vector2Int Pos { get => _pos; }
        public MG_HexRoad Type { get => _type; }

        public MG_HexRoadData(Vector2Int pos, MG_HexRoad type)
        {
            _pos = pos;
            _type = type;

            DrawRoad(type);
        }

        public void SetType(MG_HexRoad type)
        {
            
            DrawRoad(type);
            UpdateSource(type);
            ///_type = type; <--- обновляется в UpdateSource
        }

        public MG_HexRoad GetRoadType()
        {
            return _type;
        }

        public RoadDirection GetDirection()
        {
            return _type.Direction;
        }

        public bool IsEmptyRoad()
        {
            if (_type != null)
            {
                return _type.Direction == RoadDirection.None;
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

        private void UpdateSource(MG_HexRoad type)
        {
            if (MG_GameManager.GlobalHexMap.SEPARATE_ROAD_TYPES)
            {
                if (type != null)
                {
                    _type = type;
                    MG_GameManager.GlobalHexMap.GetRoads_UNSAFE(type.RoadCategory)[_pos] = this;
                }
                else
                {
                    MG_GameManager.GlobalHexMap.GetRoads_UNSAFE(_type.RoadCategory).Remove(_pos);
                }

                UpdateDirectionLibrary();
            }
            else
            {
                if (type != null)
                {
                    _type = type;
                    MG_GameManager.GlobalHexMap.GetRoads_UNSAFE()[_pos] = this;
                }
                else
                {
                    MG_GameManager.GlobalHexMap.GetRoads_UNSAFE().Remove(_pos);
                }
            }
        }

        private void UpdateDirectionLibrary()
        {
            if (MG_GameManager.GlobalHexMap.SEPARATE_ROAD_TYPES)
            {
                ///BEGIN DEFINE roadDirectionCombined
                HashSet<DirectionHexPT> directions = new HashSet<DirectionHexPT>();
                RoadCategory[] roadTypesArray = new RoadCategory[] { RoadCategory.DirtRoad, RoadCategory.Highway, RoadCategory.RailRoad };

                foreach (var roadType in roadTypesArray)
                {
                    RoadDirection roadDirection;
                    if (MG_GameManager.GlobalHexMap.HasRoad(_pos, roadType))
                    {
                        roadDirection = MG_GameManager.GlobalHexMap.GetRoadDirection(_pos, roadType);
                    }
                    else
                    {
                        roadDirection = RoadDirection.None;
                    }

                    HashSet<DirectionHexPT> temp_Directions = MG_HexRoadFunction.ExtractRoadDirection(roadDirection);
                    foreach (var direction in temp_Directions)
                    {
                        directions.Add(direction);
                    }
                }

                RoadDirection roadDirectionCombined = MG_HexRoadFunction.DefineRoadDirection(directions);
                ///END DEFINE roadDirectionCombined


                var roadLayersDirection = MG_GameManager.GlobalHexMap.GetRoadLayersDirection_UNSAFE();

                if (roadDirectionCombined != RoadDirection.None && roadDirectionCombined != RoadDirection.Circle)
                {
                    if (roadLayersDirection.ContainsKey(_pos))
                    {
                        roadLayersDirection[_pos] = roadDirectionCombined;
                    }
                    else
                    {
                        roadLayersDirection.Add(_pos, roadDirectionCombined);
                    }
                }
                else
                {
                    if (roadLayersDirection.ContainsKey(_pos))
                    {
                        roadLayersDirection.Remove(_pos);
                    }
                }
            }
            else
            {
                var roadLayersDirection = MG_GameManager.GlobalHexMap.GetRoadLayersDirection_UNSAFE();
                if (_type != null)
                {
                    if (roadLayersDirection.ContainsKey(_pos))
                    {
                        roadLayersDirection.Remove(_pos);
                    }
                }
                else
                {
                    if (roadLayersDirection.ContainsKey(_pos))
                    {
                        roadLayersDirection[_pos] = _type.Direction;
                    }
                    else
                    {
                        roadLayersDirection.Add(_pos, _type.Direction);
                    }
                }
            }
        }

        private void DrawRoad(MG_HexRoad roadType)
        {

            if (MG_GameManager.GlobalHexMap.SEPARATE_ROAD_TYPES)
            {               
                if (roadType != null)
                {
                    var tileMap = MG_GameManager.GlobalHexMap.GetRoadTilemap(roadType.RoadCategory);
                    tileMap.SetTile((Vector3Int)_pos, roadType.Tile);
                    tileMap.SetTileFlags((Vector3Int)_pos, TileFlags.None);
                }
                else
                {
                    RoadCategory[] roadTypesArray = new RoadCategory[] { RoadCategory.DirtRoad, RoadCategory.Highway, RoadCategory.RailRoad };
                    foreach (var currentRoadType in roadTypesArray)
                    {
                        var tileMap = MG_GameManager.GlobalHexMap.GetRoadTilemap(currentRoadType);
                        tileMap.SetTile((Vector3Int)_pos, null);
                        tileMap.SetTileFlags((Vector3Int)_pos, TileFlags.None);
                    }                   
                }             
            }
            else
            {
                var tileMap = MG_GameManager.GlobalHexMap.GetRoadTilemap(RoadCategory.None);

                if (roadType != null)
                {
                    tileMap.SetTile((Vector3Int)_pos, roadType.Tile);
                }
                else
                {
                    tileMap.SetTile((Vector3Int)_pos, null);
                }

                tileMap.SetTileFlags((Vector3Int)_pos, TileFlags.None);
            }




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

    [Serializable]
    public class JSON_HexRoadData
    {
        public Vector2Int pos;
        public string roadId;
        public RoadDirection riverDirection;
    }
}