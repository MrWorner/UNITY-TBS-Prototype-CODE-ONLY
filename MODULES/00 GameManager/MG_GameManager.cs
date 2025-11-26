using MG_Base.Control;
using MG_Base.QueueManager;
using MG_Base.СSharpExtension;
using MG_HexGameTBS.RiverBetweenCells;
using MG_HexGameTBS.Cleaner;
using MG_HexGameTBS.FogOfWar;
using MG_HexGameTBS.HexArrow;
using MG_HexGameTBS.LineOfSight;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.MapGenerator;
using MG_HexGameTBS.Minimap;
using MG_HexGameTBS.Pathfinding;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.PlayerBorder;
using MG_HexGameTBS.River;
using MG_HexGameTBS.Road;
using MG_HexGameTBS.SaveLoad;
using MG_HexGameTBS.TurnControl;
using MG_HexGameTBS.UI;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MG_HexGameTBS.Cliffs;
using Obvious.Soap;
using MG_HexGameTBS.EarthquakeTrench;
using MG_HexGameTBS.Building;
using MG_HexGameTBS.Control.Strategy;

namespace MG_HexGameTBS.GameManager
{
    public class MG_GameManager : CS_Singleton<MG_GameManager>
    {
        #region Поля: необходимые модули
        [BoxGroup("00 Модуль GameManager"), Required(InfoMessageType.Error), SerializeField] MG_GameManager _gameCore;
        [BoxGroup("00 Модуль GameManager"), Required(InfoMessageType.Error), SerializeField] MG_GameStarter _gameStarter;
        [BoxGroup("01 Модуль Control"), Required(InfoMessageType.Error), SerializeField] MG_PlayerController _playerController;
        [BoxGroup("01 Модуль Control"), Required(InfoMessageType.Error), SerializeField] MG_MouseS_BuildingPlacement _mouseS_BuildingPlacement;
        [BoxGroup("02 Модуль Map"), Required(InfoMessageType.Error), SerializeField] MG_GlobalHexMap _globalHexMap;
        [BoxGroup("XX - Модуль генератора карты"), Required(InfoMessageType.Error), SerializeField] MG_MapGenerator _mapGenerator;
        [BoxGroup("XX - Модуль пошагового менеджера"), Required(InfoMessageType.Error), SerializeField] MG_TurnManager _turnManager;
        [BoxGroup("XX - Модуль Туман войны"), Required(InfoMessageType.Error), SerializeField] MG_FogOfWar _fogOfWar;
        [BoxGroup("XX - Модуль загрузки карты"), Required(InfoMessageType.Error), SerializeField] MG_LoadGame _loadGame;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_HexArrowLayer _arrowLayerManager;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_PathAreaVisualizator _pathAreaVisualizator;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_MultiThreadPathExecuter _multiThreadPathExecuter;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_UnderMouseCellStroke _underMouseCellTarget;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_HexRiverBetweenCellsBuilder _hexRiverBetweenCellsBuilder;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_LineOfSight _lineOfSight;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_HexRiverBuilder _hexRiverBuilder;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_HexResourceManager _resourceManager;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_HexRiverLibrary _riverTileLibrary;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_HexDivisionHighlighterSettings _unitHighlighterSettings;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_HexBorderLibrary _hexBorderLibrary;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_HexRoadLibrary _hexRoadLibrary;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_HexRoadBuilder _hexRoadBuilder;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_HexDivisionObjectFactory _unitObjectFactory;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_BuildingFactory _buildingtFactory;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_GameCleaner _gameCleaner;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_MiniMap _miniMap;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_HexResourceLibrary _resourceLibrary;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_QueueManager _queueManager;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] WN_BattleScreenController _WN_BattleScreenController;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_HexDivisionTypeLibrary _hexUnitTypeLibrary;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_HexCliffsLibrary _hexCliffsLibrary;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_HexCliffsBuilder _hexCliffsBuilder;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_HexEarthquakeTrenchBuilder _hexEarthquakeTrenchBuilder;
        [BoxGroup("XX - Модуль"), Required(InfoMessageType.Error), SerializeField] MG_MouseS_GlobalMapControl _mouseS_GlobalMapControl;

