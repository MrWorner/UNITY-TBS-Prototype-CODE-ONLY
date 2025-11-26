/////////////////////////////////////////////////////////////////////////////////
//
//	MG_GameSenarioTestCeator.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//
//	Описание:	Тестовый класс для расстановки необходимых объектов на карте
//  Замечания: ---
//
/////////////////////////////////////////////////////////////////////////////////

using MG_HexGameTBS.GameManager;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.Minimap;
using System;
using MG_HexGameTBS.MapGenerator;
using MG_HexGameTBS.FogOfWar;
using MG_HexGameTBS.Unit;

namespace MG_HexGameTBS.Test
{
    public class MG_GameSenarioTestCeator : MonoBehaviour
    {
        private static MG_GameSenarioTestCeator _instance;
        public static MG_GameSenarioTestCeator Instance { get => _instance; }

        [Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [Required(InfoMessageType.Error), SerializeField] private MG_Faction _sidePC;
        [Required(InfoMessageType.Error), SerializeField] private MG_Faction _sideEnemy;
        [Required(InfoMessageType.Error), SerializeField] private MG_HexResourceLibrary resourceLibrary;
        [Required(InfoMessageType.Error), SerializeField] private MG_MiniMap _miniMapTargetCameraHelper;

        [Required(InfoMessageType.Error), SerializeField] private MG_HexDivisionTypeSO _hexUnitType_MVC;
        [Required(InfoMessageType.Error), SerializeField] private MG_HexDivisionTypeSO _hexUnitType_Buggy;
        [Required(InfoMessageType.Error), SerializeField] private MG_MapGenerator_ResourcePlacer _resourcePlacer;
        [Required(InfoMessageType.Error), SerializeField] private MG_MapGenerator_PlayerSpawn _playerSpawnGenerator;
        [Required(InfoMessageType.Error), SerializeField] private List<MG_UnitTypeSO> _unitTypes;

        List<Map.Terrain> _exceptionGroundTypes = new List<Map.Terrain>() { Map.Terrain.Mountains, Map.Terrain.Ocean, Map.Terrain.Lake };
        Vector2Int _minMapSize = new Vector2Int(10, 10);

        private void Awake()
        {
            _instance = this;
            _map = _map ?? MG_GameManager.GlobalHexMap;
            if (_sidePC == null) Debug.Log("<color=red>MG_GameSenarioTestCeator Awake(): MISSING COMPONENT! _sidePC</color>", this);
            if (_sideEnemy == null) Debug.Log("<color=red>MG_GameSenarioTestCeator Awake(): MISSING COMPONENT! _sideEnemy</color>", this);
            if (resourceLibrary == null) Debug.Log("<color=red>MG_GameSenarioTestCeator Awake(): MISSING COMPONENT! resourceLibrary</color>", this);
            if (_miniMapTargetCameraHelper == null) Debug.Log("<color=red>MG_GameSenarioTestCeator Awake(): MISSING COMPONENT! _miniMap</color>", this);
        
            if (_hexUnitType_Buggy == null) Debug.Log("<color=red>MG_GameSenarioTestCeator Awake(): MISSING COMPONENT! _hexUnitType_Buggy</color>", this);
            if (_hexUnitType_MVC == null) Debug.Log("<color=red>MG_GameSenarioTestCeator Awake(): MISSING COMPONENT! _hexUnitType_MVC</color>", this);
            if (_resourcePlacer == null) Debug.Log("<color=red>MG_GameSenarioTestCeator Awake(): MISSING COMPONENT! _resourcePlacer</color>", this);
            if (_playerSpawnGenerator == null) Debug.Log("<color=red>MG_GameSenarioTestCeator Awake(): MISSING COMPONENT! _playerSpawnGenerator</color>", this);
        }

        #region Публичные методы
        public void GenerateScenario2025()
        {
            Debug.Log("<color=green>GenerateScenario2025()</color>", this);

            _resourcePlacer.StartGeneration();
            _playerSpawnGenerator.StartGeneration();

            MG_FogOfWar.Instance.RedrawFogOfWarCurrentSide();


            var PlayerSpawnPoint =_map.GetRandomPlayerSpawnPoint();
            Vector3 realPos = _map.TileMap.CellToWorld((Vector3Int) PlayerSpawnPoint);
            
            Camera mainCamera;
            mainCamera = Camera.main;

            _map.CreateDivisionOnFreeCell(PlayerSpawnPoint, _hexUnitType_MVC, _sidePC);

            var division = _map.CreateDivisionOnFreeCell(PlayerSpawnPoint, _hexUnitType_Buggy, _sidePC);

            foreach (var unitType in _unitTypes)
            {
                //if (UnityEngine.Random.Range(0,100) >= 75)
                //{
                    division.AddUnitToDvision(unitType);
                //}               
            }

            
            foreach (var unitType in _unitTypes)
            {
                //if (UnityEngine.Random.Range(0,100) >= 75)
                //{
                    division.AddUnitToDvision(unitType);
                //}               
            }
            foreach (var unitType in _unitTypes)
            {
                //if (UnityEngine.Random.Range(0,100) >= 75)
                //{
                    division.AddUnitToDvision(unitType);
                //}               
            }
            

            _map.CreateDivisionOnFreeCell(PlayerSpawnPoint, _hexUnitType_MVC, _sidePC);

            Vector3 newPosition = new Vector3(realPos.x, realPos.y, mainCamera.transform.position.z);
            mainCamera.transform.position = newPosition;

            ///UI.MGUI_UnitFormation.Instance.ShowWindow(division);
        }
        #endregion Публичные методы

        #region Личные методы
        #endregion Личные методы
    }
}
