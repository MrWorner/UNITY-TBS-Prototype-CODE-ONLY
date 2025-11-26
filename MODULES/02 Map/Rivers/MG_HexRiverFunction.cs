/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexRiverFunction.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Функции по созданию рек
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_HexGameTBS;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.GameManager;

namespace MG_HexGameTBS.River
{
    public static class MG_HexRiverFunction
    {
        #region Публичные методы
        public static RiverDirection DefineRiverDirectionByNeighbours(Vector2Int pos)
        {
            HashSet<DirectionHexPT> riverNeighbours = DefineRiverNeigbourds(pos);
            int count = riverNeighbours.Count;

            RiverDirection chosenDir = RiverDirection.None;
            switch (count)
            {
                case 0:
                    chosenDir = RiverDirection.Circle;
                    break;
                case 1:
                    chosenDir = OneSide(riverNeighbours.First());
                    break;
                case 2:
                    chosenDir = TwoSides(riverNeighbours);
                    break;
                case 3:
                    chosenDir = ThreeSides(riverNeighbours);
                    break;
                case 4:
                    chosenDir = FourSides(riverNeighbours);
                    break;
                case 5:
                    chosenDir = FiveSides(riverNeighbours);
                    break;
                case 6:
                    chosenDir = RiverDirection.ABCDEF;
                    break;
                default:
                    Debug.Log("MG_HexRiverBuilder ERROR (DefineRiverType)!");
                    break;
            }

            return chosenDir;
        }

        public static RiverDirection DefineRiverDirection(HashSet<DirectionHexPT> directions)
        {
            int count = directions.Count;
            RiverDirection chosenDir = RiverDirection.None;
            switch (count)
            {
                case 0:
                    chosenDir = RiverDirection.Circle;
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
                    chosenDir = RiverDirection.ABCDEF;
                    break;
                default:
                    Debug.LogError("MG_HexRiverBuilder ERROR (DefineRiverDirection)!");
                    break;
            }
            return chosenDir;
        }

        public static HashSet<DirectionHexPT> ExtractRiverDirection(RiverDirection riverDirection)
        {
            switch (riverDirection)
            {
                case RiverDirection.None:
                    return new HashSet<DirectionHexPT>();
                case RiverDirection.A:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE };
                case RiverDirection.B:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E };

                case RiverDirection.C:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE };

