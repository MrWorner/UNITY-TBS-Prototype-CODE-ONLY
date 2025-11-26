using MG_Base.Control;
using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.Map;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.UI.ScenarioEditor
{
    public class MGUI_ResourceToolMainController : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_Resource _mouseS_ResourceBrush;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_PlayerController _playerController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_ToolsSelectorController _toolsSelectorController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_ResourceBrushController _resourceBrushController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_ResourceSelectorController _resourceSelectorController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_ResourceErasorController _resourceErasorController;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_ResourceToolMainView _view;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        #endregion Поля: Необходимые модули/компоненты

        #region Методы UNITY
        private void Awake()
        {
            if (_view == null) Debug.Log("<color=red>MGUI_ResourceToolMainController Awake(): '_view' не задан!</color>", this);
            if (_map == null) Debug.Log("<color=red>MGUI_ResourceToolMainController Awake(): '_finalMap' не задан!</color>", this);
            if (_mouseS_ResourceBrush == null) Debug.Log("<color=red>MGUI_ResourceToolMainController Awake(): '_mouseStrategy' не задан!</color>", this);
            if (_playerController == null) Debug.Log("<color=red>MGUI_ResourceToolMainController Awake(): '_playerController' не задан!</color>", this);
            if (_playerController == null) Debug.Log("<color=red>MGUI_ResourceToolMainController Awake(): '_playerController' не задан!</color>", this);

            if (_toolsSelectorController == null) Debug.Log("<color=red>MGUI_ResourceToolMainController Awake(): '_toolsSelectorController' не задан!</color>", this);

            if (_resourceBrushController == null) Debug.Log("<color=red>MGUI_ResourceToolMainController Awake(): '_resourceBrushController' не задан!</color>", this);
            if (_resourceSelectorController == null) Debug.Log("<color=red>MGUI_ResourceToolMainController Awake(): '_resourceSelectorController' не задан!</color>", this);
            if (_resourceErasorController == null) Debug.Log("<color=red>MGUI_ResourceToolMainController Awake(): '_resourceErasorController' не задан!</color>", this);

            _toolsSelectorController.OnCategoryChosen += Activate;
            _toolsSelectorController.OnCategoryUnchosen += Deactivate;
        }
        #endregion Методы UNITY


        #region Личные методы
        private void Activate(MGUI_ToolsSelectorController.ChosenMode mode)
        {
            if (mode == MGUI_ToolsSelectorController.ChosenMode.ResourceBuilder)
            {
                _view.Show();

                _resourceBrushController.Reset();
                _resourceSelectorController.Reset();
                _resourceErasorController.Reset();

                _playerController.SetMouseStrategy(_mouseS_ResourceBrush);
            }
        }

        private void Deactivate(MGUI_ToolsSelectorController.ChosenMode mode)
        {
            if (mode == MGUI_ToolsSelectorController.ChosenMode.ResourceBuilder)
            {
                _view.Hide();
                _map.GhostTileMap1.ClearAllTiles();
            }
        }
        #endregion Личные методы
    }
}
