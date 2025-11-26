/////////////////////////////////////////////////////////////////////////////////
//
//	MG_GameStarter.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Главный класс, который запускает все необходимы модули в 	    				
//			    правильной последовательности.
//
/////////////////////////////////////////////////////////////////////////////////

using MG_HexGameTBS.FogOfWar;
using MG_HexGameTBS.MapGenerator;
using MG_HexGameTBS.SaveLoad;
using MG_HexGameTBS.Test;
using MG_HexGameTBS.TurnControl;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MG_HexGameTBS.GameManager
{
    public class MG_GameStarter : MonoBehaviour
    {
        private enum FogOfWarOption { Default, Revealed, Disabled };
        private enum SelectMap { Load, Random, Clear };
        private enum GenerateScenario { Off, On};

        public Action OnInitialized;

        private static MG_GameStarter _instance;

        #region Поля: необходимые модули
        [BoxGroup("необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_MapGenerator _mapGenerator;
        [BoxGroup("необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_TurnManager _turnManager;
        [BoxGroup("необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_FogOfWar _fogOfWar;
        [BoxGroup("необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_LoadGame _loadGame;
        #endregion Поля: необходимые модули

        #region Поля
        [BoxGroup("Settings"), SerializeField] FogOfWarOption _fogOfWarOption = FogOfWarOption.Default;
        [BoxGroup("Settings"), SerializeField] SelectMap _selectMap = SelectMap.Random;
        [BoxGroup("Settings"), SerializeField] GenerateScenario _GgenerateScenario = GenerateScenario.Off;
        #endregion Поля

        //#region Свойства
        //#endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_GameStarter Awake(): найден лишний MG_GameStarter!</color>", this);

            _mapGenerator = _mapGenerator ?? MG_GameManager.MapGenerator;
            _turnManager = _turnManager ?? MG_GameManager.TurnManager;
            _fogOfWar = _fogOfWar ?? MG_GameManager.FogOfWar;
            _loadGame = _loadGame ?? MG_GameManager.LoadGame;
        }

        private void Start()
        {
            ///---ШАГ 1: Сгенерировать карту ИЛИ загрузить карту
            switch (_selectMap)
            {
                case SelectMap.Load:
                    _loadGame.Load();
                    break;
                case SelectMap.Random:
                    _mapGenerator.GenerateMap();
                    break;
                case SelectMap.Clear:
                    _mapGenerator.GenerateEmptyMap();
                    break;
                default:
                    break;
            }

            ///---ШАГ 2: Активировать туман войны
            _fogOfWar.RedrawBlackFogOnAllCells();
           
            ///---ШАГ 3: Активировать менеджер ходов
            _turnManager.Activate();
            
            ///---ШАГ 4: Отключить Туман войны или разведать ЕСЛИ ВКЛЮЧЕНА ОДНА ИЗ ОПЦИЙ!
            switch (_fogOfWarOption)
            {
                case FogOfWarOption.Default:
                    break;
                case FogOfWarOption.Revealed:
                    _fogOfWar.DisableFogOfWarCurrentSide();
                    _fogOfWar.EnableFogOfWarCurrentSide();
                    break;
                case FogOfWarOption.Disabled:
                    _fogOfWar.DisableFogOfWar(_turnManager.CurrentPlayer);
                    break;
                default:
                    break;
            }

            ///---ШАГ 5: ТЕСТОВЫЙ ШАГ: Воссоздать Сценарий
            switch (_GgenerateScenario)
            {
                case GenerateScenario.Off:
                    break;
                case GenerateScenario.On:
                    ///MG_GameSenarioTestCeator.Instance.GenerateScenario2023();
                    MG_GameSenarioTestCeator.Instance.GenerateScenario2025();
                    break;
                default:
                    break;
            }

            OnInitialized?.Invoke();
        }
        #endregion Методы UNITY
    }
}