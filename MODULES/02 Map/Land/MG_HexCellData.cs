/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexCellData.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:   хексагоновая клетка (легкий вариант, экспериментальный)		
//
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.Common;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.PlaybleObjects;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace MG_HexGameTBS.Map
{
    public struct MG_HexCellData : IEquatableUID<MG_HexCellData>// IEquatable<MG_HexCellData>
    {
        private static uint _uidCounter = 0;
        private uint _uid;

        public Vector2Int pos;
        public Vector3 worldPos;
        public MG_HexCellType cellType;
        public Tile tileGround;
        public Tile tileObject;
        public bool isEvenRow;///нечетный ли ряд (нужен для HEXAGON PointTopped)// НА ЗАМЕТКУ: а у Float Topped не ряд, а столбец

        private Vector2Int[] _neighboursPos;

        #region Конструктор
        public MG_HexCellData(Vector2Int pos, Vector3 worldPos, MG_HexCellType type, Tile tile, Tile tile_Object, bool isOddRow)
        {
            this.pos = pos;
            this.worldPos = worldPos;
            this.cellType = type;
            this.tileGround = tile;
            this.tileObject = tile_Object;
            this.isEvenRow = isOddRow;
            this._neighboursPos = new Vector2Int[0];

            _uid = 0;
            GenerateUID();

        }

        public bool Equals(MG_HexCellData other)
        {
            return pos == other.pos;
        }
        #endregion

        public MG_HexCellData DefineNeighboursPositions(Vector2Int mapSize)
        {
            List<Vector2Int> result = new List<Vector2Int>();

            int x = pos.x;
            int y = pos.y;

            int[][] coord;
            if (isEvenRow)//данная клетка находиться в четном ряде? (Point Flopped)
                coord = MG_Direction.Coord_EvenRow;//присваиваем координаты для суммирования для четного ряда
            else
                coord = MG_Direction.Coord_OddRow;//присваиваем координаты для суммирования для нечетного ряда

            for (int i = 0; i < coord.Length; i++)
            {
                int dirX = coord[i][0];
                int dirY = coord[i][1];
                int xn = x + dirX;
                int yn = y + dirY;

                Vector2Int posN = new Vector2Int(xn, yn);

                if (posN.x >= 0 && posN.x < mapSize.x && posN.y >= 0 && posN.y < mapSize.y)
                {
                    result.Add(posN);
                }
            }

            _neighboursPos = result.ToArray();

            return this;//RETURN UPDATED STRUCT
        }

        public IReadOnlyCollection<Vector2Int> GetNeighboursPositions()
        {
            return _neighboursPos;
        }

        public bool IsInvalid()
        {
            return _uid == 0;
        }

        public bool IsValid()
        {
            return _uid != 0;
        }

        public bool IsTaken()
        {
            return MG_GameManager.GlobalHexMap.IsCellOccupied(pos);
        }

        public MG_HexDivision GetUnit()
        {
            return MG_GameManager.GlobalHexMap.GetOccupyingUnits(pos)[0];
        }

        #region МЕТОДЫ ИНТЕРФЕЙСА "IEquatableUID"
        public bool EqualsUID(MG_HexCellData other)
        {
            return _uid == other._uid;
        }

        public void GenerateUID()
        {
            _uidCounter++;
            _uid = _uidCounter;

            //Debug.Log("<color=green>_uid= </color>" + _uid);
        }
        #endregion МЕТОДЫ ИНТЕРФЕЙСА "IEquatableUID"
    }
}
