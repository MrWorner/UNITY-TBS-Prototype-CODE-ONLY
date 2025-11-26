/////////////////////////////////////////////////////////////////////////////////
//
//	MG_Sputnik.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Спутник для отключения тумана войны   				
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_HexGameTBS.LineOfSight;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.PlaybleObjects;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MG_HexGameTBS.FogOfWar
{
    public class MG_Sputnik : ICellObserver
    {
        private HashSet<MG_Sputnik> _instanceList = new HashSet<MG_Sputnik>();
        private HashSet<Vector2Int> _visibleCells = new HashSet<Vector2Int>();
        private MG_Faction _side;

        public MG_Sputnik(MG_Faction side)
        {
            _side = side;

            if (_instanceList.Any())
            {
                foreach (var instance in _instanceList)
                {
                    if (_side.EqualsUID(instance._side))
                    {
                        Debug.Log("<color=red>MG_Sputnik()</color>: найдет лишний _instance для стороны: " + _side.name);
                        break;
                    }
                }
            }
            _instanceList.Add(this);
        }

        #region МЕТОДЫ ИНТЕРФЕЙСА "ICellObserver"
        public MG_Faction GetSide()
        {
            return _side;
        }

        public IReadOnlyCollection<Vector2Int> GetVisibleCells()
        {
            return _visibleCells;
        }

        public void SetVisibleCells(IEnumerable<Vector2Int> NewList)
        {
            _visibleCells = NewList.ToHashSet();
        }

        public Vector2Int GetCurrentPos()
        {
            return new Vector2Int(0,0);
        }

        public int GetVisibilityRadius()
        {
            return int.MaxValue;
        }

        public bool IsLandUnit()
        {
            return false;
        }

        public void RevealOnMap()
        {
            ///NOT NEEDED!
        }

        public void HideOnMap()
        {
            ///NOT NEEDED!
        }

        public string GetObserverName()
        {
            return "Sputnik (" + _side.FactionName + ")";
        }
        #endregion МЕТОДЫ ИНТЕРФЕЙСА "ICellObserver"

    }
}

