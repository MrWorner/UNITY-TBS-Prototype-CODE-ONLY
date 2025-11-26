using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityRandom = UnityEngine.Random;

namespace MG_HexGameTBS.Cliffs
{
    public class MG_HexCliffsFunction : MonoBehaviour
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
            //if ((pos.AdvancedCliffsData.CentersOfSides == null))
            //{
            //    Debug.Log("pos.AdvancedCliffsData.CentersOfSides= " + (pos.AdvancedCliffsData.CentersOfSides == null));
            //}
            ////Debug.Log("pos.AdvancedCliffsData= " + (pos.AdvancedCliffsData));

            IReadOnlyDictionary<DirectionHexPT, Vector3> dictionarySidesPos = GetSidesPos(pos);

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

        public static CliffsDirection DefineCliffsDirection(Vector2Int pos)
        {
            return DefineCliffsDirection(ExtractDirections(pos));
        }

        public static CliffsDirection DefineCliffsDirection(HashSet<DirectionHexPT> directions)
        {
            int count = directions.Count;
            CliffsDirection chosenDir = CliffsDirection.None;
            switch (count)
            {
                case 0:
                    chosenDir = CliffsDirection.None;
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
                    chosenDir = CliffsDirection.ABCDEF;
                    break;
                default:
                    Debug.LogError("MG_HexAdvancedCliffsManager ERROR (DefineCliffsDirection)!");
                    break;
            }
            return chosenDir;
        }

        public static CliffsDirection DefineCliffsDirection(DirectionHexPT[] dirs)
        {
            return DefineCliffsDirection(dirs.ToHashSet());
        }

        public static MG_HexCliffsType ConvertDirsToType(DirectionHexPT[] dirs)
        {
            CliffsDirection cliffsDirectionCombined = DefineCliffsDirection(dirs);
            MG_HexCliffsType cliffsType = MG_HexCliffsLibrary.GetItem(cliffsDirectionCombined);

            return cliffsType;
        }

        public static HashSet<DirectionHexPT> ExtractDirections(Vector2Int pos)
        {

            var cliffsDictionary = MG_GameManager.GlobalHexMap.Cliffs_UNSAFE;

            if (cliffsDictionary.ContainsKey(pos))
            {
                return ExtractDirections(cliffsDictionary[pos].GetDirection());
            }

            return new HashSet<DirectionHexPT>();
        }

        public static HashSet<DirectionHexPT> ExtractDirections(CliffsDirection CliffsDirection)
        {
            switch (CliffsDirection)
            {
                case CliffsDirection.None:
                    return new HashSet<DirectionHexPT>();
                case CliffsDirection.A:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE };
                case CliffsDirection.B:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E };

