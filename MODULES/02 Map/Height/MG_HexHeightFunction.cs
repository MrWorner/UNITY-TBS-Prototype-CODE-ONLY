/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexBorderFunction.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Функции по работе с высотой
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

namespace MG_HexGameTBS.Height
{
    public static class MG_HexHeightFunction
    {

        #region Публичные методы
        public static HeightDirection DefineHeightType(Vector2Int pos, int height)
        {
            HashSet<DirectionHexPT> listOfEmptySides = DefineEmptyCellSides(pos, height);// Определить пустые стороны (с какой стороны нужна граница)
            int count = listOfEmptySides.Count;

            HeightDirection chosenBorder = HeightDirection.None;
            switch (count)
            {
                case 0:
                    chosenBorder = HeightDirection.None;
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
                    chosenBorder = HeightDirection.ABCDEF;
                    break;
                default:
                    Debug.Log("ERROR MG_HexBorderManager (DefineBorderType)!");
                    break;
            }
            return chosenBorder;
        }
        #endregion Публичные методы

        #region Личные методы
        private static HashSet<DirectionHexPT> DefineEmptyCellSides(Vector2Int pos, int height)
        {
            HashSet<DirectionHexPT> listOfEmptySides = new HashSet<DirectionHexPT>();
            MG_GlobalHexMap map = MG_GameManager.GlobalHexMap;

            foreach (var item in map.GetNeighboursWithDirection(pos))
            {
                var posN = item.Value;
                var directionN = item.Key;
                var heightN = 0;
                if (map.HasAnyHeight(posN))
                {
                    heightN = map.Height_UNSAFE[posN].height;
                }

                if (height == heightN)
                {
                    continue;
                }

                ///bool positive = height >= 0;
                ///bool positiveN = heightN >= 0;

                if (height > heightN)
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

        private static HeightDirection OneSide(DirectionHexPT side)
        {
            switch (side)
            {
                case DirectionHexPT.NE:
                    //A
                    return HeightDirection.A;
                case DirectionHexPT.E:
                    //B
                    return HeightDirection.B;
                case DirectionHexPT.SE:
                    //C
                    return HeightDirection.C;
                case DirectionHexPT.SW:
                    //D
                    return HeightDirection.D;
                case DirectionHexPT.W:
                    //E
                    return HeightDirection.E;
                case DirectionHexPT.NW:
                    //F
                    return HeightDirection.F;
                default:
                    Debug.Log("ERROR MG_HexBorderFunction (OneSide)!");
                    return HeightDirection.None;
            }
        }

        private static HeightDirection TwoSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<HeightDirection> borders = new HashSet<HeightDirection>();
            foreach (var side in listOfSides)
            {
                HeightDirection border = OneSide(side);
                borders.Add(border);
            }

            HeightDirection correctBorder = HeightDirection.None;

            //----------A + (X)
            if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.B))
                correctBorder = HeightDirection.AB;
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.C))
                correctBorder = HeightDirection.AC;
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.D))
                correctBorder = HeightDirection.AD;
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.E))
                correctBorder = HeightDirection.AE;
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.AF;

            //----------B + (X)
            else if (borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.C))
                correctBorder = HeightDirection.BC;
            else if (borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.D))
                correctBorder = HeightDirection.BD;
            else if (borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.E))
                correctBorder = HeightDirection.BE;
            else if (borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.BF;

            //----------C + (X)
            else if (borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.D))
                correctBorder = HeightDirection.CD;
            else if (borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.E))
                correctBorder = HeightDirection.CE;
            else if (borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.CF;

            //----------D + (X)
            else if (borders.Contains(HeightDirection.D) && borders.Contains(HeightDirection.E))
                correctBorder = HeightDirection.DE;
            else if (borders.Contains(HeightDirection.D) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.DF;

            //----------F + (X)
            else if (borders.Contains(HeightDirection.E) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.EF;

            //----------ERROR!
            else
                Debug.Log("ERROR MG_HexBorderFunction (TwoSides)");

            return correctBorder;
        }

        private static HeightDirection ThreeSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<HeightDirection> borders = new HashSet<HeightDirection>();
            foreach (var side in listOfSides)
            {
                HeightDirection border = OneSide(side);
                borders.Add(border);
            }

            HeightDirection correctBorder = HeightDirection.None;

            //----------A + B + (X)
            if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.C))
                correctBorder = HeightDirection.ABC;
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.D))
                correctBorder = HeightDirection.ABD;
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.E))
                correctBorder = HeightDirection.ABE;
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.ABF;

            //----------A + C + (X)
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.D))
                correctBorder = HeightDirection.ACD;
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.E))
                correctBorder = HeightDirection.ACE;
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.ACF;

            //----------A + D + (X)
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.D) && borders.Contains(HeightDirection.E))
                correctBorder = HeightDirection.ADE;
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.D) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.ADF;

            //----------A + E + (X)
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.E) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.AEF;

            //----------B + C + (X)
            else if (borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.D))
                correctBorder = HeightDirection.BCD;
            else if (borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.E))
                correctBorder = HeightDirection.BCE;
            else if (borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.BCF;

            //----------B + D + (X)
            else if (borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.D) && borders.Contains(HeightDirection.E))
                correctBorder = HeightDirection.BDE;
            else if (borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.D) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.BDF;

            //----------B + E + (X)
            else if (borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.E) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.BEF;

            //----------C + D + (X)
            else if (borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.D) && borders.Contains(HeightDirection.E))
                correctBorder = HeightDirection.CDE;
            else if (borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.D) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.CDF;

            //----------C + E + (X)
            else if (borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.E) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.CEF;

            //----------D + E + (X)
            else if (borders.Contains(HeightDirection.D) && borders.Contains(HeightDirection.E) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.DEF;

            //----------ERROR!
            else
                Debug.Log("ERROR MG_HexBorderFunction (ThreeSides)");

            return correctBorder;
        }

        private static HeightDirection FourSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<HeightDirection> borders = new HashSet<HeightDirection>();
            foreach (var side in listOfSides)
            {
                HeightDirection border = OneSide(side);
                borders.Add(border);
            }

            HeightDirection correctBorder = HeightDirection.None;

            //----------A + B + C + (X)
            if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.D))
                correctBorder = HeightDirection.ABCD;
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.E))
                correctBorder = HeightDirection.ABCE;
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.ABCF;

            //----------A + B + D + (X)
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.D) && borders.Contains(HeightDirection.E))
                correctBorder = HeightDirection.ABDE;
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.D) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.ABDF;

            //----------A + B + E + (X)
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.E) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.ABEF;

            //----------A + C + D + (X)
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.D) && borders.Contains(HeightDirection.E))
                correctBorder = HeightDirection.ACDE;
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.D) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.ACDF;

            //----------A + C + E + (X)
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.E) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.ACEF;

            //----------A + D + E + (X)
            else if (borders.Contains(HeightDirection.A) && borders.Contains(HeightDirection.D) && borders.Contains(HeightDirection.E) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.ADEF;

            //----------B + C + D + (X)
            else if (borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.D) && borders.Contains(HeightDirection.E))
                correctBorder = HeightDirection.BCDE;
            else if (borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.D) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.BCDF;

            //----------B + C + E + (X)
            else if (borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.E) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.BCEF;

            //----------B + D + E + (X)
            else if (borders.Contains(HeightDirection.B) && borders.Contains(HeightDirection.D) && borders.Contains(HeightDirection.E) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.BDEF;

            //----------C + D + E + (X)
            else if (borders.Contains(HeightDirection.C) && borders.Contains(HeightDirection.D) && borders.Contains(HeightDirection.E) && borders.Contains(HeightDirection.F))
                correctBorder = HeightDirection.CDEF;

            //----------ERROR!
            else
                Debug.Log("ERROR MG_HexBorderFunction (FourSides)");

            return correctBorder;
        }

        private static HeightDirection FiveSides(HashSet<DirectionHexPT> listOfSides)
        {
            HeightDirection correctBorder = HeightDirection.None;
            HashSet<HeightDirection> borders = new HashSet<HeightDirection>();

            foreach (var side in listOfSides)
            {
                HeightDirection border = OneSide(side);
                borders.Add(border);
            }

            if (
                borders.Contains(HeightDirection.A)
                && borders.Contains(HeightDirection.B)
                && borders.Contains(HeightDirection.C)
                && borders.Contains(HeightDirection.D)
                && borders.Contains(HeightDirection.E)
                )
                correctBorder = HeightDirection.ABCDE;

            else if
                (
                borders.Contains(HeightDirection.A)
                && borders.Contains(HeightDirection.B)
                && borders.Contains(HeightDirection.C)
                && borders.Contains(HeightDirection.D)
                && borders.Contains(HeightDirection.F)
                )
                correctBorder = HeightDirection.ABCDF;

            else if
                (
                borders.Contains(HeightDirection.A)
                && borders.Contains(HeightDirection.B)
                && borders.Contains(HeightDirection.C)
                && borders.Contains(HeightDirection.E)
                && borders.Contains(HeightDirection.F)
                )
                correctBorder = HeightDirection.ABCEF;

            else if
                (
                borders.Contains(HeightDirection.A)
                && borders.Contains(HeightDirection.B)
                && borders.Contains(HeightDirection.D)
                && borders.Contains(HeightDirection.E)
                && borders.Contains(HeightDirection.F)
                )
                correctBorder = HeightDirection.ABDEF;

            else if
                (
                borders.Contains(HeightDirection.A)
                && borders.Contains(HeightDirection.C)
                && borders.Contains(HeightDirection.D)
                && borders.Contains(HeightDirection.E)
                && borders.Contains(HeightDirection.F)
                )
                correctBorder = HeightDirection.ACDEF;

            else if
                (
                borders.Contains(HeightDirection.B)
                && borders.Contains(HeightDirection.C)
                && borders.Contains(HeightDirection.D)
                && borders.Contains(HeightDirection.E)
                && borders.Contains(HeightDirection.F)
                )
                correctBorder = HeightDirection.BCDEF;

            //----------ERROR!
            else
                Debug.Log("ERROR MG_HexBorderFunction (FiveSides)");

            return correctBorder;
        }
        #endregion Личные методы

    }

}
