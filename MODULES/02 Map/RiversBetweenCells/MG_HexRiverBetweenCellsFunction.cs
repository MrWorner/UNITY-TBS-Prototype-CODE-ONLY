/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexRiverBetweenCellsData.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Функции продвинутой реки	    				
//			    
/////////////////////////////////////////////////////////////////////////////////

using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.River;
using MG_HexGameTBS.GameManager;
using UnityEngine.Tilemaps;

namespace MG_HexGameTBS.RiverBetweenCells
{
    public static class MG_HexRiverBetweenCellsFunction
    {
        //содержит правила по которым необходимо удалять сторону реки, чтобы получить красивый путь реки!
        private static readonly Dictionary<DirectionHexPT, (DirectionHexPT, DirectionHexPT)[]> _ruleBookConnectionRemove = new Dictionary<DirectionHexPT, (DirectionHexPT, DirectionHexPT)[]>();
        private static bool _isRuleBookFilled = false;
        private static bool _randomizeSeed = true;
        private static System.Random _random = new System.Random();

        public static bool RandomizeSeed { get => _randomizeSeed; set => _randomizeSeed = value; }

        #region Публичные методы
        public static void SetSeed(int Seed)
        {
            _random = new System.Random(Seed);
        }

        public static DirectionHexPT GetClosestSidePoint(Vector3 mousePos, Vector2Int pos)
        {
            if (pos == null)
                return DirectionHexPT.None;

            DirectionHexPT result_dir = DirectionHexPT.None;

            //if ((pos == null))
            //{
            //    Debug.Log("pos= " + (pos == null));
            //}           
            //if ((pos.AdvancedRiverData.CentersOfSides == null))
            //{
            //    Debug.Log("pos.AdvancedRiverData.CentersOfSides= " + (pos.AdvancedRiverData.CentersOfSides == null));
            //}
            ////Debug.Log("pos.AdvancedRiverData= " + (pos.AdvancedRiverData));

            IReadOnlyDictionary<DirectionHexPT, Vector3> dictionarySidesPos = GetCentersOfSides(pos);

            float minDistance = 9999;
            foreach (var item in dictionarySidesPos)
            {
                DirectionHexPT dir = item.Key;
                Vector3 worldPos = item.Value;

                float distance = Vector3.Distance(mousePos, worldPos);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    result_dir = dir;
                }
            }

            return result_dir;
        }

        public static RiverBetweenCellsDirection DefineRiverDirection(Vector2Int pos, LiquidType liquidType)
        {
            return DefineRiverDirection(ExtractDirections(pos, liquidType));
        }

        public static RiverBetweenCellsDirection DefineRiverDirection(HashSet<DirectionHexPT> directions)
        {
            int count = directions.Count;
            RiverBetweenCellsDirection chosenDir = RiverBetweenCellsDirection.None;
            switch (count)
            {
                case 0:
                    chosenDir = RiverBetweenCellsDirection.None;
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
                    chosenDir = RiverBetweenCellsDirection.ABCDEF;
                    break;
                default:
                    Debug.LogError("MG_HexAdvancedRiverManager ERROR (DefineRiverDirection)!");
                    break;
            }
            return chosenDir;
        }

        public static RiverBetweenCellsDirection DefineRiverDirection(DirectionHexPT[] dirs)
        {
            return DefineRiverDirection(dirs.ToHashSet());
        }

        public static MG_HexRiverBetweenCellsType ConvertDirsToType(DirectionHexPT[] dirs, LiquidType type)
        {
            RiverBetweenCellsDirection riverDirectionCombined = DefineRiverDirection(dirs);
            var library = MG_HexRiverBetweenCellsLibrary.GetLibraryByType(type);
            MG_HexRiverBetweenCellsType riverType = library.GetRiver(riverDirectionCombined);

            return riverType;
        }

        //public RiverBetweenCellsDirection DefineAdvancedRiverDirectionByNeighbours(MG_HexCell pos)
        //{
        //    HashSet<DirectionHexPT> riverNeighbours = DefineRiverNeigbourds(pos);
        //    int count = riverNeighbours.Count;

        //    //Debug.Log(count);