                case CliffsDirection.C:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE };

                case CliffsDirection.D:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW };

                case CliffsDirection.E:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.W };

                case CliffsDirection.F:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NW };

                case CliffsDirection.AB:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E };

                case CliffsDirection.AC:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE };

                case CliffsDirection.AD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW };

                case CliffsDirection.AE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.W };

                case CliffsDirection.AF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.NW };

                case CliffsDirection.BC:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE };

                case CliffsDirection.BD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW };

                case CliffsDirection.BE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.W };

                case CliffsDirection.BF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.NW };

                case CliffsDirection.CD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW };

                case CliffsDirection.CE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.W };

                case CliffsDirection.CF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.NW };

                case CliffsDirection.DE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW, DirectionHexPT.W };

                case CliffsDirection.DF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW, DirectionHexPT.NW };

                case CliffsDirection.EF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.W, DirectionHexPT.NW };



                case CliffsDirection.ABC:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE };

                case CliffsDirection.ABD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW };

                case CliffsDirection.ABE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.W };

                case CliffsDirection.ABF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.NW };

                case CliffsDirection.ACD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW };

                case CliffsDirection.ACE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.W };

                case CliffsDirection.ACF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.NW };

                case CliffsDirection.ADE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW, DirectionHexPT.W };

                case CliffsDirection.ADF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW, DirectionHexPT.NW };

                case CliffsDirection.AEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.W, DirectionHexPT.NW };

                case CliffsDirection.BCD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW };

                case CliffsDirection.BCE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W };

                case CliffsDirection.BCF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.NW };

                case CliffsDirection.BDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W };

                case CliffsDirection.BDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.NW };

                case CliffsDirection.BEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.W, DirectionHexPT.NW };

                case CliffsDirection.CDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };

                case CliffsDirection.CDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case CliffsDirection.CEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case CliffsDirection.DEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };


                case CliffsDirection.CDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case CliffsDirection.BDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case CliffsDirection.BCEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case CliffsDirection.BCDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case CliffsDirection.BCDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };

                case CliffsDirection.ADEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case CliffsDirection.ACEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case CliffsDirection.ACDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case CliffsDirection.ACDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };

                case CliffsDirection.ABEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.W, DirectionHexPT.NW };

                case CliffsDirection.ABDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.NW };

                case CliffsDirection.ABDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W };

                case CliffsDirection.ABCF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.NW };

                case CliffsDirection.ABCE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W };

                case CliffsDirection.ABCD:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW };



                case CliffsDirection.BCDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case CliffsDirection.ACDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case CliffsDirection.ABDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                case CliffsDirection.ABCEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.W, DirectionHexPT.NW };

                case CliffsDirection.ABCDF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.NW };

                case CliffsDirection.ABCDE:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W };



                case CliffsDirection.ABCDEF:
                    return new HashSet<DirectionHexPT>() { DirectionHexPT.NE, DirectionHexPT.E, DirectionHexPT.SE, DirectionHexPT.SW, DirectionHexPT.W, DirectionHexPT.NW };

                default:
                    return new HashSet<DirectionHexPT>();
            }
            //result.Add(DirectionHexPT.NE);
        }

        internal static Vector3 GetSideWorldPos(Vector2Int pos, DirectionHexPT availableSide)
        {
            var map = MG_GameManager.GlobalHexMap;
            var tilemap = map.TileMap;
            var posN = map.GetNeighbourByDirection(pos, availableSide);

            var worldPos = tilemap.CellToWorld((Vector3Int)pos);
            var worldPosN = tilemap.CellToWorld((Vector3Int)posN);

            Vector3 midPoint = (worldPos + worldPosN) / 2;

            return midPoint;
        }

        public static Vector3 GetRealPosOfDirCell(DirectionHexPT chosenDir, Vector2Int pos)
        {
            IReadOnlyDictionary<DirectionHexPT, Vector3> dictionarySidesPos = GetSidesPos(pos);

            Vector3 result;
            if (dictionarySidesPos.TryGetValue(chosenDir, out result))
            {
                return result;
            }
            else
            {
                Debug.LogError("MG_HexCliffsFunction GetRealPosOfDirCell(): ОШИБКА! ВИДИМО СПРАВОЧНИК НЕ ДО КОНЦА ЗАПОЛНЕН!");
                return new Vector3(0, 0, 0);
            }
        }

        public static List<DirectionHexPT> GenerateCircle(DirectionHexPT chosenStarterDir, DirectionHexPT targetDir)
        {
            if (DirectionHexPT.None.Equals(chosenStarterDir) || DirectionHexPT.None.Equals(targetDir))
            {
                Debug.LogError("MG_HexCliffsFunction GenerateCircle: ERROR!  DirectionHexPT.None");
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
                Debug.LogError("MG_HexCliffsFunction IsInRuleBook: ERROR! Справочник не заполнен до конца! Либо None, который не должен быть! dirBetween= " + dirBetween);
                return false;
            }
        }

        public static Dictionary<DirectionHexPT, Vector3> GetSidesPos(Vector2Int pos)
        {
            Dictionary<DirectionHexPT, Vector3> result = new Dictionary<DirectionHexPT, Vector3>();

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
            result.Add(DirectionHexPT.NE, pos_NE);
            result.Add(DirectionHexPT.E, pos_E);
            result.Add(DirectionHexPT.SE, pos_SE);
            result.Add(DirectionHexPT.SW, pos_SW);
            result.Add(DirectionHexPT.W, pos_W);
            result.Add(DirectionHexPT.NW, pos_NW);

            return result;
        }
        #endregion Публичные методы

        #region Личные методы
        private static CliffsDirection OneSide(DirectionHexPT side)
        {
            switch (side)
            {
                case DirectionHexPT.NE:
                    //A
                    return CliffsDirection.A;
                case DirectionHexPT.E:
                    //B
                    return CliffsDirection.B;
                case DirectionHexPT.SE:
                    //C
                    return CliffsDirection.C;
                case DirectionHexPT.SW:
                    //D
                    return CliffsDirection.D;
                case DirectionHexPT.W:
                    //E
                    return CliffsDirection.E;
                case DirectionHexPT.NW:
                    //F
                    return CliffsDirection.F;
                default:
                    Debug.Log("<color=red>MG_HexCliffsFunction ERROR (OneSide)!</color>");
                    return CliffsDirection.None;
            }
        }

        private static CliffsDirection TwoSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<CliffsDirection> cliffss = new HashSet<CliffsDirection>();
            foreach (var side in listOfSides)
            {
                CliffsDirection border = OneSide(side);
                cliffss.Add(border);
            }

            CliffsDirection result = CliffsDirection.None;

            //----------A + (X)
            if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.B))
                result = CliffsDirection.AB;
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.C))
                result = CliffsDirection.AC;
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.D))
                result = CliffsDirection.AD;
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.E))
                result = CliffsDirection.AE;
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.AF;

            //----------B + (X)
            else if (cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.C))
                result = CliffsDirection.BC;
            else if (cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.D))
                result = CliffsDirection.BD;
            else if (cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.E))
                result = CliffsDirection.BE;
            else if (cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.BF;

            //----------C + (X)
            else if (cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.D))
                result = CliffsDirection.CD;
            else if (cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.E))
                result = CliffsDirection.CE;
            else if (cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.CF;

            //----------D + (X)
            else if (cliffss.Contains(CliffsDirection.D) && cliffss.Contains(CliffsDirection.E))
                result = CliffsDirection.DE;
            else if (cliffss.Contains(CliffsDirection.D) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.DF;

            //----------F + (X)
            else if (cliffss.Contains(CliffsDirection.E) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.EF;

            //----------ERROR!
            else
                Debug.Log("<color=red>MG_HexCliffsFunction ERROR (TwoSides)</color>");

            return result;
        }

        private static CliffsDirection ThreeSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<CliffsDirection> cliffss = new HashSet<CliffsDirection>();
            foreach (var side in listOfSides)
            {
                CliffsDirection border = OneSide(side);
                cliffss.Add(border);
            }

            CliffsDirection result = CliffsDirection.None;

            //----------A + B + (X)
            if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.C))
                result = CliffsDirection.ABC;
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.D))
                result = CliffsDirection.ABD;
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.E))
                result = CliffsDirection.ABE;
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.ABF;

            //----------A + C + (X)
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.D))
                result = CliffsDirection.ACD;
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.E))
                result = CliffsDirection.ACE;
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.ACF;

            //----------A + D + (X)
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.D) && cliffss.Contains(CliffsDirection.E))
                result = CliffsDirection.ADE;
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.D) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.ADF;

            //----------A + E + (X)
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.E) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.AEF;

            //----------B + C + (X)
            else if (cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.D))
                result = CliffsDirection.BCD;
            else if (cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.E))
                result = CliffsDirection.BCE;
            else if (cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.BCF;

            //----------B + D + (X)
            else if (cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.D) && cliffss.Contains(CliffsDirection.E))
                result = CliffsDirection.BDE;
            else if (cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.D) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.BDF;

            //----------B + E + (X)
            else if (cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.E) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.BEF;

            //----------C + D + (X)
            else if (cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.D) && cliffss.Contains(CliffsDirection.E))
                result = CliffsDirection.CDE;
            else if (cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.D) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.CDF;

            //----------C + E + (X)
            else if (cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.E) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.CEF;

            //----------D + E + (X)
            else if (cliffss.Contains(CliffsDirection.D) && cliffss.Contains(CliffsDirection.E) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.DEF;

            //----------ERROR!
            else
                Debug.Log("<color=red>MG_HexCliffsFunction ERROR (ThreeSides)</color>");

            return result;
        }

        private static CliffsDirection FourSides(HashSet<DirectionHexPT> listOfSides)
        {
            HashSet<CliffsDirection> cliffss = new HashSet<CliffsDirection>();
            foreach (var side in listOfSides)
            {
                CliffsDirection border = OneSide(side);
                cliffss.Add(border);
            }

            CliffsDirection result = CliffsDirection.None;

            //----------A + B + C + (X)
            if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.D))
                result = CliffsDirection.ABCD;
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.E))
                result = CliffsDirection.ABCE;
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.ABCF;

            //----------A + B + D + (X)
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.D) && cliffss.Contains(CliffsDirection.E))
                result = CliffsDirection.ABDE;
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.D) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.ABDF;

            //----------A + B + E + (X)
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.E) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.ABEF;

            //----------A + C + D + (X)
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.D) && cliffss.Contains(CliffsDirection.E))
                result = CliffsDirection.ACDE;
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.D) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.ACDF;

            //----------A + C + E + (X)
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.E) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.ACEF;

            //----------A + D + E + (X)
            else if (cliffss.Contains(CliffsDirection.A) && cliffss.Contains(CliffsDirection.D) && cliffss.Contains(CliffsDirection.E) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.ADEF;

            //----------B + C + D + (X)
            else if (cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.D) && cliffss.Contains(CliffsDirection.E))
                result = CliffsDirection.BCDE;
            else if (cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.D) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.BCDF;

            //----------B + C + E + (X)
            else if (cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.E) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.BCEF;

            //----------B + D + E + (X)
            else if (cliffss.Contains(CliffsDirection.B) && cliffss.Contains(CliffsDirection.D) && cliffss.Contains(CliffsDirection.E) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.BDEF;

            //----------C + D + E + (X)
            else if (cliffss.Contains(CliffsDirection.C) && cliffss.Contains(CliffsDirection.D) && cliffss.Contains(CliffsDirection.E) && cliffss.Contains(CliffsDirection.F))
                result = CliffsDirection.CDEF;

            //----------ERROR!
            else
                Debug.Log("<color=red>MG_HexCliffsFunction ERROR (FourSides)</color>");

            return result;
        }

        private static CliffsDirection FiveSides(HashSet<DirectionHexPT> listOfSides)
        {
            CliffsDirection result = CliffsDirection.None;
            HashSet<CliffsDirection> cliffss = new HashSet<CliffsDirection>();

            foreach (var side in listOfSides)
            {
                CliffsDirection border = OneSide(side);
                cliffss.Add(border);
            }

            if (//----------A + B + C + D + (X) variant 1
                cliffss.Contains(CliffsDirection.A)
                && cliffss.Contains(CliffsDirection.B)
                && cliffss.Contains(CliffsDirection.C)
                && cliffss.Contains(CliffsDirection.D)
                && cliffss.Contains(CliffsDirection.E)
                )
                result = CliffsDirection.ABCDE;

            else if
                (//----------A + B + C + D + (X) variant 2
                cliffss.Contains(CliffsDirection.A)
                && cliffss.Contains(CliffsDirection.B)
                && cliffss.Contains(CliffsDirection.C)
                && cliffss.Contains(CliffsDirection.D)
                && cliffss.Contains(CliffsDirection.F)
                )
                result = CliffsDirection.ABCDF;

            else if
                (//----------A + B + C + E +(X)
                cliffss.Contains(CliffsDirection.A)
                && cliffss.Contains(CliffsDirection.B)
                && cliffss.Contains(CliffsDirection.C)
                && cliffss.Contains(CliffsDirection.E)
                && cliffss.Contains(CliffsDirection.F)
                )
                result = CliffsDirection.ABCEF;

            else if
                (//----------A + B + D + E +(X)
                cliffss.Contains(CliffsDirection.A)
                && cliffss.Contains(CliffsDirection.B)
                && cliffss.Contains(CliffsDirection.D)
                && cliffss.Contains(CliffsDirection.E)
                && cliffss.Contains(CliffsDirection.F)
                )
                result = CliffsDirection.ABDEF;

            else if
                (//----------A + C + D + E +(X)
                cliffss.Contains(CliffsDirection.A)
                && cliffss.Contains(CliffsDirection.C)
                && cliffss.Contains(CliffsDirection.D)
                && cliffss.Contains(CliffsDirection.E)
                && cliffss.Contains(CliffsDirection.F)
                )
                result = CliffsDirection.ACDEF;

            else if
                (//----------B + C + D + E +(X)
                cliffss.Contains(CliffsDirection.B)
                && cliffss.Contains(CliffsDirection.C)
                && cliffss.Contains(CliffsDirection.D)
                && cliffss.Contains(CliffsDirection.E)
                && cliffss.Contains(CliffsDirection.F)
                )
                result = CliffsDirection.BCDEF;
            else //----------ERROR!
                Debug.Log("<color=red>MG_HexCliffsFunction ERROR (FiveSides)</color>");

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