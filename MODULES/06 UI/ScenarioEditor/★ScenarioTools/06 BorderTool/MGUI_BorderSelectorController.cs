using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.PlaybleObjects;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MG_HexGameTBS.UI.ScenarioEditor
{
    public class MGUI_BorderSelectorController : MonoBehaviour
    {
        public enum ActivePalette { None, Left, Right };

        private static MGUI_BorderSelectorController _instance;
        public static MGUI_BorderSelectorController Instance { get => _instance; }

        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_BorderBuilder _mouseStrategy;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_Faction _defaultLeftItem;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_Faction _defaultRightItem;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGWN_FactionTypeSelectorController _window_FactionTypeSelector;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private HorizontalLayoutGroup _panel_with_HorizontalLayout;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_BorderSelectorView _view;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private ActivePalette _activedPalette = ActivePalette.None;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_Faction _chosenLeftItem;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_Faction _chosenRightItem;
        #endregion Поля

        #region Методы UNITY
        private void Awake()
        {
            if (_instance)
                Debug.Log("<color=red>MGUI_BorderSelectorController Awake(): '_instance' уже задан!</color>", this);
            else
                _instance = this;

            if (_mouseStrategy == null) Debug.Log("<color=red>MGUI_BorderSelectorController Awake(): '_mouseStrategy' не задан!</color>", this);
            if (_defaultLeftItem == null) Debug.Log("<color=red>MGUI_BorderSelectorController Awake(): '_defaultLeftItem' не задан!</color>", this);
            if (_defaultRightItem == null) Debug.Log("<color=red>MGUI_BorderSelectorController Awake(): '_defaultRightItem' не задан!</color>", this);
            if (_window_FactionTypeSelector == null) Debug.Log("<color=red>MGUI_BorderSelectorController Awake(): '_window' не задан!</color>", this);
            if (_view == null) Debug.Log("<color=red>MGUI_BorderSelectorController Awake(): '_view' не задан!</color>", this);
            if (_panel_with_HorizontalLayout == null) Debug.Log("<color=red>MGUI_BorderSelectorController Awake(): '_panel_with_HorizontalLayout' не задан!</color>", this);

            _view.LeftButton.onClick.AddListener(() => SetActivePalette(ActivePalette.Left));
            _view.RightButton.onClick.AddListener(() => SetActivePalette(ActivePalette.Right));
        }

        private void Start()
        {
            Reset();

#if UNITY_PC || UNITY_EDITOR
            _view.RightButton.gameObject.SetActive(false);
#elif UNITY_ANDROID || UNITY_IPHONE
         
#endif
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void Reset()
        {
            SetLeftItem(_defaultLeftItem);
            SetRightItem(_defaultRightItem);
            ForceUpdateLayoutGroup();
        }

        public void ForceUpdateLayoutGroup()
        {
            RectTransform rt = (RectTransform)_panel_with_HorizontalLayout.gameObject.transform;
            _panel_with_HorizontalLayout.enabled = false;
            LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
            _panel_with_HorizontalLayout.enabled = true;
            LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
        }

        public void SetLeftItem(MG_Faction faction)
        {
            _chosenLeftItem = faction;
            _view.SetLeftIconSprite(faction.Emblem, faction.Emblem);
            _mouseStrategy.SetChosenLeftType(faction);
        }

        public void SetRightItem(MG_Faction faction)
        {
            _chosenRightItem = faction;
            _view.SetRightIconSprite(faction.Emblem, faction.Emblem);
            _mouseStrategy.SetChosenRightType(faction);
        }

        public void UpdateChosenItemAndCloseWindow(MG_Faction faction)
        {
            switch (_activedPalette)
            {
                case ActivePalette.Left:
                    SetLeftItem(faction);
                    _view.BackgroundLeft.color = Color.white;
                    break;
                case ActivePalette.Right:
                    SetRightItem(faction);
                    _view.BackgroundRight.color = Color.white;
                    break;
                default:
                    Debug.LogError("MGUI_BorderSelectorController UpdateChosenItem(): DEFAULT!", this);
                    break;
            }

            _window_FactionTypeSelector.Hide();
        }
        #endregion Публичные методы

        #region Личные методы
        private void SetActivePalette(ActivePalette chosenEditorPanelFactionType)
        {
            if (_view.IsLeftButonDisabled && ActivePalette.Left == chosenEditorPanelFactionType)
            {
                return;
            }

            if (_view.IsRightButonDisabled && ActivePalette.Right == chosenEditorPanelFactionType)
            {
                return;
            }

            _activedPalette = chosenEditorPanelFactionType;

            switch (chosenEditorPanelFactionType)
            {
                case ActivePalette.Left:
                    _window_FactionTypeSelector.Show(_chosenLeftItem);
                    _view.BackgroundLeft.color = Color.yellow;

                    if (!_view.IsRightButonDisabled)
                        _view.BackgroundRight.color = Color.white;

                    break;
                case ActivePalette.Right:
                    _window_FactionTypeSelector.Show(_chosenRightItem);
                    _view.BackgroundRight.color = Color.yellow;

                    if (!_view.IsLeftButonDisabled)
                        _view.BackgroundLeft.color = Color.white;

                    break;
                default:
                    Debug.LogError("MGUI_BorderSelectorController SetActivePalette(): DEFAULT!", this);
                    break;
            }
        }
        #endregion Личные методы
    }
}
