using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.TurnControl;
using MG_HexGameTBS.UI.ConstructionYard;
using MG_HexGameTBS.UI.ScenarioEditor;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static MG_HexGameTBS.PlaybleObjects.MG_Faction;

namespace MG_HexGameTBS.UI
{
    public class ResourceBarController : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MGUI_ResourceBarView _view;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private List<MGUI_ResourceBarItemController> _barItems;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_FactionList _factionList;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_TurnManager _turnManager;
        [PropertyOrder(-2), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MGUI_ToolsSelectorController _toolsSelectorController;
        [PropertyOrder(-2), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MGUI_ResourceBarTooltip _resourceBarTooltip;
        [PropertyOrder(-1), BoxGroup("For Developer | Create All Resources"), Required(InfoMessageType.Error), SerializeField] private GameObject _resourceBarItemPrefab;
        [PropertyOrder(-1), BoxGroup("For Developer | Create All Resources"), Required(InfoMessageType.Error), SerializeField] private GameObject _layout;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        private MG_Faction _currentFaction;
        #endregion Поля

        #region Методы UNITY
        private void Awake()
        {
            if (_view == null) DebugUtils.LogMissingReference(this, nameof(_view));
            if (_factionList == null) DebugUtils.LogMissingReference(this, nameof(_factionList));
            if (_resourceBarTooltip == null) DebugUtils.LogMissingReference(this, nameof(_resourceBarTooltip));
            if (_barItems.Any() == false) DebugUtils.LogMissingReference(this, nameof(_barItems));
            if (_turnManager == null) DebugUtils.LogMissingReference(this, nameof(_turnManager));
            if (_toolsSelectorController == null) DebugUtils.LogMissingReference(this, nameof(_toolsSelectorController));


            foreach (var barItem in _barItems)
            {
                barItem.SetToolTip(_resourceBarTooltip);
                ColoredDebug.CLog(gameObject, "<color=cyan>ResourceBarController:</color> Установлена подсказка для элемента <color=yellow>{0}</color>.", _ColoredDebug, barItem.Resource.ResourceName);
            }

            _turnManager.OnFactionTurnStart += FactionTurnStart;
            _toolsSelectorController.OnCategoryChosen += Activate;
            _toolsSelectorController.OnCategoryUnchosen += Deactivate;

            _resourceBarTooltip.HideTooltip();
        }
        #endregion Методы UNITY

        private void FactionTurnStart(MG_Faction newFaction)
        {
            ColoredDebug.CLog(gameObject, "<color=cyan>ResourceBarController:</color> Начало хода фракции <color=yellow>{0}</color>. Обновление панели ресурсов.", _ColoredDebug, newFaction.FactionName);

            if (_currentFaction != null)
            {
                _currentFaction.OnResourceUpdated -= OnResourceUpdated;
            }

            _currentFaction = newFaction;

            if (_currentFaction.IsPlayer() == false)
            {
                foreach (var item in _barItems) item.gameObject.SetActive(false);
                return;
            }

            _currentFaction.OnResourceUpdated += OnResourceUpdated;
            UpdateAllResourceViews();
        }

        #region Личные методы
        private void Activate(MGUI_ToolsSelectorController.ChosenMode mode)
        {
            if (mode == MGUI_ToolsSelectorController.ChosenMode.Cursor)
            {
                _view.Show();
            }
        }

        private void Deactivate(MGUI_ToolsSelectorController.ChosenMode mode)
        {
            if (mode == MGUI_ToolsSelectorController.ChosenMode.Cursor)
            {
                _view.Hide();
            }
        }

        private void OnResourceUpdated(ResourceEntry entry)
        {
            ColoredDebug.CLog(gameObject, "<color=cyan>ResourceBarController:</color> Получено обновление для ресурса <color=yellow>{0}</color>. Обновление всей панели.", _ColoredDebug, entry.ResourceType.ResourceName);
            UpdateAllResourceViews();
        }

        private void UpdateAllResourceViews()
        {
            if (_currentFaction == null || !_currentFaction.IsPlayer()) return;

            var factionResources = _currentFaction.CurrentResources.ToDictionary(r => r.ResourceType, r => r);

            foreach (var barItem in _barItems)
            {
                if (factionResources.TryGetValue(barItem.Resource, out ResourceEntry resourceData))
                {
                    barItem.gameObject.SetActive(true);
                    barItem.UpdateResourceInfo(resourceData);
                }
                else
                {
                    barItem.gameObject.SetActive(false);
                }
            }
        }
        #endregion Личные методы

#if UNITY_EDITOR
        [Button]
        private void CreateAllResourceBarItems()
        {
            if (_resourceBarItemPrefab == null || _layout == null)
            {
                Debug.LogError("<color=red>ResourceBarController.CreateAllResourceBarItems(): Не задан префаб элемента ресурса или Layout!</color>", this);
                return;
            }

            foreach (Transform child in _layout.transform)
            {

                DestroyImmediate(child.gameObject);
            }

            _barItems.Clear();

            MG_ResourceTypeSO[] allResourceTypes = Resources.LoadAll<MG_ResourceTypeSO>("");

            var sortedResourceTypes = allResourceTypes
                .Where(r => r.ResourceTypeEnum != ResourceTypeEnum.NotSet)
                .OrderBy(r => (int)r.ResourceTypeEnum)
                .ToArray();

            foreach (var resourceType in sortedResourceTypes)
            {
                ///GameObject newItemGO = Instantiate(_resourceBarItemPrefab, _layout.transform);
                GameObject newItemGO = (GameObject)PrefabUtility.InstantiatePrefab(_resourceBarItemPrefab, _layout.transform);

                MGUI_ResourceBarItemController newItemUI = newItemGO.GetComponent<MGUI_ResourceBarItemController>();

                if (newItemUI != null)
                {
                    newItemUI.SetResource(resourceType);
                    newItemGO.name = $"ResourceBarItemUI ({resourceType.ResourceName})";
                    _barItems.Add(newItemUI);
                }
                else
                {
                    Debug.LogError($"<color=red>ResourceBarController.CreateAllResourceBarItems(): Префаб '{_resourceBarItemPrefab.name}' не имеет компонента ResourceBarItemUI!</color>", newItemGO);

                    DestroyImmediate(newItemGO);


                }
            }
        }
#endif
    }
}
