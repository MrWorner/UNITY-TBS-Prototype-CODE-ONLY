using MG_Base.Map;
using MG_HexGameTBS.FogOfWar;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.River;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace MG_HexGameTBS.Map
{
    public partial class MG_GlobalHexMap
    {
        //private MG_HexCellData[,] _cellDataList;

        public void PlaceBlackFog(Vector2Int cellPos)
        {
            Tile tile = MG_GameManager.FogOfWar.FogTile;
            SetTile(cellPos, tile, null);
            UnMarkCell(cellPos);

            _roadTileMap_General.SetTile((Vector3Int)cellPos, null);
            _roadTileMap_Highway.SetTile((Vector3Int)cellPos, null);
            _roadTileMap_Railroad.SetTile((Vector3Int)cellPos, null);
            _riverTileMap.SetTile((Vector3Int)cellPos, null);
            _riverBetweenCellsTileMap_Lava.SetTile((Vector3Int)cellPos, null);
            _riverBetweenCellsTileMap_Toxic.SetTile((Vector3Int)cellPos, null);
            _riverBetweenCellsTileMap_Water.SetTile((Vector3Int)cellPos, null);
            _cliffsTileMap.SetTile((Vector3Int)cellPos, null);
            _earthquakeTrenchTileMap.SetTile((Vector3Int)cellPos, null);
            _heightTileMap.SetTile((Vector3Int)cellPos, null);
            _resourceTileMap.SetTile((Vector3Int)cellPos, null);
            _borderTileMap.SetTile((Vector3Int)cellPos, null);
        }

        public void RevealCell(Vector2Int cellPos)
        {
            ReDrawTiles(cellPos);
            UnMarkCell(cellPos);

            RedrawRoad(cellPos);
            RedrawRiver(cellPos);
            RedrawRiverBetweenCells(cellPos);
            RedrawCliffs(cellPos);
            RedrawEarthquakeTrench(cellPos);
            RedrawHeight(cellPos);
            RedrawResource(cellPos);

            _riverTileMap.SetColor((Vector3Int)cellPos, Color.white);
            _roadTileMap_General.SetColor((Vector3Int)cellPos, Color.white);
            _roadTileMap_Highway.SetColor((Vector3Int)cellPos, Color.white);
            _roadTileMap_Railroad.SetColor((Vector3Int)cellPos, Color.white);
            _riverBetweenCellsTileMap_Lava.SetColor((Vector3Int)cellPos, Color.white);
            _riverBetweenCellsTileMap_Toxic.SetColor((Vector3Int)cellPos, Color.white);
            _riverBetweenCellsTileMap_Water.SetColor((Vector3Int)cellPos, Color.white);
            _cliffsTileMap.SetColor((Vector3Int)cellPos, Color.white);
            _earthquakeTrenchTileMap.SetColor((Vector3Int)cellPos, Color.white);
            _heightTileMap.SetColor((Vector3Int)cellPos, Color.white);
            _resourceTileMap.SetColor((Vector3Int)cellPos, Color.white);

            _borderTileMap.SetColor((Vector3Int)cellPos, Color.white);
            RedrawBorders(cellPos);///<--- Это здесь должно находиться, чтобы перекрасить клетки на цвет владельца!

            SetColorByHeight(cellPos);
        }

        public void PlaceGreyFog(Vector2Int cellPos)
        {
            var greyFogColor = MG_GameManager.LineOfSight.GreyFogOfWar;

            ReDrawTiles(cellPos);
            MarkCell(cellPos, greyFogColor);

            RedrawRoad(cellPos);
            RedrawRiver(cellPos);
            RedrawRiverBetweenCells(cellPos);
            RedrawCliffs(cellPos);
            RedrawEarthquakeTrench(cellPos);
            RedrawHeight(cellPos);
            RedrawResource(cellPos);

            _riverTileMap.SetColor((Vector3Int)cellPos, greyFogColor);
            _roadTileMap_General.SetColor((Vector3Int)cellPos, greyFogColor);
            _roadTileMap_Highway.SetColor((Vector3Int)cellPos, greyFogColor);
            _roadTileMap_Railroad.SetColor((Vector3Int)cellPos, greyFogColor);
            _riverBetweenCellsTileMap_Lava.SetColor((Vector3Int)cellPos, greyFogColor);
            _riverBetweenCellsTileMap_Toxic.SetColor((Vector3Int)cellPos, greyFogColor);
            _riverBetweenCellsTileMap_Water.SetColor((Vector3Int)cellPos, greyFogColor);
            _cliffsTileMap.SetColor((Vector3Int)cellPos, greyFogColor);
            _earthquakeTrenchTileMap.SetColor((Vector3Int)cellPos, greyFogColor);

            _borderTileMap.SetColor((Vector3Int)cellPos, Color.white);
            RedrawBorders(cellPos);///<--- Это здесь должно находиться, чтобы перекрасить клетки на цвет владельца!

            _resourceTileMap.SetColor((Vector3Int)cellPos, greyFogColor);
        }

        public void MarkCell(Vector2Int cellPos, Color color)
        {
            ChangeCellColor((Vector3Int)cellPos, color);
        }

        public void UnMarkCell(Vector2Int cellPos)
        {
            ChangeCellColor((Vector3Int)cellPos, Color.white);
        }

        public void RevealAllCells()
        {
            foreach (var cellPos in CellsPosList)
            {
                RevealCell(cellPos);
            }
        }

    }
}
