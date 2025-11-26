//////////////////////////////////////////////////////////////////////////
//
//	IPathContainer.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Интерфейс Контейнера найденного пути
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.Pathfinding;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.PlaybleObjects;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

namespace MG_HexGameTBS.Pathfinding
{
    public interface IPathContainer
    {
        MG_PathContainerComponent GetPathContainer();
        int GetAvailableMovementPoints();
        MG_Faction GetSide();
        Vector2Int GetCurrentPosition();
        IReadOnlyList<Map.Terrain> GetUnwalkableCellTypes();
        int GetAvailableActionPoints();
    }
}