        [BoxGroup("XX - Переменные"), Required(InfoMessageType.Error), SerializeField] IntVariable _riverCost_Water;
        [BoxGroup("XX - Переменные"), Required(InfoMessageType.Error), SerializeField] IntVariable _riverCost_Toxic;
        [BoxGroup("XX - Переменные"), Required(InfoMessageType.Error), SerializeField] IntVariable _riverCost_Lava;
        #endregion Поля: необходимые модули

        #region Свойства
        public static MG_MapGenerator MapGenerator { get => Instance._mapGenerator; }
        public static MG_TurnManager TurnManager { get => Instance._turnManager; }
        public static MG_FogOfWar FogOfWar { get => Instance._fogOfWar; }
        public static MG_LoadGame LoadGame { get => Instance._loadGame; }
        public static MG_PlayerController PlayerController { get => Instance._playerController; }
        public static MG_GameStarter GameStarter { get => Instance._gameStarter; }
        public static MG_GlobalHexMap GlobalHexMap { get => Instance._globalHexMap; }
        public static MG_HexArrowLayer ArrowLayerManager { get => Instance._arrowLayerManager; }
        public static MG_PathAreaVisualizator PathAreaVisualizator { get => Instance._pathAreaVisualizator; }
        public static MG_MultiThreadPathExecuter MultiThreadPathExecuter { get => Instance._multiThreadPathExecuter; }
        public static MG_UnderMouseCellStroke UnderMouseCellTarget { get => Instance._underMouseCellTarget; }
        public static MG_HexRiverBetweenCellsBuilder HexRiverBetweenCellsBuilder { get => Instance._hexRiverBetweenCellsBuilder; }
        public static MG_LineOfSight LineOfSight { get => Instance._lineOfSight; }
        public static MG_HexRiverBuilder HexRiverBuilder { get => Instance._hexRiverBuilder; }
        public static MG_HexResourceManager ResourceManager { get => Instance._resourceManager; }
        public static MG_HexRiverLibrary RiverTileLibrary { get => Instance._riverTileLibrary; }
        public static MG_HexDivisionHighlighterSettings UnitHighlighterSettings { get => Instance._unitHighlighterSettings; }
        public static MG_HexBorderLibrary HexBorderLibrary { get => Instance._hexBorderLibrary; }
        public static MG_HexRoadLibrary HexRoadLibrary { get => Instance._hexRoadLibrary; }
        public static MG_HexRoadBuilder HexRoadBuilder { get => Instance._hexRoadBuilder; }
        public static MG_HexDivisionObjectFactory UnitObjectFactory { get => Instance._unitObjectFactory; }
        public static MG_GameCleaner GameCleaner { get => Instance._gameCleaner; }
        public static MG_MiniMap MiniMap { get => Instance._miniMap; }
        public static MG_HexResourceLibrary ResourceLibrary { get => Instance._resourceLibrary; }
        public static MG_QueueManager QueueManager { get => Instance._queueManager; }
        public static WN_BattleScreenController WN_BattleScreenController { get => Instance._WN_BattleScreenController; }
        public static MG_HexDivisionTypeLibrary HexUnitTypeLibrary { get => Instance._hexUnitTypeLibrary; }
        public static MG_HexCliffsLibrary HexCliffsLibrary { get => Instance._hexCliffsLibrary; }
        public static MG_HexCliffsBuilder HexCliffsBuilder { get => Instance._hexCliffsBuilder; }
        public static MG_HexEarthquakeTrenchBuilder HexEarthquakeTrenchBuilder { get => Instance._hexEarthquakeTrenchBuilder; }
        public static IntVariable RiverCost_Water { get => Instance._riverCost_Water; }
        public static IntVariable RiverCost_Toxic { get => Instance._riverCost_Toxic; }
        public static IntVariable RiverCost_Lava { get => Instance._riverCost_Lava; }
        public static MG_BuildingFactory BuildingtFactory { get => Instance._buildingtFactory; }
        public static MG_MouseS_BuildingPlacement MouseS_BuildingPlacement { get => Instance._mouseS_BuildingPlacement; }
        public static MG_MouseS_GlobalMapControl MouseS_GlobalMapControl { get => Instance._mouseS_GlobalMapControl; }
        #endregion Свойства

