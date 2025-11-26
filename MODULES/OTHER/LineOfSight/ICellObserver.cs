/////////////////////////////////////////////////////////////////////////////////
//
//	ICellObserver.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Интерфейс Наблюдателя     				
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.LineOfSight;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.PlaybleObjects;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.LineOfSight
{
    public interface ICellObserver
    {
        MG_Faction GetSide();
        IReadOnlyCollection<Vector2Int> GetVisibleCells();
        void SetVisibleCells(IEnumerable<Vector2Int> NewList);
        void RevealOnMap();
        void HideOnMap();
        Vector2Int GetCurrentPos();
        int GetVisibilityRadius();
        bool IsLandUnit();
        string GetObserverName();
    }
}