using MG_HexGameTBS.Building;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.TurnControl;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Control.Strategy;
using UnityEngine.Events;

namespace MG_HexGameTBS.UI.ConstructionYard
{
    public class MGUI_BuildingPanel : MonoBehaviour
    {
        public event UnityAction<object> OnFilterActivated;

        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private RectTransform _buildingsGridContainer;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private RectTransform _QueueGridContainer;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MGUI_BuildingTooltip _tooltip;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MGUI_BuildingButton _buildingIconPrefab;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MGUI_QueuedBuildingButton _queuedBuildingButtonPrefab;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private GameObject _canvas;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private RectTransform _panelRectTransform;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _cityNameLabel;
        [PropertyOrder(-2), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_TurnManager _turnManager;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_GlobalMapControl _globalMapControl;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_BuildingPlacement _mouseS_BuildingPlacement;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("Settings"), SerializeField] private List<MG_BuildingTypeSO> _allAvailableBuildings;
        [BoxGroup("Debug"), SerializeField] protected bool _ColoredDebug;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private List<MGUI_BuildingButton> _instantiatedButtons = new List<MGUI_BuildingButton>();
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private List<MGUI_QueuedBuildingButton> _queueButtons = new List<MGUI_QueuedBuildingButton>();
        [BoxGroup("Debug"), SerializeField, ReadOnly] private object _activeFilter = null;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private MG_Building _currentConstructionYard;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private MGUI_BuildingButton _selectedButton;
        #endregion Поля

        #region Свойства
        public bool IsVisible => _canvas.activeSelf;
        public MG_Building CurrentConstructionYard => _currentConstructionYard;
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (_buildingsGridContainer == null) DebugUtils.LogMissingReference(this, nameof(_buildingsGridContainer));
            if (_QueueGridContainer == null) DebugUtils.LogMissingReference(this, nameof(_QueueGridContainer));
            if (_tooltip == null) DebugUtils.LogMissingReference(this, nameof(_tooltip));
            if (_buildingIconPrefab == null) DebugUtils.LogMissingReference(this, nameof(_buildingIconPrefab));
            if (_queuedBuildingButtonPrefab == null) DebugUtils.LogMissingReference(this, nameof(_queuedBuildingButtonPrefab));
            if (_canvas == null) DebugUtils.LogMissingReference(this, nameof(_canvas));
            if (_cityNameLabel == null) DebugUtils.LogMissingReference(this, nameof(_cityNameLabel));
            if (_panelRectTransform == null) DebugUtils.LogMissingReference(this, nameof(_panelRectTransform));
            //_turnManager = MG_TurnManager.Instance;
            if (_turnManager == null) DebugUtils.LogMissingReference(this, nameof(_turnManager));
            //_globalMapControl = MG_GameManager.MouseS_GlobalMapControl;
            if (_globalMapControl == null) DebugUtils.LogMissingReference(this, nameof(_globalMapControl));
            if (_mouseS_BuildingPlacement == null) DebugUtils.LogMissingReference(this, nameof(_mouseS_BuildingPlacement));

            _canvas.SetActive(false);
        }

        private void Start()
        {
            ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MGUI_BuildingPanel:</color> Инициализация панели. Доступно <color=yellow>{0}</color> зданий.", _ColoredDebug, _allAvailableBuildings.Count);
            _tooltip.HideTooltip();
            InitializeBuildingButtons();
            Hide();

            _mouseS_BuildingPlacement.OnNewConstructionSiteCreated += OnConstructionSiteCreated;
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void Show(MG_Building building)
        {
            _currentConstructionYard = building;
            _cityNameLabel.text = building.GetCityName();

            if (MG_GameManager.MouseS_BuildingPlacement != null)
            {
                MG_GameManager.MouseS_BuildingPlacement.OnNewConstructionSiteCreated += OnConstructionSiteCreated;
            }

            if (_turnManager.CurrentPlayer != null)
            {
                _turnManager.CurrentPlayer.OnResourcesChanged += UpdateAllButtonAvailability;
            }

            if (_selectedButton != null)
            {
                _selectedButton.SetSelected(false);
                _selectedButton = null;
            }
            _globalMapControl.ExitBuildingMode();

            // Активируем панель
            _canvas.SetActive(true);

            // Обновляем UI
            UpdateAllButtonAvailability();
            UpdateConstructionQueue(); // ЭТО УЖЕ ЕСТЬ - убедитесь что работает

            // Принудительное обновление макета
            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRectTransform);

            ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MGUI_BuildingPanel:</color> Панель показана для города <color=yellow>{0}</color>.", _ColoredDebug, building.GetCityName());
        }

