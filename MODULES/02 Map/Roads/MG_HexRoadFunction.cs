/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexRoadFunction.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Функции для строительства дорог
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_HexGameTBS;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.GameManager;

namespace MG_HexGameTBS.Road
{
    public static class MG_HexRoadFunction
    {
        #region Публичные методы
        public static RoadDirection DefineRoadDirectionByNeighbours(Vector2Int pos)
        {
            HashSet<DirectionHexPT> roadNeighbours = DefineRoadNeigbourds(pos);
            int count = roadNeighbours.Count;

            RoadDirection chosenDir = RoadDirection.None;
            switch (count)
            {
                case 0:
                    chosenDir = RoadDirection.Circle;
                    break;
                case 1:
                    chosenDir = OneSide(roadNeighbours.First());
                    break;
                case 2:
                    chosenDir = TwoSides(roadNeighbours);
                    break;
                case 3:
                    chosenDir = ThreeSides(roadNeighbours);
                    break;
                case 4:
                    chosenDir = FourSides(roadNeighbours);
                    break;
                case 5:
                    chosenDir = FiveSides(roadNeighbours);
                    break;
                case 6:
                    chosenDir = RoadDirection.ABCDEF;
                    break;
                default:
                    Debug.Log("MG_HexRoadFunction ERROR (DefineRoadType)!");
                    break;
            }

            return chosenDir;
        }


        public static RoadDirection DefineRoadDirectionByNeighbours(Vector2Int pos, RoadCategory type)
        {
            HashSet<DirectionHexPT> roadNeighbours = DefineRoadNeigbourds(pos, type);
            int count = roadNeighbours.Count;

            RoadDirection chosenDir = RoadDirection.None;
            switch (count)
            {
                case 0:
                    chosenDir = RoadDirection.Circle;
                    break;
                case 1:
                    chosenDir = OneSide(roadNeighbours.First());
                    break;
                case 2:
                    chosenDir = TwoSides(roadNeighbours);
                    break;
                case 3:
                    chosenDir = ThreeSides(roadNeighbours);
                    break;
                case 4:
                    chosenDir = FourSides(roadNeighbours);
                    break;
                case 5:
                    chosenDir = FiveSides(roadNeighbours);
                    break;
                case 6:
                    chosenDir = RoadDirection.ABCDEF;
                    break;
                default:
                    Debug.Log("MG_HexRoadFunction ERROR (DefineRoadType)!");
                    break;
            }

            return chosenDir;
        }

        public static RoadDirection DefineRoadDirection(HashSet<DirectionHexPT> directions)
        {
            int count = directions.Count;
            RoadDirection chosenDir = RoadDirection.None;
            switch (count)
            {
                case 0:
                    ///chosenDir = RoadDirection.Circle;
                    chosenDir = RoadDirection.None;
                    break;
                case 1:
                    chosenDir = OneSide(directions.First());
                    break;
                case 2:
                    chosenDir = TwoSides(directions);
                    break;
                case 3:
                    chosenDir = ThreeSides(directions);
                    break;
                case 4:
                    chosenDir = FourSides(directions);
                    break;
                case 5:
                    chosenDir = FiveSides(directions);
                    break;
                case 6:
                    chosenDir = RoadDirection.ABCDEF;
                    break;
                default:
                    Debug.LogError("MG_HexRoadFunction ERROR (DefineRoadDirection)!");
                    break;
            }
            return chosenDir;
        }

        public static HashSet<DirectionHexPT> ExtractRoadDirection(RoadDirection roadDirection)
        {
            switch (roadDirection)
            {
                case RoadDirection.None:
                    return new HashSet<DirectionHexPT>();
                case RoadDirection.A:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE };
                case RoadDirection.B:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E };

                case RoadDirection.C:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE };

