using UnityEngine;
using TMPro;
using MG_HexGameTBS.Building;
using Sirenix.OdinInspector;
using UnityEngine.UI;
using System.Collections.Generic;
using MG_HexGameTBS.TurnControl;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.GameManager;

namespace MG_HexGameTBS.UI.ConstructionYard
{
    public class MGUI_BuildingTooltip : MonoBehaviour
    {
        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private RectTransform _canvas_BuildingPanel;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private RectTransform _panelRectTransform;

        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _nameText;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _descriptionText;      
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_TurnManager _turnManager;
        #endregion

        #region Поля: UI Prefabs & Containers
        [PropertyOrder(0), BoxGroup("UI Prefabs & Containers"), Required(InfoMessageType.Error), SerializeField] private GameObject _resourceItemPrefab;
        [PropertyOrder(1), BoxGroup("UI Prefabs & Containers"), Header("Cost Section")]
        [SerializeField] private GameObject _costSectionObject;
        [SerializeField] private Transform _costContainer;
        [PropertyOrder(2), BoxGroup("UI Prefabs & Containers"), Header("Income Section")]
        [SerializeField] private GameObject _incomeSectionObject;
        [SerializeField] private Transform _incomeContainer;
        [PropertyOrder(3), BoxGroup("UI Prefabs & Containers"), Header("Maintenance Section")]
        [SerializeField] private GameObject _maintenanceSectionObject;
        [SerializeField] private Transform _maintenanceContainer;
        #endregion

        #region Поля
        [BoxGroup("Settings"), SerializeField] private Vector2 _positionOffset = new Vector2(15f, -15f);
        [BoxGroup("Settings"), SerializeField] private Sprite _timeIcon;
        [BoxGroup("Settings"), SerializeField] private Color _affordableColor = Color.green;
        [BoxGroup("Settings"), SerializeField] private Color _unaffordableColor = Color.red;

        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        #endregion

        #region Личные поля
        private RectTransform _rectTransform;
        private CanvasGroup _canvasGroup;

        private readonly List<GameObject> _costItems = new List<GameObject>();
        private readonly List<GameObject> _incomeItems = new List<GameObject>();
        private readonly List<GameObject> _maintenanceItems = new List<GameObject>();
        #endregion

        #region Методы UNITY
        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _canvasGroup = GetComponent<CanvasGroup>();
            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.interactable = false;
            gameObject.SetActive(false);

            if (_nameText == null) DebugUtils.LogMissingReference(this, nameof(_nameText));
            if (_descriptionText == null) DebugUtils.LogMissingReference(this, nameof(_descriptionText));
            if (_canvas_BuildingPanel == null) DebugUtils.LogMissingReference(this, nameof(_canvas_BuildingPanel));
            if (_panelRectTransform == null) DebugUtils.LogMissingReference(this, nameof(_panelRectTransform));
            if (_resourceItemPrefab == null) DebugUtils.LogMissingReference(this, nameof(_resourceItemPrefab));

            _turnManager = MG_GameManager.TurnManager;
            if (_turnManager == null) DebugUtils.LogMissingReference(this, nameof(_turnManager));
        }

        private void LateUpdate()
        {
            if (gameObject.activeSelf)
            {
                UpdatePosition();
            }
        }
        #endregion

