using MG_Base.Control;
using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.GameManager;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MG_HexGameTBS.UI.ScenarioEditor
{
    public class MGUI_ToolsSelectorController : MonoBehaviour
    {


        public enum ChosenMode { None, Cursor, LandBrush, RiverBuilder, RiverBetweenCellsBuilder, CliffsBuilder, EarthquakeTrenchBuilder, ResourceBuilder, RoadBuilder, BorderBuilder, BiomeBuilder, HeightBuilder };
        public UnityAction<ChosenMode> OnCategoryChosen;
        public UnityAction<ChosenMode> OnCategoryUnchosen;

        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_GlobalMapControl _mouseS_GlobalMapControl;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_PlayerController _playerController;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_ToolsSelectorView _view;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private ChosenMode _currentMode = ChosenMode.None;
        private Dictionary<ChosenMode, Button> _modeDictionary = new Dictionary<ChosenMode, Button>();
        #endregion Поля

        private void Awake()
        {
            if (_view == null) Debug.Log("<color=red>MGUI_ToolsSelectorController Awake(): '_view' не задан!</color>", this);
            if (_mouseS_GlobalMapControl == null) Debug.Log("<color=red>MGUI_ToolsSelectorController Awake(): '_mouseS_GlobalMapControl' не задан!</color>", this);
            if (_playerController == null) Debug.Log("<color=red>MGUI_ToolsSelectorController Awake(): '_playerController' не задан!</color>", this);

            _modeDictionary.Add(ChosenMode.Cursor, _view.Btn_Cursor);
            _modeDictionary.Add(ChosenMode.LandBrush, _view.Btn_BrushLand);
            _modeDictionary.Add(ChosenMode.RiverBuilder, _view.Btn_River);
            _modeDictionary.Add(ChosenMode.RiverBetweenCellsBuilder, _view.Btn_RiverBetweenCells);
            _modeDictionary.Add(ChosenMode.CliffsBuilder, _view.Btn_Cliffs);
            _modeDictionary.Add(ChosenMode.EarthquakeTrenchBuilder, _view.Btn_EarthquakeTrench);
            _modeDictionary.Add(ChosenMode.RoadBuilder, _view.Btn_Road);
            _modeDictionary.Add(ChosenMode.ResourceBuilder, _view.Btn_Resource);
            _modeDictionary.Add(ChosenMode.BorderBuilder, _view.Btn_Border);
            _modeDictionary.Add(ChosenMode.BiomeBuilder, _view.Btn_Biomes);
            _modeDictionary.Add(ChosenMode.HeightBuilder, _view.Btn_Height);

            foreach (var item in _modeDictionary)
            {
                item.Value.onClick.AddListener(() => CategoryChosen(item.Key));
            }
        }

        private void Start()
        {
            Reset();
        }

        #region Публичные методы
        public void Reset()
        {
            CategoryChosen(ChosenMode.Cursor);
            ///CategoryChosen(ChosenMode.CliffsBuilder);///DEL!
        }
        #endregion Публичные методы

        #region Личные методы
        private void CategoryChosen(ChosenMode mode)
        {
            if (mode == _currentMode)
                return;

            if (mode == ChosenMode.Cursor)
            {
                SetDefaultStrategyForMouse();
                MG_GameManager.FogOfWar.RedrawFogOfWarCurrentSide();
            }
            else
            {
                MG_GameManager.FogOfWar.RevealAllCells_ForMapEditor();
            }

            if (_currentMode != ChosenMode.None)
            {
                OnCategoryUnchosen?.Invoke(_currentMode);
                _view.UnmarkButton(_modeDictionary[_currentMode]);
            }

            _view.MarkButton(_modeDictionary[mode]);
            _currentMode = mode;
            OnCategoryChosen?.Invoke(mode);
        }

        private void SetDefaultStrategyForMouse()
        {
            _playerController.SetMouseStrategy(_mouseS_GlobalMapControl);
        }
        #endregion Личные методы
    }
}