                case RoadDirection.D:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW };

                case RoadDirection.E:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.W };

                case RoadDirection.F:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NW };



                case RoadDirection.AB:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E };

                case RoadDirection.AC:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE };

                case RoadDirection.AD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW };

                case RoadDirection.AE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.W };

                case RoadDirection.AF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.NW };

                case RoadDirection.BC:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE };

                case RoadDirection.BD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW };

                case RoadDirection.BE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.W };

                case RoadDirection.BF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.NW };

                case RoadDirection.CD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW };

                case RoadDirection.CE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.W };

                case RoadDirection.CF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.NW };

                case RoadDirection.DE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW, DirectionHexPT.W };

                case RoadDirection.DF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW, DirectionHexPT.NW };

                case RoadDirection.EF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.W, DirectionHexPT.NW };



                case RoadDirection.ABC:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE };

                case RoadDirection.ABD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW };

                case RoadDirection.ABE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.W };

                case RoadDirection.ABF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.NW };

                case RoadDirection.ACD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW };

                case RoadDirection.ACE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.W };

                case RoadDirection.ACF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.NW };

                case RoadDirection.ADE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW, DirectionHexPT.W };

                case RoadDirection.ADF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW, DirectionHexPT.NW };

                case RoadDirection.AEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.W, DirectionHexPT.NW };

                case RoadDirection.BCD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW };

                case RoadDirection.BCE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W };

                case RoadDirection.BCF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.NW };

                case RoadDirection.BDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W };

                case RoadDirection.BDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.NW };

                case RoadDirection.BEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.W, DirectionHexPT.NW };

                case RoadDirection.CDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };

                case RoadDirection.CDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case RoadDirection.CEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case RoadDirection.DEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };


                case RoadDirection.CDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RoadDirection.BDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RoadDirection.BCEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case RoadDirection.BCDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case RoadDirection.BCDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };

                case RoadDirection.ADEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RoadDirection.ACEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case RoadDirection.ACDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case RoadDirection.ACDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };

                case RoadDirection.ABEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.W, DirectionHexPT.NW };

                case RoadDirection.ABDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.NW };

                case RoadDirection.ABDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W };

                case RoadDirection.ABCF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.NW };

                case RoadDirection.ABCE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W };

                case RoadDirection.ABCD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW };



                case RoadDirection.BCDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RoadDirection.ACDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RoadDirection.ABDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RoadDirection.ABCEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case RoadDirection.ABCDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case RoadDirection.ABCDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };



                case RoadDirection.ABCDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RoadDirection.Circle:
                    return new HashSet<DirectionHexPT>();

                default:
                    return new HashSet<DirectionHexPT>();
            }
            //result.Add(DirectionHexPT.NE);
        }

        #endregion Публичные методы

        #region Личные методы

        private static HashSet<DirectionHexPT> DefineRoadNeigbourds(Vector2Int pos)
        {
            var map = MG_GameManager.GlobalHexMap;
            HashSet<DirectionHexPT> roadNeighbours = new HashSet<DirectionHexPT>();
 
            foreach (var item in map.GetNeighboursWithDirection(pos))
            {
                var directionN = item.Key;
                /// var cellN = item.Value;
                RoadDirection roadDir = map.GetRoadDirection(pos);

                if (!roadDir.Equals(RoadDirection.None))/// || cellN.HasSettlement())//НЕ равняется бездорожному (нет дороги) типу клетки у соседа ИЛИ есть поселение
                {
                    roadNeighbours.Add(directionN);
                }
            }
            
            return roadNeighbours;
        }

        private static HashSet<DirectionHexPT> DefineRoadNeigbourds(Vector2Int pos, RoadCategory type)
        {
            var map = MG_GameManager.GlobalHexMap;
            HashSet<DirectionHexPT> roadNeighbours = new HashSet<DirectionHexPT>();

            foreach (var item in map.GetNeighboursWithDirection(pos))
            {
                var directionN = item.Key;
                /// var cellN = item.Value;
                RoadDirection roadDir = map.GetRoadDirection(item.Value, type);///---------------------------------------

                if (!roadDir.Equals(RoadDirection.None))/// || cellN.HasSettlement())//НЕ равняется бездорожному (нет дороги) типу клетки у соседа ИЛИ есть поселение
                {
                    roadNeighbours.Add(directionN);
                }
            }

            return roadNeighbours;
        }
        #endregion Личные методы

        #region Личные методы (Получение RoadDirection)
        private static RoadDirection OneSide(DirectionHexPT side)
        {
            switch (side)
            {
                case DirectionHexPT.NE:
                    //A
                    return RoadDirection.A;
                case DirectionHexPT.E:
                    //B
                    return RoadDirection.B;
                case DirectionHexPT.SE:
                    //C
                    return RoadDirection.C;
                case DirectionHexPT.SW:
                    //D
                    return RoadDirection.D;
                case DirectionHexPT.W:
                    //E
                    return RoadDirection.E;
                case DirectionHexPT.NW:
                    //F
                    return RoadDirection.F;
                default:
                    Debug.Log("MG_HexRoadFunction ERROR (OneSide)!");
                    return RoadDirection.None;
            }
        }

        private static RoadDirection TwoSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<RoadDirection> roads = new HashSet<RoadDirection>();
            foreach (var side in listOfSides)
            {
                RoadDirection border = OneSide(side);
                roads.Add(border);
            }

            RoadDirection correctRoad = RoadDirection.None;

            //----------A + (X)
            if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.B))
                correctRoad = RoadDirection.AB;
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.C))
                correctRoad = RoadDirection.AC;
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.D))
                correctRoad = RoadDirection.AD;
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.E))
                correctRoad = RoadDirection.AE;
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.AF;

            //----------B + (X)
            else if (roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.C))
                correctRoad = RoadDirection.BC;
            else if (roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.D))
                correctRoad = RoadDirection.BD;
            else if (roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.E))
                correctRoad = RoadDirection.BE;
            else if (roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.BF;

            //----------C + (X)
            else if (roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.D))
                correctRoad = RoadDirection.CD;
            else if (roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.E))
                correctRoad = RoadDirection.CE;
            else if (roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.CF;

            //----------D + (X)
            else if (roads.Contains(RoadDirection.D) && roads.Contains(RoadDirection.E))
                correctRoad = RoadDirection.DE;
            else if (roads.Contains(RoadDirection.D) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.DF;

            //----------F + (X)
            else if (roads.Contains(RoadDirection.E) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.EF;

            //----------ERROR!
            else
                Debug.Log("MG_HexRoadFunction ERROR (TwoSides)");

            return correctRoad;
        }

        private static RoadDirection ThreeSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<RoadDirection> roads = new HashSet<RoadDirection>();
            foreach (var side in listOfSides)
            {
                RoadDirection border = OneSide(side);
                roads.Add(border);
            }

            RoadDirection correctRoad = RoadDirection.None;

            //----------A + B + (X)
            if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.C))
                correctRoad = RoadDirection.ABC;
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.D))
                correctRoad = RoadDirection.ABD;
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.E))
                correctRoad = RoadDirection.ABE;
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.ABF;

            //----------A + C + (X)
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.D))
                correctRoad = RoadDirection.ACD;
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.E))
                correctRoad = RoadDirection.ACE;
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.ACF;

            //----------A + D + (X)
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.D) && roads.Contains(RoadDirection.E))
                correctRoad = RoadDirection.ADE;
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.D) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.ADF;

            //----------A + E + (X)
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.E) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.AEF;

            //----------B + C + (X)
            else if (roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.D))
                correctRoad = RoadDirection.BCD;
            else if (roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.E))
                correctRoad = RoadDirection.BCE;
            else if (roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.BCF;

            //----------B + D + (X)
            else if (roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.D) && roads.Contains(RoadDirection.E))
                correctRoad = RoadDirection.BDE;
            else if (roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.D) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.BDF;

            //----------B + E + (X)
            else if (roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.E) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.BEF;

            //----------C + D + (X)
            else if (roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.D) && roads.Contains(RoadDirection.E))
                correctRoad = RoadDirection.CDE;
            else if (roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.D) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.CDF;

            //----------C + E + (X)
            else if (roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.E) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.CEF;

            //----------D + E + (X)
            else if (roads.Contains(RoadDirection.D) && roads.Contains(RoadDirection.E) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.DEF;

            //----------ERROR!
            else
                Debug.Log("MG_HexRoadFunction ERROR (ThreeSides)");

            return correctRoad;
        }

        private static RoadDirection FourSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<RoadDirection> roads = new HashSet<RoadDirection>();
            foreach (var side in listOfSides)
            {
                RoadDirection border = OneSide(side);
                roads.Add(border);
            }

            RoadDirection correctRoad = RoadDirection.None;

            //----------A + B + C + (X)
            if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.D))
                correctRoad = RoadDirection.ABCD;
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.E))
                correctRoad = RoadDirection.ABCE;
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.ABCF;

            //----------A + B + D + (X)
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.D) && roads.Contains(RoadDirection.E))
                correctRoad = RoadDirection.ABDE;
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.D) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.ABDF;

            //----------A + B + E + (X)
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.E) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.ABEF;

            //----------A + C + D + (X)
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.D) && roads.Contains(RoadDirection.E))
                correctRoad = RoadDirection.ACDE;
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.D) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.ACDF;

            //----------A + C + E + (X)
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.E) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.ACEF;

            //----------A + D + E + (X)
            else if (roads.Contains(RoadDirection.A) && roads.Contains(RoadDirection.D) && roads.Contains(RoadDirection.E) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.ADEF;

            //----------B + C + D + (X)
            else if (roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.D) && roads.Contains(RoadDirection.E))
                correctRoad = RoadDirection.BCDE;
            else if (roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.D) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.BCDF;

            //----------B + C + E + (X)
            else if (roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.E) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.BCEF;

            //----------B + D + E + (X)
            else if (roads.Contains(RoadDirection.B) && roads.Contains(RoadDirection.D) && roads.Contains(RoadDirection.E) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.BDEF;

            //----------C + D + E + (X)
            else if (roads.Contains(RoadDirection.C) && roads.Contains(RoadDirection.D) && roads.Contains(RoadDirection.E) && roads.Contains(RoadDirection.F))
                correctRoad = RoadDirection.CDEF;

            //----------ERROR!
            else
                Debug.Log("MG_HexRoadFunction ERROR (FourSides)");

            return correctRoad;
        }

        private static RoadDirection FiveSides(HashSet<DirectionHexPT> listOfSides)
        {
            RoadDirection correctRoad = RoadDirection.None;
            HashSet<RoadDirection> roads = new HashSet<RoadDirection>();

            foreach (var side in listOfSides)
            {
                RoadDirection border = OneSide(side);
                roads.Add(border);
            }

            if (//----------A + B + C + D + (X) variant 1
                roads.Contains(RoadDirection.A)
                && roads.Contains(RoadDirection.B)
                && roads.Contains(RoadDirection.C)
                && roads.Contains(RoadDirection.D)
                && roads.Contains(RoadDirection.E)
                )
                correctRoad = RoadDirection.ABCDE;

            else if
                (//----------A + B + C + D + (X) variant 2
                roads.Contains(RoadDirection.A)
                && roads.Contains(RoadDirection.B)
                && roads.Contains(RoadDirection.C)
                && roads.Contains(RoadDirection.D)
                && roads.Contains(RoadDirection.F)
                )
                correctRoad = RoadDirection.ABCDF;

            else if
                (//----------A + B + C + E +(X)
                roads.Contains(RoadDirection.A)
                && roads.Contains(RoadDirection.B)
                && roads.Contains(RoadDirection.C)
                && roads.Contains(RoadDirection.E)
                && roads.Contains(RoadDirection.F)
                )
                correctRoad = RoadDirection.ABCEF;

            else if
                (//----------A + B + D + E +(X)
                roads.Contains(RoadDirection.A)
                && roads.Contains(RoadDirection.B)
                && roads.Contains(RoadDirection.D)
                && roads.Contains(RoadDirection.E)
                && roads.Contains(RoadDirection.F)
                )
                correctRoad = RoadDirection.ABDEF;

            else if
                (//----------A + C + D + E +(X)
                roads.Contains(RoadDirection.A)
                && roads.Contains(RoadDirection.C)
                && roads.Contains(RoadDirection.D)
                && roads.Contains(RoadDirection.E)
                && roads.Contains(RoadDirection.F)
                )
                correctRoad = RoadDirection.ACDEF;

            else if
                (//----------B + C + D + E +(X)
                roads.Contains(RoadDirection.B)
                && roads.Contains(RoadDirection.C)
                && roads.Contains(RoadDirection.D)
                && roads.Contains(RoadDirection.E)
                && roads.Contains(RoadDirection.F)
                )
                correctRoad = RoadDirection.BCDEF;

            //----------ERROR!
            else
                Debug.Log("MG_HexRoadFunction ERROR (FiveSides)");

            return correctRoad;
        }
        #endregion Личные методы (Получение RoadDirection)
    }
}
