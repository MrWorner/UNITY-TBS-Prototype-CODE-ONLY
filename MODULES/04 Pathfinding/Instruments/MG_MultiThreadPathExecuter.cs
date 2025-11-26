//////////////////////////////////////////////////////////////////////////
//
//	IPriorityQueue.cs
//	Автор: Crooked Head
//  Unity Store: https://assetstore.unity.com/packages/templates/systems/turn-based-strategy-framework-50282
//	
//	Описание:	Обрабатывает нахождение пути на другом потоке
//		    
/////////////////////////////////////////////////////////////////////////////////

using DigitalRuby.Threading;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.PlaybleObjects;

namespace MG_HexGameTBS.Pathfinding
{
    public class MG_MultiThreadPathExecuter : MonoBehaviour
    {
        #region Поля 
        //[PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private EZThread _EZThread;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private bool _isRunning;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private bool _isReady;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private MG_HexDivision _chosenUnit;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private MG_Faction _chosenSide;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private int _resultSize = -1;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private IReadOnlyCollection<Map.Terrain> _unwalkableGroundTypes;
        private Vector2Int _chosenStarterCellPos = new Vector2Int(-999,-999);
        private Vector2Int _chosenDestinationPos = new Vector2Int(-999, -999);
        private List<(Vector2Int, int)> _result = new List<(Vector2Int, int)>();
        #endregion Поля 

        #region Свойства 
        public bool IsReady { get => _isReady; }
        public bool IsRunning { get => _isRunning; }
        #endregion Свойства 

        #region Unity
        private void Awake()
        {
            //if (_EZThread == null) Debug.Log("<color=red>MG_MultiThreadPathExecuter Awake(): объект '_EZThread' не прикреплен!</color>");
        }
        #endregion Unity

        #region Публичные методы 
        public void Execute(MG_HexDivision chosenUnit, Vector2Int chosenDestinationPos)
        {
            if (_isRunning == false)
            {
                _isRunning = true;
            }
            //else
            //{
            //    Debug.Log("RESET!!!!!!!!!!!!");
            //    EZThread.Reset();//NEW
            //}

            if (_isReady)
            {
                _isReady = false;
            }

            _chosenUnit = chosenUnit;
            _chosenDestinationPos = chosenDestinationPos;
            //_chosenCellPosition = chosenDestination.Pos;
            EZThread.ExecuteInBackground(StartThreadWork);
        }

        public void Execute(Vector2Int starterCellPos, Vector2Int endCellPos, IReadOnlyCollection<Map.Terrain> unwalkableGroundTypes)
        {
            if (_isRunning == false)
            {
                _isRunning = true;
            }

            if (_isReady)
            {
                _isReady = false;
            }
            //_chosenSide = side;            
            _chosenStarterCellPos = starterCellPos;
            _chosenDestinationPos = endCellPos;
            _unwalkableGroundTypes = unwalkableGroundTypes;
            //_chosenCellPosition = chosenDestination.Pos;
            EZThread.ExecuteInBackground(StartThreadWork_RoadsAndRivers);
        }

        public void ExecuteForCliffs(Vector2Int starterCellPos, Vector2Int endCellPos, IReadOnlyCollection<Map.Terrain> unwalkableGroundTypes)
        {
            if (_isRunning == false)
            {
                _isRunning = true;
            }

            if (_isReady)
            {
                _isReady = false;
            }
            //_chosenSide = side;            
            _chosenStarterCellPos = starterCellPos;
            _chosenDestinationPos = endCellPos;
            _unwalkableGroundTypes = unwalkableGroundTypes;
            //_chosenCellPosition = chosenDestination.Pos;
            EZThread.ExecuteInBackground(StartThreadWork_Cliffs);
        }

        private void StartThreadWork()
        {
            //System.Threading.Thread.Sleep(2000);
            List<(Vector2Int, int)> path = _chosenUnit.Movement.FindPath(_chosenDestinationPos);

            //результат
            _result = path.ToList();
            _resultSize = _result.Count();
            _isRunning = false;
            _isReady = true;
        }

        private void StartThreadWork_RoadsAndRivers()
        {
            //List<(Vector2Int, int)> path = MG_AStarPathfinding.FindPathWithCosts_MapTools(_chosenStarterCellPos, _chosenDestinationPos, _unwalkableGroundTypes);
            List<(Vector2Int, int)> path = MG_AStarPathfinding_EDITOR.FindPath(_chosenStarterCellPos, _chosenDestinationPos, _unwalkableGroundTypes, false);
            path.Add((_chosenStarterCellPos, 0));
            //результат
            _result = path.ToList();
            _resultSize = _result.Count();
            _isRunning = false;
            _isReady = true;
        }

        private void StartThreadWork_Cliffs()
        {
            //List<(Vector2Int, int)> path = MG_AStarPathfinding.FindPathWithCosts_MapTools(_chosenStarterCellPos, _chosenDestinationPos, _unwalkableGroundTypes);
            List<(Vector2Int, int)> path = MG_AStarPathfinding_EDITOR.FindPath_Cliffs(_chosenStarterCellPos, _chosenDestinationPos, _unwalkableGroundTypes);
            path.Add((_chosenStarterCellPos, 0));
            //результат
            _result = path.ToList();
            _resultSize = _result.Count();
            _isRunning = false;
            _isReady = true;
        }

        public List<(Vector2Int, int)> GetResult()
        {
            _isReady = false;
            List<(Vector2Int, int)> resultCopy = _result.ToList();

            return resultCopy;
        }
        #endregion Публичные методы  
    }
}

