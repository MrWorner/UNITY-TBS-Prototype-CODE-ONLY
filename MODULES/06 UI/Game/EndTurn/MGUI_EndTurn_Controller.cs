using MG_Base.PlaybleObjects;
using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.TurnControl;
using MG_HexGameTBS.UI.ScenarioEditor;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MG_HexGameTBS.UI
{
    public class MGUI_EndTurn_Controller : MonoBehaviour
    {
        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MGUI_EndTurn_View _view;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MGUI_ToolsSelectorController _toolsSelectorController;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_TurnManager _turnManager;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_GlobalMapControl _mouseS_GlobalMapControl;
        #endregion

        #region Поля
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private List<MG_HexDivision> _unorderedUnits = new List<MG_HexDivision>();
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_HexDivision _currentlySelectedUnit;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private int _cycleUnitIndex = -1;
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;//Должен быть в каждом классе
        #endregion

        #region Методы UNITY
        private void Awake()
        {
            if (_view == null) DebugUtils.LogMissingReference(this, nameof(_view));
            if (_toolsSelectorController == null) DebugUtils.LogMissingReference(this, nameof(_toolsSelectorController));
            if (_turnManager == null) DebugUtils.LogMissingReference(this, nameof(_turnManager));
            if (_mouseS_GlobalMapControl == null) DebugUtils.LogMissingReference(this, nameof(_mouseS_GlobalMapControl));

            _view.Button_EndTurn.onClick.AddListener(OnMainActionButtonClicked);
            _view.Button_ForceEndTurn.onClick.AddListener(_turnManager.EndTurn);
        }

        private void OnEnable()
        {
            _toolsSelectorController.OnCategoryChosen += Activate;
            _toolsSelectorController.OnCategoryUnchosen += Deactivate;
            _turnManager.OnFactionTurnStart += HandleFactionTurnStart;
            MG_HexDivision.OnOrderGiven += HandleUnitOrderGiven;
            _mouseS_GlobalMapControl.OnDivisionSelected += HandleDivisionSelected;
            _mouseS_GlobalMapControl.OnDivisionDeselected += HandleDivisionDeselected;
        }

        private void OnDisable()
        {
            _toolsSelectorController.OnCategoryChosen -= Activate;
            _toolsSelectorController.OnCategoryUnchosen -= Deactivate;
            _turnManager.OnFactionTurnStart -= HandleFactionTurnStart;
            MG_HexDivision.OnOrderGiven -= HandleUnitOrderGiven;
            _mouseS_GlobalMapControl.OnDivisionSelected -= HandleDivisionSelected;
            _mouseS_GlobalMapControl.OnDivisionDeselected -= HandleDivisionDeselected;
        }
        #endregion

        #region Публичные методы
        public void UpdateEndTurnButtonState()
        {
            if (_turnManager.CurrentFactionTurn == null || _turnManager.CurrentFactionTurn.Type != PlayerType.Player)
            {
                return;
            }

            _unorderedUnits = _turnManager.CurrentFactionTurn.Divisions.Where(d => !d.HasBeenOrdered).ToList();
            int count = _unorderedUnits.Count;

            if (_currentlySelectedUnit != null)
            {
                if (count > 0)
                {
                    _view.Button_EndTurn_Text.text = $"Skip Unit ({count})";
                }
                else
                {
                    _view.Button_EndTurn_Text.text = $"Skip Unit";
                }
                ColoredDebug.CLog(gameObject, "<color=cyan>EndTurnController:</color> Кнопка обновлена: <color=yellow>Skip Unit ({0})</color>, так как выбран юнит <color=lime>{1}</color>.", _ColoredDebug, count, _currentlySelectedUnit.name);
            }
            else
            {
                if (count == 0)
                {
                    _view.Button_EndTurn_Text.text = "End Turn";
                    ColoredDebug.CLog(gameObject, "<color=cyan>EndTurnController:</color> Кнопка обновлена: <color=green>End Turn</color>. Юнитов без приказов не осталось.", _ColoredDebug);
                }
                else
                {
                    _view.Button_EndTurn_Text.text = $"Waiting Orders ({count})";
                    ColoredDebug.CLog(gameObject, "<color=cyan>EndTurnController:</color> Кнопка обновлена: <color=white>Waiting Orders ({0})</color>. Юнит не выбран.", _ColoredDebug, count);
                }
            }
        }
        #endregion

        #region Личные методы
        private void Activate(MGUI_ToolsSelectorController.ChosenMode mode)
        {
            if (mode == MGUI_ToolsSelectorController.ChosenMode.Cursor)
            {
                ///_view.ShowTooltip();
                HandleFactionTurnStart(_turnManager.CurrentFactionTurn);
                _view.AntiClicks.SetActive(false);
            }
        }

        private void Deactivate(MGUI_ToolsSelectorController.ChosenMode mode)
        {
            if (mode == MGUI_ToolsSelectorController.ChosenMode.Cursor)
            {
                ///_view.Hide();
                _view.AntiClicks.SetActive(true);
            }
        }

        private void HandleFactionTurnStart(MG_Faction faction)
        {
            if (faction != null && faction.Type == PlayerType.Player)
            {
                ColoredDebug.CLog(gameObject, "<color=cyan>EndTurnController:</color> <color=green>Начало хода</color> для фракции <color=yellow>{0}</color>. Сброс состояния.", _ColoredDebug, faction.name);
                _cycleUnitIndex = -1;
                _currentlySelectedUnit = null;
                UpdateEndTurnButtonState();
            }
        }

        private void HandleDivisionSelected(MG_HexDivision division)
        {
            ColoredDebug.CLog(gameObject, "<color=cyan>EndTurnController:</color> Получено событие: <color=green>Юнит выбран</color> -> <color=yellow>{0}</color>.", _ColoredDebug, division.name);
            _currentlySelectedUnit = division;
            UpdateEndTurnButtonState();
        }

        private void HandleDivisionDeselected(MG_HexDivision division)
        {
            ColoredDebug.CLog(gameObject, "<color=cyan>EndTurnController:</color> Получено событие: <color=red>Выбор с юнита снят</color> -> <color=yellow>{0}</color>.", _ColoredDebug, division.name);
            if (_currentlySelectedUnit != null && _currentlySelectedUnit.EqualsUID(division))
            {
                _currentlySelectedUnit = null;
                _cycleUnitIndex = -1;
                UpdateEndTurnButtonState();
            }
        }

        private void HandleUnitOrderGiven()
        {
            ColoredDebug.CLog(gameObject, "<color=cyan>EndTurnController:</color> Получено событие: <color=lime>Юниту отдан приказ</color>. Обновление состояния кнопки.", _ColoredDebug);
            _cycleUnitIndex = -1; // Сбрасываем индекс, чтобы цикл начался заново
            UpdateEndTurnButtonState();
        }

        private void OnMainActionButtonClicked()
        {
            ColoredDebug.CLog(gameObject, "<color=cyan>EndTurnController:</color> <color=magenta>Кнопка нажата!</color> Текущий текст: <color=yellow>'{0}'</color>.", _ColoredDebug, _view.Button_EndTurn_Text.text);

            // --- СЛУЧАЙ 1: Выбран юнит. Значит, мы его пропускаем. ---
            if (_currentlySelectedUnit != null)
            {
                ColoredDebug.CLog(gameObject, "<color=orange>EndTurnController:</color> Действие: <color=yellow>Пропустить выбранного юнита</color> <color=lime>{0}</color>.", _ColoredDebug, _currentlySelectedUnit.name);
                _currentlySelectedUnit.SetOrderReceived();

                _currentlySelectedUnit.Visuals.StopPulsatingBackground();

                // Проверяем, остались ли ЕЩЕ юниты ПОСЛЕ пропуска.
                var remainingUnits = _turnManager.CurrentFactionTurn.Divisions.Where(d => !d.HasBeenOrdered).ToList();
                if (remainingUnits.Any())
                {
                    // Юниты еще есть - выбираем следующего.
                    CycleToNextUnorderedUnit();
                }
                else
                {
                    // Это был последний юнит. Просто сбрасываем выделение.
                    // Кнопка сама обновится на "End Turn" через обработчики событий.
                    _mouseS_GlobalMapControl.ResetSelectionAndState();
                }
            }
            // --- СЛУЧАЙ 2: Юнит не выбран. ---
            else
            {
                // Проверяем, есть ли вообще юниты без приказа.
                var unorderedUnits = _turnManager.CurrentFactionTurn.Divisions.Where(d => !d.HasBeenOrdered).ToList();
                if (unorderedUnits.Any())
                {
                    // Если есть, то кнопка работала в режиме "Waiting Orders" - выбираем следующего.
                    CycleToNextUnorderedUnit();
                }
                else
                {
                    // Если нет, то кнопка работала в режиме "End Turn" - завершаем ход.
                    ColoredDebug.CLog(gameObject, "<color=orange>EndTurnController:</color> Действие: <color=green>Завершить ход</color>.", _ColoredDebug);
                    _turnManager.EndTurn();
                }
            }
        }

        private void CycleToNextUnorderedUnit()
        {
            var unitsToCycle = _turnManager.CurrentFactionTurn.Divisions.Where(d => !d.HasBeenOrdered).ToList();
            if (!unitsToCycle.Any())
            {
                // Если по какой-то причине юнитов не нашлось, просто сбрасываем состояние.
                // Кнопка сама обновится на "End Turn".
                _mouseS_GlobalMapControl.ResetSelectionAndState();
                return;
            }

            _cycleUnitIndex++;
            if (_cycleUnitIndex >= unitsToCycle.Count)
            {
                _cycleUnitIndex = 0;
            }

            MG_HexDivision unitToFocus = unitsToCycle[_cycleUnitIndex];
            ColoredDebug.CLog(gameObject, "<color=orange>EndTurnController:</color> Действие: <color=white>Выбор следующего юнита</color>. Индекс: <color=yellow>{0}</color>, Юнит: <color=lime>{1}</color>.", _ColoredDebug, _cycleUnitIndex, unitToFocus.name);

            if (MG_CameraController.Instance != null)
            {
                MG_CameraController.Instance.FocusOnCell(unitToFocus.GetCurrentPos());
            }

            _mouseS_GlobalMapControl.ForceSelectUnit(unitToFocus);
        }
        #endregion
    }
}