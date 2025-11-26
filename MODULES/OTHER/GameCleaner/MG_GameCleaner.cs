//////////////////////////////////////////////////////////////////////////////
//
//	MG_GameCleaner.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание: Очистка игровой карты от всех объектов юнитов до самой карты. Может быть использовать для переформирования и перезагрузки карты.
//
/////////////////////////////////////////////////////////////////////////////////

using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.Road;
using MG_HexGameTBS.River;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.RiverBetweenCells;

namespace MG_HexGameTBS.Cleaner
{
    public class MG_GameCleaner : MonoBehaviour
    {
        private static MG_GameCleaner _instance;

        #region Поля: Необходимые модули/компоненты
        //[PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_HexCellTypeLibrary _hexCellTypeLibrary;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_HexResourceManager _resourceManager;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_HexRiverBetweenCellsBuilder _hexAdvancedRiverBuilder;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_FactionList _factionList;
        #endregion Поля: Необходимые модули/компоненты

        #region Методы UNITY
        void Awake()
        {
            _map = _map ?? MG_GameManager.GlobalHexMap;
            //_hexCellTypeLibrary = _hexCellTypeLibrary ?? MG_GameManager.HexCellTypeLibrary;
            _resourceManager = _resourceManager ?? MG_GameManager.ResourceManager;
            _hexAdvancedRiverBuilder = _hexAdvancedRiverBuilder ?? MG_GameManager.HexRiverBetweenCellsBuilder;

            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_GameCleaner Awake(): найден лишний MG_GameCleaner!</color>");

            if (_factionList == null) Debug.Log("<color=red>MG_GameCleaner Awake(): '_factionList' не задан!</color>", this);
        }
        #endregion Методы UNITY

        #region Публичные методы
        [Button]
        public void Execute(bool DestroyCells)
        {
            RemoveAllDivisions();
            //RemoveAllSettlements();          
            RemoveAllRoads();
            RemoveAllRivers();
            RemoveAllRiversBetweenCells();
            RemoveAllResources();
            RemoveAllHeight();
            RemoveAllBorders();
            RemoveAllCliffs();
            RemoveAllEarthquakeTrench();

            if (DestroyCells)
            {
                //_map.DestroyAllCells();
                ClearTilemapsHiddenInformation();
            }
            else
            {
                ClearTilemapsHiddenInformation();
                MG_GameManager.MapGenerator.GenerateEmptyMap(_map.Size);
            }                
        }

        [Button]
        public void RemoveAllRoads()
        {
            _map.RemoveAllRoads();                    
        }

        [Button]
        public void RemoveAllRivers()
        {
            _map.RemoveAllRivers();                    
        }

        [Button]
        public void RemoveAllRiversBetweenCells()
        {
            _map.RemoveAllRiversBetweenCells();                    
        }
        
        public void RemoveAllHeight()
        {
            _map.RemoveAllHeight();
        }
        
        public void RemoveAllCliffs()
        {
            _map.RemoveAllCliffs();
        }

        public void RemoveAllBorders()
        {
            _map.RemoveAllBorders();
        }

        public void RemoveAllEarthquakeTrench()
        {
            _map.RemoveAllEarthquakeTrench();
        }

        /*
        [Button]
        public void RemoveAllSettlements()
        {
            _map.RemoveAllSettlements();
        }
        */

        [Button]
        public void RemoveAllResources()
        {
            _map.RemoveAllResources();
        }
        
        [Button]
        public void RemoveAllDivisions()
        {
            int i = 0;
            IReadOnlyList<MG_Faction> playerList = _factionList.Players;
            if (playerList.Any())
            {
                foreach (MG_Faction player in playerList)
                {
                    i += player.Divisions.Count;
                    player.DestroyAllDivisions();
                }
            }
            ///Debug.Log("<color=orange>Removing all divisions... Total removed: </color>" + i);
        }

        public void ClearTilemapsHiddenInformation()
        {
            _map.TileMap.ClearAllTiles();
            _map.TileMap_objects.ClearAllTiles();
            _map.TileMap.ResizeBounds();
            _map.TileMap_objects.ResizeBounds();
        }

        #endregion Публичные методы
    }
}
