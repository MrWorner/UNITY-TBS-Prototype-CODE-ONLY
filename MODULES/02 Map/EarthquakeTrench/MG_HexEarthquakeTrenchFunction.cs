using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityRandom = UnityEngine.Random;

namespace MG_HexGameTBS.EarthquakeTrench
{
    public class MG_HexEarthquakeTrenchFunction : MonoBehaviour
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
            //if ((pos.AdvancedEarthquakeTrenchData.CentersOfSides == null))
            //{
            //    Debug.Log("pos.AdvancedEarthquakeTrenchData.CentersOfSides= " + (pos.AdvancedEarthquakeTrenchData.CentersOfSides == null));
            //}
            ////Debug.Log("pos.AdvancedEarthquakeTrenchData= " + (pos.AdvancedEarthquakeTrenchData));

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

        public static EarthquakeTrenchDirection DefineEarthquakeTrenchDirection(Vector2Int pos)
        {
            return DefineEarthquakeTrenchDirection(ExtractDirections(pos));
        }

        public static EarthquakeTrenchDirection DefineEarthquakeTrenchDirection(HashSet<DirectionHexPT> directions)
        {
            int count = directions.Count;
            EarthquakeTrenchDirection chosenDir = EarthquakeTrenchDirection.None;
            switch (count)
            {
                case 0:
                    chosenDir = EarthquakeTrenchDirection.None;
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
                    chosenDir = EarthquakeTrenchDirection.ABCDEF;
                    break;
                default:
                    Debug.LogError("MG_HexAdvancedEarthquakeTrenchManager ERROR (DefineEarthquakeTrenchDirection)!");
                    break;
            }
            return chosenDir;
        }

        public static EarthquakeTrenchDirection DefineEarthquakeTrenchDirection(DirectionHexPT[] dirs)
        {
            return DefineEarthquakeTrenchDirection(dirs.ToHashSet());
        }

        public static MG_HexEarthquakeTrenchType ConvertDirsToType(DirectionHexPT[] dirs)
        {
            EarthquakeTrenchDirection EarthquakeTrenchDirectionCombined = DefineEarthquakeTrenchDirection(dirs);
            MG_HexEarthquakeTrenchType EarthquakeTrenchType = MG_HexEarthquakeTrenchLibrary.GetItem(EarthquakeTrenchDirectionCombined);

            return EarthquakeTrenchType;
        }

        public static HashSet<DirectionHexPT> ExtractDirections(Vector2Int pos)
        {

            var EarthquakeTrenchDictionary = MG_GameManager.GlobalHexMap.EarthquakeTrench_UNSAFE;

            if (EarthquakeTrenchDictionary.ContainsKey(pos))
            {
                return ExtractDirections(EarthquakeTrenchDictionary[pos].GetDirection());
            }

            return new HashSet<DirectionHexPT>();
        }

        public static HashSet<DirectionHexPT> ExtractDirections(EarthquakeTrenchDirection EarthquakeTrenchDirection)
        {
            switch (EarthquakeTrenchDirection)
            {
                case EarthquakeTrenchDirection.None:
                    return new HashSet<DirectionHexPT>();
                case EarthquakeTrenchDirection.A:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE };
                case EarthquakeTrenchDirection.B:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E };

