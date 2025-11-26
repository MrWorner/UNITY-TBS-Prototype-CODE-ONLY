/////////////////////////////////////////////////////////////////////////////////
//
//	MG_LineOfSight.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Зона видимости
//			    
/////////////////////////////////////////////////////////////////////////////////

using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.FogOfWar;
using MG_Base.LineOfSight;

namespace MG_HexGameTBS.LineOfSight
{
    public class MG_LineOfSight : MonoBehaviour
    {
        private static MG_LineOfSight _instance;

        public static Action<MG_Faction> OnVisibilitySideSwitched;
        public static Action<Vector2Int> OnRedrawVisibleCell;

        #region Поля
        [BoxGroup("Настройки"), SerializeField] private Color _greyFogOfWar = Color.gray;
        //[BoxGroup("Настройки"), Required(InfoMessageType.Error), SerializeField] private List<Map.Terrain> _penalityGroundTypes = new List<Map.Terrain>() { Map.Terrain.Hills };
        //[BoxGroup("Настройки"), Required(InfoMessageType.Error), SerializeField] private List<Map.Terrain> _blockGroundTypes = new List<Map.Terrain>() { Map.Terrain.Mountains };
        #endregion Поля

        #region Поля: необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_FogOfWar _fogOfWar;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_GlobalHexMap _map;
        #endregion Поля: необходимые модули/компоненты

        #region Свойства   
        public Color GreyFogOfWar { get => _greyFogOfWar; }
        #endregion Свойства

