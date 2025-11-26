using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.Map;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace MG_HexGameTBS.UI.ScenarioEditor
{
    public class MGUI_BiomeSelectorController : MonoBehaviour
    {
        public enum ActivePalette { None, Left, Right };

        private static MGUI_BiomeSelectorController _instance;
        public static MGUI_BiomeSelectorController Instance { get => _instance; }

        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_BiomeBuilder _mouseStrategy;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_HexBiomeInfo _defaultLeftItem;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_HexBiomeInfo _defaultRightItem;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGWN_BiomeTypeSelectorController _window_BiomeTypeSelector;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private HorizontalLayoutGroup _panel_with_HorizontalLayout;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_BiomeSelectorView _view;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private ActivePalette _activedPalette = ActivePalette.None;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_HexBiomeInfo _chosenLeftItem;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_HexBiomeInfo _chosenRightItem;
        #endregion Поля

        #region Методы UNITY
        private void Awake()
        {
            if (_instance)
                Debug.Log("<color=red>MGUI_BiomeSelectorController Awake(): '_instance' уже задан!</color>", this);
            else
                _instance = this;

            if (_mouseStrategy == null) Debug.Log("<color=red>MGUI_BiomeSelectorController Awake(): '_mouseStrategy' не задан!</color>", this);
            if (_defaultLeftItem == null) Debug.Log("<color=red>MGUI_BiomeSelectorController Awake(): '_defaultLeftItem' не задан!</color>", this);
            if (_defaultRightItem == null) Debug.Log("<color=red>MGUI_BiomeSelectorController Awake(): '_defaultRightItem' не задан!</color>", this);
            if (_window_BiomeTypeSelector == null) Debug.Log("<color=red>MGUI_BiomeSelectorController Awake(): '_window' не задан!</color>", this);
            if (_view == null) Debug.Log("<color=red>MGUI_BiomeSelectorController Awake(): '_view' не задан!</color>", this);
            if (_panel_with_HorizontalLayout == null) Debug.Log("<color=red>MGUI_BiomeSelectorController Awake(): '_panel_with_HorizontalLayout' не задан!</color>", this);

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

        public void SetLeftItem(MG_HexBiomeInfo type)
        {
            _chosenLeftItem = type;

            Sprite groundSprite = type.Background;
            Sprite objectSprite = type.Emblem;

            _view.SetLeftIconSprite(groundSprite, objectSprite);
            _mouseStrategy.SetChosenLeftType(type);
        }

        public void SetRightItem(MG_HexBiomeInfo type)
        {

            Sprite groundSprite = type.Background;
            Sprite objectSprite = type.Emblem;

            _chosenRightItem = type;
            _view.SetRightIconSprite(groundSprite, objectSprite);
            _mouseStrategy.SetChosenRightType(type);
        }

        public void UpdateChosenItemAndCloseWindow(MG_HexBiomeInfo type)
        {
            switch (_activedPalette)
            {
                case ActivePalette.Left:
                    SetLeftItem(type);
                    _view.BackgroundLeft.color = Color.white;
                    break;
                case ActivePalette.Right:
                    SetRightItem(type);
                    _view.BackgroundRight.color = Color.white;
                    break;
                default:
                    Debug.LogError("MGUI_BiomeSelectorController UpdateChosenItem(): DEFAULT!", this);
                    break;
            }

            _window_BiomeTypeSelector.Hide();
        }
        #endregion Публичные методы

        #region Личные методы
        private void SetActivePalette(ActivePalette chosenEditorPanelBiomeType)
        {
            if (_view.IsLeftButonDisabled && ActivePalette.Left == chosenEditorPanelBiomeType)
            {
                return;
            }

            if (_view.IsRightButonDisabled && ActivePalette.Right == chosenEditorPanelBiomeType)
            {
                return;
            }

            _activedPalette = chosenEditorPanelBiomeType;

            switch (chosenEditorPanelBiomeType)
            {
                case ActivePalette.Left:
                    _window_BiomeTypeSelector.Show(_chosenLeftItem);
                    _view.BackgroundLeft.color = Color.yellow;

                    if (!_view.IsRightButonDisabled)
                        _view.BackgroundRight.color = Color.white;

                    break;
                case ActivePalette.Right:
                    _window_BiomeTypeSelector.Show(_chosenRightItem);
                    _view.BackgroundRight.color = Color.yellow;

                    if (!_view.IsLeftButonDisabled)
                        _view.BackgroundLeft.color = Color.white;

                    break;
                default:
                    Debug.LogError("MGUI_BiomeSelectorController SetActivePalette(): DEFAULT!", this);
                    break;
            }
        }
        #endregion Личные методы
    }
}
