/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexArrowLayer.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Слой хекс стрелок
//			    
/////////////////////////////////////////////////////////////////////////////////

using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.LineOfSight;
using MG_HexGameTBS.GameManager;

namespace MG_HexGameTBS.HexArrow
{
    public class MG_HexArrowLayer : MonoBehaviour
    {
        private static MG_HexArrowLayer _instance;

        #region Поля
        private readonly HashSet<Vector2Int> _cashedCellPositions = new HashSet<Vector2Int>();
        private Coroutine _drawArrowsCoroutine = null;
        [BoxGroup("Цвет стрелки"), SerializeField] Color _arrowColor_InArea = Color.green;
        [BoxGroup("Цвет стрелки"), SerializeField] Color _arrowColor_OutOfArea = Color.yellow;
        [BoxGroup("Цвет стрелки"), SerializeField] Color _arrowColor_Unwalkable = Color.red;
        [BoxGroup("Цвет стрелки"), SerializeField] Color _arrowColor_BlackFog = Color.black;
        #endregion Поля

        #region Поля: необходимые модули
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_GlobalHexMap _map;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_HexArrowLibrary _arrowTileLibrary;
        #endregion Поля: необходимые модули

        #region Методы UNITY
        private void Awake()
        {
            _map = _map ?? MG_GameManager.GlobalHexMap;

            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_HexArrowLayer Awake(): найден лишний MG_ArrowDrawSystemManager!</color>");
            if (_arrowTileLibrary == null) Debug.Log("<color=red>MG_HexArrowLayer Awake(): '_arrowTileLibrary' не задан!</color>");
        }
        #endregion Методы UNITY

        #region Статический метод GetInstance()
        public static MG_HexArrowLayer GetInstance()
        {
            return _instance;
        }
        #endregion Статический метод GetInstance()

        #region Публичные методы
        public void ShowArrowPath(IEnumerable<(Vector2Int, int)> path, Vector2Int starterCellPos, IEnumerable<Vector2Int> area)
        {
            if (_drawArrowsCoroutine != null)
            {
                StopCoroutine(_drawArrowsCoroutine);
            }
            ClearArrowTileMap();//очищаем тайл мап от предыдущих стрелок
            _drawArrowsCoroutine = StartCoroutine(StartDrawingArrows(path, starterCellPos, area));
        }

        public void CheckAndStopDrawing()
        {
            if (_drawArrowsCoroutine != null)
            {
                StopCoroutine(_drawArrowsCoroutine);
                ClearArrowTileMap();//очищаем тайл мап от предыдущих стрелок
            }
        }

        public void ClearArrowTileMap()
        {
            if (_drawArrowsCoroutine != null)
                StopCoroutine(_drawArrowsCoroutine);///26.03.2023


            if (_cashedCellPositions.Any())
            {

                _map.ArrowTileMap.ClearAllTiles();
                _map.ArrowTileMap.ResizeBounds();

                //foreach (var pos in _cashedCellPositions)
                //    _finalMap.ArrowTileMap.SetTile((Vector3Int) pos, null);
                _cashedCellPositions.Clear();
            }
        }


