/////////////////////////////////////////////////////////////////////////////////
//
//	MG_GlobalHexMap.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:   Глобальная карта  				
//
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.Map;
using MG_HexGameTBS.Building;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.River;
using MG_HexGameTBS.RiverBetweenCells;
using MG_HexGameTBS.Road;
using Obvious.Soap;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;

namespace MG_HexGameTBS.Map
{
    public partial class MG_GlobalHexMap : MG_BasicMap<Vector2Int, MG_HexDivision>
    {
        private static MG_GlobalHexMap _instance;

        public new UnityAction<Vector2Int, MG_HexDivision> OnOccupiedCell;
        public new UnityAction<Vector2Int> OnCellTypeChanged;

        #region Необходимые модули/компоненты      
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_Grid _grid;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] protected Tilemap _tileMap;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] protected Tilemap _tileMap_objects;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _borderTileMap;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _borderTileMap_Transparent;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _riverTileMap;

        //[PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _riverTileMapEditorTileMap;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _ghostTileMap1;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _ghostTileMap2;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _ghostTileMapCliffs;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _ghostTileMap3;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _arrowTileMap;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _resourceTileMap;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _playerSpawnTileMap;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _cliffsTileMap;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _earthquakeTrenchTileMap;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _heightTileMap;


        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private IntVariable _maxHeight;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private IntVariable _minHeight;
        #endregion Необходимые модули/компоненты  

        #region поля
        [BoxGroup("Тип карты"), SerializeField] protected MapType mapType = MapType.Hexagonal2DPT;
        protected int _riverCost_Water;
        protected int _riverCost_Toxic;
        protected int _riverCost_Lava;
        #endregion поля

        #region Свойства
        public Tilemap TileMap { get => _tileMap; }
        public Tilemap TileMap_objects { get => _tileMap_objects; }
        public Tilemap BorderTileMap { get => _borderTileMap; }
        public Tilemap BorderTileMapTransparent { get => _borderTileMap_Transparent; }
        public Tilemap RiverTileMap { get => _riverTileMap; }

        //public Tilemap RiverTileMapEditorTileMap { get => _riverTileMapEditorTileMap; }
        public Tilemap GhostTileMap1 { get => _ghostTileMap1; }
        public Tilemap GhostTileMap2 { get => _ghostTileMap2; }
        public Tilemap GhostTileMapCliffs { get => _ghostTileMapCliffs; }
        public Tilemap GhostTileMap3 { get => _ghostTileMap3; }
        public Tilemap ArrowTileMap { get => _arrowTileMap; }
        public Tilemap ResourceTileMap { get => _resourceTileMap; }
        public Tilemap PlayerSpawnTileMap { get => _playerSpawnTileMap; }
        public Tilemap CliffsTileMap { get => _cliffsTileMap; }
        public Tilemap EarthquakeTrenchTileMap { get => _earthquakeTrenchTileMap; }
        public Tilemap HeightTileMap { get => _heightTileMap; }
        #endregion Свойства

        #region Методы UNITY
        void Awake()
        {

            if (!_instance)
                _instance = this;
            else
                Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_instance' найден дубликат!</color>");

            if (_tileMap_objects == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_tileMap_objects' не прикреплен!</color>");
            if (_borderTileMap == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_borderTileMap' не прикреплен!</color>");
            if (_riverTileMap == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_riverTileMap' не прикреплен!</color>");
            if (_arrowTileMap == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_arrowTileMap' не прикреплен!</color>");
            if (_ghostTileMap1 == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_ghostTileMap1' не прикреплен!</color>");
            if (_ghostTileMapCliffs == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_ghostTileMap2' не прикреплен!</color>");
            if (_ghostTileMap3 == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_ghostTileMap3' не прикреплен!</color>");
            if (_resourceTileMap == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_resourceTileMap' не прикреплен!</color>");
            if (_tileMap == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): 'tileMap' не прикреплен!</color>");
            if (_grid == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_grid' не прикреплен!</color>");

            if (_roadTileMap_General == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_roadTileMap_General' не прикреплен!</color>");
            if (_roadTileMap_Highway == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_roadTileMap_Highway' не прикреплен!</color>");
            if (_roadTileMap_Railroad == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_roadTileMap_Railroad' не прикреплен!</color>");

            if (_riverBetweenCellsTileMap_Water == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_riverBetweenCellsTileMap_Water' не прикреплен!</color>");
            if (_riverBetweenCellsTileMap_Toxic == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_riverBetweenCellsTileMap_Toxic' не прикреплен!</color>");
            if (_riverBetweenCellsTileMap_Lava == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_riverBetweenCellsTileMap_Lava' не прикреплен!</color>");

            if (_playerSpawnTileMap == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_playerSpawnTileMap' не прикреплен!</color>");
            if (_cliffsTileMap == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_cliffsTileMap' не прикреплен!</color>");
            if (_earthquakeTrenchTileMap == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_earthquakeTrenchTileMap' не прикреплен!</color>");
            if (_heightTileMap == null) Debug.Log("<color=red>MG_GlobalHexMap Awake(): '_heightTileMap' не прикреплен!</color>");

            _tileMap.ClearAllTiles();

            InitRoadMapLayers();
            InitRiverBetweenCellsMapLayers();

            _riverCost_Water = MG_GameManager.RiverCost_Water.Value;
            _riverCost_Toxic = MG_GameManager.RiverCost_Toxic.Value;
            _riverCost_Lava = MG_GameManager.RiverCost_Lava.Value;
        }
        #endregion

        public void ChangeCellColor(Vector3Int pos, Color color)
        {
            _tileMap.SetColor(pos, color);
            _tileMap_objects.SetColor(pos, color);
        }

        public void ChangeCellColor(Vector2Int pos, Color color)
        {
            ChangeCellColor((Vector3Int)pos, color);
        }

        public void UpdateMapSizeInfo()
        {
            int x_min = 0;
            int y_min = 0;
            int x_max = 0;
            int y_max = 0;
            int x_final;
            int y_final;

            if (_cells.Count > 0)
            {
                foreach (var cell in _cells)
                {
                    if (cell.Key.x > x_max)
                        x_max = cell.Key.x;
                    if (cell.Key.y > y_max)
                        y_max = cell.Key.y;
                    {
                        if (cell.Key.x < x_min)
                            x_min = cell.Key.x;
                        if (cell.Key.y < y_min)
                            y_min = cell.Key.y;
                    }
                }
                x_final = x_max - x_min + 1;
                y_final = y_max - y_min + 1;
            }
            else
            {
                x_final = 0;
                y_final = 0;
            }

            _size = new Vector2Int(x_final, y_final);
        }

        #region Личные методы

        [Button]
        void ReorderAllTileLayerOrders()
        {
            TilemapRenderer tilemapRenderer = TileMap_objects.GetComponent<TilemapRenderer>();

            // Получаем всех детей объекта
            Transform[] children = GetComponentsInChildren<Transform>();

            // Проходимся по каждому дочернему объекту
            foreach (Transform child in children)
            {
                // Получаем компонент Tilemap
                TilemapRenderer tilemap = child.GetComponent<TilemapRenderer>();

                // Если компонент Tilemap присутствует, устанавливаем Order in Layer
                if (tilemap != null)
                {
                    tilemap.sortingOrder = child.GetSiblingIndex(); // Устанавливаем Order in Layer в порядке индекса дочернего объекта

                    if (tilemapRenderer == tilemap)
                    {
                        MG_Settings.Map_ObjectTilemapSpriteOrder.Value = tilemap.sortingOrder;
                    }
                }
            }
        }
        #endregion Личные методы
    }
}