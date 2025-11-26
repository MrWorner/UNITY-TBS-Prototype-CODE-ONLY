using MG_Base.Control;
using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.UI.ScenarioEditor;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MGUI_EarthquakeTrenchToolMainController : MonoBehaviour
{
    #region Поля: Необходимые модули/компоненты
    [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_EarthquakeTrench _mouseS_EarthquakeTrenchBuilder;
    [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_PlayerController _playerController;
    [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_ToolsSelectorController _toolsSelectorController;
    [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_EarthquakeTrenchSelectorController _EarthquakeTrenchSelectorController;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_EarthquakeTrenchToolMainView _view;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
    #endregion Поля: Необходимые модули/компоненты

    #region Методы UNITY
    private void Awake()
    {
        if (_view == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchToolMainController Awake(): '_view' не задан!</color>", this);
        if (_map == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchToolMainController Awake(): '_finalMap' не задан!</color>", this);
        if (_mouseS_EarthquakeTrenchBuilder == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchToolMainController Awake(): '_mouseS_EarthquakeTrenchBuilder' не задан!</color>", this);
        if (_playerController == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchToolMainController Awake(): '_playerController' не задан!</color>", this);
        if (_playerController == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchToolMainController Awake(): '_playerController' не задан!</color>", this);

        if (_toolsSelectorController == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchToolMainController Awake(): '_toolsSelectorController' не задан!</color>", this);

        if (_EarthquakeTrenchSelectorController == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchToolMainController Awake(): '_EarthquakeTrenchSelectorController' не задан!</color>", this);

        _toolsSelectorController.OnCategoryChosen += Activate;
        _toolsSelectorController.OnCategoryUnchosen += Deactivate;
    }
    #endregion Методы UNITY


    #region Личные методы
    private void Activate(MGUI_ToolsSelectorController.ChosenMode mode)
    {
        if (mode == MGUI_ToolsSelectorController.ChosenMode.EarthquakeTrenchBuilder)
        {
            _view.Show();
            _EarthquakeTrenchSelectorController.Reset();
            _playerController.SetMouseStrategy(_mouseS_EarthquakeTrenchBuilder);
        }
    }

    private void Deactivate(MGUI_ToolsSelectorController.ChosenMode mode)
    {
        if (mode == MGUI_ToolsSelectorController.ChosenMode.EarthquakeTrenchBuilder)
        {
            _view.Hide();
            _map.GhostTileMap1.ClearAllTiles();
        }
    }
    #endregion Личные методы
}
