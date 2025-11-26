//////////////////////////////////////////////////////////////////////////
//
//	MG_AStarPathfinding.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	A* Алгоритм
//		    
/////////////////////////////////////////////////////////////////////////////////

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.Road;
using MG_HexGameTBS.River;
using MG_HexGameTBS.RiverBetweenCells;
using MG_HexGameTBS.GameManager;

//Можно поизучать, но там требования NET 5.0, который недоступен для UNITY https://habr.com/ru/post/513158/
//Можно попробовать getHash и сравнивать, а не ссылки. Чтобы ускорить производительность.
//Стоит также поизучать https://harablog.wordpress.com/2009/01/29/clearance-based-pathfinding/

namespace MG_HexGameTBS.Pathfinding
{

    public interface ICostAlgorithm_EDITOR
    {
        int DefinePrice(Vector2Int currentCellPos, Vector2Int posN, Vector2Int targetCellPos, IReadOnlyCollection<Map.Terrain> unwalkableGroundTypes);
    }

    public class RealCostStyle : ICostAlgorithm_EDITOR
    {
        public int DefinePrice(Vector2Int currentCellPos, Vector2Int posN, Vector2Int targetCellPos, IReadOnlyCollection<Map.Terrain> unwalkableGroundTypes)
        {
            var map = MG_GameManager.GlobalHexMap;

            int result;
            bool hasRoadInStraightDirection;
            DirectionHexPT directionOfNeighbourCell = map.GetDirectionOfNeighbour(currentCellPos, posN);
            if (map.HasRoad(currentCellPos))
            {
                hasRoadInStraightDirection = map.HasStraightRoadByDir(currentCellPos, directionOfNeighbourCell);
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

            if (hasBridge == false)
            {
                hasRiverBetweenCells = map.HasRiverBetweenCellsByDir(currentCellPos, directionOfNeighbourCell);
                hasCliffs = map.HasCliffsByDir(currentCellPos, directionOfNeighbourCell);
                hasEarthquakeTrench = map.HasEarthquakeTrenchByDir(currentCellPos, directionOfNeighbourCell);
            }

            if (posN != targetCellPos)
            {
                //if (hasRoadInStraightDirection == false)
                //{
                if (unwalkableGroundTypes.Contains(map.GetCellType(posN).Terrain))
                    return 0;
                //}
            }

            if (hasRoadInStraightDirection)
            {
                result = map.GetBestRoadCostOnCell(currentCellPos);
            }
            else
            {
                result = map.GetCellType(posN).MovementCost;
                if (hasCliffs || hasEarthquakeTrench)
                {
                    result += 0;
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

            return result;
        }
    }

    public class IgnoreEverythingCostStyle : ICostAlgorithm_EDITOR
    {
        public int DefinePrice(Vector2Int currentCellPos, Vector2Int posN, Vector2Int targetCellPos, IReadOnlyCollection<Map.Terrain> unwalkableGroundTypes)
        {
            var map = MG_GameManager.GlobalHexMap;
            if (posN != targetCellPos)
            {
                if (unwalkableGroundTypes.Contains(map.GetCellType(posN).Terrain))
                    return 0;
            }

            return 10;
        }
    }


    public static class MG_AStarPathfinding_EDITOR
    {
        #region Публичные методы          
        public static List<(Vector2Int, int)> FindPath(Vector2Int originCellPos, Vector2Int targetCellPos, IReadOnlyCollection<Map.Terrain> unwalkableGroundTypes, bool ignoreTerrainCost)
        {
            ICostAlgorithm_EDITOR CostAlgorithm;
            if (ignoreTerrainCost)
            {
                CostAlgorithm = new IgnoreEverythingCostStyle();
            }
            else
            {
                CostAlgorithm = new RealCostStyle();
            }

            var map = MG_GameManager.GlobalHexMap;

            //--BEGIN Клетка цель = начало
            if (originCellPos == targetCellPos)
                return new List<(Vector2Int, int)>() { (originCellPos, 0) };


            IPriorityQueue<Vector2Int> frontier = new HeapPriorityQueue<Vector2Int>();
            frontier.Enqueue(originCellPos, 0);

            var cameFrom = new Dictionary<Vector2Int, Vector2Int>();
            cameFrom.Add(originCellPos, default(Vector2Int));
            var costSoFar = new Dictionary<Vector2Int, int>();
            costSoFar.Add(originCellPos, 0);
            while (frontier.Count != 0)
            {
                Vector2Int currentCellPos = frontier.Dequeue();
                if (currentCellPos == targetCellPos) break;

                var neighboursPositions = map.GetCellNeighbourPositions(currentCellPos);

                foreach (var posN in neighboursPositions)
                {
                    if (posN != targetCellPos)
                    {
                        //---BEGIN РАБОТАЕТ. Если гора, то через эту клетку нельзя передвигаться!
                        if (unwalkableGroundTypes.Contains(map.GetCellType(posN).Terrain))
                            continue;
                        //---END РАБОТАЕТ. Если гора, то через эту клетку нельзя передвигаться!
                    }

                    int cost = CostAlgorithm.DefinePrice(currentCellPos, posN, targetCellPos, unwalkableGroundTypes);
                    if (cost == 0)
                        continue;

                    int newCost = costSoFar[currentCellPos] + cost * 100000;//09.04.2021 | UPD: 11.03.2022 <--- НЕОБХОДИМО для "ЛУЧШЕЕ РЕШЕНИЕ ВСЕХ ВРЕМЕН!", иначе баг: неверный патч через густой лес где в итоге -1 будет показывать AreaPath при наведении
                    if (!costSoFar.ContainsKey(posN) || newCost < costSoFar[posN])
                    {
                        costSoFar[posN] = newCost;
                        cameFrom[posN] = currentCellPos;
                        int distance = MG_GeometryHexFunctions.Cube_distance(posN, targetCellPos);
                        int priority = newCost + distance;                                                                                                                 //
                        frontier.Enqueue(posN, priority);
                    }
                }
            }

            if (!cameFrom.ContainsKey(targetCellPos))
                return new List<(Vector2Int, int)>();

            List<Vector2Int> path = new List<Vector2Int>();
            path.Add(targetCellPos);

            Vector2Int temp = targetCellPos;
            while (cameFrom[temp] != originCellPos)
            {
                Vector2Int currentPathElement = cameFrom[temp];
                path.Add(currentPathElement);
                temp = currentPathElement;
            }

            ///BEGIN НЕОБХОДИМО ПОДПРАВИТЬ ЦЕНУ КАЖДОЙ КЛЕТКИ, ДРУГОГО СПОСОБА ПОКА НЕ ПРИДУМАЛ, ПРИШЛОСЬ ОТДЕЛЬНО СНОВА ВЫЧИТЫВАТЬ ВСЕ!
            List<(Vector2Int, int)> fixedPath = new List<(Vector2Int, int)>();
            Vector2Int previousCell = originCellPos;
            path.Reverse();
            foreach (var cell in path)
            {
                int cost = CostAlgorithm.DefinePrice(previousCell, cell, targetCellPos, unwalkableGroundTypes);
                previousCell = cell;
                fixedPath.Add((cell, cost));
            }
            ///END НЕОБХОДИМО ПОДПРАВИТЬ ЦЕНУ КАЖДОЙ КЛЕТКИ, ДРУГОГО СПОСОБА ПОКА НЕ ПРИДУМАЛ, ПРИШЛОСЬ ОТДЕЛЬНО СНОВА ВЫЧИТЫВАТЬ ВСЕ!
            fixedPath.Reverse();

            return fixedPath;
        }



        public static List<(Vector2Int, int)> FindPath_Cliffs(Vector2Int originCellPos, Vector2Int targetCellPos, IReadOnlyCollection<Map.Terrain> unwalkableGroundTypes)
        {
            ICostAlgorithm_EDITOR CostAlgorithm = new IgnoreEverythingCostStyle();

            var map = MG_GameManager.GlobalHexMap;

            //--BEGIN Клетка цель = начало
            if (originCellPos == targetCellPos)
                return new List<(Vector2Int, int)>() { (originCellPos, 0) };


            IPriorityQueue<Vector2Int> frontier = new HeapPriorityQueue<Vector2Int>();
            frontier.Enqueue(originCellPos, 0);

            var cameFrom = new Dictionary<Vector2Int, Vector2Int>();
            cameFrom.Add(originCellPos, default(Vector2Int));
            var costSoFar = new Dictionary<Vector2Int, int>();
            costSoFar.Add(originCellPos, 0);
            while (frontier.Count != 0)
            {
                Vector2Int currentCellPos = frontier.Dequeue();
                if (currentCellPos == targetCellPos) break;

                var neighboursPositions = map.GetCellNeighbourPositions(currentCellPos);

                foreach (var posN in neighboursPositions)
                {
                    if (posN != targetCellPos)
                    {
                        //---BEGIN РАБОТАЕТ. Если гора, то через эту клетку нельзя передвигаться!
                        if (unwalkableGroundTypes.Contains(map.GetCellType(posN).Terrain))
                            continue;
                        //---END РАБОТАЕТ. Если гора, то через эту клетку нельзя передвигаться!
                    }

                    int cost = CostAlgorithm.DefinePrice(currentCellPos, posN, targetCellPos, unwalkableGroundTypes);
                    if (cost == 0)
                        continue;

                    int newCost = costSoFar[currentCellPos] + cost * 100000;//09.04.2021 | UPD: 11.03.2022 <--- НЕОБХОДИМО для "ЛУЧШЕЕ РЕШЕНИЕ ВСЕХ ВРЕМЕН!", иначе баг: неверный патч через густой лес где в итоге -1 будет показывать AreaPath при наведении
                    if (!costSoFar.ContainsKey(posN) || newCost < costSoFar[posN])
                    {
                        costSoFar[posN] = newCost;
                        cameFrom[posN] = currentCellPos;
                        int distance = MG_GeometryHexFunctions.Cube_distance(posN, targetCellPos);
                        int priority = newCost + distance;                                                                                                                 //
                        frontier.Enqueue(posN, priority);
                    }
                }
            }

            if (!cameFrom.ContainsKey(targetCellPos))
                return new List<(Vector2Int, int)>();

            List<Vector2Int> path = new List<Vector2Int>();
            path.Add(targetCellPos);

            Vector2Int temp = targetCellPos;
            while (cameFrom[temp] != originCellPos)
            {
                Vector2Int currentPathElement = cameFrom[temp];
                path.Add(currentPathElement);
                temp = currentPathElement;
            }

            ///BEGIN НЕОБХОДИМО ПОДПРАВИТЬ ЦЕНУ КАЖДОЙ КЛЕТКИ, ДРУГОГО СПОСОБА ПОКА НЕ ПРИДУМАЛ, ПРИШЛОСЬ ОТДЕЛЬНО СНОВА ВЫЧИТЫВАТЬ ВСЕ!
            List<(Vector2Int, int)> fixedPath = new List<(Vector2Int, int)>();
            Vector2Int previousCell = originCellPos;
            path.Reverse();
            foreach (var cell in path)
            {
                int cost = CostAlgorithm.DefinePrice(previousCell, cell, targetCellPos, unwalkableGroundTypes);
                previousCell = cell;
                fixedPath.Add((cell, cost));
            }
            ///END НЕОБХОДИМО ПОДПРАВИТЬ ЦЕНУ КАЖДОЙ КЛЕТКИ, ДРУГОГО СПОСОБА ПОКА НЕ ПРИДУМАЛ, ПРИШЛОСЬ ОТДЕЛЬНО СНОВА ВЫЧИТЫВАТЬ ВСЕ!
            fixedPath.Reverse();

            return fixedPath;
        }
        #endregion
    }
}