        //    RiverBetweenCellsDirection chosenDir = RiverBetweenCellsDirection.None;
        //    switch (count)
        //    {
        //        case 0:
        //            chosenDir = RiverBetweenCellsDirection.None;
        //            break;
        //        case 1:
        //            chosenDir = OneSide(riverNeighbours.First());
        //            break;
        //        case 2:
        //            chosenDir = TwoSides(riverNeighbours);
        //            break;
        //        case 3:
        //            chosenDir = ThreeSides(riverNeighbours);
        //            break;
        //        case 4:
        //            chosenDir = FourSides(riverNeighbours);
        //            break;
        //        case 5:
        //            chosenDir = FiveSides(riverNeighbours);
        //            break;
        //        case 6:
        //            chosenDir = RiverBetweenCellsDirection.ABCDEF;
        //            break;
        //        default:
        //            Debug.Log("<color=red>MG_HexRiverBetweenCellsFunction ERROR (DefineRiverType)!</color>");
        //            break;
        //    }

        //    return chosenDir;
        //}


        //public static bool ContainsDirection(Vector2Int pos, RiverBetweenCellsDirection RiverBetweenCellsDirection)
        //{      
        //    if (MG_GameManager.GlobalHexMap.RiversBetweenCells.ContainsKey(pos))
        //    {
        //        RiverBetweenCellsDirection advancedDirection = MG_GameManager.GlobalHexMap.RiversBetweenCells[pos].GetDirection();

        //        var dir = ExtractDirections(RiverBetweenCellsDirection);

        //        return ExtractDirections(RiverBetweenCellsDirection).Contains(RiverBetweenCellsDirection);
        //    }

        //    return RiverBetweenCellsDirection == RiverBetweenCellsDirection.None;
        //}

        public static HashSet<DirectionHexPT> ExtractDirections(Vector2Int pos, LiquidType liquidType)
        {
            if (liquidType == LiquidType.None)
            {
                var riverBetweenCellsLayers_Directions = MG_GameManager.GlobalHexMap.RiverBetweenCellsLayers_Directions_UNSAFE;

                if (riverBetweenCellsLayers_Directions.ContainsKey(pos))
                {
                    return ExtractDirections(riverBetweenCellsLayers_Directions[pos]);
                }
            }
            else
            {
                if (MG_GameManager.GlobalHexMap.HasAnyRiverBetweenCells(pos, liquidType))
                {
                    RiverBetweenCellsDirection dir = MG_GameManager.GlobalHexMap.GetRiverBetweenCellsDirection(pos, liquidType);
                    return ExtractDirections(dir);
                }
            }

            return new HashSet<DirectionHexPT>();
        }

        public static HashSet<DirectionHexPT> ExtractDirections(RiverBetweenCellsDirection RiverBetweenCellsDirection)
        {
            switch (RiverBetweenCellsDirection)
            {
                case RiverBetweenCellsDirection.None:
                    return new HashSet<DirectionHexPT>();
                case RiverBetweenCellsDirection.A:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE };
                case RiverBetweenCellsDirection.B:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E };

