// НАЗНАЧЕНИЕ: Управляет UI-панелью военной фабрики. Отвечает за отображение доступных для постройки юнитов, очереди производства, фильтров и всплывающих подсказок.
// ОСНОВНЫЕ ЗАВИСИМОСТИ: MG_Building (для получения данных), MG_UnitTypeSO (для отображения), MG_TurnManager (для обновления по ходам).
// ПРИМЕЧАНИЕ: Содержит логику подписки/отписки на события для обновления UI при блокировке производства.
using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System.Linq;
using DG.Tweening;
using MG_HexGameTBS.Unit;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.TurnControl;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Building;
using System;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;
using MG_Base.СSharpExtension;

public class MGUI_UnitFactoryPanel : MonoBehaviour
{
    #region Поля: Required
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private GameObject _canvas;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MGUI_UnitFactoryTooltip _unitTooltip;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private List<MG_UnitTypeSO> _allUnitTypes;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private GameObject _unitButtonPrefab;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private GameObject _queuedUnitButtonPrefab;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private GameObject _filterButtonPrefab;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Transform _buttonsContainer;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Transform _queueContainer;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Transform _filtersContainer;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private RectTransform _panelRectTransform;
    [PropertyOrder(-2), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_TurnManager _turnManager;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _cityNameLabel;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField, Tooltip("Панель, которая показывается, когда производство заблокировано.")] private GameObject _productionBlockedWarningPanel;
    #endregion Поля: Required