                case EarthquakeTrenchDirection.C:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE };

                case EarthquakeTrenchDirection.D:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW };

                case EarthquakeTrenchDirection.E:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.W };

                case EarthquakeTrenchDirection.F:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NW };

                case EarthquakeTrenchDirection.AB:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E };

                case EarthquakeTrenchDirection.AC:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE };

                case EarthquakeTrenchDirection.AD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW };

                case EarthquakeTrenchDirection.AE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.W };

                case EarthquakeTrenchDirection.AF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.BC:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE };

                case EarthquakeTrenchDirection.BD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW };

                case EarthquakeTrenchDirection.BE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.W };

                case EarthquakeTrenchDirection.BF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.CD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW };

                case EarthquakeTrenchDirection.CE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.W };

                case EarthquakeTrenchDirection.CF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.DE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW, DirectionHexPT.W };

                case EarthquakeTrenchDirection.DF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.EF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.W, DirectionHexPT.NW };



                case EarthquakeTrenchDirection.ABC:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE };

                case EarthquakeTrenchDirection.ABD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW };

                case EarthquakeTrenchDirection.ABE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.W };

                case EarthquakeTrenchDirection.ABF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.ACD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW };

                case EarthquakeTrenchDirection.ACE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.W };

                case EarthquakeTrenchDirection.ACF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.ADE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW, DirectionHexPT.W };

                case EarthquakeTrenchDirection.ADF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.AEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.W, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.BCD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW };

                case EarthquakeTrenchDirection.BCE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W };

                case EarthquakeTrenchDirection.BCF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.BDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W };

                case EarthquakeTrenchDirection.BDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.BEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.W, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.CDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };

                case EarthquakeTrenchDirection.CDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.CEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.DEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };


                case EarthquakeTrenchDirection.CDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.BDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.BCEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.BCDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.BCDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };

                case EarthquakeTrenchDirection.ADEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.ACEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.ACDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.ACDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };

                case EarthquakeTrenchDirection.ABEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.W, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.ABDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.ABDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W };

                case EarthquakeTrenchDirection.ABCF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.ABCE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W };

                case EarthquakeTrenchDirection.ABCD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW };



                case EarthquakeTrenchDirection.BCDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.ACDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.ABDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.ABCEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.ABCDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case EarthquakeTrenchDirection.ABCDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };



                case EarthquakeTrenchDirection.ABCDEF:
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
                Debug.LogError("MG_HexEarthquakeTrenchFunction GetRealPosOfDirCell(): ОШИБКА! ВИДИМО СПРАВОЧНИК НЕ ДО КОНЦА ЗАПОЛНЕН!");
                return new Vector3(0, 0, 0);
            }
        }

        public static List<DirectionHexPT> GenerateCircle(DirectionHexPT chosenStarterDir, DirectionHexPT targetDir)
        {
            if (DirectionHexPT.None.Equals(chosenStarterDir) || DirectionHexPT.None.Equals(targetDir))
            {
                Debug.LogError("MG_HexEarthquakeTrenchFunction GenerateCircle: ERROR!  DirectionHexPT.None");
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
                Debug.LogError("MG_HexEarthquakeTrenchFunction IsInRuleBook: ERROR! Справочник не заполнен до конца! Либо None, который не должен быть! dirBetween= " + dirBetween);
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
        private static EarthquakeTrenchDirection OneSide(DirectionHexPT side)
        {
            switch (side)
            {
                case DirectionHexPT.NE:
                    //A
                    return EarthquakeTrenchDirection.A;
                case DirectionHexPT.E:
                    //B
                    return EarthquakeTrenchDirection.B;
                case DirectionHexPT.SE:
                    //C
                    return EarthquakeTrenchDirection.C;
                case DirectionHexPT.SW:
                    //D
                    return EarthquakeTrenchDirection.D;
                case DirectionHexPT.W:
                    //E
                    return EarthquakeTrenchDirection.E;
                case DirectionHexPT.NW:
                    //F
                    return EarthquakeTrenchDirection.F;
                default:
                    Debug.Log("<color=red>MG_HexEarthquakeTrenchFunction ERROR (OneSide)!</color>");
                    return EarthquakeTrenchDirection.None;
            }
        }

        private static EarthquakeTrenchDirection TwoSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<EarthquakeTrenchDirection> EarthquakeTrenchs = new HashSet<EarthquakeTrenchDirection>();
            foreach (var side in listOfSides)
            {
                EarthquakeTrenchDirection border = OneSide(side);
                EarthquakeTrenchs.Add(border);
            }

            EarthquakeTrenchDirection result = EarthquakeTrenchDirection.None;

            //----------A + (X)
            if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B))
                result = EarthquakeTrenchDirection.AB;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C))
                result = EarthquakeTrenchDirection.AC;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D))
                result = EarthquakeTrenchDirection.AD;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E))
                result = EarthquakeTrenchDirection.AE;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.AF;

            //----------B + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C))
                result = EarthquakeTrenchDirection.BC;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D))
                result = EarthquakeTrenchDirection.BD;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E))
                result = EarthquakeTrenchDirection.BE;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.BF;

            //----------C + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D))
                result = EarthquakeTrenchDirection.CD;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E))
                result = EarthquakeTrenchDirection.CE;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.CF;

            //----------D + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E))
                result = EarthquakeTrenchDirection.DE;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.DF;

            //----------F + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.EF;

            //----------ERROR!
            else
                Debug.Log("<color=red>MG_HexEarthquakeTrenchFunction ERROR (TwoSides)</color>");

            return result;
        }

        private static EarthquakeTrenchDirection ThreeSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<EarthquakeTrenchDirection> EarthquakeTrenchs = new HashSet<EarthquakeTrenchDirection>();
            foreach (var side in listOfSides)
            {
                EarthquakeTrenchDirection border = OneSide(side);
                EarthquakeTrenchs.Add(border);
            }

            EarthquakeTrenchDirection result = EarthquakeTrenchDirection.None;

            //----------A + B + (X)
            if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C))
                result = EarthquakeTrenchDirection.ABC;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D))
                result = EarthquakeTrenchDirection.ABD;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E))
                result = EarthquakeTrenchDirection.ABE;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.ABF;

            //----------A + C + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D))
                result = EarthquakeTrenchDirection.ACD;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E))
                result = EarthquakeTrenchDirection.ACE;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.ACF;

            //----------A + D + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E))
                result = EarthquakeTrenchDirection.ADE;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.ADF;

            //----------A + E + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.AEF;

            //----------B + C + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D))
                result = EarthquakeTrenchDirection.BCD;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E))
                result = EarthquakeTrenchDirection.BCE;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.BCF;

            //----------B + D + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E))
                result = EarthquakeTrenchDirection.BDE;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.BDF;

            //----------B + E + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.BEF;

            //----------C + D + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E))
                result = EarthquakeTrenchDirection.CDE;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.CDF;

            //----------C + E + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.CEF;

            //----------D + E + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.DEF;

            //----------ERROR!
            else
                Debug.Log("<color=red>MG_HexEarthquakeTrenchFunction ERROR (ThreeSides)</color>");

            return result;
        }

        private static EarthquakeTrenchDirection FourSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<EarthquakeTrenchDirection> EarthquakeTrenchs = new HashSet<EarthquakeTrenchDirection>();
            foreach (var side in listOfSides)
            {
                EarthquakeTrenchDirection border = OneSide(side);
                EarthquakeTrenchs.Add(border);
            }

            EarthquakeTrenchDirection result = EarthquakeTrenchDirection.None;

            //----------A + B + C + (X)
            if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D))
                result = EarthquakeTrenchDirection.ABCD;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E))
                result = EarthquakeTrenchDirection.ABCE;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.ABCF;

            //----------A + B + D + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E))
                result = EarthquakeTrenchDirection.ABDE;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.ABDF;

            //----------A + B + E + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.ABEF;

            //----------A + C + D + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E))
                result = EarthquakeTrenchDirection.ACDE;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.ACDF;

            //----------A + C + E + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.ACEF;

            //----------A + D + E + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.ADEF;

            //----------B + C + D + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E))
                result = EarthquakeTrenchDirection.BCDE;
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.BCDF;

            //----------B + C + E + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.BCEF;

            //----------B + D + E + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.BDEF;

            //----------C + D + E + (X)
            else if (EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E) && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F))
                result = EarthquakeTrenchDirection.CDEF;

            //----------ERROR!
            else
                Debug.Log("<color=red>MG_HexEarthquakeTrenchFunction ERROR (FourSides)</color>");

            return result;
        }

        private static EarthquakeTrenchDirection FiveSides(HashSet<DirectionHexPT> listOfSides)
        {
            EarthquakeTrenchDirection result = EarthquakeTrenchDirection.None;
            HashSet<EarthquakeTrenchDirection> EarthquakeTrenchs = new HashSet<EarthquakeTrenchDirection>();

            foreach (var side in listOfSides)
            {
                EarthquakeTrenchDirection border = OneSide(side);
                EarthquakeTrenchs.Add(border);
            }

            if (//----------A + B + C + D + (X) variant 1
                EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E)
                )
                result = EarthquakeTrenchDirection.ABCDE;

            else if
                (//----------A + B + C + D + (X) variant 2
                EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F)
                )
                result = EarthquakeTrenchDirection.ABCDF;

            else if
                (//----------A + B + C + E +(X)
                EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F)
                )
                result = EarthquakeTrenchDirection.ABCEF;

            else if
                (//----------A + B + D + E +(X)
                EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F)
                )
                result = EarthquakeTrenchDirection.ABDEF;

            else if
                (//----------A + C + D + E +(X)
                EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.A)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F)
                )
                result = EarthquakeTrenchDirection.ACDEF;

            else if
                (//----------B + C + D + E +(X)
                EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.B)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.C)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.D)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.E)
                && EarthquakeTrenchs.Contains(EarthquakeTrenchDirection.F)
                )
                result = EarthquakeTrenchDirection.BCDEF;
            else //----------ERROR!
                Debug.Log("<color=red>MG_HexEarthquakeTrenchFunction ERROR (FiveSides)</color>");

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