                case RiverDirection.D:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW };

                case RiverDirection.E:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.W };

                case RiverDirection.F:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NW };



                case RiverDirection.AB:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E };

                case RiverDirection.AC:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE };

                case RiverDirection.AD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW };

                case RiverDirection.AE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.W };

                case RiverDirection.AF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.NW };

                case RiverDirection.BC:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE };

                case RiverDirection.BD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW };

                case RiverDirection.BE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.W };

                case RiverDirection.BF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.NW };

                case RiverDirection.CD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW };

                case RiverDirection.CE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.W };

                case RiverDirection.CF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.NW };

                case RiverDirection.DE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW, DirectionHexPT.W };

                case RiverDirection.DF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW, DirectionHexPT.NW };

                case RiverDirection.EF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.W, DirectionHexPT.NW };



                case RiverDirection.ABC:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE };

                case RiverDirection.ABD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW };

                case RiverDirection.ABE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.W };

                case RiverDirection.ABF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.NW };

                case RiverDirection.ACD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW };

                case RiverDirection.ACE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.W };

                case RiverDirection.ACF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.NW };

                case RiverDirection.ADE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW, DirectionHexPT.W };

                case RiverDirection.ADF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW, DirectionHexPT.NW };

                case RiverDirection.AEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverDirection.BCD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW };

                case RiverDirection.BCE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W };

                case RiverDirection.BCF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.NW };

                case RiverDirection.BDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W };

                case RiverDirection.BDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.NW };

                case RiverDirection.BEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverDirection.CDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };

                case RiverDirection.CDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case RiverDirection.CEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverDirection.DEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };


                case RiverDirection.CDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverDirection.BDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverDirection.BCEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverDirection.BCDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case RiverDirection.BCDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };

                case RiverDirection.ADEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverDirection.ACEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverDirection.ACDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case RiverDirection.ACDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };

                case RiverDirection.ABEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverDirection.ABDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.NW };

                case RiverDirection.ABDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W };

                case RiverDirection.ABCF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.NW };

                case RiverDirection.ABCE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W };

                case RiverDirection.ABCD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW };



                case RiverDirection.BCDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverDirection.ACDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverDirection.ABDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverDirection.ABCEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverDirection.ABCDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case RiverDirection.ABCDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };



                case RiverDirection.ABCDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverDirection.Circle:
                    return new HashSet<DirectionHexPT>();

                default:
                    return new HashSet<DirectionHexPT>();
            }
            //result.Add(DirectionHexPT.NE);
        }
        #endregion Публичные методы

        #region Личные методы
        private static HashSet<DirectionHexPT> DefineRiverNeigbourds(Vector2Int pos)
        {
            var map = MG_GameManager.GlobalHexMap;
            HashSet<DirectionHexPT> riverNeighbours = new HashSet<DirectionHexPT>();
            foreach (var item in map.GetNeighboursWithDirection(pos))
            {
                var directionN = item.Key;
                var cellN = item.Value;
                MG_HexRiverType riverType = map.Rivers_UNSAFE[pos].GetRiverType();
                RiverDirection riverDir = riverType.Direction;

                if (!riverDir.Equals(RiverDirection.None))/// || cellN.HasSettlement()//НЕ равняется бездорожному (нет дороги) типу клетки у соседа ИЛИ есть поселение
                {
                    riverNeighbours.Add(directionN);
                }
            }

            return riverNeighbours;
        }
        #endregion Личные методы

        #region Личные методы (Получение RiverDirection)

        private static RiverDirection OneSide(DirectionHexPT side)
        {
            switch (side)
            {
                case DirectionHexPT.NE:
                    //A
                    return RiverDirection.A;
                case DirectionHexPT.E:
                    //B
                    return RiverDirection.B;
                case DirectionHexPT.SE:
                    //C
                    return RiverDirection.C;
                case DirectionHexPT.SW:
                    //D
                    return RiverDirection.D;
                case DirectionHexPT.W:
                    //E
                    return RiverDirection.E;
                case DirectionHexPT.NW:
                    //F
                    return RiverDirection.F;
                default:
                    Debug.Log("MG_HexRiverBuilder ERROR (OneSide)!");
                    return RiverDirection.None;
            }
        }

        private static RiverDirection TwoSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<RiverDirection> rivers = new HashSet<RiverDirection>();
            foreach (var side in listOfSides)
            {
                RiverDirection border = OneSide(side);
                rivers.Add(border);
            }

            RiverDirection correctRiver = RiverDirection.None;

            //----------A + (X)
            if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.B))
                correctRiver = RiverDirection.AB;
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.C))
                correctRiver = RiverDirection.AC;
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.D))
                correctRiver = RiverDirection.AD;
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.E))
                correctRiver = RiverDirection.AE;
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.AF;

            //----------B + (X)
            else if (rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.C))
                correctRiver = RiverDirection.BC;
            else if (rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.D))
                correctRiver = RiverDirection.BD;
            else if (rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.E))
                correctRiver = RiverDirection.BE;
            else if (rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.BF;

            //----------C + (X)
            else if (rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.D))
                correctRiver = RiverDirection.CD;
            else if (rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.E))
                correctRiver = RiverDirection.CE;
            else if (rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.CF;

            //----------D + (X)
            else if (rivers.Contains(RiverDirection.D) && rivers.Contains(RiverDirection.E))
                correctRiver = RiverDirection.DE;
            else if (rivers.Contains(RiverDirection.D) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.DF;

            //----------F + (X)
            else if (rivers.Contains(RiverDirection.E) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.EF;

            //----------ERROR!
            else
                Debug.Log("MG_HexRiverBuilder ERROR (TwoSides)");

            return correctRiver;
        }

        private static RiverDirection ThreeSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<RiverDirection> rivers = new HashSet<RiverDirection>();
            foreach (var side in listOfSides)
            {
                RiverDirection border = OneSide(side);
                rivers.Add(border);
            }

            RiverDirection correctRiver = RiverDirection.None;

            //----------A + B + (X)
            if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.C))
                correctRiver = RiverDirection.ABC;
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.D))
                correctRiver = RiverDirection.ABD;
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.E))
                correctRiver = RiverDirection.ABE;
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.ABF;

            //----------A + C + (X)
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.D))
                correctRiver = RiverDirection.ACD;
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.E))
                correctRiver = RiverDirection.ACE;
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.ACF;

            //----------A + D + (X)
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.D) && rivers.Contains(RiverDirection.E))
                correctRiver = RiverDirection.ADE;
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.D) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.ADF;

            //----------A + E + (X)
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.E) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.AEF;

            //----------B + C + (X)
            else if (rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.D))
                correctRiver = RiverDirection.BCD;
            else if (rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.E))
                correctRiver = RiverDirection.BCE;
            else if (rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.BCF;

            //----------B + D + (X)
            else if (rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.D) && rivers.Contains(RiverDirection.E))
                correctRiver = RiverDirection.BDE;
            else if (rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.D) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.BDF;

            //----------B + E + (X)
            else if (rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.E) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.BEF;

            //----------C + D + (X)
            else if (rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.D) && rivers.Contains(RiverDirection.E))
                correctRiver = RiverDirection.CDE;
            else if (rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.D) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.CDF;

            //----------C + E + (X)
            else if (rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.E) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.CEF;

            //----------D + E + (X)
            else if (rivers.Contains(RiverDirection.D) && rivers.Contains(RiverDirection.E) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.DEF;

            //----------ERROR!
            else
                Debug.Log("MG_HexRiverBuilder ERROR (ThreeSides)");

            return correctRiver;
        }

        private static RiverDirection FourSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<RiverDirection> rivers = new HashSet<RiverDirection>();
            foreach (var side in listOfSides)
            {
                RiverDirection border = OneSide(side);
                rivers.Add(border);
            }

            RiverDirection correctRiver = RiverDirection.None;

            //----------A + B + C + (X)
            if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.D))
                correctRiver = RiverDirection.ABCD;
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.E))
                correctRiver = RiverDirection.ABCE;
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.ABCF;

            //----------A + B + D + (X)
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.D) && rivers.Contains(RiverDirection.E))
                correctRiver = RiverDirection.ABDE;
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.D) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.ABDF;

            //----------A + B + E + (X)
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.E) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.ABEF;

            //----------A + C + D + (X)
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.D) && rivers.Contains(RiverDirection.E))
                correctRiver = RiverDirection.ACDE;
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.D) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.ACDF;

            //----------A + C + E + (X)
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.E) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.ACEF;

            //----------A + D + E + (X)
            else if (rivers.Contains(RiverDirection.A) && rivers.Contains(RiverDirection.D) && rivers.Contains(RiverDirection.E) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.ADEF;

            //----------B + C + D + (X)
            else if (rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.D) && rivers.Contains(RiverDirection.E))
                correctRiver = RiverDirection.BCDE;
            else if (rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.D) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.BCDF;

            //----------B + C + E + (X)
            else if (rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.E) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.BCEF;

            //----------B + D + E + (X)
            else if (rivers.Contains(RiverDirection.B) && rivers.Contains(RiverDirection.D) && rivers.Contains(RiverDirection.E) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.BDEF;

            //----------C + D + E + (X)
            else if (rivers.Contains(RiverDirection.C) && rivers.Contains(RiverDirection.D) && rivers.Contains(RiverDirection.E) && rivers.Contains(RiverDirection.F))
                correctRiver = RiverDirection.CDEF;

            //----------ERROR!
            else
                Debug.Log("MG_HexRiverBuilder ERROR (FourSides)");

            return correctRiver;
        }

        private static RiverDirection FiveSides(HashSet<DirectionHexPT> listOfSides)
        {
            RiverDirection correctRiver = RiverDirection.None;
            HashSet<RiverDirection> rivers = new HashSet<RiverDirection>();

            foreach (var side in listOfSides)
            {
                RiverDirection border = OneSide(side);
                rivers.Add(border);
            }

            if (//----------A + B + C + D + (X) variant 1
                rivers.Contains(RiverDirection.A)
                && rivers.Contains(RiverDirection.B)
                && rivers.Contains(RiverDirection.C)
                && rivers.Contains(RiverDirection.D)
                && rivers.Contains(RiverDirection.E)
                )
                correctRiver = RiverDirection.ABCDE;

            else if
                (//----------A + B + C + D + (X) variant 2
                rivers.Contains(RiverDirection.A)
                && rivers.Contains(RiverDirection.B)
                && rivers.Contains(RiverDirection.C)
                && rivers.Contains(RiverDirection.D)
                && rivers.Contains(RiverDirection.F)
                )
                correctRiver = RiverDirection.ABCDF;

            else if
                (//----------A + B + C + E +(X)
                rivers.Contains(RiverDirection.A)
                && rivers.Contains(RiverDirection.B)
                && rivers.Contains(RiverDirection.C)
                && rivers.Contains(RiverDirection.E)
                && rivers.Contains(RiverDirection.F)
                )
                correctRiver = RiverDirection.ABCEF;

            else if
                (//----------A + B + D + E +(X)
                rivers.Contains(RiverDirection.A)
                && rivers.Contains(RiverDirection.B)
                && rivers.Contains(RiverDirection.D)
                && rivers.Contains(RiverDirection.E)
                && rivers.Contains(RiverDirection.F)
                )
                correctRiver = RiverDirection.ABDEF;

            else if
                (//----------A + C + D + E +(X)
                rivers.Contains(RiverDirection.A)
                && rivers.Contains(RiverDirection.C)
                && rivers.Contains(RiverDirection.D)
                && rivers.Contains(RiverDirection.E)
                && rivers.Contains(RiverDirection.F)
                )
                correctRiver = RiverDirection.ACDEF;

            else if
                (//----------B + C + D + E +(X)
                rivers.Contains(RiverDirection.B)
                && rivers.Contains(RiverDirection.C)
                && rivers.Contains(RiverDirection.D)
                && rivers.Contains(RiverDirection.E)
                && rivers.Contains(RiverDirection.F)
                )
                correctRiver = RiverDirection.BCDEF;

            //----------ERROR!
            else
                Debug.Log("MG_HexRiverBuilder ERROR (FiveSides)");

            return correctRiver;
        }
        #endregion Личные методы (Получение RiverDirection)

    }
}