        public void Hide(bool initiatedByGlobalControl = false)
        {
            if (!_canvas.activeSelf) return;

            if (_turnManager.CurrentPlayer != null)
            {
                _turnManager.CurrentPlayer.OnResourcesChanged -= UpdateAllButtonAvailability;
            }

            if (_selectedButton != null)
            {
                _selectedButton.SetSelected(false);
                _selectedButton = null;
            }

            if (!initiatedByGlobalControl)
            {
                _globalMapControl.ExitBuildingMode();
            }

            _currentConstructionYard = null;
            _canvas.SetActive(false);
            ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MGUI_BuildingPanel:</color> Панель скрыта.", _ColoredDebug);
        }

        public void BuildingButtonClicked(MGUI_BuildingButton clickedButton)
        {
            if (_selectedButton == clickedButton)
            {
                ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MGUI_BuildingPanel:</color> Повторный клик по <color=yellow>{0}</color>. Отмена строительства.", _ColoredDebug, clickedButton.BuildingData.name);
                _selectedButton.SetSelected(false);
                _selectedButton = null;
                _globalMapControl.ExitBuildingMode();
                return;
            }

            if (_selectedButton != null)
            {
                _selectedButton.SetSelected(false);
            }

            MG_Faction currentPlayer = _turnManager.CurrentPlayer;
            bool canAfford = currentPlayer != null && currentPlayer.HasEnoughResources(clickedButton.BuildingData.BuildCost);

            if (!canAfford)
            {
                ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MGUI_BuildingPanel:</color> Недостаточно ресурсов для <color=yellow>{0}</color>. Отмена строительства.", _ColoredDebug, clickedButton.BuildingData.name);
                _selectedButton = null;
                _globalMapControl.ExitBuildingMode();
                return;
            }

            ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MGUI_BuildingPanel:</color> Выбрано новое здание <color=yellow>{0}</color>. Вход в режим строительства.", _ColoredDebug, clickedButton.BuildingData.name);
            _selectedButton = clickedButton;
            _selectedButton.SetSelected(true);

            _globalMapControl.EnterBuildingMode(_selectedButton.BuildingData, _currentConstructionYard);
        }

        public void UpdateAllButtonAvailability()
        {
            if (!IsVisible) return;

            var currentFaction = _turnManager.CurrentFactionTurn;
            if (currentFaction == null) return;

            ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MGUI_BuildingPanel:</color> Обновление доступности кнопок для фракции <color=yellow>{0}</color>.", _ColoredDebug, currentFaction.name);

            foreach (var icon in _instantiatedButtons)
            {
                bool canAfford = currentFaction.HasEnoughResources(icon.BuildingData.BuildCost);
                icon.UpdateAvailability(canAfford);
            }

            if (_selectedButton != null && !currentFaction.HasEnoughResources(_selectedButton.BuildingData.BuildCost))
            {
                ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MGUI_BuildingPanel:</color> Выбранное здание <color=yellow>{0}</color> стало недоступным. Отмена строительства.", _ColoredDebug, _selectedButton.BuildingData.name);
                _selectedButton.SetSelected(false);
                _selectedButton = null;
                _globalMapControl.ExitBuildingMode();
            }
        }

        public void FilterButtonClicked(object clickedFilterId)
        {
            if (clickedFilterId != null && clickedFilterId.Equals(_activeFilter))
            {
                _activeFilter = null;
                ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MGUI_BuildingPanel:</color> Фильтр <color=red>ДЕАКТИВИРОВАН</color>: <color=yellow>{0}</color>.", _ColoredDebug, clickedFilterId.ToString());
            }
            else
            {
                _activeFilter = clickedFilterId;
                ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MGUI_BuildingPanel:</color> Фильтр <color=lime>АКТИВИРОВАН</color>: <color=yellow>{0}</color>.", _ColoredDebug, clickedFilterId?.ToString() ?? "NULL");
            }

            OnFilterActivated?.Invoke(_activeFilter);
            ApplyFilters();
        }

