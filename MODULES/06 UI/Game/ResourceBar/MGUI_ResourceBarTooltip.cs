// Оригинальный путь: Assets/MG_HexGameTBS/MODULES/06 UI/Game/ResourceBar/MGUI_ResourceBarTooltip.cs

using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.TurnControl;
using MG_HexGameTBS.Utils;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MG_HexGameTBS.UI.ConstructionYard
{
    public class MGUI_ResourceBarTooltip : MonoBehaviour
    {
        #region Поля: UI Panels
        [PropertyOrder(-2), BoxGroup("Required Panels"), Required(InfoMessageType.Error), SerializeField]
        private GameObject _panel;
        [PropertyOrder(-2), BoxGroup("Required Panels"), Required(InfoMessageType.Error), SerializeField]
        private RectTransform _canvas_ResourcePanel;
        [PropertyOrder(-2), BoxGroup("Required Panels"), Required(InfoMessageType.Error), SerializeField]
        private RectTransform _panelRectTransform;

        [PropertyOrder(-1), BoxGroup("Component Panels"), Header("Main Panels"), Required(InfoMessageType.Error), SerializeField]
        private GameObject _totalPanel;
        [PropertyOrder(-1), BoxGroup("Component Panels"), Required(InfoMessageType.Error), SerializeField]
        private GameObject _balancePanel;
        [PropertyOrder(-1), BoxGroup("Component Panels"), Required(InfoMessageType.Error), SerializeField]
        private GameObject _incomePanel;
        [PropertyOrder(-1), BoxGroup("Component Panels"), Required(InfoMessageType.Error), SerializeField]
        private GameObject _upkeepPanel;

        [PropertyOrder(0), BoxGroup("Component Panels"), Header("Sub-Panels"), Required(InfoMessageType.Error), SerializeField]
        private GameObject _incomeFromBuildingsPanel;
        [PropertyOrder(0), BoxGroup("Component Panels"), Required(InfoMessageType.Error), SerializeField]
        private GameObject _incomeFromUnitsPanel;
        [PropertyOrder(0), BoxGroup("Component Panels"), Required(InfoMessageType.Error), SerializeField]
        private GameObject _upkeepFromBuildingsPanel;
        [PropertyOrder(0), BoxGroup("Component Panels"), Required(InfoMessageType.Error), SerializeField]
        private GameObject _upkeepFromUnitsPanel;
        #endregion

        #region Поля: UI Labels
        [PropertyOrder(1), BoxGroup("UI Labels"), Required(InfoMessageType.Error), SerializeField]
        private TextMeshProUGUI _resourceNameLabel;
        [PropertyOrder(1), BoxGroup("UI Labels"), Required(InfoMessageType.Error), SerializeField]
        private TextMeshProUGUI _descriptionLabel;
        [PropertyOrder(1), BoxGroup("UI Labels"), Required(InfoMessageType.Error), SerializeField]
        private TextMeshProUGUI _totalLabel;
        [PropertyOrder(1), BoxGroup("UI Labels"), Required(InfoMessageType.Error), SerializeField]
        private TextMeshProUGUI _balanceLabel;
        [PropertyOrder(1), BoxGroup("UI Labels"), Required(InfoMessageType.Error), SerializeField]
        private TextMeshProUGUI _incomeFromBuildingsLabel;
        [PropertyOrder(1), BoxGroup("UI Labels"), Required(InfoMessageType.Error), SerializeField]
        private TextMeshProUGUI _incomeFromUnitsLabel;
        [PropertyOrder(1), BoxGroup("UI Labels"), Required(InfoMessageType.Error), SerializeField]
        private TextMeshProUGUI _upkeepFromBuildingsLabel;
        [PropertyOrder(1), BoxGroup("UI Labels"), Required(InfoMessageType.Error), SerializeField]
        private TextMeshProUGUI _upkeepFromUnitsLabel;
        #endregion

        #region Поля: Dependencies & Settings
        [PropertyOrder(2), BoxGroup("Dependencies"), Required(InfoMessageType.Error), SerializeField, ReadOnly]
        private MG_TurnManager _turnManager;

        [BoxGroup("SETTINGS"), SerializeField]
        private Vector2 _positionOffset = new Vector2(15f, -15f);
        [BoxGroup("DEBUG"), SerializeField]
        protected bool _ColoredDebug;
        #endregion

        #region Личные поля
        private RectTransform _rectTransform;
        private CanvasGroup _canvasGroup;
        #endregion

        #region Методы UNITY
        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _canvasGroup = GetComponent<CanvasGroup>();
            if (_canvasGroup != null)
            {
                _canvasGroup.blocksRaycasts = false;
                _canvasGroup.interactable = false;
            }

            _panel.SetActive(false);

            // --- Проверка ссылок --- //
            if (_panel == null) DebugUtils.LogMissingReference(this, nameof(_panel));
            if (_canvas_ResourcePanel == null) DebugUtils.LogMissingReference(this, nameof(_canvas_ResourcePanel));
            if (_panelRectTransform == null) DebugUtils.LogMissingReference(this, nameof(_panelRectTransform));
            if (_totalPanel == null) DebugUtils.LogMissingReference(this, nameof(_totalPanel));
            if (_balancePanel == null) DebugUtils.LogMissingReference(this, nameof(_balancePanel));
            if (_incomePanel == null) DebugUtils.LogMissingReference(this, nameof(_incomePanel));
            if (_upkeepPanel == null) DebugUtils.LogMissingReference(this, nameof(_upkeepPanel));
            if (_incomeFromBuildingsPanel == null) DebugUtils.LogMissingReference(this, nameof(_incomeFromBuildingsPanel));
            if (_incomeFromUnitsPanel == null) DebugUtils.LogMissingReference(this, nameof(_incomeFromUnitsPanel));
            if (_upkeepFromBuildingsPanel == null) DebugUtils.LogMissingReference(this, nameof(_upkeepFromBuildingsPanel));
            if (_upkeepFromUnitsPanel == null) DebugUtils.LogMissingReference(this, nameof(_upkeepFromUnitsPanel));
            if (_resourceNameLabel == null) DebugUtils.LogMissingReference(this, nameof(_resourceNameLabel));
            if (_descriptionLabel == null) DebugUtils.LogMissingReference(this, nameof(_descriptionLabel));
            if (_totalLabel == null) DebugUtils.LogMissingReference(this, nameof(_totalLabel));
            if (_balanceLabel == null) DebugUtils.LogMissingReference(this, nameof(_balanceLabel));
            if (_incomeFromBuildingsLabel == null) DebugUtils.LogMissingReference(this, nameof(_incomeFromBuildingsLabel));
            if (_incomeFromUnitsLabel == null) DebugUtils.LogMissingReference(this, nameof(_incomeFromUnitsLabel));
            if (_upkeepFromBuildingsLabel == null) DebugUtils.LogMissingReference(this, nameof(_upkeepFromBuildingsLabel));
            if (_upkeepFromUnitsLabel == null) DebugUtils.LogMissingReference(this, nameof(_upkeepFromUnitsLabel));

            _turnManager = MG_GameManager.TurnManager;
            if (_turnManager == null) DebugUtils.LogMissingReference(this, nameof(_turnManager));
        }

        private void LateUpdate()
        {
            if (_panel.activeSelf)
            {
                UpdatePosition();
            }
        }
        #endregion

        #region Публичные методы
        /// <summary>
        /// Показывает подсказку с информацией о ресурсе.
        /// </summary>
        /// <param name="resourceType">Тип ресурса для отображения.</param>
        /// <param name="currentAmount">Текущее количество этого ресурса у игрока.</param>
        public void ShowTooltip(MG_ResourceTypeSO resourceType, int currentAmount)
        {
            ColoredDebug.CLog(gameObject, "<color=magenta>ResourceBarTooltip:</color> Показываю подсказку для ресурса <color=yellow>{0}</color>.", _ColoredDebug, resourceType.name);

            _resourceNameLabel.text = resourceType.ResourceName;
            _descriptionLabel.text = $"<i>{resourceType.Description}</i>";

            UpdateResourceData(resourceType, currentAmount);

            _panel.SetActive(true);

            // Принудительное обновление Layout для корректного расчета размера
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRectTransform);

            UpdatePosition();
        }

        public void HideTooltip()
        {
            _panel.SetActive(false);
            ColoredDebug.CLog(gameObject, "<color=magenta>ResourceBarTooltip:</color> Подсказка скрыта.", _ColoredDebug);
        }
        #endregion

        #region Личные методы

        private void UpdateResourceData(MG_ResourceTypeSO resourceType, int currentAmount)
        {
            MG_Faction currentPlayer = _turnManager.CurrentPlayer;
            if (currentPlayer == null)
            {
                ColoredDebug.CLog(gameObject, "<color=red>ResourceBarTooltip:</color> Не удалось получить текущего игрока.", _ColoredDebug);
                HideTooltip();
                return;
            }

            // --- Получаем данные --- //
            currentPlayer.GetTotalIncomeForResource(resourceType, out int buildingIncome, out int unitIncome);
            currentPlayer.GetTotalUpkeepForResource(resourceType, out int buildingUpkeep, out int unitUpkeep);
            int netBalance = (buildingIncome + unitIncome) - (buildingUpkeep + unitUpkeep);

            // --- Обновляем тексты --- //
            _totalLabel.text = ResourceFormatter.FormatNumber(currentAmount);

            string balanceSign = netBalance >= 0 ? "+" : "";
            _balanceLabel.text = $"{balanceSign}{ResourceFormatter.FormatNumber(netBalance, true)}";
            _balanceLabel.color = netBalance >= 0 ? Color.green : Color.red;

            _incomeFromBuildingsLabel.text = $"+{ResourceFormatter.FormatNumber(buildingIncome, true)}";
            _incomeFromUnitsLabel.text = $"+{ResourceFormatter.FormatNumber(unitIncome, true)}";
            _upkeepFromBuildingsLabel.text = $"-{ResourceFormatter.FormatNumber(buildingUpkeep, true)}";
            _upkeepFromUnitsLabel.text = $"-{ResourceFormatter.FormatNumber(unitUpkeep, true)}";

            // --- Логика видимости панелей --- //
            bool showIncomeFromBuildings = buildingIncome > 0;
            _incomeFromBuildingsPanel.SetActive(showIncomeFromBuildings);

            bool showIncomeFromUnits = unitIncome > 0;
            _incomeFromUnitsPanel.SetActive(showIncomeFromUnits);

            _incomePanel.SetActive(showIncomeFromBuildings || showIncomeFromUnits);

            bool showUpkeepFromBuildings = buildingUpkeep > 0;
            _upkeepFromBuildingsPanel.SetActive(showUpkeepFromBuildings);

            bool showUpkeepFromUnits = unitUpkeep > 0;
            _upkeepFromUnitsPanel.SetActive(showUpkeepFromUnits);

            _upkeepPanel.SetActive(showUpkeepFromBuildings || showUpkeepFromUnits);

            ColoredDebug.CLog(gameObject, "<color=magenta>ResourceBarTooltip:</color> Информация о ресурсе <color=yellow>{0}</color> обновлена. Доход (Зд/Юн): <color=lime>+{1}/+{2}</color>. Расход (Зд/Юн): <color=red>-{3}/-{4}</color>.", _ColoredDebug, resourceType.ResourceName, buildingIncome, unitIncome, buildingUpkeep, unitUpkeep);
        }

        private void UpdatePosition()
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvas_ResourcePanel, Input.mousePosition, null, out Vector2 localPoint);

            Vector2 tooltipSize = _panelRectTransform.rect.size;
            Vector2 canvasSize = _canvas_ResourcePanel.rect.size;

            float canvasLeft = -canvasSize.x * 0.5f;
            float canvasRight = canvasSize.x * 0.5f;
            float canvasTop = canvasSize.y * 0.5f;
            float canvasBottom = -canvasSize.y * 0.5f;

            Vector2 targetPosition = localPoint + _positionOffset;

            // Clamp, чтобы тултип не выходил за границы канваса
            targetPosition.x = Mathf.Clamp(targetPosition.x, canvasLeft, canvasRight - tooltipSize.x);
            targetPosition.y = Mathf.Clamp(targetPosition.y, canvasBottom + tooltipSize.y, canvasTop);

            _rectTransform.pivot = new Vector2(0f, 1f);
            _rectTransform.localPosition = targetPosition;
        }
        #endregion
    }
}