    #region Поля
    [BoxGroup("SETTINGS"), SerializeField] private int _maxQueueSize = 999;
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private List<MGUI_UnitFactoryButton> _instantiatedButtons = new List<MGUI_UnitFactoryButton>();
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_Building _currentUnitFactory;
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MGUI_UnitFactoryButton _selectedButton;
    [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
    #endregion Поля

    #region Свойства
    public bool IsVisible => _canvas.activeSelf;
    #endregion Свойства

    #region Методы UNITY
    private void Awake()
    {
        _turnManager = MG_GameManager.TurnManager;
        if (_turnManager == null) DebugUtils.LogMissingReference(this, nameof(_turnManager));
        if (_unitTooltip == null) DebugUtils.LogMissingReference(this, nameof(_unitTooltip));
        if (_allUnitTypes == null) DebugUtils.LogMissingReference(this, nameof(_allUnitTypes));
        if (_unitButtonPrefab == null) DebugUtils.LogMissingReference(this, nameof(_unitButtonPrefab));
        if (_queuedUnitButtonPrefab == null) DebugUtils.LogMissingReference(this, nameof(_queuedUnitButtonPrefab));
        if (_filterButtonPrefab == null) DebugUtils.LogMissingReference(this, nameof(_filterButtonPrefab));
        if (_buttonsContainer == null) DebugUtils.LogMissingReference(this, nameof(_buttonsContainer));
        if (_queueContainer == null) DebugUtils.LogMissingReference(this, nameof(_queueContainer));
        if (_filtersContainer == null) DebugUtils.LogMissingReference(this, nameof(_filtersContainer));
        if (_productionBlockedWarningPanel == null) DebugUtils.LogMissingReference(this, nameof(_productionBlockedWarningPanel));
    }

    private void Start()
    {
        Hide();
        InitializeUnitButtons();
        InitializeFilterButtons();
        _turnManager.OnFactionTurnStart += ProcessTurn;
        _productionBlockedWarningPanel.SetActive(false);
        ColoredDebug.CLog(gameObject, "<color=cyan>MGUI_UnitFactoryPanel:</color> Панель юнитов инициализирована и подписана на смену хода.", _ColoredDebug);
    }

    private void OnDestroy()
    {
        if (_turnManager != null)
        {
            _turnManager.OnFactionTurnStart -= ProcessTurn;
        }
        // Отписываемся от события при уничтожении, чтобы избежать утечек памяти
        if (_currentUnitFactory != null && _currentUnitFactory.UnitQueue != null)
        {
            _currentUnitFactory.UnitQueue.OnPauseStateChanged -= SetProductionBlockedWarning;
        }
    }
    #endregion Методы UNITY

    #region Публичные методы
    public void TryToTrainUnit(MG_UnitTypeSO unitType)
    {
        ColoredDebug.CLog(gameObject, "<color=cyan>MGUI_UnitFactoryPanel:</color> Попытка создать юнита <color=yellow>{0}</color>.", _ColoredDebug, unitType.UnitName);
        if (_currentUnitFactory == null)
        {
            ColoredDebug.CLog(gameObject, "<color=red>MGUI_UnitFactoryPanel:</color> Нет активной фабрики юнитов.", _ColoredDebug);
            return;
        }

        if (_currentUnitFactory.UnitQueue.Count >= _maxQueueSize)
        {
            ColoredDebug.CLog(gameObject, "<color=orange>MGUI_UnitFactoryPanel:</color> Очередь заполнена. Невозможно добавить <color=yellow>{0}</color>.", _ColoredDebug, unitType.UnitName);
            return;
        }

        MG_Faction currentPlayer = _turnManager.CurrentPlayer;
        bool canAfford = currentPlayer.HasEnoughResources(unitType.BuildCost);
        if (canAfford)
        {
            currentPlayer.SpendResources(unitType.BuildCost);
            _currentUnitFactory.UnitQueue.AddToQueue(unitType);
            UpdateQueueDisplay();
        }
        else
        {
            ColoredDebug.CLog(gameObject, "<color=orange>MGUI_UnitFactoryPanel:</color> Недостаточно ресурсов для <color=yellow>{0}</color>.", _ColoredDebug, unitType.UnitName);
        }
    }

    public void CancelTraining(QueuedUnitInfo unitToCancel)
    {
        if (_currentUnitFactory == null) return;
        int index = _currentUnitFactory.UnitQueue.Queue.IndexOf(unitToCancel);
        if (index == -1) return;

        _currentUnitFactory.UnitQueue.RemoveFromQueue(index, true);
        UpdateQueueDisplay();
    }

    public void Show(MG_Building building)
    {
        if (building == null || !building.IsMilitaryFactory()) return;

        // Отписываемся от предыдущей фабрики, если она была
        if (_currentUnitFactory != null && _currentUnitFactory.UnitQueue != null)
        {
            _currentUnitFactory.UnitQueue.OnPauseStateChanged -= SetProductionBlockedWarning;
        }

        _currentUnitFactory = building;
        _cityNameLabel.text = building.GetCityName();
        _canvas.SetActive(true);

        // Подписываемся на события новой фабрики
        if (_currentUnitFactory.UnitQueue != null)
        {
            _currentUnitFactory.UnitQueue.OnPauseStateChanged += SetProductionBlockedWarning;
            SetProductionBlockedWarning(_currentUnitFactory.UnitQueue.IsPaused);
        }

        UpdateAllButtonAvailability();
        UpdateQueueDisplay();

        LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRectTransform);
        LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRectTransform);

        ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MGUI_UnitFactoryPanel:</color> Панель показана для фабрики <color=yellow>{0}</color>.", _ColoredDebug, building.GetCityName());
    }

    public void Hide()
    {
        if (_currentUnitFactory != null && _currentUnitFactory.UnitQueue != null)
        {
            _currentUnitFactory.UnitQueue.OnPauseStateChanged -= SetProductionBlockedWarning;
        }

        _currentUnitFactory = null;
        ClearQueueDisplay();
        _canvas.SetActive(false);

        ColoredDebug.CLog(gameObject, "<color=cyan>MGUI_UnitFactoryPanel:</color> Панель скрыта.", _ColoredDebug);
    }

    public void UpdateAllButtonAvailability()
    {
        if (!IsVisible) return;
        var currentFaction = _turnManager.CurrentFactionTurn;
        if (currentFaction == null) return;

        ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MGUI_UnitFactoryPanel:</color> Обновление доступности кнопок для фракции <color=yellow>{0}</color>.", _ColoredDebug, currentFaction.name);
        foreach (var button in _instantiatedButtons)
        {
            bool canAfford = currentFaction.HasEnoughResources(button.UnitType.BuildCost);
            button.UpdateAvailability(canAfford);
        }
    }
    #endregion Публичные методы

    #region Личные методы
    private void SetProductionBlockedWarning(bool isBlocked)
    {
        if (_productionBlockedWarningPanel != null)
        {
            _productionBlockedWarningPanel.SetActive(isBlocked);
            ColoredDebug.CLog(gameObject, "<color=cyan>MGUI_UnitFactoryPanel:</color> Панель предупреждения о блокировке производства: <color=yellow>{0}</color>.", _ColoredDebug, isBlocked ? "ПОКАЗАНА" : "СКРЫТА");
        }
    }

    private void ProcessTurn(MG_Faction faction)
    {
        if (faction != _turnManager.CurrentPlayer || _currentUnitFactory == null) return;
        ColoredDebug.CLog(gameObject, "<color=cyan>MGUI_UnitFactoryPanel:</color> Начало хода фракции <color=yellow>{0}</color>. Обработка очереди юнитов.", _ColoredDebug, faction.FactionName);

        // NOTE: Обработка очереди теперь вызывается из MG_UnitQueueManager
        // _currentUnitFactory.UnitQueue.ProcessTurn();

        UpdateQueueDisplay();
    }

    private void InitializeUnitButtons()
    {
        foreach (Transform child in _buttonsContainer)
        {
            Destroy(child.gameObject);
        }
        _instantiatedButtons.Clear();

        foreach (var unitType in _allUnitTypes)
        {
            GameObject buttonGO = Instantiate(_unitButtonPrefab, _buttonsContainer);
            MGUI_UnitFactoryButton unitButton = buttonGO.GetComponent<MGUI_UnitFactoryButton>();
            if (unitButton != null)
            {
                unitButton.Initialize(unitType, this, _unitTooltip);
                _instantiatedButtons.Add(unitButton);
            }
        }
    }

    private void InitializeFilterButtons()
    {
        var categories = _allUnitTypes.Select(u => u.Category).Distinct();
        foreach (var category in categories)
        {
            GameObject buttonGO = Instantiate(_filterButtonPrefab, _filtersContainer);
            MGUI_UnitFactoryFilterButton filterButton = buttonGO.GetComponent<MGUI_UnitFactoryFilterButton>();
            if (filterButton != null)
            {
                filterButton.Initialize(category, OnFilterSelected);
            }
        }
    }

    private void OnFilterSelected(UnitCategory category)
    {
        ColoredDebug.CLog(gameObject, "<color=cyan>MGUI_UnitFactoryPanel:</color> Выбран фильтр: <color=yellow>{0}</color>.", _ColoredDebug, category);
        foreach (MGUI_UnitFactoryButton button in _instantiatedButtons)
        {
            if (button != null)
            {
                bool isActive = button.UnitType.Category == category;
                button.gameObject.SetActive(isActive);
            }
        }
    }

    private void UpdateQueueDisplay()
    {
        if (_currentUnitFactory == null) return;
        ClearQueueDisplay();

        var unitQueue = _currentUnitFactory.UnitQueue;
        for (int i = 0; i < unitQueue.Count; i++)
        {
            var queuedUnitInfo = unitQueue.Queue[i];
            GameObject queuedButtonGO = Instantiate(_queuedUnitButtonPrefab, _queueContainer);
            MGUI_QueuedUnitFactoryButton queuedButton = queuedButtonGO.GetComponent<MGUI_QueuedUnitFactoryButton>();

            queuedUnitInfo.QueuedButtonInstance = queuedButton;
            queuedButton.Initialize(queuedUnitInfo, this, _unitTooltip);
            queuedButton.SetQueuePosition(i);
            queuedButton.UpdateTimeRemaining(queuedUnitInfo.TurnsRemaining);
        }

        UpdateAllButtonAvailability();
    }

    private void ClearQueueDisplay()
    {
        foreach (Transform child in _queueContainer)
        {
            Destroy(child.gameObject);
        }
    }
    #endregion Личные методы
}