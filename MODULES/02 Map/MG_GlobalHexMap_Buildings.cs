using MG_Base.Map;
using MG_HexGameTBS.Building;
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
using UnityEngine.Events;
using UnityEngine.Tilemaps;

namespace MG_HexGameTBS.Map
{
    public partial class MG_GlobalHexMap
    {
        public UnityAction<Vector2Int, MG_Building> OnBuildingCreatedOnCell;
        public UnityAction<Vector2Int, MG_Building> OnBuildingRemovedOnCell;

        private Dictionary<Vector2Int, MG_Building> _buildingsOnСells = new Dictionary<Vector2Int, MG_Building>();

        public IReadOnlyDictionary<Vector2Int, MG_Building> BuildingsOnСells { get => _buildingsOnСells; }

        #region Методы для _OccupiedСells
        public bool HasBuildingOnCell(MG_HexCellData cell)
        {
            return HasBuildingOnCell(cell.pos);
        }

        public bool HasBuildingOnCell(Vector2Int pos)
        {
            return _buildingsOnСells.ContainsKey(pos);
        }

        public MG_Building GetBuildingOnCell(MG_HexCellData cell)
        {
            return GetBuildingOnCell(cell.pos);
        }

        public MG_Building GetBuildingOnCell(Vector2Int pos)
        {
            if (_buildingsOnСells.ContainsKey(pos))
            {
                return _buildingsOnСells[pos];
            }
            else
            {
                return null;
            }
        }

        public void SetBuildingOnCell(MG_HexCellData cell, MG_Building building)
        {
            SetBuildingOnCell(cell.pos, building);
        }

        public void SetBuildingOnCell(Vector2Int pos, MG_Building building)
        {
            if (building == null)
            {
                Debug.Log("<color=red>MG_GlobalHexMap SetBuildingOnCell: == NULL</color>", this);
                return;
            }

            if (_buildingsOnСells.ContainsKey(pos) == false)
            {
                _buildingsOnСells.Add(pos, building);
            }

            OnBuildingCreatedOnCell?.Invoke(pos, building);
        }

        // FIX: Method refactored to only take position
        public void RemoveBuildingFromCell(Vector2Int pos)
        {
            if (_buildingsOnСells.TryGetValue(pos, out MG_Building building))
            {
                RemoveBuildingFromCell(building);
            }
        }

        public void RemoveBuildingFromCell(MG_Building building)
        {
            _buildingsOnСells.Remove(building.Pos);
            OnBuildingRemovedOnCell?.Invoke(building.Pos, building);

            if (building.Side != null)
            {
                building.Side.RemoveBuilding(building);
            }

            _buildingsOnСells.Remove(building.ConstructionSite.Pos);
            SetCellType(building.ConstructionSite.Pos, building.PreviousCellType);
            RedrawBorders(building.ConstructionSite.Pos);
            Destroy(building.gameObject);
        }
        #endregion Методы для _OccupiedСells

        #region Creator MG_Building
        /**
        public MG_Building CreateBuilding(MG_HexCellData cell, MG_BuildingTypeSO type, MG_Faction side, GeneratedNameData nameData = null)
        {
            return CreateBuilding(cell.pos, type, side);
        }
        **/
        public MG_Building CreateBuilding(Vector2Int pos, MG_BuildingTypeSO type, MG_Faction side, MG_Building constructionYard, GeneratedNameData nameData = null, bool ignoreTime = true, bool ignoreGrowBorders = false)
        {
            if (!IsValidCell(pos))
            {
                Debug.Log("CreateBuilding(): <color=red>Неверные координаты для карты!</color>");
                return null;
            }

            if (HasBuildingOnCell(pos))
            {
                Debug.Log("CreateBuilding(): <color=orange>Creation cancelled! Current cell has building!</color>");
                return null;
            }

            MG_HexCellType cellType = GetCellData(pos).cellType;
            var urbanCellType = MG_HexCellTypeLibrary.GetCellTypeByParameters(Terrain.Urban, Feature.None, cellType.BiomeType);
            SetCellType(pos, urbanCellType);
            RedrawBorders(pos);

            var newBuilding = MG_GameManager.BuildingtFactory.Create(pos, side, type, nameData);
            _buildingsOnСells.Add(pos, newBuilding);
            newBuilding.PreviousCellType = cellType;

            var site = newBuilding.ConstructionSite;
            site.Init(pos, type, side, constructionYard);

            if (ignoreGrowBorders == false)
            {
                GrowBorders(pos, type.GrowBorders, side);
            }

            return newBuilding;
        }
        #endregion Creator MG_HexDivision
    }
}
