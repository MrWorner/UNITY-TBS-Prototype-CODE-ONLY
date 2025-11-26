using Sirenix.OdinInspector;
using System;
using UnityEngine;
using MG_HexGameTBS.Unit;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MG_HexGameTBS.PlaybleObjects
{

    public enum PutUnitRule
    {
        Random,             // случайная ячейка
        Center,             // центр поля, затем расходится наружу
        MiddleLeftSide,     // середина слева, затем вверх/вниз
        MiddleRightSide,    // середина справа, затем вверх/вниз
        FrontLine,          // передняя линия (нижний ряд)
        BackLine,           // задняя линия (верхний ряд)
        Flanks,             // сначала крайние левые/правые колонки
        ColumnByColumn,     // столбец за столбцом
        RowByRow,           // строка за строкой
        DiagonalLeft,       // диагональ слева сверху → вправо вниз
        DiagonalRight       // диагональ справа сверху → влево вниз
    }


    [Serializable]
    public class MG_UnitFormation
    {
        #region Поля
        private MG_BattlefieldSettings _battlefieldSettings;
        private MG_Unit[,] _units;
        protected PutUnitRule _unitRule;
        protected bool _ColoredDebug = false;
        #endregion Поля

        #region Свойства
        public MG_Unit[,] Units { get => _units; }
        public int Width { get => _battlefieldSettings.Columns; }
        public int Height { get => _battlefieldSettings.Rows; }
        #endregion Свойства

        #region Публичные методы
        public void Initialize(MG_BattlefieldSettings settings)
        {
            _unitRule = GetRandomPutUnitRule();
            _battlefieldSettings = settings;
            _units = new MG_Unit[_battlefieldSettings.Columns, _battlefieldSettings.Rows];
            ColoredDebug.CLog(null, "<color=green>MG_UnitFormation:</color> Инициализация формации с размером <color=yellow>{0}x{1}</color>.", _ColoredDebug, Width, Height);
        }

        public bool IsValidPosition(int x, int y)
        {
            return x >= 0 && x < Width && y >= 0 && y < Height;
        }

        public bool TryPlaceUnitByRule(MG_Unit unit, PutUnitRule rule)
        {
            if (unit == null) return false;

            List<Vector2Int> positions = GetPriorityCoordinates(rule);

            foreach (var pos in positions)
            {
                if (IsAreaFree(pos.x, pos.y, 1, 1))
                {
                    return TryPlaceUnit(unit, pos.x, pos.y);
                }
            }
            return false;
        }

        public bool TryPlaceUnitInFirstAvailableSlot(MG_Unit unit)
        {
            return TryPlaceUnitByRule(unit, _unitRule);
        }

        public bool TryPlaceUnit(MG_Unit unit, int x, int y, int width = 1, int height = 1)
        {
            if (!IsAreaFree(x, y, width, height)) return false;

            for (int i = y; i < y + height; i++)
            {
                for (int j = x; j < x + width; j++)
                {
                    _units[j, i] = unit;
                }
            }
            ColoredDebug.CLog(null, "<color=green>MG_UnitFormation:</color> Юнит <color=yellow>{0}</color> размещен в ячейке <color=yellow>({1},{2})</color>.", _ColoredDebug, unit.UnitType.UnitName, x, y);
            return true;
        }

        public bool HasAvailableSlot()
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (_units[x, y] == null) return true;
                }
            }
            return false;
        }

        public int GetAvailableSlotsCount()
        {
            int count = 0;
            if (_units == null) return 0;
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (_units[x, y] == null)
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        public void SwapUnits(int x1, int y1, int x2, int y2)
        {
            if (!IsValidPosition(x1, y1) || !IsValidPosition(x2, y2)) return;

            MG_Unit temp = _units[x1, y1];
            _units[x1, y1] = _units[x2, y2];
            _units[x2, y2] = temp;
            ColoredDebug.CLog(null, "<color=cyan>MG_UnitFormation:</color> Юниты в <color=yellow>({0},{1})</color> и <color=yellow>({2},{3})</color> поменялись местами.", _ColoredDebug, x1, y1, x2, y2);
        }

        public void RemoveUnit(int x, int y)
        {
            if (!IsValidPosition(x, y) || _units[x, y] == null) return;
            _units[x, y] = null;
            ColoredDebug.CLog(null, "<color=orange>MG_UnitFormation:</color> Юнит удален из ячейки <color=yellow>({0},{1})</color>.", _ColoredDebug, x, y);
        }

        public MG_Unit GetUnitAt(int x, int y)
        {
            return IsValidPosition(x, y) ? _units[x, y] : null;
        }

        public Vector2Int GetUnitAnchorPosition(MG_Unit unitToFind)
        {
            if (unitToFind == null) return new Vector2Int(-1, -1);

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (_units[x, y] == unitToFind) return new Vector2Int(x, y);
                }
            }
            return new Vector2Int(-1, -1);
        }

        public void MoveUnit(int fromX, int fromY, int toX, int toY)
        {
            if (!IsValidPosition(fromX, fromY) || !IsValidPosition(toX, toY)) return;

            MG_Unit unitToMove = _units[fromX, fromY];
            if (unitToMove == null || _units[toX, toY] != null) return;

            _units[toX, toY] = unitToMove;
            _units[fromX, fromY] = null;
            ColoredDebug.CLog(null, "<color=cyan>MG_UnitFormation:</color> Юнит перемещен из <color=yellow>({0},{1})</color> в <color=yellow>({2},{3})</color>.", _ColoredDebug, fromX, fromY, toX, toY);
        }

        public List<MG_Unit> GetAllUnits()
        {
            HashSet<MG_Unit> uniqueUnits = new HashSet<MG_Unit>();
            if (_units != null)
            {
                for (int y = 0; y < Height; y++)
                {
                    for (int x = 0; x < Width; x++)
                    {
                        if (_units[x, y] != null)
                        {
                            uniqueUnits.Add(_units[x, y]);
                        }
                    }
                }
            }
            ColoredDebug.CLog(null, "<color=green>MG_UnitFormation:</color> Найдено <color=yellow>{0}</color> уникальных юнитов в формации.", _ColoredDebug, uniqueUnits.Count);
            return uniqueUnits.ToList();
        }
        #endregion Публичные методы

        #region Личные методы
        private bool IsAreaFree(int startX, int startY, int width, int height, MG_Unit unitToIgnore = null)
        {
            for (int y = startY; y < startY + height; y++)
            {
                for (int x = startX; x < startX + width; x++)
                {
                    if (!IsValidPosition(x, y)) return false;

                    MG_Unit occupant = _units[x, y];
                    if (occupant != null && occupant != unitToIgnore)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public PutUnitRule GetRandomPutUnitRule()
        {
            Array values = Enum.GetValues(typeof(PutUnitRule));
            int randomIndex = UnityEngine.Random.Range(0, values.Length);
            return (PutUnitRule)values.GetValue(randomIndex);
        }

        // --- ИСПРАВЛЕННЫЙ МЕТОД ---
        private List<Vector2Int> GetPriorityCoordinates(PutUnitRule rule)
        {
            List<Vector2Int> coords = new List<Vector2Int>();
            List<Vector2Int> allCoords = new List<Vector2Int>();
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    allCoords.Add(new Vector2Int(x, y));
                }
            }

            switch (rule)
            {
                case PutUnitRule.FrontLine:
                    for (int y = Height - 1; y >= 0; y--) // Сначала передняя линия
                        for (int x = 0; x < Width; x++)
                            coords.Add(new Vector2Int(x, y));
                    return coords;

                case PutUnitRule.BackLine:
                    for (int y = 0; y < Height; y++) // Сначала задняя линия
                        for (int x = 0; x < Width; x++)
                            coords.Add(new Vector2Int(x, y));
                    return coords;

                case PutUnitRule.Flanks:
                    // Сначала добавляем фланги
                    for (int y = 0; y < Height; y++)
                    {
                        coords.Add(new Vector2Int(0, y));
                        if (Width > 1) coords.Add(new Vector2Int(Width - 1, y));
                    }
                    // Затем добавляем все остальные ячейки, которые еще не в списке
                    coords.AddRange(allCoords.Except(coords));
                    return coords;

                case PutUnitRule.Center:
                    int midX = Width / 2;
                    int midY = Height / 2;
                    // Сортируем все ячейки по их удаленности от центра
                    return allCoords.OrderBy(p => Vector2.Distance(p, new Vector2(midX, midY))).ToList();

                case PutUnitRule.ColumnByColumn:
                    return allCoords.OrderBy(p => p.x).ThenBy(p => p.y).ToList();

                // Для RowByRow и Random (по умолчанию) достаточно простого списка всех координат
                case PutUnitRule.RowByRow:
                case PutUnitRule.Random:
                default:
                    // Для Random просто перемешаем полный список
                    return allCoords.OrderBy(_ => UnityEngine.Random.value).ToList();
            }
        }
        #endregion Личные методы
    }
}