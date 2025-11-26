using MG_Base.Control;
using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.Map;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.UI.ScenarioEditor
{
    public class MGUI_LandToolMainController : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_LandBrush _mouseS_LandBrush;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_PlayerController _playerController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_ToolsSelectorController _toolsSelectorController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_LandBrushController _landBrushController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_LandSelectorController _landSelectorController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_LandErasorController _landErasorController;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_LandToolMainView _view;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        #endregion Поля: Необходимые модули/компоненты

        #region Методы UNITY
        private void Awake()
        {
            if (_view == null) Debug.Log("<color=red>MGUI_LandToolMainController Awake(): '_view' не задан!</color>", this);
            if (_map == null) Debug.Log("<color=red>MGUI_LandToolMainController Awake(): '_finalMap' не задан!</color>", this);
            if (_mouseS_LandBrush == null) Debug.Log("<color=red>MGUI_LandToolMainController Awake(): '_mouseStrategy' не задан!</color>", this);
            if (_playerController == null) Debug.Log("<color=red>MGUI_LandToolMainController Awake(): '_playerController' не задан!</color>", this);
            if (_playerController == null) Debug.Log("<color=red>MGUI_LandToolMainController Awake(): '_playerController' не задан!</color>", this);

            if (_toolsSelectorController == null) Debug.Log("<color=red>MGUI_LandToolMainController Awake(): '_toolsSelectorController' не задан!</color>", this);

            if (_landBrushController == null) Debug.Log("<color=red>MGUI_LandToolMainController Awake(): '_resourceBrushController' не задан!</color>", this);
            if (_landSelectorController == null) Debug.Log("<color=red>MGUI_LandToolMainController Awake(): '_resourceSelectorController' не задан!</color>", this);
            if (_landErasorController == null) Debug.Log("<color=red>MGUI_LandToolMainController Awake(): '_resourceErasorController' не задан!</color>", this);

            _toolsSelectorController.OnCategoryChosen += Activate;
            _toolsSelectorController.OnCategoryUnchosen += Deactivate;
        }
        #endregion Методы UNITY


        #region Личные методы
        private void Activate(MGUI_ToolsSelectorController.ChosenMode mode)
        {
            if (mode == MGUI_ToolsSelectorController.ChosenMode.LandBrush)
            {
                _view.Show();

                _landBrushController.Reset();
                _landSelectorController.Reset();
                _landErasorController.Reset();                
                
                _playerController.SetMouseStrategy(_mouseS_LandBrush);
            }        
        }

        private void Deactivate(MGUI_ToolsSelectorController.ChosenMode mode)
        {
            if (mode == MGUI_ToolsSelectorController.ChosenMode.LandBrush)
            {
                _view.Hide();
                _map.GhostTileMap1.ClearAllTiles();
            }          
        }
        #endregion Личные методы
    }
}
