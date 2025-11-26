using MG_Base.Control;
using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.UI.ScenarioEditor;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MGUI_RiverBetweenCellsToolMainController : MonoBehaviour
{
    #region Поля: Необходимые модули/компоненты
    [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_RiverBetweenCellsBuilder _mouseS_RiverBetweenCellsBuilder;
    [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_PlayerController _playerController;
    [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_ToolsSelectorController _toolsSelectorController;
    [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_RiverBetweenCellsSelectorController _riverBetweenCellsSelectorController;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_RiverBetweenCellsToolMainView _view;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
    #endregion Поля: Необходимые модули/компоненты

    #region Методы UNITY
    private void Awake()
    {
        if (_view == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsToolMainController Awake(): '_view' не задан!</color>", this);
        if (_map == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsToolMainController Awake(): '_finalMap' не задан!</color>", this);
        if (_mouseS_RiverBetweenCellsBuilder == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsToolMainController Awake(): '_mouseS_RiverBetweenCellsBuilder' не задан!</color>", this);
        if (_playerController == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsToolMainController Awake(): '_playerController' не задан!</color>", this);
        if (_playerController == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsToolMainController Awake(): '_playerController' не задан!</color>", this);

        if (_toolsSelectorController == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsToolMainController Awake(): '_toolsSelectorController' не задан!</color>", this);

        if (_riverBetweenCellsSelectorController == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsToolMainController Awake(): '_riverBetweenCellsSelectorController' не задан!</color>", this);
   
        _toolsSelectorController.OnCategoryChosen += Activate;
        _toolsSelectorController.OnCategoryUnchosen += Deactivate;
    }
    #endregion Методы UNITY


    #region Личные методы
    private void Activate(MGUI_ToolsSelectorController.ChosenMode mode)
    {
        if (mode == MGUI_ToolsSelectorController.ChosenMode.RiverBetweenCellsBuilder)
        {
            _view.Show();
            _riverBetweenCellsSelectorController.Reset();
            _playerController.SetMouseStrategy(_mouseS_RiverBetweenCellsBuilder);
        }
    }

    private void Deactivate(MGUI_ToolsSelectorController.ChosenMode mode)
    {
        if (mode == MGUI_ToolsSelectorController.ChosenMode.RiverBetweenCellsBuilder)
        {
            _view.Hide();
            _map.GhostTileMap1.ClearAllTiles();
        }
    }
    #endregion Личные методы
}
