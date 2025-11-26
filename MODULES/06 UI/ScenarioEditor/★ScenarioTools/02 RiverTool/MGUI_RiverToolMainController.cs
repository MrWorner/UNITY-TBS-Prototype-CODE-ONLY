using MG_Base.Control;
using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.UI.ScenarioEditor;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MGUI_RiverToolMainController : MonoBehaviour
{
    #region Поля: Необходимые модули/компоненты
    [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_RiverBuilder _mouseS_RiverBuilder;
    [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_PlayerController _playerController;
    [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_ToolsSelectorController _toolsSelectorController;
    [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_RiverSelectorController _riverSelectorController;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_RiverToolMainView _view;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
    #endregion Поля: Необходимые модули/компоненты

    #region Методы UNITY
    private void Awake()
    {
        if (_view == null) Debug.Log("<color=red>MGUI_RiverToolMainController Awake(): '_view' не задан!</color>", this);
        if (_map == null) Debug.Log("<color=red>MGUI_RiverToolMainController Awake(): '_finalMap' не задан!</color>", this);
        if (_mouseS_RiverBuilder == null) Debug.Log("<color=red>MGUI_RiverToolMainController Awake(): '_mouseS_RiverBetweenCellsBuilder' не задан!</color>", this);
        if (_playerController == null) Debug.Log("<color=red>MGUI_RiverToolMainController Awake(): '_playerController' не задан!</color>", this);
        if (_playerController == null) Debug.Log("<color=red>MGUI_RiverToolMainController Awake(): '_playerController' не задан!</color>", this);

        if (_toolsSelectorController == null) Debug.Log("<color=red>MGUI_RiverToolMainController Awake(): '_toolsSelectorController' не задан!</color>", this);

        if (_riverSelectorController == null) Debug.Log("<color=red>MGUI_RiverToolMainController Awake(): '_riverBetweenCellsSelectorController' не задан!</color>", this);
   
        _toolsSelectorController.OnCategoryChosen += Activate;
        _toolsSelectorController.OnCategoryUnchosen += Deactivate;
    }
    #endregion Методы UNITY


    #region Личные методы
    private void Activate(MGUI_ToolsSelectorController.ChosenMode mode)
    {
        if (mode == MGUI_ToolsSelectorController.ChosenMode.RiverBuilder)
        {
            _view.Show();

            _riverSelectorController.Reset();

            _playerController.SetMouseStrategy(_mouseS_RiverBuilder);
        }
    }

    private void Deactivate(MGUI_ToolsSelectorController.ChosenMode mode)
    {
        if (mode == MGUI_ToolsSelectorController.ChosenMode.RiverBuilder)
        {
            _view.Hide();
            _map.GhostTileMap1.ClearAllTiles();
        }
    }
    #endregion Личные методы
}
