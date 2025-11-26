/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexBorderFunction.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Функции по работе с границами
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.LineOfSight;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.PlaybleObjects;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace MG_HexGameTBS.PlayerBorder
{
    public static class MG_HexBorderFunction
    {
        #region Публичные методы
        public static BorderDirection DefineBorderType(Vector2Int pos, MG_Faction side)
        {
            HashSet<DirectionHexPT> listOfEmptySides = DefineEmptyCellSides(pos, side);// Определить пустые стороны (с какой стороны нужна граница)
            int count = listOfEmptySides.Count;

            BorderDirection chosenBorder = BorderDirection.None;
            switch (count)
            {
                case 0:
                    chosenBorder = BorderDirection.None;
                    break;
                case 1:
                    chosenBorder = OneSide(listOfEmptySides.First());
                    break;
                case 2:
                    chosenBorder = TwoSides(listOfEmptySides);
                    break;
                case 3:
                    chosenBorder = ThreeSides(listOfEmptySides);
                    break;
                case 4:
                    chosenBorder = FourSides(listOfEmptySides);
                    break;
                case 5:
                    chosenBorder = FiveSides(listOfEmptySides);
                    break;
                case 6:
                    chosenBorder = BorderDirection.ABCDEF;
                    break;
                default:
                    Debug.Log("ERROR MG_HexBorderManager (DefineBorderType)!");
                    break;
            }
            return chosenBorder;
        }
        #endregion Публичные методы

        #region Личные методы
        private static HashSet<DirectionHexPT> DefineEmptyCellSides(Vector2Int pos, MG_Faction faction)
        {
            HashSet<DirectionHexPT> listOfEmptySides = new HashSet<DirectionHexPT>();
            MG_GlobalHexMap map = MG_GameManager.GlobalHexMap;

            foreach (var item in map.GetNeighboursWithDirection(pos))
            {
                var posN = item.Value;
                var directionN = item.Key;
                if (map.HasAnyBorder(posN))
                {
                    var factionN = map.Borders_UNSAFE[posN].Faction;
                    if (factionN != faction)
                    {
                        listOfEmptySides.Add(directionN);
                    }
                }
                else
                {
                    listOfEmptySides.Add(directionN);
                }
            }

            var allEnums = MG_Direction.DirectionHexPTs.ToList();
            int enumMemberCount = allEnums.Count;
            if (map.GetNeighboursWithDirection(pos).Count < enumMemberCount)
            {
                //если кол-во соседей меньше чем существующих направлений, значит нужно также взять те направления, которые направлены за границы карты.
                //без этого не будут начерчены границы у пределов карты, так что исправляем это.
                foreach (var item in (map.GetNeighboursWithDirection(pos)))
                {
                    var directionN = item.Key;
                    if (allEnums.Contains(directionN))
                    {
                        allEnums.Remove(directionN);
                    }
                }

                if (allEnums.Count > 0)
                {
                    listOfEmptySides.AddRange(allEnums);
                }
            }

            return listOfEmptySides;
        }

        private static BorderDirection OneSide(DirectionHexPT side)
        {
            switch (side)
            {
                case DirectionHexPT.NE:
                    //A
                    return BorderDirection.A;
                case DirectionHexPT.E:
                    //B
                    return BorderDirection.B;
                case DirectionHexPT.SE:
                    //C
                    return BorderDirection.C;
                case DirectionHexPT.SW:
                    //D
                    return BorderDirection.D;
                case DirectionHexPT.W:
                    //E
                    return BorderDirection.E;
                case DirectionHexPT.NW:
                    //F
                    return BorderDirection.F;
                default:
                    Debug.Log("ERROR MG_HexBorderFunction (OneSide)!");
                    return BorderDirection.None;
            }
        }

        private static BorderDirection TwoSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<BorderDirection> borders = new HashSet<BorderDirection>();
            foreach (var side in listOfSides)
            {
                BorderDirection border = OneSide(side);
                borders.Add(border);
            }

            BorderDirection correctBorder = BorderDirection.None;

            //----------A + (X)
            if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.B))
                correctBorder = BorderDirection.AB;
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.C))
                correctBorder = BorderDirection.AC;
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.D))
                correctBorder = BorderDirection.AD;
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.E))
                correctBorder = BorderDirection.AE;
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.AF;

            //----------B + (X)
            else if (borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.C))
                correctBorder = BorderDirection.BC;
            else if (borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.D))
                correctBorder = BorderDirection.BD;
            else if (borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.E))
                correctBorder = BorderDirection.BE;
            else if (borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.BF;

            //----------C + (X)
            else if (borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.D))
                correctBorder = BorderDirection.CD;
            else if (borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.E))
                correctBorder = BorderDirection.CE;
            else if (borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.CF;

            //----------D + (X)
            else if (borders.Contains(BorderDirection.D) && borders.Contains(BorderDirection.E))
                correctBorder = BorderDirection.DE;
            else if (borders.Contains(BorderDirection.D) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.DF;

            //----------F + (X)
            else if (borders.Contains(BorderDirection.E) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.EF;

            //----------ERROR!
            else
                Debug.Log("ERROR MG_HexBorderFunction (TwoSides)");

            return correctBorder;
        }

        private static BorderDirection ThreeSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<BorderDirection> borders = new HashSet<BorderDirection>();
            foreach (var side in listOfSides)
            {
                BorderDirection border = OneSide(side);
                borders.Add(border);
            }

            BorderDirection correctBorder = BorderDirection.None;

            //----------A + B + (X)
            if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.C))
                correctBorder = BorderDirection.ABC;
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.D))
                correctBorder = BorderDirection.ABD;
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.E))
                correctBorder = BorderDirection.ABE;
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.ABF;

            //----------A + C + (X)
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.D))
                correctBorder = BorderDirection.ACD;
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.E))
                correctBorder = BorderDirection.ACE;
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.ACF;

            //----------A + D + (X)
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.D) && borders.Contains(BorderDirection.E))
                correctBorder = BorderDirection.ADE;
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.D) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.ADF;

            //----------A + E + (X)
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.E) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.AEF;

            //----------B + C + (X)
            else if (borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.D))
                correctBorder = BorderDirection.BCD;
            else if (borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.E))
                correctBorder = BorderDirection.BCE;
            else if (borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.BCF;

            //----------B + D + (X)
            else if (borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.D) && borders.Contains(BorderDirection.E))
                correctBorder = BorderDirection.BDE;
            else if (borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.D) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.BDF;

            //----------B + E + (X)
            else if (borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.E) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.BEF;

            //----------C + D + (X)
            else if (borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.D) && borders.Contains(BorderDirection.E))
                correctBorder = BorderDirection.CDE;
            else if (borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.D) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.CDF;

            //----------C + E + (X)
            else if (borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.E) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.CEF;

            //----------D + E + (X)
            else if (borders.Contains(BorderDirection.D) && borders.Contains(BorderDirection.E) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.DEF;

            //----------ERROR!
            else
                Debug.Log("ERROR MG_HexBorderFunction (ThreeSides)");

            return correctBorder;
        }

        private static BorderDirection FourSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<BorderDirection> borders = new HashSet<BorderDirection>();
            foreach (var side in listOfSides)
            {
                BorderDirection border = OneSide(side);
                borders.Add(border);
            }

            BorderDirection correctBorder = BorderDirection.None;

            //----------A + B + C + (X)
            if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.D))
                correctBorder = BorderDirection.ABCD;
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.E))
                correctBorder = BorderDirection.ABCE;
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.ABCF;

            //----------A + B + D + (X)
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.D) && borders.Contains(BorderDirection.E))
                correctBorder = BorderDirection.ABDE;
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.D) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.ABDF;

            //----------A + B + E + (X)
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.E) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.ABEF;

            //----------A + C + D + (X)
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.D) && borders.Contains(BorderDirection.E))
                correctBorder = BorderDirection.ACDE;
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.D) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.ACDF;

            //----------A + C + E + (X)
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.E) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.ACEF;

            //----------A + D + E + (X)
            else if (borders.Contains(BorderDirection.A) && borders.Contains(BorderDirection.D) && borders.Contains(BorderDirection.E) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.ADEF;

            //----------B + C + D + (X)
            else if (borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.D) && borders.Contains(BorderDirection.E))
                correctBorder = BorderDirection.BCDE;
            else if (borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.D) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.BCDF;

            //----------B + C + E + (X)
            else if (borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.E) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.BCEF;

            //----------B + D + E + (X)
            else if (borders.Contains(BorderDirection.B) && borders.Contains(BorderDirection.D) && borders.Contains(BorderDirection.E) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.BDEF;

            //----------C + D + E + (X)
            else if (borders.Contains(BorderDirection.C) && borders.Contains(BorderDirection.D) && borders.Contains(BorderDirection.E) && borders.Contains(BorderDirection.F))
                correctBorder = BorderDirection.CDEF;

            //----------ERROR!
            else
                Debug.Log("ERROR MG_HexBorderFunction (FourSides)");

            return correctBorder;
        }

        private static BorderDirection FiveSides(HashSet<DirectionHexPT> listOfSides)
        {
            BorderDirection correctBorder = BorderDirection.None;
            HashSet<BorderDirection> borders = new HashSet<BorderDirection>();

            foreach (var side in listOfSides)
            {
                BorderDirection border = OneSide(side);
                borders.Add(border);
            }

            if (
                borders.Contains(BorderDirection.A)
                && borders.Contains(BorderDirection.B)
                && borders.Contains(BorderDirection.C)
                && borders.Contains(BorderDirection.D)
                && borders.Contains(BorderDirection.E)
                )
                correctBorder = BorderDirection.ABCDE;

            else if
                (
                borders.Contains(BorderDirection.A)
                && borders.Contains(BorderDirection.B)
                && borders.Contains(BorderDirection.C)
                && borders.Contains(BorderDirection.D)
                && borders.Contains(BorderDirection.F)
                )
                correctBorder = BorderDirection.ABCDF;

            else if
                (
                borders.Contains(BorderDirection.A)
                && borders.Contains(BorderDirection.B)
                && borders.Contains(BorderDirection.C)
                && borders.Contains(BorderDirection.E)
                && borders.Contains(BorderDirection.F)
                )
                correctBorder = BorderDirection.ABCEF;

            else if
                (
                borders.Contains(BorderDirection.A)
                && borders.Contains(BorderDirection.B)
                && borders.Contains(BorderDirection.D)
                && borders.Contains(BorderDirection.E)
                && borders.Contains(BorderDirection.F)
                )
                correctBorder = BorderDirection.ABDEF;

            else if
                (
                borders.Contains(BorderDirection.A)
                && borders.Contains(BorderDirection.C)
                && borders.Contains(BorderDirection.D)
                && borders.Contains(BorderDirection.E)
                && borders.Contains(BorderDirection.F)
                )
                correctBorder = BorderDirection.ACDEF;

            else if
                (
                borders.Contains(BorderDirection.B)
                && borders.Contains(BorderDirection.C)
                && borders.Contains(BorderDirection.D)
                && borders.Contains(BorderDirection.E)
                && borders.Contains(BorderDirection.F)
                )
                correctBorder = BorderDirection.BCDEF;

            //----------ERROR!
            else
                Debug.Log("ERROR MG_HexBorderFunction (FiveSides)");

            return correctBorder;
        }
        #endregion Личные методы
    }
}
