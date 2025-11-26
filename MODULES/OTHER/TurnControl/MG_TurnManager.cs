using MG_Base.PlaybleObjects;
using MG_HexGameTBS.LineOfSight;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.UI;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MG_HexGameTBS.TurnControl
{
    public class MG_TurnManager : MonoBehaviour
    {
        public UnityAction OnEndTurn;
        public UnityAction<MG_Faction> OnFactionTurnStart;

        private static MG_TurnManager _instance;
        public static MG_TurnManager Instance => _instance;

        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_LineOfSight _lineOfSight;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_FactionList _factionList;
        #endregion

        #region Поля
        [BoxGroup("SETTINGS"), SerializeField] private MG_Faction _currentFactionTurn;
        [BoxGroup("SETTINGS"), SerializeField] private MG_Faction _currentPlayer;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private int _turn = 0;
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        #endregion

        #region Свойства
        public MG_Faction CurrentFactionTurn { get => _currentFactionTurn; }
        public MG_Faction CurrentPlayer { get => _currentPlayer; }
        public int Turn { get => _turn; }
        #endregion

        private Queue<MG_Faction> _turnQueue = new();

        #region Методы UNITY
        private void Awake()
        {
            if (!_instance)
            {
                _instance = this;
            }
            else
            {
                DebugUtils.LogInstanceAlreadyExists(this, _instance);
            }

            if (_lineOfSight == null) DebugUtils.LogMissingReference(this, nameof(_lineOfSight));
            if (_factionList == null) DebugUtils.LogMissingReference(this, nameof(_factionList));
        }

        private void Start()
        {
            Activate();
        }
        #endregion

        #region Публичные методы
        public void Activate()
        {
            if (_factionList.Players.Count == 0)
            {
                ColoredDebug.CLog(gameObject, "<color=red>MG_TurnManager Activate(): '_factionList.Players' пуст!</color>", _ColoredDebug);
                return;
            }
            _turn = 0;
            _currentPlayer = _factionList.Players.First();
            StartNewRound();
        }

        public void EndTurn()
        {
            if (MGUI_EventMessageController.Instance != null)
            {
                MGUI_EventMessageController.Instance.ClearAllMessages();
                ColoredDebug.CLog(gameObject, "<color=yellow>MG_TurnManager:</color> Очистка всех сообщений по завершению хода.", _ColoredDebug);
            }
            OnEndTurn?.Invoke();
            ProceedToNextTurn();
        }
        #endregion

        #region Личные методы
        private void StartNewRound()
        {
            _turn++;
            _turnQueue = new Queue<MG_Faction>(_factionList.Players);
            ColoredDebug.CLog(gameObject, $"<color=yellow>MG_TurnManager:</color> Начинаем новый раунд! <color=cyan>Раунд: {_turn}</color>", _ColoredDebug);

            foreach (var faction in _factionList.Players)
            {
                foreach (var division in faction.Divisions)
                {
                    division.RefreshMovementPoints();
                }

                foreach (var building in faction.BuildingsUnderConstruction.ToList())
                {
                    if (building.ConstructionSite != null)
                    {
                        building.ConstructionSite.ProcessTurn();
                    }
                }
            }
            ProceedToNextTurn();
        }

        private void ProceedToNextTurn()
        {
            int maxIterations = 100;
            int iterations = 0;
            while (_turnQueue.Count > 0 && iterations < maxIterations)
            {
                iterations++;
                _currentFactionTurn = _turnQueue.Dequeue();
                if (_currentFactionTurn.IsEmptySide())
                {
                    ColoredDebug.CLog(gameObject, $"<color=orange>MG_TurnManager:</color> Сторона <color=red>{_currentFactionTurn.name}</color> пуста, пропускаем ход.", _ColoredDebug);
                    continue;
                }
                ColoredDebug.CLog(gameObject, $"<color=yellow>MG_TurnManager:</color> Ход начинает фракция: <color=lime>{_currentFactionTurn.name}</color>.", _ColoredDebug);
                _currentFactionTurn.RefreshAllPlayableObjects();
                _currentFactionTurn.ApplyTurnResourceChanges();
                OnFactionTurnStart?.Invoke(_currentFactionTurn);
                if (_currentFactionTurn.Type == PlayerType.Player)
                {
                    if (_currentPlayer != _currentFactionTurn)
                    {
                        _currentPlayer = _currentFactionTurn;
                        _lineOfSight.SwitchVisibilityMapFor(_currentPlayer);
                        ColoredDebug.CLog(gameObject, $"<color=cyan>MG_TurnManager:</color> Переключаем видимость для игрока: <color=lime>{_currentPlayer.name}</color>.", _ColoredDebug);
                    }
                    ColoredDebug.CLog(gameObject, $"<color=lime>MG_TurnManager:</color> Ход игрока: <color=lime>{_currentFactionTurn.name}</color>, Раунд: <color=cyan>{_turn}</color>", _ColoredDebug);
                    return;
                }
                else
                {
                    ColoredDebug.CLog(gameObject, $"<color=magenta>MG_TurnManager:</color> ИИ <color=lime>{_currentFactionTurn.name}</color> выполняет ход...", _ColoredDebug);
                    SimulateAI(_currentFactionTurn);
                }
            }
            if (iterations >= maxIterations)
            {
                Debug.LogError("MG_TurnManager: Обнаружен потенциальный бесконечный цикл в ProceedToNextTurn()!");
                return;
            }
            StartNewRound();
        }

        private void SimulateAI(MG_Faction faction)
        {
            ColoredDebug.CLog(gameObject, $"<color=magenta>MG_TurnManager:</color> ИИ <color=lime>{faction.name}</color> выполняет ход...", _ColoredDebug);

            // Здесь должна быть логика ИИ - принятие решений, перемещение юнитов и т.д.
            // Например:
            // faction.ExecuteAITurn();
            // или
            // ProcessAIActions(faction);

            ColoredDebug.CLog(gameObject, $"<color=magenta>MG_TurnManager:</color> ИИ <color=lime>{faction.name}</color> завершил ход.", _ColoredDebug);

            // НЕ ВЫЗЫВАЙТЕ EndTurn() здесь!
            // Цикл в ProceedToNextTurn() сам продолжит обработку следующей фракции
        }
        #endregion
    }
}