        public void UpdateConstructionQueue()
        {
            if (_currentConstructionYard == null) return;

            foreach (Transform child in _QueueGridContainer)
            {
                Destroy(child.gameObject);
            }
            _queueButtons.Clear();

            var queue = _currentConstructionYard.ConstructionQueue;
            if (queue == null || queue.Count == 0)
            {
                ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MGUI_BuildingPanel:</color> Очередь строительства пуста для <color=yellow>{0}</color>.", _ColoredDebug, _currentConstructionYard.GetCityName());
                return;
            }

            for (int i = 0; i < queue.Queue.Count; i++)
            {
                var queueItem = queue.Queue[i];
                var buttonGO = Instantiate(_queuedBuildingButtonPrefab, _QueueGridContainer);
                var button = buttonGO.GetComponent<MGUI_QueuedBuildingButton>();
                button.Initialize(queueItem, i, this, _tooltip);
                _queueButtons.Add(button);
            }

            ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MGUI_BuildingPanel:</color> Обновлена очередь строительства. Зданий в очереди: <color=yellow>{0}</color>.", _ColoredDebug, queue.Count);
        }

        public void CancelConstructionQueue(int queueIndex)
        {
            if (_currentConstructionYard == null) return;

            var queue = _currentConstructionYard.ConstructionQueue;
            if (queue == null) return;

            if (queue.RemoveFromQueue(queueIndex, false, true))
            {
                UpdateConstructionQueue();
                UpdateAllButtonAvailability(); // Обновляем доступность кнопок, так как ресурсы вернулись
                ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MGUI_BuildingPanel:</color> Удалено здание из очереди на позиции <color=orange>{0}</color>.", _ColoredDebug, queueIndex);
            }
        }

        public void DeselectBuildingButton()
        {
            if (_selectedButton != null)
            {
                _selectedButton.SetSelected(false);
                _selectedButton = null;
                ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MGUI_BuildingPanel:</color> Выделенная кнопка строительства <color=yellow>сброшена</color>.", _ColoredDebug);

                // --- ДОБАВЛЕНО: Гарантированный выход из режима строительства ---
                if (_globalMapControl != null)
                {
                    _globalMapControl.ExitBuildingMode();
                }
            }
        }
        #endregion Публичные методы

        #region Личные методы
        private void OnConstructionSiteCreated(MG_Building newBuilding)
        {
            if (_currentConstructionYard != null && newBuilding.ConstructionSite?.ConstructionYard == _currentConstructionYard)
            {
                ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MGUI_BuildingPanel:</color> Новое здание добавлено в очередь. Обновление UI.", _ColoredDebug);
                UpdateConstructionQueue();
                UpdateAllButtonAvailability();
            }
        }

        private void InitializeBuildingButtons()
        {
            foreach (Transform child in _buildingsGridContainer)
            {
                Destroy(child.gameObject);
            }
            _instantiatedButtons.Clear();

            foreach (var buildingData in _allAvailableBuildings)
            {
                MGUI_BuildingButton newIcon = Instantiate(_buildingIconPrefab, _buildingsGridContainer);
                newIcon.Initialize(buildingData, _tooltip, this);
                _instantiatedButtons.Add(newIcon);
            }
            ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MGUI_BuildingPanel:</color> Сетка заполнена. Создано <color=yellow>{0}</color> иконок.", _ColoredDebug, _instantiatedButtons.Count);
        }

        private void ApplyFilters()
        {
            int visibleCount = 0;
            if (_activeFilter == null)
            {
                _instantiatedButtons.ForEach(icon => icon.gameObject.SetActive(true));
                visibleCount = _instantiatedButtons.Count;
            }
            else
            {
                foreach (var icon in _instantiatedButtons)
                {
                    bool shouldBeVisible = CheckBuildingAgainstFilter(icon.BuildingData);
                    icon.gameObject.SetActive(shouldBeVisible);
                    if (shouldBeVisible) visibleCount++;
                }
            }
            ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MGUI_BuildingPanel:</color> Фильтры применены. Видимо зданий: <color=yellow>{0}</color> из <color=cyan>{1}</color>.", _ColoredDebug, visibleCount, _instantiatedButtons.Count);
        }

        private bool CheckBuildingAgainstFilter(MG_BuildingTypeSO buildingData)
        {
            if (_activeFilter == null) return true;

            bool matchFound = false;
            if (_activeFilter is string filterString && filterString == "Military")
            {
                if (buildingData.Category == BuildingCategory.Military || buildingData.Category == BuildingCategory.MilitaryFactory)
                {
                    matchFound = true;
                }
            }
            else if (_activeFilter is MG_ResourceTypeSO resourceFilter)
            {
                if (buildingData.Income.Any(incomeResource => incomeResource.ResourceType == resourceFilter))
                {
                    matchFound = true;
                }
            }

            return matchFound;
        }
        #endregion Личные методы
    }
}
