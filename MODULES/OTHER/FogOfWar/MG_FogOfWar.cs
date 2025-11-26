using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.Pathfinding;
using MG_HexGameTBS.LineOfSight;
using MG_HexGameTBS.TurnControl;
using MG_Base.LineOfSight;
using System;

namespace MG_HexGameTBS.FogOfWar
{
    public class MG_FogOfWar : MonoBehaviour
    {
        private static MG_FogOfWar _instance;
        private static bool _isEditorMode; ///True = видимость по всей карте для редактора

        public static Action<MG_Faction> OnReenableFogOfWar;
        public static Action<MG_Faction> OnEnableFogOfWar;
        public static Action<MG_Faction> OnDisableFogOfWar;
        public static Action<MG_Faction> OnRedrawFogOfWar;

        #region Поля + необходимые модули/компоненты 
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_GlobalHexMap _map;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_TurnManager _turnManager;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] Tile _fogTile;
        #endregion Поля + необходимые модули/компоненты

        #region Поля
        [BoxGroup("Debug"), SerializeField] bool _isEditorModeActive = false;///Нужен чтобы переключать между режимом редактора и игровым.
        #endregion Поля

        #region Свойства       
        public Tile FogTile { get => _fogTile; }
        public static MG_FogOfWar Instance { get => _instance;  }
        public bool IsEditorMode { get => _isEditorMode;  }
        #endregion Свойства

        #region Методы UNITY
        void Awake()
        {
            _map = _map ?? MG_GameManager.GlobalHexMap;
            _turnManager = _turnManager ?? MG_GameManager.TurnManager;

            if (!_instance)
                _instance = this;
            else
                Debug.Log("<color=orange>MG_FogOfWar Awake(): найдет лишний _instance.</color>");

            if (_fogTile == null) Debug.Log("<color=red>MG_FogOfWar Awake(): '_fogTile' не задан!</color>", this);
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void RedrawBlackFogOnAllCells()
        {
            var cells = _map.GetAllCells_UNPROTECTED();
            foreach (var cell in cells)
            {
                _map.PlaceBlackFog(cell.pos);
            }
        }

        [Button]
        public void DisableFogOfWar(MG_Faction side)
        {
            if (_isEditorMode)
                _isEditorMode = false;

            if (side.IsFogDeactivated)
            {
                Debug.Log("DisableFogOfWar(): ALREADY DISABLED FOG OF WAR, SKIPPED FOR: " + side.name);
                return;
            }

            side.SetFogDeactivationStatus(true);
            Debug.Log("<color=orange>DisableFogOfWar(): REVEALING FOR: </color>" + side.name);
            OnDisableFogOfWar?.Invoke(side);
        }

        [Button]
        public void EnableFogOfWar(MG_Faction side)
        {
            if (_isEditorMode)
                _isEditorMode = false;

            if (side.IsFogDeactivated == false)
            {
                Debug.Log("EnableFogOfWar(): ALREADY ENABLED FOG OF WAR, SKIPPED FOR :" + side.name);
                return;
            }

            side.SetFogDeactivationStatus(false);
            Debug.Log("EnableFogOfWar(): ENABLING FOG OF WAR FOR :" + side.name);
            OnEnableFogOfWar?.Invoke(side);
        }

        [Button]
        public void DisableFogOfWarCurrentSide()
        {
            MG_Faction side = _turnManager.CurrentPlayer;
            DisableFogOfWar(side);
        }

        [Button]
        public void EnableFogOfWarCurrentSide()
        {
            MG_Faction side = _turnManager.CurrentPlayer;
            EnableFogOfWar(side);
        }

        [Button]
        public void ReenabletFogOfWarCurrentSide_KeepVisible()
        {
            Debug.Log("MG ResetFogOfWarCurrentSide()");
            MG_Faction currentSide = _turnManager.CurrentPlayer;
            ReenableFogOfWar_KeepVisible(currentSide);
        }

        public void ReenableFogOfWar_KeepVisible(MG_Faction side)
        {
            if (_isEditorMode)
                _isEditorMode = false;

            EnableFogOfWar(side);
            side.ForgetAllDiscoveredCells();
            ///RedrawBlackFogOnAllCells();
            OnReenableFogOfWar?.Invoke(side);
        }

        [Button]
        public void RedrawFogOfWarCurrentSide()
        {
            MG_Faction currentSide = _turnManager.CurrentPlayer;
            RedrawFogOfWar(currentSide);
        }

        public void RedrawFogOfWar(MG_Faction side)
        {
            if (_isEditorMode)
                _isEditorMode = false;

            if (side.IsFogDeactivated)
            {
                Debug.Log("RedrawFogOfWar(): FOG OF WAR IS DISABLED!, SKIPPED FOR: " + side.name);
                return;
            }

            ///EnableFogOfWar(side);
            OnRedrawFogOfWar?.Invoke(side);///Реализовано в LineOfSight
        }

        [Button]
        public void RevealAllCells_ForMapEditor()
        {
            _isEditorMode = true;
            _map.RevealAllCells();
            MG_Faction.ForceRelevealEverything_ForEditor();
        }
        #endregion Публичные методы

        #region Личные методы
        #endregion Личные методы
    }
}
