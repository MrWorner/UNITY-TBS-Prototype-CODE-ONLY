//////////////////////////////////////////////////////////////////////////
//
//	MG_DijkstraPathfinding.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Алгоритм Дейкстры
//		    
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.Pathfinding;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.River;
using MG_HexGameTBS.RiverBetweenCells;
using MG_HexGameTBS.Road;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MG_HexGameTBS.Pathfinding
{
    public static class MG_DijkstraPathfinding
    {
        #region Публичные методы            
        public static HashSet<Vector2Int> FindArea(IPathContainer movableUnit)
        {
            HashSet<Vector2Int> result = new HashSet<Vector2Int>();

            movableUnit.GetPathContainer().ClearPathInRange();
            movableUnit.GetPathContainer().ClearAllBlockedPositionsInRangeByEnemy();
            movableUnit.GetPathContainer().ClearAllBlockedPositionsInRangeByEnemy();

            if (movableUnit.GetAvailableActionPoints() < 1)
            {
                return result;
            }

            Vector2Int originCellPos = movableUnit.GetCurrentPosition();
            IReadOnlyCollection<Map.Terrain> unwalkableGroundTypes = movableUnit.GetUnwalkableCellTypes();
            int movementPoints = movableUnit.GetAvailableMovementPoints();
            MG_Faction side = movableUnit.GetSide();
            var map = MG_GameManager.GlobalHexMap;

            movableUnit.GetPathContainer().AddBlockedPositionInRangeByFriendly(originCellPos);///Хозяин клетки

            IPriorityQueue<Vector2Int> frontier = new HeapPriorityQueue<Vector2Int>();
            frontier.Enqueue(originCellPos, 0);

            var cameFrom = new Dictionary<Vector2Int, Vector2Int>();
            cameFrom.Add(originCellPos, default(Vector2Int));
            var costSoFar = new Dictionary<Vector2Int, int>();
            costSoFar.Add(originCellPos, 0);

            while (frontier.Count != 0)
            {
                Vector2Int currentCellPos = frontier.Dequeue();
                //MG_HexCellData currentCell = map.GetCellData(currentCellPos);

                var neighboursPositions = map.GetCellNeighbourPositions(currentCellPos);

                foreach (var posN in neighboursPositions)
                {
                    // MG_HexCellData cellN = map.GetCellData(posN);
                    ///Vector2Int currentCellPos, Vector2Int posN, Vector2Int targetCellPos, MG_Faction side, IReadOnlyCollection<Terrain> unwalkableGroundTypes, bool blockLastFriendlyTakenCell, bool getRealCostUnderBlackFog)
                    ///int cost = DefinePrice(currentCell, cellN, side, unwalkableGroundTypes, movableUnit.GetPathContainer(), false);
                    int cost = DefinePrice(currentCellPos, posN, side, unwalkableGroundTypes, false);
                    if (cost == 0)
                        continue;

                    int newCost = costSoFar[currentCellPos] + cost;

                    if (movementPoints >= newCost)
                    {
                        if (!costSoFar.ContainsKey(posN) || newCost < costSoFar[posN])
                        {
                            costSoFar[posN] = newCost;
                            cameFrom[posN] = currentCellPos;

                            frontier.Enqueue(posN, newCost);
                        }
                    }
                }
            }

            ///Необходимо не учитывать уже занятые клетки дружественными войсками, но через которые можно проходить
            foreach (var destinationPos in cameFrom.Keys)
            {
                var path = new List<Vector2Int>();
                Vector2Int currentPos = destinationPos;
                //current.Mark(Color.red);
                while (currentPos != originCellPos)
                {
                    path.Add(currentPos);
                    currentPos = cameFrom[currentPos];
                }

                if (map.IsCellOccupied(destinationPos) && side.IsCellVisible(destinationPos))
                {
                    //Debug.Log("<color=purple>CellOccupied </color>" + destination.pos + " for " + map.GetOccupyingUnit(originCell.pos).name);
                    movableUnit.GetPathContainer().AddBlockedPositionInRangeByFriendly(destinationPos);

                }
                else
                {
                    result.Add(destinationPos);
                }
            }
            ///Необходимо не учитывать уже занятые клетки дружественными войсками, но через которые можно проходить

            movableUnit.GetPathContainer().SetPathInRange(result);

            return result;
        }
        #endregion

        #region Личные методы
        private static int DefinePrice(Vector2Int currentCellPos, Vector2Int posN, MG_Faction side, IReadOnlyCollection<Map.Terrain> unwalkableGroundTypes, bool getRealCostUnderBlackFog)
        {
            var map = MG_GameManager.GlobalHexMap;

            int result;
            bool isNotBlackFog = side.IsCellDiscovered(posN);
            bool hasRoadInStraightDirection;
            if (map.HasRoad(currentCellPos))
            {
                DirectionHexPT dir = map.GetDirectionOfNeighbour(currentCellPos, posN);
                hasRoadInStraightDirection = map.HasStraightRoadByDir(currentCellPos, dir);
            }
            else
            {
                hasRoadInStraightDirection = false;
            }

            bool hasRiver = map.HasRiver(posN);
            bool hasBridge = hasRoadInStraightDirection;
            bool hasRiverBetweenCells = false;
            bool hasCliffs = false;
            bool hasEarthquakeTrench = false;

            DirectionHexPT directionOfNeighbourCell = map.GetDirectionOfNeighbour(currentCellPos, posN);
            if (hasBridge == false)
            {
                hasRiverBetweenCells = map.HasRiverBetweenCellsByDir(currentCellPos, directionOfNeighbourCell);
                hasCliffs = map.HasCliffsByDir(currentCellPos, directionOfNeighbourCell);
                hasEarthquakeTrench = map.HasEarthquakeTrenchByDir(currentCellPos, directionOfNeighbourCell);
            }

            bool visible = side.IsCellVisible(posN);
            //---BEGIN РАБОТАЕТ. Если противник на клетке, то через эту клетку нельзя передвигаться!
            if (visible)
            {
                if (map.IsCellOccupied(posN))
                {
                    var sideN = map.GetOccupyingUnitsSide(posN);
                    
                    if (!side.EqualsUID(sideN))
                    {
                        return 0;//БЛОКИРУЕМ КЛЕТКУ ТАК КАК ЧЕРЕЗ НЕЁ НЕЛЬЗЯ ПЕРЕДВИГАТЬСЯ ИЗ-ЗА ЮНИТА ДРУГОЙ СТОРОНЫ
                    }
                }
                else
                {
                    ///MG_Settlement settlement = posN.Settlement;
                    ///if (settlement != null)
                    ///{
                    ///    if (!settlement.Side.EqualsUID(side))
                    ///        return 0f;//Если город не принадлежит юниту, то через него лучше не проходить!
                    ///}
                }
            }
            //---END РАБОТАЕТ. Если противник на клетке, то через эту клетку нельзя передвигаться!

            if (isNotBlackFog)
            {
                //---BEGIN РАБОТАЕТ. Если гора, то через эту клетку нельзя передвигаться!
                if (hasRoadInStraightDirection == false)
                {
                    if (unwalkableGroundTypes.Contains(map.GetCellType(posN).Terrain))
                        return 0;
                }

                //---END РАБОТАЕТ. Если гора, то через эту клетку нельзя передвигаться!
            }

            if (isNotBlackFog || getRealCostUnderBlackFog)
            {
                if (hasRoadInStraightDirection)
                {
                    result = map.GetBestRoadCostOnCell(currentCellPos);//Road
                    /*
                    if (hasRiverBetweenCells)
                        if (hasBridge == false)//Если нет моста, то есть у текущей и следующей клетки нет дорог которые соединяли бы, то штраф через реку (ADVANCED)                               
                            result += map.GetRiverBetweenCellsCostOnCell(currentCellPos, directionOfNeighbourCell);
                    */
                }
                else
                {
                    result = map.GetCellType(posN).MovementCost;
                    if (hasCliffs || hasEarthquakeTrench)
                    {
                        result = 0;
                    }
                    else if (hasRiverBetweenCells)
                    {
                        result += map.GetRiverBetweenCellsCostOnCell(currentCellPos, directionOfNeighbourCell);
                    }
                    else if (hasRiver)
                    {
                        result += map.GetRiverCostOnCell(currentCellPos);
                    }
                }
            }
            else
                result = 10;

            return result;
        }
        #endregion
    }
}