        public bool IsTilemapClean()
        {
            //// Iterate through the tiles in the Tilemap
            //foreach (Vector3Int position in _finalMap.ArrowTileMap.cellBounds.allPositionsWithin)
            //{
            //    // Check if the tile at this position is not null
            //    if (_finalMap.ArrowTileMap.GetTile(position) != null)
            //    {
            //        // The Tilemap is not empty
            //        return false;
            //    }
            //}

            //return true;


            if (_map.ArrowTileMap.cellBounds.size == Vector3Int.zero)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion Публичные методы

        #region Личные методы
        private IEnumerator StartDrawingArrows(IEnumerable<(Vector2Int, int)> path, Vector2Int starterCellPos, IEnumerable<Vector2Int> area)
        {

            //yield return new WaitForSeconds(.1f);
            ClearArrowTileMap();//очищаем тайл мап от предыдущих стрелок
            if (path.Any())
            {
                List<(Vector2Int, int)> pathCopy = path.ToList();//необходимая копия пути, чтобы не модифицорвать и не сломать оригинальный лист! Уже такое происходило.
                pathCopy.Add((starterCellPos, 0));//добавляем стартовую клетку, так как путь не содержит это
                bool first = true;//первый ли элемент
                Vector2Int nullVector = new Vector2Int(-999, -999);
                Vector2Int pastCell = nullVector;//предыдущая клетка
                Vector2Int currentCell = nullVector;//текущая клетка

                //----НАЧИНАЕМ ОПРЕДЕЛЯТЬ И РИСОВАТЬ ПУТЬ СТРЕЛКАМИ
                foreach (var tuple in pathCopy)
                {
                    var nextCell = tuple.Item1;
                    if (first == false)
                    {
                        if (pastCell != nullVector)
                        {
                            MG_HexArrow arrow = DefineArrowType_new(pastCell, currentCell, nextCell);
                            Draw(arrow, currentCell, area);
                        }
                    }
                    else
                    {
                        first = false;
                        //-----------------------Draw(_arrowTileLibrary.TargetArrowType, nextCell, area);
                    }
                    pastCell = currentCell;
                    currentCell = nextCell;
                    yield return 0f;
                }
                yield break;
            }
        }

        private void Draw(MG_HexArrow arrow, Vector2Int cellPos, IEnumerable<Vector2Int> area)
        {
            Vector3Int cellPos_vector3Int = (Vector3Int)cellPos;
            _map.ArrowTileMap.SetTile(cellPos_vector3Int, arrow.Tile);//устанавливаем тайл
            _map.ArrowTileMap.SetTileFlags(cellPos_vector3Int, TileFlags.None);//сбрасываем флаги тайла
            AddToCash_New(cellPos);

            var side = MG_GameManager.TurnManager.CurrentFactionTurn;

            if (side.IsCellBlackFog(cellPos))
                _map.ArrowTileMap.SetColor(cellPos_vector3Int, _arrowColor_BlackFog);
            else if (area.Contains(cellPos))
                _map.ArrowTileMap.SetColor(cellPos_vector3Int, _arrowColor_InArea);
            else
                _map.ArrowTileMap.SetColor(cellPos_vector3Int, _arrowColor_OutOfArea);
        }

        private MG_HexArrow DefineArrowType_new(Vector2Int pastPos, Vector2Int currentPos, Vector2Int nextPos)
        {
            //ОБРАТИ ВНИМАНИЕ. ЛИСТ ПУТИ СОДЕРЖИТ ВСЕ ЭЛЕМЕНТЫ НАОБОРОТ от Цели до Юнита.
            //past - клетка от цели
            //current - текущая клетка
            //next - клетка до юнита

            Vector2Int posDirectionFrom = pastPos - currentPos;//Определяем координаты направления ОТКУДА
            Vector2Int posDirectionTo = nextPos - currentPos;//Определяем координаты направления ДО

            bool isEvenRow = (currentPos.y % 2) == 0;
            DirectionHexPT dirFrom = MG_Direction.GetDirectionByXY(posDirectionTo.x, posDirectionTo.y, isEvenRow);//определям направления ОТКУДА
            DirectionHexPT dirTo = MG_Direction.GetDirectionByXY(posDirectionFrom.x, posDirectionFrom.y, isEvenRow);//определям направления ДО

            ArrowDirection arrowDirection = DefineArrowDirection(dirFrom, dirTo);//Определяем тип направления стрелки
            MG_HexArrow arrow = _arrowTileLibrary.GetItem(arrowDirection);//Получаем объект стрелки из библиотеки стрелок

            return arrow;
        }

        private void AddToCash_New(Vector2Int pos)
        {
            _cashedCellPositions.Add(pos);
        }

        //private DirectionHexPT DefineDirectionByPos(Vector3Int pos)
        //{
        //    //https://www.redblobgames.com/grids/hexagons/
        //    int x = pos.x;
        //    int y = pos.y;
        //    int z = pos.z;

        //    if (x > 0)
        //    {
        //        if (y == 0)
        //        {
        //            if (z < 0)
        //                return DirectionHexPT.NE;//XYZ = 1,0,-1
        //        }
        //        else if (y < 0)
        //        {
        //            if (z == 0)
        //                return DirectionHexPT.E;//XYZ = 1,-1,0
        //        }
        //    }
        //    else if (x == 0)
        //    {
        //        if (y > 0)
        //        {
        //            if (z < 0)
        //                return DirectionHexPT.NW;//XYZ = 0,1,-1
        //        }
        //        else if (y < 0)
        //        {
        //            if (z > 0)
        //                return DirectionHexPT.SE;//XYZ = 0,-1,1
        //        }
        //    }
        //    else if (x < 0)
        //    {
        //        if (y > 0)
        //        {
        //            if (z == 0)
        //                return DirectionHexPT.W;//XYZ = -1,1,0
        //        }
        //        else if (y == 0)
        //        {
        //            if (z > 0)
        //                return DirectionHexPT.SW; //XYZ = -1,0,1
        //        }
        //    }
        //    Debug.Log("ERROR! x=" + x + " y=" + y + " z=" + z);
        //    return DirectionHexPT.NE;
        //

        private ArrowDirection DefineArrowDirection(DirectionHexPT sideFrom, DirectionHexPT sideTo)
        {
            switch (sideFrom)
            {
                case DirectionHexPT.NE:
                    return A(sideTo); //A+(X)
                case DirectionHexPT.E:
                    return B(sideTo);//B+(X)
                case DirectionHexPT.SE:
                    return C(sideTo);//C+(X)
                case DirectionHexPT.SW:
                    return D(sideTo);//D+(X)
                case DirectionHexPT.W:
                    return E(sideTo);//E+(X)
                case DirectionHexPT.NW:
                    return F(sideTo);//F+(X)
                default:
                    Debug.Log("ERROR?");
                    return ArrowDirection.None;
            }
        }

        private ArrowDirection A(DirectionHexPT sideTo)
        {
            switch (sideTo)
            {
                case DirectionHexPT.NE:
                    //A+A
                    Debug.Log("ERROR! A+A");
                    return ArrowDirection.None;
                case DirectionHexPT.E:
                    //A+B
                    return ArrowDirection.AB;
                case DirectionHexPT.SE:
                    //A+C
                    return ArrowDirection.AC;
                case DirectionHexPT.SW:
                    //A+D
                    return ArrowDirection.AD;
                case DirectionHexPT.W:
                    //A+E
                    return ArrowDirection.AE;
                case DirectionHexPT.NW:
                    //A+F
                    return ArrowDirection.AF;
                default:
                    Debug.Log("ERROR?");
                    return ArrowDirection.None;
            }
        }

        private ArrowDirection B(DirectionHexPT sideTo)
        {
            switch (sideTo)
            {
                case DirectionHexPT.NE:
                    //B+A
                    return ArrowDirection.BA;
                case DirectionHexPT.E:
                    //B+B
                    Debug.Log("ERROR! B+B");
                    return ArrowDirection.None;
                case DirectionHexPT.SE:
                    //B+C
                    return ArrowDirection.BC;
                case DirectionHexPT.SW:
                    //B+D
                    return ArrowDirection.BD;
                case DirectionHexPT.W:
                    //B+E
                    return ArrowDirection.BE;
                case DirectionHexPT.NW:
                    //B+F
                    return ArrowDirection.BF;
                default:
                    Debug.Log("ERROR?");
                    return ArrowDirection.None;
            }
        }

        private ArrowDirection C(DirectionHexPT sideTo)
        {
            switch (sideTo)
            {
                case DirectionHexPT.NE:
                    //C+A
                    return ArrowDirection.CA;
                case DirectionHexPT.E:
                    //C+B
                    return ArrowDirection.CB;
                case DirectionHexPT.SE:
                    //C+C
                    Debug.Log("ERROR! C+C");
                    return ArrowDirection.None;
                case DirectionHexPT.SW:
                    //C+D
                    return ArrowDirection.CD;
                case DirectionHexPT.W:
                    //C+E
                    return ArrowDirection.CE;
                case DirectionHexPT.NW:
                    //C+F
                    return ArrowDirection.CF;
                default:
                    Debug.Log("ERROR?");
                    return ArrowDirection.None;
            }
        }

        private ArrowDirection D(DirectionHexPT sideTo)
        {
            switch (sideTo)
            {
                case DirectionHexPT.NE:
                    //D+A
                    return ArrowDirection.DA;
                case DirectionHexPT.E:
                    //D+B
                    return ArrowDirection.DB;
                case DirectionHexPT.SE:
                    //D+C                
                    return ArrowDirection.DC;
                case DirectionHexPT.SW:
                    //D+D
                    Debug.Log("ERROR! D+D");
                    return ArrowDirection.None;
                case DirectionHexPT.W:
                    //D+E
                    return ArrowDirection.DE;
                case DirectionHexPT.NW:
                    //D+F
                    return ArrowDirection.DF;
                default:
                    Debug.Log("ERROR?");
                    return ArrowDirection.None;
            }
        }

        private ArrowDirection E(DirectionHexPT sideTo)
        {
            switch (sideTo)
            {
                case DirectionHexPT.NE:
                    //E+A
                    return ArrowDirection.EA;
                case DirectionHexPT.E:
                    //E+B
                    return ArrowDirection.EB;
                case DirectionHexPT.SE:
                    //E+C                
                    return ArrowDirection.EC;
                case DirectionHexPT.SW:
                    //E+D            
                    return ArrowDirection.ED;
                case DirectionHexPT.W:
                    //E+E
                    Debug.Log("ERROR! E+E");
                    return ArrowDirection.None;
                case DirectionHexPT.NW:
                    //E+F
                    return ArrowDirection.EF;
                default:
                    Debug.Log("ERROR?");
                    return ArrowDirection.None;
            }
        }

        private ArrowDirection F(DirectionHexPT sideTo)
        {
            switch (sideTo)
            {
                case DirectionHexPT.NE:
                    //F+A
                    return ArrowDirection.FA;
                case DirectionHexPT.E:
                    //F+B
                    return ArrowDirection.FB;
                case DirectionHexPT.SE:
                    //F+C                
                    return ArrowDirection.FC;
                case DirectionHexPT.SW:
                    //F+D            
                    return ArrowDirection.FD;
                case DirectionHexPT.W:
                    //F+E               
                    return ArrowDirection.FE;
                case DirectionHexPT.NW:
                    //F+F
                    Debug.Log("ERROR! F+F");
                    return ArrowDirection.None;
                default:
                    Debug.Log("ERROR?");
                    return ArrowDirection.None;
            }
        }

        #endregion Личные методы
    }
}