        #region Публичные методы
        public void ShowTooltip(MG_BuildingTypeSO buildingData)
        {
            ColoredDebug.CLog(gameObject, "<color=magenta>ConstructionYardToolTip:</color> Показываю подсказку для здания <color=yellow>{0}</color>.", _ColoredDebug, buildingData.name);
            _nameText.text = buildingData.BuildingName;
            _descriptionText.text = $"<i>{buildingData.Description}</i>";

            MG_Faction currentFaction = _turnManager.CurrentFactionTurn;
            if (currentFaction != null && currentFaction.IsPlayer())
            {
                bool canAfford = currentFaction.HasEnoughResources(buildingData.BuildCost);
                _nameText.color = canAfford ? _affordableColor : _unaffordableColor;
                ColoredDebug.CLog(gameObject, "<color=magenta>ConstructionYardToolTip:</color> Проверка ресурсов для <color=yellow>{0}</color>. Можно построить: <color=cyan>{1}</color>. Цвет заголовка: <color={2}>{3}</color>.", _ColoredDebug, buildingData.name, canAfford, canAfford ? "green" : "red", canAfford ? "Доступно" : "Недоступно");
            }
            else
            {
                _nameText.color = Color.white;
            }

            bool hasCost = buildingData.BuildCost != null && buildingData.BuildCost.Count > 0;
            _costSectionObject.SetActive(hasCost);
            if (hasCost)
            {
                PopulateResourceContainer(_costContainer, buildingData.BuildCost, "", _costItems);
            }

            bool hasIncome = buildingData.Income != null && buildingData.Income.Count > 0;
            _incomeSectionObject.SetActive(hasIncome);
            if (hasIncome)
            {
                PopulateResourceContainer(_incomeContainer, buildingData.Income, "", _incomeItems);
            }

            bool hasMaintenance = buildingData.MaintenanceCost != null && buildingData.MaintenanceCost.Count > 0;
            _maintenanceSectionObject.SetActive(hasMaintenance);
            if (hasMaintenance)
            {
                PopulateResourceContainer(_maintenanceContainer, buildingData.MaintenanceCost, "", _maintenanceItems);
            }

            gameObject.SetActive(true);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRectTransform);

            // 1. Сначала активируем объект, чтобы он попал в цикл обновления UI
            gameObject.SetActive(true);

            // 2. (ИЗМЕНЕНИЕ) Добавляем принудительное обновление всех канвасов.
            // Это заставит все компоненты, включая ContentSizeFitter, немедленно пересчитать свои размеры.
            Canvas.ForceUpdateCanvases();

            // 3. Выполняем пересчет компоновки еще раз для надежности.
            // Этот двойной вызов — частая практика для сложных иерархий.
            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRectTransform);

            // 4. Теперь, когда размер гарантированно правильный, обновляем позицию.
            UpdatePosition();
        }

        public void HideTooltip()
        {
            gameObject.SetActive(false);
            ColoredDebug.CLog(gameObject, "<color=magenta>ConstructionYardToolTip:</color> Подсказка скрыта.", _ColoredDebug);
        }
        #endregion

        #region Личные методы
        private void PopulateResourceContainer(Transform container, IReadOnlyList<ResourceCostTurns> resourceList, string amountPrefix, List<GameObject> trackedItems)
        {
            int i = -1;
            foreach (Transform child in container)
            {
                i++;
                if (i == 0)
                {
                    continue;
                }
                Destroy(child.gameObject);
            }
            trackedItems.Clear();

            if (resourceList == null || resourceList.Count == 0)
            {
                return;
            }

            foreach (ResourceCostTurns resource in resourceList)
            {
                GameObject itemGO = Instantiate(_resourceItemPrefab, container);
                MGUI_BuildingResourceItem itemUI = itemGO.GetComponent<MGUI_BuildingResourceItem>();

                itemUI.SetData(resource, amountPrefix);
                trackedItems.Add(itemGO);
            }
        }

        private void UpdatePosition()
        {
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvas_BuildingPanel, Input.mousePosition, null, out localPoint);

            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRectTransform);

            Vector2 tooltipSize = _panelRectTransform.rect.size;
            Vector2 canvasSize = _canvas_BuildingPanel.rect.size;

            float canvasLeft = -canvasSize.x * 0.5f;
            float canvasRight = canvasSize.x * 0.5f;
            float canvasTop = canvasSize.y * 0.5f;
            float canvasBottom = -canvasSize.y * 0.5f;

            Vector2 targetPosition = localPoint + _positionOffset;

            targetPosition.x = Mathf.Clamp(targetPosition.x, canvasLeft, canvasRight - tooltipSize.x);
            targetPosition.y = Mathf.Clamp(targetPosition.y, canvasBottom + tooltipSize.y, canvasTop);

            _rectTransform.pivot = new Vector2(0f, 1f);
            _rectTransform.localPosition = targetPosition;
        }
        #endregion
    }
}