        #region Методы UNITY
        void Awake()
        {
            _fogOfWar = _fogOfWar ?? MG_GameManager.FogOfWar;
            _map = _map ?? MG_GameManager.GlobalHexMap;

            if (!_instance)
                _instance = this;
            else
                Debug.Log("<color=orange>MG_LineOfSight Awake(): найдет лишний _instance.</color>");

            MG_FogOfWar.OnReenableFogOfWar += SwitchVisibilityMapFor;
            MG_FogOfWar.OnEnableFogOfWar += DeactivateSputnik;
            MG_FogOfWar.OnDisableFogOfWar += ActivateSputnik;
            MG_FogOfWar.OnRedrawFogOfWar += SwitchVisibilityMapFor;
            _map.OnBorderCreated += OnBorderCreated;
            _map.OnBorderLost += OnBorderLost;
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void SwitchVisibilityMapFor(MG_Faction side)
        {
            OnVisibilitySideSwitched?.Invoke(side);
            _fogOfWar.RedrawBlackFogOnAllCells();
            SetGreyFogOnAllVisitedCells(side);
            RedrawVisibleCells(side);
        }

        public void UpdateFOV(ICellObserver cellObserver)
        {
            Vector2Int starterCellPos = cellObserver.GetCurrentPos();
            int radius = cellObserver.GetVisibilityRadius();
            IEnumerable<Vector2Int> visibleCellPosList = cellObserver.GetVisibleCells();
            bool isLandUnit = cellObserver.IsLandUnit();

            HashSet<Vector2Int> updatedVisibleCells = DefineVisibleCells(starterCellPos, radius, isLandUnit);

            if (updatedVisibleCells.Any())
            {
                FindAndRemoveNotVisibleCells(visibleCellPosList, updatedVisibleCells, cellObserver);
                AddVisibleCells(updatedVisibleCells, cellObserver);
            }
            else
            {
                RemoveVisibleCells(visibleCellPosList, cellObserver);
            }

            cellObserver.SetVisibleCells(updatedVisibleCells);
        }

        public void RemoveFromFOV(ICellObserver cellObserver)
        {
            IEnumerable<Vector2Int> visibleCellPosList = cellObserver.GetVisibleCells();
            RemoveVisibleCells(visibleCellPosList, cellObserver);
        }


        public void AddStaticFOV(IEnumerable<Vector2Int> cells, ICellObserver cellObserver)
        {
            //var Faction = cellObserver.GetSide();
            if (cells.Any())
            {
                AddVisibleCells(cells, cellObserver);
            }
        }

        public void RemoveStaticFOV(IEnumerable<Vector2Int> cells, ICellObserver cellObserver)
        {
            if (cells.Any())
            {
                RemoveVisibleCells(cells, cellObserver);
            }
        }

        public void RemoveStaticFOV(Vector2Int cell, ICellObserver cellObserver)
        {
            if (cell != null)
            {
                RemoveVisibleCells(new HashSet<Vector2Int>() { cell }, cellObserver);
            }
        }

        public void ActivateSputnik(MG_Faction side)
        {
            AddStaticFOV(_map.CellsPosList, side.Sputnik);
        }

        public void DeactivateSputnik(MG_Faction side)
        {
            RemoveStaticFOV(_map.CellsPosList, side.Sputnik);
        }

        public void OnBorderCreated((Vector2Int pos, MG_Faction faction) data)
        {
            data.faction.AddVisibleCell(data.pos, data.faction.Sputnik);
        }

        public void OnBorderLost((Vector2Int pos, MG_Faction faction) data)
        {
            data.faction.RemoveVisibleCell(data.pos, data.faction.Sputnik);
        }
        #endregion Публичные методы

        #region Личные методы
        private void RedrawVisibleCells(MG_Faction side)
        {
            var VisibleCells = side.VisibleCells;
            foreach (var VisibleCell in VisibleCells)
            {
                var cellPos = VisibleCell.Key;
                _map.RevealCell(cellPos);
                OnRedrawVisibleCell?.Invoke(cellPos);
            }
        }

        private void SetGreyFogOnAllVisitedCells(MG_Faction side)
        {
            for (int i = 0; i < side.AllVisitedCells.GetLength(0); i++)
            {
                for (int ii = 0; ii < side.AllVisitedCells.GetLength(1); ii++)
                {
                    if (side.AllVisitedCells[i, ii])
                    {
                        MG_GameManager.GlobalHexMap.PlaceGreyFog(new Vector2Int(i, ii));
                    }
                }
            }
        }

        private void AddVisibleCells(IEnumerable<Vector2Int> list, ICellObserver cellObserver)
        {
            var Faction = cellObserver.GetSide();
            foreach (var cellPos in list)
            {
                Faction.AddVisibleCell(cellPos, cellObserver);
            }
        }

        private void FindAndRemoveNotVisibleCells(IEnumerable<Vector2Int> visibleCellPosList, HashSet<Vector2Int> newVisibleCells, ICellObserver cellObserver)
        {
            if (visibleCellPosList.Any())
            {
                foreach (var cellPos in visibleCellPosList.ToArray())
                {
                    if (!newVisibleCells.Contains(cellPos))
                    {
                        var Faction = cellObserver.GetSide();
                        Faction.RemoveVisibleCell(cellPos, cellObserver);

                    }
                }
            }
        }

        private void RemoveVisibleCells(IEnumerable<Vector2Int> visibleCells, ICellObserver cellObserver)
        {
            var Faction = cellObserver.GetSide();
            if (visibleCells.Any())
            {
                foreach (var cellPos in visibleCells.ToArray())
                {
                    Faction.RemoveVisibleCell(cellPos, cellObserver);
                }
            }
        }

        private HashSet<Vector2Int> DefineVisibleCells(Vector2Int starterCellPos, int radius, bool isLandUnit)
        {
            HashSet<Vector2Int> newVisibleCells = new HashSet<Vector2Int>();//Здесь будут храниться все новые+старые видимые клетки
            var starterHexPos = MG_GeometryHexFunctions.Oddr_to_cube(starterCellPos);
            HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(starterHexPos, radius);//Получить координаты кольца

            foreach (var resultPos in ringCells)
            {
                Vector2Int cellPosN = _map.GetCellByHexPos(resultPos);

                var line = MG_GeometryHexFunctions.Cube_Line(starterHexPos, resultPos);
                bool first = true;
                int penality = 0;//штраф к видимости следующей клетки
                foreach (var pos in line)
                {
                    cellPosN = _map.GetCellByHexPos(pos);

                    if (_map.IsValidCell(cellPosN) == false)
                    {
                        continue;
                    }


                    if (cellPosN != null)
                    {
                        if (first)
                        {
                            newVisibleCells.Add(cellPosN);
                            first = false;
                            continue;
                        }

                        if (isLandUnit)
                        {
                            Map.Terrain terrainType = _map.GetCellType(cellPosN).Terrain;
                            if (terrainType == Map.Terrain.Mountains)
                            {
                                newVisibleCells.Add(cellPosN);
                                break;
                            }
                            else if (terrainType == Map.Terrain.Hills)
                            {
                                penality++;
                                newVisibleCells.Add(cellPosN);
                                if (penality > 1)
                                    break;
                            }
                            else
                                newVisibleCells.Add(cellPosN);
                        }
                        else
                        {
                            newVisibleCells.Add(cellPosN);
                        }

                    }
                }
            }

            return newVisibleCells;
        }
        #endregion Личные методы
    }
}