        #region Unity 
        private void Awake()
        {
            if (_instance == null) { _instance = this; } else { DebugUtils.LogInstanceAlreadyExists(this, _instance); }

            if (_gameCore == null) DebugUtils.LogMissingReference(this, nameof(_gameCore));
            if (_gameStarter == null) DebugUtils.LogMissingReference(this, nameof(_gameStarter));
            if (_playerController == null) DebugUtils.LogMissingReference(this, nameof(_playerController));
            if (_mouseS_BuildingPlacement == null) DebugUtils.LogMissingReference(this, nameof(_mouseS_BuildingPlacement));
            if (_globalHexMap == null) DebugUtils.LogMissingReference(this, nameof(_globalHexMap));
            if (_mapGenerator == null) DebugUtils.LogMissingReference(this, nameof(_mapGenerator));
            if (_turnManager == null) DebugUtils.LogMissingReference(this, nameof(_turnManager));
            if (_fogOfWar == null) DebugUtils.LogMissingReference(this, nameof(_fogOfWar));
            if (_loadGame == null) DebugUtils.LogMissingReference(this, nameof(_loadGame));
            if (_arrowLayerManager == null) DebugUtils.LogMissingReference(this, nameof(_arrowLayerManager));
            if (_pathAreaVisualizator == null) DebugUtils.LogMissingReference(this, nameof(_pathAreaVisualizator));
            if (_multiThreadPathExecuter == null) DebugUtils.LogMissingReference(this, nameof(_multiThreadPathExecuter));
            if (_underMouseCellTarget == null) DebugUtils.LogMissingReference(this, nameof(_underMouseCellTarget));
            if (_hexRiverBetweenCellsBuilder == null) DebugUtils.LogMissingReference(this, nameof(_hexRiverBetweenCellsBuilder));
            if (_lineOfSight == null) DebugUtils.LogMissingReference(this, nameof(_lineOfSight));
            if (_hexRiverBuilder == null) DebugUtils.LogMissingReference(this, nameof(_hexRiverBuilder));
            if (_resourceManager == null) DebugUtils.LogMissingReference(this, nameof(_resourceManager));
            if (_riverTileLibrary == null) DebugUtils.LogMissingReference(this, nameof(_riverTileLibrary));
            if (_unitHighlighterSettings == null) DebugUtils.LogMissingReference(this, nameof(_unitHighlighterSettings));
            if (_hexBorderLibrary == null) DebugUtils.LogMissingReference(this, nameof(_hexBorderLibrary));
            if (_hexRoadLibrary == null) DebugUtils.LogMissingReference(this, nameof(_hexRoadLibrary));
            if (_hexRoadBuilder == null) DebugUtils.LogMissingReference(this, nameof(_hexRoadBuilder));
            if (_unitObjectFactory == null) DebugUtils.LogMissingReference(this, nameof(_unitObjectFactory));
            if (_buildingtFactory == null) DebugUtils.LogMissingReference(this, nameof(_buildingtFactory));
            if (_gameCleaner == null) DebugUtils.LogMissingReference(this, nameof(_gameCleaner));
            if (_miniMap == null) DebugUtils.LogMissingReference(this, nameof(_miniMap));
            if (_resourceLibrary == null) DebugUtils.LogMissingReference(this, nameof(_resourceLibrary));
            if (_queueManager == null) DebugUtils.LogMissingReference(this, nameof(_queueManager));
            if (_WN_BattleScreenController == null) DebugUtils.LogMissingReference(this, nameof(_WN_BattleScreenController));
            if (_hexUnitTypeLibrary == null) DebugUtils.LogMissingReference(this, nameof(_hexUnitTypeLibrary));
            if (_hexCliffsLibrary == null) DebugUtils.LogMissingReference(this, nameof(_hexCliffsLibrary));
            if (_hexCliffsBuilder == null) DebugUtils.LogMissingReference(this, nameof(_hexCliffsBuilder));
            if (_hexEarthquakeTrenchBuilder == null) DebugUtils.LogMissingReference(this, nameof(_hexEarthquakeTrenchBuilder));
            if (_riverCost_Water == null) DebugUtils.LogMissingReference(this, nameof(_riverCost_Water));
            if (_riverCost_Toxic == null) DebugUtils.LogMissingReference(this, nameof(_riverCost_Toxic));
            if (_riverCost_Lava == null) DebugUtils.LogMissingReference(this, nameof(_riverCost_Lava));
            if (_mouseS_GlobalMapControl == null) DebugUtils.LogMissingReference(this, nameof(_mouseS_GlobalMapControl));
        }
        #endregion
    }
}