                case RiverBetweenCellsDirection.C:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE };

                case RiverBetweenCellsDirection.D:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW };

                case RiverBetweenCellsDirection.E:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.W };

                case RiverBetweenCellsDirection.F:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NW };

                case RiverBetweenCellsDirection.AB:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E };

                case RiverBetweenCellsDirection.AC:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE };

                case RiverBetweenCellsDirection.AD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW };

                case RiverBetweenCellsDirection.AE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.W };

                case RiverBetweenCellsDirection.AF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.BC:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE };

                case RiverBetweenCellsDirection.BD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW };

                case RiverBetweenCellsDirection.BE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.W };

                case RiverBetweenCellsDirection.BF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.CD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW };

                case RiverBetweenCellsDirection.CE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.W };

                case RiverBetweenCellsDirection.CF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.DE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW, DirectionHexPT.W };

                case RiverBetweenCellsDirection.DF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.EF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.W, DirectionHexPT.NW };



                case RiverBetweenCellsDirection.ABC:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE };

                case RiverBetweenCellsDirection.ABD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW };

                case RiverBetweenCellsDirection.ABE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.W };

                case RiverBetweenCellsDirection.ABF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.ACD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW };

                case RiverBetweenCellsDirection.ACE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.W };

                case RiverBetweenCellsDirection.ACF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.ADE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW, DirectionHexPT.W };

                case RiverBetweenCellsDirection.ADF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.AEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.BCD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW };

                case RiverBetweenCellsDirection.BCE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W };

                case RiverBetweenCellsDirection.BCF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.BDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W };

                case RiverBetweenCellsDirection.BDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.BEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.CDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };

                case RiverBetweenCellsDirection.CDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.CEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.DEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };


                case RiverBetweenCellsDirection.CDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.BDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.BCEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.BCDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.BCDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };

                case RiverBetweenCellsDirection.ADEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.ACEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.ACDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.ACDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };

                case RiverBetweenCellsDirection.ABEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.ABDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.ABDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W };

                case RiverBetweenCellsDirection.ABCF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.ABCE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W };

                case RiverBetweenCellsDirection.ABCD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW };



                case RiverBetweenCellsDirection.BCDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.ACDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.ABDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.ABCEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.ABCDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case RiverBetweenCellsDirection.ABCDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };



                case RiverBetweenCellsDirection.ABCDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                default:
                    return new HashSet<DirectionHexPT>();
            }
            //result.Add(DirectionHexPT.NE);
        }

        public static Vector3 GetRealPosOfDirCell(DirectionHexPT chosenDir, Vector2Int pos)
        {
            IReadOnlyDictionary<DirectionHexPT, Vector3> dictionarySidesPos = GetCentersOfSides(pos);

            Vector3 result;
            if (dictionarySidesPos.TryGetValue(chosenDir, out result))
            {
                return result;
            }
            else
            {
                Debug.LogError("MG_HexRiverBetweenCellsFunction GetRealPosOfDirCell(): ОШИБКА! ВИДИМО СПРАВОЧНИК НЕ ДО КОНЦА ЗАПОЛНЕН!");
                return new Vector3(0, 0, 0);
            }
        }

        public static List<DirectionHexPT> GenerateCircle(DirectionHexPT chosenStarterDir, DirectionHexPT targetDir)
        {
            if (DirectionHexPT.None.Equals(chosenStarterDir) || DirectionHexPT.None.Equals(targetDir))
            {
                Debug.LogError("MG_HexRiverBetweenCellsFunction GenerateCircle: ERROR!  DirectionHexPT.None");
                return new List<DirectionHexPT>() { DirectionHexPT.E };
            }

            DirectionHexPT[] forwardDirs = new DirectionHexPT[]
            {
                DirectionHexPT.NE,
                DirectionHexPT.E,
                DirectionHexPT.SE,
                DirectionHexPT.SW,
                DirectionHexPT.W,
                DirectionHexPT.NW
            };

            DirectionHexPT[] backwardDirs = new DirectionHexPT[]
            {
                DirectionHexPT.NW,
                DirectionHexPT.W,
                DirectionHexPT.SW,
                DirectionHexPT.SE,
                DirectionHexPT.E,
                DirectionHexPT.NE
            };

            (List<DirectionHexPT>, List<DirectionHexPT>) results = (new List<DirectionHexPT>() { chosenStarterDir }, new List<DirectionHexPT>() { chosenStarterDir });

            for (int i = 0; i < 2; i++)
            {
                List<DirectionHexPT> resultsList = i == 0 ? results.Item1 : results.Item2;
                DirectionHexPT[] chosenDirsArray = i == 0 ? forwardDirs : backwardDirs;

                DirectionHexPT currentDir = chosenStarterDir;
                bool isStarted = false;
                while (currentDir.Equals(targetDir) == false)
                {
                    for (int ii = 0; ii < chosenDirsArray.Length; ii++)
                    {
                        DirectionHexPT dir = chosenDirsArray[ii];
                        currentDir = dir;
                        if (isStarted)
                        {
                            resultsList.Add(dir);
                            if (currentDir.Equals(targetDir))
                                break;
                        }
                        else
                        {
                            if (dir.Equals(chosenStarterDir))
                            {
                                isStarted = true;
                            }
                        }
                    }
                }
            }

            int count_1 = results.Item1.Count;
            int count_2 = results.Item2.Count;

      
            if (count_1 == count_2)
                return _random.Next(0, 100) < 50 ? results.Item1 : results.Item2;//Со случайной стороны
            else
                return count_1 <= count_2 ? results.Item1 : results.Item2;
        }

        public static bool IsInRuleBook(DirectionHexPT dirBetween, DirectionHexPT dirN_1, DirectionHexPT dirN_2)
        {
            if (_isRuleBookFilled == false)
                FillRuleBookConnection();

            (DirectionHexPT, DirectionHexPT)[] arrayOfConnection;

            if (_ruleBookConnectionRemove.TryGetValue(dirBetween, out arrayOfConnection))
            {
                foreach (var connection in arrayOfConnection)
                {
                    if (connection.Item1.Equals(dirN_1) && connection.Item2.Equals(dirN_2)) return true;
                    if (connection.Item1.Equals(dirN_2) && connection.Item2.Equals(dirN_1)) return true;
                }
                return false;
            }
            else
            {
                Debug.LogError("MG_HexRiverBetweenCellsFunction IsInRuleBook: ERROR! Справочник не заполнен до конца! Либо None, который не должен быть! dirBetween= " + dirBetween);
                return false;
            }
        }

        public static Dictionary<DirectionHexPT, Vector3> GetCentersOfSides(Vector2Int pos)
        {
            Dictionary<DirectionHexPT, Vector3> centersOfSides = new Dictionary<DirectionHexPT, Vector3>();

            Tilemap tileMap = MG_GameManager.GlobalHexMap.TileMap;
            Vector3 posCenter = MG_GameManager.GlobalHexMap.CellPosToWorld(pos);//Центральная клетка

            int x = pos.x;
            int y = pos.y;

            //--Находим глобальную позицию хекс клеток соседей
            Vector3 posN_1;//Сосед по направлению: DirectionHexPT.NE
            Vector3 posN_2;//Сосед по направлению: DirectionHexPT.E
            Vector3 posN_3;//Сосед по направлению: DirectionHexPT.SE
            Vector3 posN_4;//Сосед по направлению: DirectionHexPT.SW
            Vector3 posN_5;//Сосед по направлению: DirectionHexPT.W
            Vector3 posN_6;//Сосед по направлению: DirectionHexPT.NW

            bool isEvenRow = MG_GameManager.GlobalHexMap.IsCellEvenRow(pos);
            if (isEvenRow)
            {
                posN_1 = tileMap.CellToWorld(new Vector3Int(x, y + 1, 0));//Сосед по направлению: DirectionHexPT.NE
                posN_2 = tileMap.CellToWorld(new Vector3Int(x + 1, y, 0));//Сосед по направлению: DirectionHexPT.E
                posN_3 = tileMap.CellToWorld(new Vector3Int(x, y - 1, 0));//Сосед по направлению: DirectionHexPT.SE
                posN_4 = tileMap.CellToWorld(new Vector3Int(x - 1, y - 1, 0));//Сосед по направлению: DirectionHexPT.SW
                posN_5 = tileMap.CellToWorld(new Vector3Int(x - 1, y, 0));//Сосед по направлению: DirectionHexPT.W
                posN_6 = tileMap.CellToWorld(new Vector3Int(x - 1, y + 1, 0));//Сосед по направлению: DirectionHexPT.NW
            }
            else
            {
                posN_1 = tileMap.CellToWorld(new Vector3Int(x + 1, y + 1, 0));//Сосед по направлению: DirectionHexPT.NE
                posN_2 = tileMap.CellToWorld(new Vector3Int(x + 1, y, 0));//Сосед по направлению: DirectionHexPT.E
                posN_3 = tileMap.CellToWorld(new Vector3Int(x + 1, y - 1, 0));//Сосед по направлению: DirectionHexPT.SE
                posN_4 = tileMap.CellToWorld(new Vector3Int(x, y - 1, 0));//Сосед по направлению: DirectionHexPT.SW
                posN_5 = tileMap.CellToWorld(new Vector3Int(x - 1, y, 0));//Сосед по направлению: DirectionHexPT.W
                posN_6 = tileMap.CellToWorld(new Vector3Int(x, y + 1, 0));//Сосед по направлению: DirectionHexPT.NW
            }
            //--Находим глобальную позицию центров (сторон) хекс клеток соседей
            Vector3 pos_NE = (posCenter + posN_1) / 2;//Позиция на ребре по направлению: DirectionHexPT.NE
            Vector3 pos_E = (posCenter + posN_2) / 2;//Позиция на ребре по направлению: DirectionHexPT.E
            Vector3 pos_SE = (posCenter + posN_3) / 2;//Позиция на ребре по направлению: DirectionHexPT.SE
            Vector3 pos_SW = (posCenter + posN_4) / 2;//Позиция на ребре по направлению: DirectionHexPT.SW
            Vector3 pos_W = (posCenter + posN_5) / 2;//Позиция на ребре по направлению: DirectionHexPT.W
            Vector3 pos_NW = (posCenter + posN_6) / 2;//Позиция на ребре по направлению: DirectionHexPT.NW

            //--Добавляем данные в справочник
            centersOfSides.Add(DirectionHexPT.NE, pos_NE);
            centersOfSides.Add(DirectionHexPT.E, pos_E);
            centersOfSides.Add(DirectionHexPT.SE, pos_SE);
            centersOfSides.Add(DirectionHexPT.SW, pos_SW);
            centersOfSides.Add(DirectionHexPT.W, pos_W);
            centersOfSides.Add(DirectionHexPT.NW, pos_NW);

            return centersOfSides;
        }
        #endregion Публичные методы

        #region Личные методы
        private static RiverBetweenCellsDirection OneSide(DirectionHexPT side)
        {
            switch (side)
            {
                case DirectionHexPT.NE:
                    //A
                    return RiverBetweenCellsDirection.A;
                case DirectionHexPT.E:
                    //B
                    return RiverBetweenCellsDirection.B;
                case DirectionHexPT.SE:
                    //C
                    return RiverBetweenCellsDirection.C;
                case DirectionHexPT.SW:
                    //D
                    return RiverBetweenCellsDirection.D;
                case DirectionHexPT.W:
                    //E
                    return RiverBetweenCellsDirection.E;
                case DirectionHexPT.NW:
                    //F
                    return RiverBetweenCellsDirection.F;
                default:
                    Debug.Log("<color=red>MG_HexRiverBetweenCellsFunction ERROR (OneSide)!</color>");
                    return RiverBetweenCellsDirection.None;
            }
        }

        private static RiverBetweenCellsDirection TwoSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<RiverBetweenCellsDirection> rivers = new HashSet<RiverBetweenCellsDirection>();
            foreach (var side in listOfSides)
            {
                RiverBetweenCellsDirection border = OneSide(side);
                rivers.Add(border);
            }

            RiverBetweenCellsDirection result = RiverBetweenCellsDirection.None;

            //----------A + (X)
            if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.B))
                result = RiverBetweenCellsDirection.AB;
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.C))
                result = RiverBetweenCellsDirection.AC;
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.D))
                result = RiverBetweenCellsDirection.AD;
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.E))
                result = RiverBetweenCellsDirection.AE;
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.AF;

            //----------B + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.C))
                result = RiverBetweenCellsDirection.BC;
            else if (rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.D))
                result = RiverBetweenCellsDirection.BD;
            else if (rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.E))
                result = RiverBetweenCellsDirection.BE;
            else if (rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.BF;

            //----------C + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.D))
                result = RiverBetweenCellsDirection.CD;
            else if (rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.E))
                result = RiverBetweenCellsDirection.CE;
            else if (rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.CF;

            //----------D + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.D) && rivers.Contains(RiverBetweenCellsDirection.E))
                result = RiverBetweenCellsDirection.DE;
            else if (rivers.Contains(RiverBetweenCellsDirection.D) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.DF;

            //----------F + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.E) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.EF;

            //----------ERROR!
            else
                Debug.Log("<color=red>MG_HexRiverBetweenCellsFunction ERROR (TwoSides)</color>");

            return result;
        }

        private static RiverBetweenCellsDirection ThreeSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<RiverBetweenCellsDirection> rivers = new HashSet<RiverBetweenCellsDirection>();
            foreach (var side in listOfSides)
            {
                RiverBetweenCellsDirection border = OneSide(side);
                rivers.Add(border);
            }

            RiverBetweenCellsDirection result = RiverBetweenCellsDirection.None;

            //----------A + B + (X)
            if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.C))
                result = RiverBetweenCellsDirection.ABC;
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.D))
                result = RiverBetweenCellsDirection.ABD;
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.E))
                result = RiverBetweenCellsDirection.ABE;
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.ABF;

            //----------A + C + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.D))
                result = RiverBetweenCellsDirection.ACD;
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.E))
                result = RiverBetweenCellsDirection.ACE;
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.ACF;

            //----------A + D + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.D) && rivers.Contains(RiverBetweenCellsDirection.E))
                result = RiverBetweenCellsDirection.ADE;
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.D) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.ADF;

            //----------A + E + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.E) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.AEF;

            //----------B + C + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.D))
                result = RiverBetweenCellsDirection.BCD;
            else if (rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.E))
                result = RiverBetweenCellsDirection.BCE;
            else if (rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.BCF;

            //----------B + D + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.D) && rivers.Contains(RiverBetweenCellsDirection.E))
                result = RiverBetweenCellsDirection.BDE;
            else if (rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.D) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.BDF;

            //----------B + E + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.E) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.BEF;

            //----------C + D + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.D) && rivers.Contains(RiverBetweenCellsDirection.E))
                result = RiverBetweenCellsDirection.CDE;
            else if (rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.D) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.CDF;

            //----------C + E + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.E) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.CEF;

            //----------D + E + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.D) && rivers.Contains(RiverBetweenCellsDirection.E) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.DEF;

            //----------ERROR!
            else
                Debug.Log("<color=red>MG_HexRiverBetweenCellsFunction ERROR (ThreeSides)</color>");

            return result;
        }

        private static RiverBetweenCellsDirection FourSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<RiverBetweenCellsDirection> rivers = new HashSet<RiverBetweenCellsDirection>();
            foreach (var side in listOfSides)
            {
                RiverBetweenCellsDirection border = OneSide(side);
                rivers.Add(border);
            }

            RiverBetweenCellsDirection result = RiverBetweenCellsDirection.None;

            //----------A + B + C + (X)
            if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.D))
                result = RiverBetweenCellsDirection.ABCD;
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.E))
                result = RiverBetweenCellsDirection.ABCE;
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.ABCF;

            //----------A + B + D + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.D) && rivers.Contains(RiverBetweenCellsDirection.E))
                result = RiverBetweenCellsDirection.ABDE;
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.D) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.ABDF;

            //----------A + B + E + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.E) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.ABEF;

            //----------A + C + D + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.D) && rivers.Contains(RiverBetweenCellsDirection.E))
                result = RiverBetweenCellsDirection.ACDE;
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.D) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.ACDF;

            //----------A + C + E + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.E) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.ACEF;

            //----------A + D + E + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.A) && rivers.Contains(RiverBetweenCellsDirection.D) && rivers.Contains(RiverBetweenCellsDirection.E) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.ADEF;

            //----------B + C + D + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.D) && rivers.Contains(RiverBetweenCellsDirection.E))
                result = RiverBetweenCellsDirection.BCDE;
            else if (rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.D) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.BCDF;

            //----------B + C + E + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.E) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.BCEF;

            //----------B + D + E + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.B) && rivers.Contains(RiverBetweenCellsDirection.D) && rivers.Contains(RiverBetweenCellsDirection.E) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.BDEF;

            //----------C + D + E + (X)
            else if (rivers.Contains(RiverBetweenCellsDirection.C) && rivers.Contains(RiverBetweenCellsDirection.D) && rivers.Contains(RiverBetweenCellsDirection.E) && rivers.Contains(RiverBetweenCellsDirection.F))
                result = RiverBetweenCellsDirection.CDEF;

            //----------ERROR!
            else
                Debug.Log("<color=red>MG_HexRiverBetweenCellsFunction ERROR (FourSides)</color>");

            return result;
        }

        private static RiverBetweenCellsDirection FiveSides(HashSet<DirectionHexPT> listOfSides)
        {
            RiverBetweenCellsDirection result = RiverBetweenCellsDirection.None;
            HashSet<RiverBetweenCellsDirection> rivers = new HashSet<RiverBetweenCellsDirection>();

            foreach (var side in listOfSides)
            {
                RiverBetweenCellsDirection border = OneSide(side);
                rivers.Add(border);
            }

            if (//----------A + B + C + D + (X) variant 1
                rivers.Contains(RiverBetweenCellsDirection.A)
                && rivers.Contains(RiverBetweenCellsDirection.B)
                && rivers.Contains(RiverBetweenCellsDirection.C)
                && rivers.Contains(RiverBetweenCellsDirection.D)
                && rivers.Contains(RiverBetweenCellsDirection.E)
                )
                result = RiverBetweenCellsDirection.ABCDE;

            else if
                (//----------A + B + C + D + (X) variant 2
                rivers.Contains(RiverBetweenCellsDirection.A)
                && rivers.Contains(RiverBetweenCellsDirection.B)
                && rivers.Contains(RiverBetweenCellsDirection.C)
                && rivers.Contains(RiverBetweenCellsDirection.D)
                && rivers.Contains(RiverBetweenCellsDirection.F)
                )
                result = RiverBetweenCellsDirection.ABCDF;

            else if
                (//----------A + B + C + E +(X)
                rivers.Contains(RiverBetweenCellsDirection.A)
                && rivers.Contains(RiverBetweenCellsDirection.B)
                && rivers.Contains(RiverBetweenCellsDirection.C)
                && rivers.Contains(RiverBetweenCellsDirection.E)
                && rivers.Contains(RiverBetweenCellsDirection.F)
                )
                result = RiverBetweenCellsDirection.ABCEF;

            else if
                (//----------A + B + D + E +(X)
                rivers.Contains(RiverBetweenCellsDirection.A)
                && rivers.Contains(RiverBetweenCellsDirection.B)
                && rivers.Contains(RiverBetweenCellsDirection.D)
                && rivers.Contains(RiverBetweenCellsDirection.E)
                && rivers.Contains(RiverBetweenCellsDirection.F)
                )
                result = RiverBetweenCellsDirection.ABDEF;

            else if
                (//----------A + C + D + E +(X)
                rivers.Contains(RiverBetweenCellsDirection.A)
                && rivers.Contains(RiverBetweenCellsDirection.C)
                && rivers.Contains(RiverBetweenCellsDirection.D)
                && rivers.Contains(RiverBetweenCellsDirection.E)
                && rivers.Contains(RiverBetweenCellsDirection.F)
                )
                result = RiverBetweenCellsDirection.ACDEF;

            else if
                (//----------B + C + D + E +(X)
                rivers.Contains(RiverBetweenCellsDirection.B)
                && rivers.Contains(RiverBetweenCellsDirection.C)
                && rivers.Contains(RiverBetweenCellsDirection.D)
                && rivers.Contains(RiverBetweenCellsDirection.E)
                && rivers.Contains(RiverBetweenCellsDirection.F)
                )
                result = RiverBetweenCellsDirection.BCDEF;
            else //----------ERROR!
                Debug.Log("<color=red>MG_HexRiverBetweenCellsFunction ERROR (FiveSides)</color>");

            return result;
        }

        private static void FillRuleBookConnection()
        {
            (DirectionHexPT, DirectionHexPT)[] arrayOfConnection;

            arrayOfConnection = new (DirectionHexPT, DirectionHexPT)[2] { (DirectionHexPT.NE, DirectionHexPT.NW), (DirectionHexPT.SE, DirectionHexPT.SW) };
            _ruleBookConnectionRemove.Add(DirectionHexPT.E, arrayOfConnection);

            arrayOfConnection = new (DirectionHexPT, DirectionHexPT)[2] { (DirectionHexPT.NW, DirectionHexPT.W), (DirectionHexPT.E, DirectionHexPT.SE) };
            _ruleBookConnectionRemove.Add(DirectionHexPT.NE, arrayOfConnection);

            arrayOfConnection = new (DirectionHexPT, DirectionHexPT)[2] { (DirectionHexPT.SW, DirectionHexPT.W), (DirectionHexPT.E, DirectionHexPT.NE) };
            _ruleBookConnectionRemove.Add(DirectionHexPT.NW, arrayOfConnection);

            arrayOfConnection = new (DirectionHexPT, DirectionHexPT)[2] { (DirectionHexPT.SW, DirectionHexPT.W), (DirectionHexPT.NE, DirectionHexPT.E) };
            _ruleBookConnectionRemove.Add(DirectionHexPT.SE, arrayOfConnection);

            arrayOfConnection = new (DirectionHexPT, DirectionHexPT)[2] { (DirectionHexPT.NW, DirectionHexPT.W), (DirectionHexPT.SE, DirectionHexPT.E) };
            _ruleBookConnectionRemove.Add(DirectionHexPT.SW, arrayOfConnection);

            arrayOfConnection = new (DirectionHexPT, DirectionHexPT)[2] { (DirectionHexPT.NE, DirectionHexPT.NW), (DirectionHexPT.SE, DirectionHexPT.SW) };
            _ruleBookConnectionRemove.Add(DirectionHexPT.W, arrayOfConnection);

            _isRuleBookFilled = true;
        }
        #endregion Личные методы
    }
}