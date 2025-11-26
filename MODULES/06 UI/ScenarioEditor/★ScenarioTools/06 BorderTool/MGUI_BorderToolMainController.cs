using MG_Base.Control;
using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.Map;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.UI.ScenarioEditor
{
    public class MGUI_BorderToolMainController : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_BorderBuilder _mouseS_BorderBrush;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_PlayerController _playerController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_ToolsSelectorController _toolsSelectorController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_BorderBrushController _BorderBrushController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_BorderSelectorController _BorderSelectorController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_BorderErasorController _BorderErasorController;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_BorderToolMainView _view;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        #endregion Поля: Необходимые модули/компоненты

        #region Методы UNITY
        private void Awake()
        {
            if (_view == null) Debug.Log("<color=red>MGUI_BorderToolMainController Awake(): '_view' не задан!</color>", this);
            if (_map == null) Debug.Log("<color=red>MGUI_BorderToolMainController Awake(): '_finalMap' не задан!</color>", this);
            if (_mouseS_BorderBrush == null) Debug.Log("<color=red>MGUI_BorderToolMainController Awake(): '_mouseStrategy' не задан!</color>", this);
            if (_playerController == null) Debug.Log("<color=red>MGUI_BorderToolMainController Awake(): '_playerController' не задан!</color>", this);
            if (_playerController == null) Debug.Log("<color=red>MGUI_BorderToolMainController Awake(): '_playerController' не задан!</color>", this);

            if (_toolsSelectorController == null) Debug.Log("<color=red>MGUI_BorderToolMainController Awake(): '_toolsSelectorController' не задан!</color>", this);

            if (_BorderBrushController == null) Debug.Log("<color=red>MGUI_BorderToolMainController Awake(): '_BorderBrushController' не задан!</color>", this);
            if (_BorderSelectorController == null) Debug.Log("<color=red>MGUI_BorderToolMainController Awake(): '_BorderSelectorController' не задан!</color>", this);
            if (_BorderErasorController == null) Debug.Log("<color=red>MGUI_BorderToolMainController Awake(): '_BorderErasorController' не задан!</color>", this);

            _toolsSelectorController.OnCategoryChosen += Activate;
            _toolsSelectorController.OnCategoryUnchosen += Deactivate;
        }
        #endregion Методы UNITY


        #region Личные методы
        private void Activate(MGUI_ToolsSelectorController.ChosenMode mode)
        {
            if (mode == MGUI_ToolsSelectorController.ChosenMode.BorderBuilder)
            {
                _view.Show();

                _BorderBrushController.Reset();
                _BorderSelectorController.Reset();
                _BorderErasorController.Reset();

                _playerController.SetMouseStrategy(_mouseS_BorderBrush);
            }
        }

        private void Deactivate(MGUI_ToolsSelectorController.ChosenMode mode)
        {
            if (mode == MGUI_ToolsSelectorController.ChosenMode.BorderBuilder)
            {
                _view.Hide();
                _map.GhostTileMap1.ClearAllTiles();
            }
        }
        #endregion Личные методы
    }
}
