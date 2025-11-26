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
        private Dictionary<Vector2Int, List<MG_HexDivision>> _occupiedСells = new Dictionary<Vector2Int, List<MG_HexDivision>>();

        #region Методы для _OccupiedСells
        public bool IsCellOccupied(MG_HexCellData cell)
        {
            return IsCellOccupied(cell.pos);
        }

        public bool IsCellOccupied(Vector2Int pos)
        {
            return _occupiedСells.ContainsKey(pos);
        }

        public IReadOnlyList<MG_HexDivision> GetOccupyingUnits(Vector2Int pos)
        {
            if (_occupiedСells.ContainsKey(pos))
            {
                return _occupiedСells[pos];
            }
            else
            {
                return new List<MG_HexDivision>();
            }
        }

        public void SetCellOccupied(Vector2Int pos, MG_HexDivision unit)
        {
            if (unit == null)
            {
                Debug.Log("<color=red>MG_GlobalHexMap SetCellOccupied: == NULL</color>", this);
                return;
            }

            if (_occupiedСells.ContainsKey(pos) == false)
            {
                _occupiedСells.Add(pos, new List<MG_HexDivision>());
            }

            _occupiedСells[pos].Add(unit);

            OnOccupiedCell?.Invoke(pos, unit);
        }

        public void RemoveOccupiedCellFromUnit(Vector2Int pos, MG_HexDivision unit)
        {
            if (unit == null)
            {
                Debug.Log("<color=red>MG_GlobalHexMap RemoveOccupiedCellFromUnit: unit == null</color>", this);
                return;
            }

            if (_occupiedСells.ContainsKey(pos) == false)
            {
                Debug.Log("<color=red>MG_GlobalHexMap RemoveOccupiedCellFromUnit: _occupiedСells.ContainsKey(pos) == false</color>", this);
                return;
            }

            if (_occupiedСells[pos].Contains(unit) == false)
            {
                Debug.Log("<color=red>MG_GlobalHexMap RemoveOccupiedCellFromUnit: _occupiedСells[pos].Contains(unit) == false</color>", this);
                return;
            }

            _occupiedСells[pos].Remove(unit);
            OnFreeOccupiedCellFromUnit?.Invoke(pos, unit);

            if (_occupiedСells[pos].Any() == false)
            {
                _occupiedСells.Remove(pos);
                OnFreeOccupiedCell?.Invoke(pos);
            }
        }

        public bool HasDivision_Army()
        {
            foreach (var item in _occupiedСells)
            {
                if (item.Value.Any())
                {
                    foreach (var hexDivision in (item.Value))
                    {
                        if (hexDivision.Type.IsMCV == false)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public bool HasDivision_MCV()
        {
            foreach (var item in _occupiedСells)
            {
                if (item.Value.Any())
                {
                    foreach (var hexDivision in (item.Value))
                    {
                        if (hexDivision.Type.IsMCV)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public MG_Faction GetOccupyingUnitsSide(Vector2Int pos)
        {
            var units = GetOccupyingUnits(pos);

            if (units.Any())
            {
                return units[0].Side;
            }
            else
            {
                return null;
            }
        }

        // Добавляем новые методы проверки
        public bool CanPlaceUnitOfType(Vector2Int pos, HexDivisionType divisionType)
        {
            if (!_occupiedСells.ContainsKey(pos))
                return true; // Клетка пустая, можно размещать любой тип

            var occupyingDivisions = _occupiedСells[pos];

            // Проверяем, есть ли уже юнит такого же типа
            foreach (var division in occupyingDivisions)
            {
                if (divisionType == division.Type.HexDivisionType)
                    return false; // Уже есть юнит такого типа
            }

            return true; // Юнитов такого типа нет, можно размещать
        }

        public bool CanPlaceUnit(Vector2Int pos, MG_HexDivisionTypeSO unitType)
        {
            return CanPlaceUnitOfType(pos, unitType.HexDivisionType);
        }

        // Получить юнит определенного типа на клетке
        public MG_HexDivision GetUnitOfType(Vector2Int pos, HexDivisionType divisionType)
        {
            if (!_occupiedСells.ContainsKey(pos))
                return null;

            var occupyingUnits = _occupiedСells[pos];
            return occupyingUnits.FirstOrDefault(unit => unit.Type.HexDivisionType == divisionType);
        }

        // Получить все юниты определенного типа на клетке
        public List<MG_HexDivision> GetUnitsOfType(Vector2Int pos, HexDivisionType divisionType)
        {
            if (!_occupiedСells.ContainsKey(pos))
                return new List<MG_HexDivision>();

            var occupyingUnits = _occupiedСells[pos];
            return occupyingUnits.Where(unit => unit.Type.HexDivisionType == divisionType).ToList();
        }

        /// <summary>
        /// Проверяет, занята ли клетка юнитами определенного типа
        /// </summary>
        public bool IsCellOccupiedByType(Vector2Int pos, HexDivisionType divisionType)
        {
            return GetUnitOfType(pos, divisionType) != null;
        }

        /// <summary>
        /// Получить все типы юнитов на клетке
        /// </summary>
        public HashSet<HexDivisionType> GetOccupyingUnitTypes(Vector2Int pos)
        {
            var types = new HashSet<HexDivisionType>();

            if (!_occupiedСells.ContainsKey(pos))
                return types;

            var occupyingUnits = _occupiedСells[pos];
            foreach (var unit in occupyingUnits)
            {
                types.Add(unit.Type.HexDivisionType);
            }

            return types;
        }

        #endregion Методы для _OccupiedСells

        #region Creator MG_HexDivision
        public MG_HexDivision CreateDivision(MG_HexCellData cell, MG_HexDivisionTypeSO type, MG_Faction side)
        {
            return CreateDivision(cell.pos, type, side);
        }

        public MG_HexDivision CreateDivision(Vector2Int pos, MG_HexDivisionTypeSO type, MG_Faction side)
        {
            if (!IsValidCell(pos))
            {
                Debug.Log("CreateDivision(): <color=red>Неверные координаты для карты!</color>");
                return null;
            }

            // ИЗМЕНЕНО: Проверяем не общую занятость, а возможность размещения конкретного типа
            if (!CanPlaceUnitOfType(pos, type.HexDivisionType))
            {
                Debug.Log($"CreateDivision(): <color=orange>Creation cancelled! Cell already occupied by unit of type {type.HexDivisionType}!</color>");
                return null;
            }

            // Дополнительная проверка на враждебные юниты
            if (IsCellOccupied(pos))
            {
                var existingSide = GetOccupyingUnitsSide(pos);
                if (existingSide != side)
                {
                    Debug.Log("CreateDivision(): <color=orange>Creation cancelled! Current cell is occupied by enemy division!</color>");
                    return null;
                }
            }

            return MG_GameManager.UnitObjectFactory.Create_New(pos, type, side);
        }

        public bool IsOccupiedBySameType(Vector2Int pos, MG_HexDivisionTypeSO divisionType)
        {
            if (_occupiedСells.TryGetValue(pos, out var unitsOnCell))
            {
                foreach (var unit in unitsOnCell)
                {
                    if (unit.Type.isSameDivisionType(divisionType))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        #endregion Creator MG_HexDivision
    }
}
