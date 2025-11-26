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
    public static class MG_AStarPathfinding
    {
        #region Публичные методы        
        public static List<(Vector2Int, int)> FindPathWithCosts(Vector2Int targetCellPos, IPathContainer movableUnit)
        {
            Vector2Int originCellPos = movableUnit.GetCurrentPosition();
            IReadOnlyCollection<Map.Terrain> unwalkableGroundTypes = movableUnit.GetUnwalkableCellTypes();
            MG_Faction side = movableUnit.GetSide();

            var map = MG_GameManager.GlobalHexMap;

            if (originCellPos == targetCellPos)
                return new List<(Vector2Int, int)>();//если с той клетки которой начинаем является целью, то возвращаем пустой лист

            //--BEGIN blockLastFriendlyTakenCell<- необходимо задать, данная переменная нужна если вдруг цель клетки занята вражеским юнитом, то мы перед ней остановимся, НО клетка остановки не должна быть также заблокирована кем либо! Иначе баг: два юнита на одной клетке
            bool blockLastFriendlyTakenCell = false;
            if (side.IsCellVisible(targetCellPos))
            {
                if (map.IsCellOccupied(targetCellPos))
                {
                    var sideN = map.GetOccupyingUnitsSide(targetCellPos);

                    if (!side.EqualsUID(sideN))
                    {
                        blockLastFriendlyTakenCell = true;//нужен для: должны будем заблокировать клетку на которой остановимся на атаке, так как здесь наш юнит. Иначе баг: два юнита на одной клетке
                    }
                }
            }
            //--END blockLastFriendlyTakenCell<- необходимо задать, данная переменная нужна если вдруг цель клетки занята вражеским юнитом, то мы перед ней остановимся, НО клетка остановки не должна быть также заблокирована кем либо! Иначе баг: два юнита на одной клетке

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
                    int cost = DefinePrice(currentCellPos, posN, targetCellPos, side, unwalkableGroundTypes, blockLastFriendlyTakenCell, false);
                    if (cost == 0)
                        continue;

                    int newCost = costSoFar[currentCellPos] + cost * 100000;//09.04.2021 | UPD: 11.03.2022 <--- НЕОБХОДИМО для "ЛУЧШЕЕ РЕШЕНИЕ ВСЕХ ВРЕМЕН!", иначе баг: неверный патч через густой лес где в итоге -1 будет показывать AreaPath при наведении

                    if (!costSoFar.ContainsKey(posN) || newCost < costSoFar[posN])
                    {
                        costSoFar[posN] = newCost;
                        cameFrom[posN] = currentCellPos;

                        var CellN = map.GetCellData(posN);
                        var targetCell = map.GetCellData(targetCellPos);

                        int distance = MG_GeometryHexFunctions.Cube_distance(MG_GeometryHexFunctions.Oddr_to_cube(CellN.pos), MG_GeometryHexFunctions.Oddr_to_cube(targetCell.pos));
                        int priority = newCost + distance;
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
                int cost = DefinePrice(previousCell, cell, targetCellPos, side, unwalkableGroundTypes, false, true);
                previousCell = cell;
                fixedPath.Add((cell, cost));
            }

            ////string debug = "";
            ////float sumTest = 0f;
            ////foreach (var item in fixedPath)
            ////{
            ////    //Debug.Log("place " + item.Item1.Pos);
            ////    //if (item.Item1._temp_movementCost > 1f)
            ////    //{
            ////    //    Debug.LogError("_temp_movementCost= " + item.Item1._temp_movementCost + " pos= " + item.Item1.Pos);
            ////    //}
            ////    sumTest += item.Item2;
            ////    debug += "\n " + item.Item1.Pos + " = " + item.Item2 + " sumTest1= " + sumTest + " totalCost:" + item.Item2 + " | hasRoad = " + item.Item1.TEST_HAS_ROAD;
            ////}

            ////Debug.Log("REPORT 1: " + sumTest + debug);


            ///END НЕОБХОДИМО ПОДПРАВИТЬ ЦЕНУ КАЖДОЙ КЛЕТКИ, ДРУГОГО СПОСОБА ПОКА НЕ ПРИДУМАЛ, ПРИШЛОСЬ ОТДЕЛЬНО СНОВА ВЫЧИТЫВАТЬ ВСЕ!
            fixedPath.Reverse();

            movableUnit.GetPathContainer().SetCurrentPath(fixedPath);

            return fixedPath;
        }

        public static List<(Vector2Int, int)> FindPathWithCosts_MapTools(Vector2Int originCellPos, Vector2Int targetCellPos, IReadOnlyCollection<Map.Terrain> unwalkableGroundTypes)
        {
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

                    int newCost = costSoFar[currentCellPos] + 1 * 100000;//09.04.2021 | UPD: 11.03.2022 <--- НЕОБХОДИМО для "ЛУЧШЕЕ РЕШЕНИЕ ВСЕХ ВРЕМЕН!", иначе баг: неверный патч через густой лес где в итоге -1 будет показывать AreaPath при наведении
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

            List<(Vector2Int, int)> path = new List<(Vector2Int, int)>();
            if (!cameFrom.ContainsKey(targetCellPos))
                return path;

            path.Add((targetCellPos, 0));
            Vector2Int temp = targetCellPos;

            while (cameFrom[temp] != originCellPos)
            {
                Vector2Int currentPathElement = cameFrom[temp];
                path.Add((currentPathElement, 0));
                temp = currentPathElement;
            }
            return path;
        }

        #endregion

        #region Личные методы
        private static int DefinePrice(Vector2Int currentCellPos, Vector2Int posN, Vector2Int targetCellPos, MG_Faction side, IReadOnlyCollection<Map.Terrain> unwalkableGroundTypes, bool blockLastFriendlyTakenCell, bool getRealCostUnderBlackFog)
        {
            var map = MG_GameManager.GlobalHexMap;

            int result;
            bool isNotBlackFog = side.IsCellDiscovered(posN);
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
                bool visible = side.IsCellVisible(posN);

                //---BEGIN РАБОТАЕТ. Если противник на клетке, то через эту клетку нельзя передвигаться!
                if (visible)
                {
                    if (map.IsCellOccupied(posN))
                    {
                        var sideN = map.GetOccupyingUnitsSide(posN);

                        if (!side.EqualsUID(sideN))
                            return 0;//БЛОКИРУЕМ КЛЕТКУ ТАК КАК ЧЕРЕЗ НЕЁ НЕЛЬЗЯ ПЕРЕДВИГАТЬСЯ ИЗ-ЗА ЮНИТА ДРУГОЙ СТОРОНЫ
                        else
                        {
                            if (blockLastFriendlyTakenCell)
                            {
                                if (map.DoesCellHaveNeighbour(targetCellPos, posN))
                                {
                                    return 0;//БЛОКИРУЕМ СОСЕДНЮЮ КЛЕТКУ НА КОТОРЫЙ ЕСТЬ СВОЙ ЮНИТ, ЧТОБЫ НАЙТИ СВОБОДНУЮ ДЛЯ АТАКИ
                                }
                            }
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