using MG_Base.Map;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.Road;
using Obvious.Soap;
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
        private bool _SEPARATE_ROAD_TYPES = true;///true = Как в WinSPMBT, false = как в Civilization

        #region Необходимые модули/компоненты     
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _roadTileMap_General;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _roadTileMap_Highway;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _roadTileMap_Railroad;

        [PropertyOrder(-1), BoxGroup("Необходимые компоненты | SOAP"), Required(InfoMessageType.Error), SerializeField] private IntVariable _roadCost_DirtRoad;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты | SOAP"), Required(InfoMessageType.Error), SerializeField] private IntVariable _roadCost_Highway;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты | SOAP"), Required(InfoMessageType.Error), SerializeField] private IntVariable _roadCost_Railway;
        #endregion Необходимые модули/компоненты     

        #region поля
        private Dictionary<RoadCategory, Dictionary<Vector2Int, MG_HexRoadData>> _roadLayers = new Dictionary<RoadCategory, Dictionary<Vector2Int, MG_HexRoadData>>();///ИСПОЛЬЗУЕТСЯ ЕСЛИ _SEPARATE_ROAD_TYPES = true
        private Dictionary<Vector2Int, RoadDirection> _roadLayers_Directions = new Dictionary<Vector2Int, RoadDirection>();///ИСПОЛЬЗУЕТСЯ ЕСЛИ _SEPARATE_ROAD_TYPES = true | Направления дорог из всех слоев
        private Dictionary<Vector2Int, MG_HexRoadData> _roads = new Dictionary<Vector2Int, MG_HexRoadData>();///ИСПОЛЬЗУЕТСЯ ЕСЛИ _SEPARATE_ROAD_TYPES = false
        #endregion поля

        #region Свойства
        //public Tilemap RoadTileMap_General_or_DirtRoad { get => _roadTileMap_General; }
        //public Tilemap RroadTileMap_Highway { get => _roadTileMap_Highway; }
        //public Tilemap RoadTileMap_Railroad { get => _roadTileMap_Railroad; }

        public bool SEPARATE_ROAD_TYPES { get => _SEPARATE_ROAD_TYPES; set => _SEPARATE_ROAD_TYPES = value; }
        public Dictionary<Vector2Int, MG_HexRoadData> Roads_UNSAFE { get => _roads; }
        public Dictionary<RoadCategory, Dictionary<Vector2Int, MG_HexRoadData>> RoadLayers_UNSAFE { get => _roadLayers; }
        #endregion Свойства

        private void InitRoadMapLayers()
        {           
            if (_SEPARATE_ROAD_TYPES)
            {
                _roadLayers.Add(RoadCategory.DirtRoad, new Dictionary<Vector2Int, MG_HexRoadData>());
                _roadLayers.Add(RoadCategory.Highway, new Dictionary<Vector2Int, MG_HexRoadData>());
                _roadLayers.Add(RoadCategory.RailRoad, new Dictionary<Vector2Int, MG_HexRoadData>());
            }
        }

        ///public Dictionary<Vector2Int, MG_HexRoadData> Roads { get => _roads; }

        public Dictionary<Vector2Int, MG_HexRoadData> GetRoads_UNSAFE()
        {
            return _roads;
        }

        public Dictionary<Vector2Int, RoadDirection> GetRoadLayersDirection_UNSAFE()
        {
            return _roadLayers_Directions;
        }

        public Dictionary<Vector2Int, MG_HexRoadData> GetRoads_UNSAFE(RoadCategory roadType)
        {
            return _roadLayers[roadType];
        }

        public MG_HexRoadData GetRoadData(Vector2Int pos)
        {
            if (_SEPARATE_ROAD_TYPES)
            {
                if (HasRoad(pos, RoadCategory.RailRoad) && !_roadLayers[RoadCategory.RailRoad][pos].GetRoadType().IsEmpty())
                {
                    return _roadLayers[RoadCategory.RailRoad][pos];
                }
                else if (HasRoad(pos, RoadCategory.Highway) && !_roadLayers[RoadCategory.Highway][pos].GetRoadType().IsEmpty())
                {
                    return _roadLayers[RoadCategory.Highway][pos];
                }
                else
                {
                    return _roadLayers[RoadCategory.DirtRoad][pos];
                }
            }
            else
            {
                return _roads[pos];
            }
        }

        public MG_HexRoad GetRoadType(Vector2Int pos)
        {
            if (_SEPARATE_ROAD_TYPES)
            {
                if (HasRoad(pos, RoadCategory.RailRoad) && !_roadLayers[RoadCategory.RailRoad][pos].GetRoadType().IsEmpty())
                {
                    return _roadLayers[RoadCategory.RailRoad][pos].GetRoadType();
                }
                else if (HasRoad(pos, RoadCategory.Highway) && !_roadLayers[RoadCategory.Highway][pos].GetRoadType().IsEmpty())
                {
                    return _roadLayers[RoadCategory.Highway][pos].GetRoadType();
                }
                else
                {
                    return _roadLayers[RoadCategory.DirtRoad][pos].GetRoadType();
                }
            }
            else
            {
                return _roads[pos].GetRoadType();
            }
        }

        public void CreateRoad(Vector2Int pos, RoadDirection direction, RoadCategory roadType)
        {
            if (_SEPARATE_ROAD_TYPES)
            {
                if (direction == RoadDirection.None || direction == RoadDirection.Circle)
                {
                    if (_roads.ContainsKey(pos))
                    {
                        _roadLayers[roadType][pos].SetType(null);
                    }
                    return;
                }

                MG_HexRoad type = MG_HexRoadLibrary.GetRoadType(direction, roadType);
                CreateRoad( pos,  type, roadType);
            }
            else
            {
                if (direction == RoadDirection.None || direction == RoadDirection.Circle)
                {
                    if (_roads.ContainsKey(pos))
                    {
                        _roads[pos].SetType(null);
                    }
                    return;
                }

                MG_HexRoad type = MG_HexRoadLibrary.GetRoadType(direction, roadType);

                if (_roads.ContainsKey(pos) == false)
                {
                    MG_HexRoadData roadData = new MG_HexRoadData(pos, type);
                    _roads.Add(pos, roadData);
                }
                else
                {
                    _roads[pos].SetType(type);
                }
            }
        }

        public void CreateRoad(Vector2Int pos, MG_HexRoad type, RoadCategory roadType)
        {
            if (_roadLayers[roadType].ContainsKey(pos) == false)
            {
                MG_HexRoadData roadData = new MG_HexRoadData(pos, type);
                _roadLayers[roadType].Add(pos, roadData);
            }
            else
            {
                _roadLayers[roadType][pos].SetType(type);
            }
        }

        public MG_HexRoadData GetRoad(Vector2Int pos, RoadCategory roadType = RoadCategory.None)
        {
            if (_SEPARATE_ROAD_TYPES)
            {
                return _roadLayers[roadType][pos];
            }
            else
            {
                return _roads[pos];
            }

        }

        public bool HasRoad(Vector2Int pos)
        {
            if (_SEPARATE_ROAD_TYPES)
            {
                if (HasRoad(pos, RoadCategory.DirtRoad) && !_roadLayers[RoadCategory.DirtRoad][pos].GetRoadType().IsEmpty())
                {
                    return true;
                }
                else if (HasRoad(pos, RoadCategory.Highway) && !_roadLayers[RoadCategory.Highway][pos].GetRoadType().IsEmpty())
                {
                    return true;
                }
                else if (HasRoad(pos, RoadCategory.RailRoad) && !_roadLayers[RoadCategory.RailRoad][pos].GetRoadType().IsEmpty())
                {
                    return true;
                }

                return false;
            }
            else
            {
                if (_roads.ContainsKey(pos))
                {
                    return !_roads[pos].GetRoadType().IsEmpty();
                }
                else
                {
                    return false;
                }
            }
        }

        public bool HasRoad(Vector2Int pos, RoadCategory type)
        {
            if (_SEPARATE_ROAD_TYPES)
            {
                return _roadLayers[type].ContainsKey(pos);
            }
            else
            {
                if (_roads.ContainsKey(pos))
                {
                    return _roads[pos].GetRoadType().RoadCategory == type;
                }
                else
                {
                    return false;
                }
            }
        }

        public bool HasStraightRoadByDir(Vector2Int pos, DirectionHexPT dir)
        {
            if (DirectionHexPT.None == dir)
            {
                return false;
            }
            else if (HasRoad(pos) == false)
            {
                return false;
            }

            var roadType = GetRoadType(pos);
            var roadDirections = MG_HexRoadFunction.ExtractRoadDirection(roadType.Direction);
            return roadDirections.Contains(dir);
        }

        public RoadDirection GetRoadDirection(Vector2Int pos)
        {
            if (HasRoad(pos))
            {
                if (_SEPARATE_ROAD_TYPES)
                {
                    return _roadLayers_Directions[pos];
                }
                else
                {
                    return _roads[pos].GetDirection();
                }
            }

            return RoadDirection.None;
        }

        public RoadDirection GetRoadDirection(Vector2Int pos, RoadCategory type)
        {
            if (HasRoad(pos))
            {
                if (_SEPARATE_ROAD_TYPES)
                {
                    if (_roadLayers[type].ContainsKey(pos))
                    {
                        return _roadLayers[type][pos].GetDirection();
                    }
                }
                else
                {
                    if (_roads[pos].GetRoadType().RoadCategory == type)
                    {
                        return _roads[pos].GetDirection();
                    }
                }
            }

            return RoadDirection.None;
        }

        /// <summary>
        /// Для _SEPARATE_ROAD_TYPES выберет самую лучшую дорогу
        /// </summary>
        /// <param name="pos"></param>
        /// <returns></returns>
        public RoadCategory GetRoadCategory(Vector2Int pos)
        {
            if (HasRoad(pos))
            {
                if (_SEPARATE_ROAD_TYPES)
                {
                    if (HasRoad(pos, RoadCategory.DirtRoad) && !_roadLayers[RoadCategory.DirtRoad][pos].GetRoadType().IsEmpty())
                    {
                        return RoadCategory.DirtRoad;
                    }
                    else if (HasRoad(pos, RoadCategory.Highway) && !_roadLayers[RoadCategory.Highway][pos].GetRoadType().IsEmpty())
                    {
                        return RoadCategory.Highway;
                    }
                    else if (HasRoad(pos, RoadCategory.RailRoad) && !_roadLayers[RoadCategory.RailRoad][pos].GetRoadType().IsEmpty())
                    {
                        return RoadCategory.RailRoad;
                    }
                }
                else
                {
                    return _roads[pos].GetRoadType().RoadCategory;
                }
            }

            return RoadCategory.None;
        }

        public int GetBestRoadCostOnCell(Vector2Int pos)
        {
            var roadType = GetBestRoadTypeOnCell(pos);

            switch (roadType.RoadCategory)
            {
                case RoadCategory.None:
                    break;
                case RoadCategory.DirtRoad:
                    return _roadCost_DirtRoad.Value;
                case RoadCategory.Highway:
                    return _roadCost_Highway.Value;
                case RoadCategory.RailRoad:
                    return _roadCost_Railway.Value;
                default:
                    break;
            }

            return 0;
        }

        /// <summary>
        /// Для _SEPARATE_ROAD_TYPES выберет самую лучшую дорогу
        /// </summary>
        /// <param name="pos"></param>
        /// <returns></returns>
        public MG_HexRoad GetBestRoadTypeOnCell(Vector2Int pos)
        {
            if (HasRoad(pos))
            {
                if (_SEPARATE_ROAD_TYPES)
                {
                    if (HasRoad(pos, RoadCategory.DirtRoad) && !_roadLayers[RoadCategory.DirtRoad][pos].GetRoadType().IsEmpty())
                    {
                        return _roadLayers[RoadCategory.DirtRoad][pos].GetRoadType();
                    }
                    else if (HasRoad(pos, RoadCategory.Highway) && !_roadLayers[RoadCategory.Highway][pos].GetRoadType().IsEmpty())
                    {
                        return _roadLayers[RoadCategory.Highway][pos].GetRoadType();
                    }
                    else if (HasRoad(pos, RoadCategory.RailRoad) && !_roadLayers[RoadCategory.RailRoad][pos].GetRoadType().IsEmpty())
                    {
                        return _roadLayers[RoadCategory.RailRoad][pos].GetRoadType();
                    }
                }
                else
                {
                    return _roads[pos].GetRoadType();
                }
            }

            return null;
        }

        public Tilemap GetRoadTilemap(RoadCategory roadType)
        {
            switch (roadType)
            {
                case RoadCategory.None:
                    return _roadTileMap_General;
                case RoadCategory.DirtRoad:
                    return _roadTileMap_General;
                case RoadCategory.Highway:
                    return _roadTileMap_Highway;
                case RoadCategory.RailRoad:
                    return _roadTileMap_Railroad;
                default:
                    return _roadTileMap_General;
            }
        }

        public void RedrawRoad(Vector2Int cellPos)
        {
            if (HasRoad(cellPos) == false)
            {
                return;
            }

            if (_SEPARATE_ROAD_TYPES)
            {
                if (HasRoad(cellPos, RoadCategory.DirtRoad) && !_roadLayers[RoadCategory.DirtRoad][cellPos].GetRoadType().IsEmpty())
                {
                    var tile = _roadLayers[RoadCategory.DirtRoad][cellPos].GetRoadType().Tile;
                    _roadTileMap_General.SetTile((Vector3Int)cellPos, tile);
                    _roadTileMap_General.SetTileFlags((Vector3Int)cellPos, TileFlags.None);
                }
                if (HasRoad(cellPos, RoadCategory.Highway) && !_roadLayers[RoadCategory.Highway][cellPos].GetRoadType().IsEmpty())
                {
                    var tile = _roadLayers[RoadCategory.Highway][cellPos].GetRoadType().Tile;
                    _roadTileMap_Highway.SetTile((Vector3Int)cellPos, tile);
                    _roadTileMap_Highway.SetTileFlags((Vector3Int)cellPos, TileFlags.None);
                }
                if (HasRoad(cellPos, RoadCategory.RailRoad) && !_roadLayers[RoadCategory.RailRoad][cellPos].GetRoadType().IsEmpty())
                {
                    var tile = _roadLayers[RoadCategory.RailRoad][cellPos].GetRoadType().Tile;
                    _roadTileMap_Railroad.SetTile((Vector3Int)cellPos, tile);
                    _roadTileMap_Railroad.SetTileFlags((Vector3Int)cellPos, TileFlags.None);
                }
            }
            else
            {
                var tile = _roads[cellPos].GetRoadType().Tile;
                _roadTileMap_General.SetTile((Vector3Int)cellPos, tile);
                _roadTileMap_General.SetTileFlags((Vector3Int)cellPos, TileFlags.None);
            }
        }

        public void RemoveAllRoads()
        {
            ///Debug.Log("<color=orange>All roads are removed!</color>", this);
            _roadLayers_Directions.Clear();
            _roads.Clear();
            _roadTileMap_General.ClearAllTiles();
            _roadTileMap_Highway.ClearAllTiles();
            _roadTileMap_Railroad.ClearAllTiles();
        }
    }
}
