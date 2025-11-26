using MG_Base.Control;
using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.Map;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.UI.ScenarioEditor
{
    public class MGUI_BiomeToolMainController : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_BiomeBuilder _mouseS_BiomeBuilder;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_PlayerController _playerController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_ToolsSelectorController _toolsSelectorController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_BiomeBuilderController _BiomeBuilderController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_BiomeSelectorController _BiomeSelectorController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_BiomeErasorController _BiomeErasorController;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_BiomeToolMainView _view;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        #endregion Поля: Необходимые модули/компоненты

        #region Методы UNITY
        private void Awake()
        {
            if (_view == null) Debug.Log("<color=red>MGUI_BiomeToolMainController Awake(): '_view' не задан!</color>", this);
            if (_map == null) Debug.Log("<color=red>MGUI_BiomeToolMainController Awake(): '_finalMap' не задан!</color>", this);
            if (_mouseS_BiomeBuilder == null) Debug.Log("<color=red>MGUI_BiomeToolMainController Awake(): '_mouseStrategy' не задан!</color>", this);
            if (_playerController == null) Debug.Log("<color=red>MGUI_BiomeToolMainController Awake(): '_playerController' не задан!</color>", this);
            if (_playerController == null) Debug.Log("<color=red>MGUI_BiomeToolMainController Awake(): '_playerController' не задан!</color>", this);

            if (_toolsSelectorController == null) Debug.Log("<color=red>MGUI_BiomeToolMainController Awake(): '_toolsSelectorController' не задан!</color>", this);

            if (_BiomeBuilderController == null) Debug.Log("<color=red>MGUI_BiomeToolMainController Awake(): '_resourceBrushController' не задан!</color>", this);
            if (_BiomeSelectorController == null) Debug.Log("<color=red>MGUI_BiomeToolMainController Awake(): '_resourceSelectorController' не задан!</color>", this);
            if (_BiomeErasorController == null) Debug.Log("<color=red>MGUI_BiomeToolMainController Awake(): '_resourceErasorController' не задан!</color>", this);

            _toolsSelectorController.OnCategoryChosen += Activate;
            _toolsSelectorController.OnCategoryUnchosen += Deactivate;
        }
        #endregion Методы UNITY


        #region Личные методы
        private void Activate(MGUI_ToolsSelectorController.ChosenMode mode)
        {
            if (mode == MGUI_ToolsSelectorController.ChosenMode.BiomeBuilder)
            {
                _view.Show();

                _BiomeBuilderController.Reset();
                _BiomeSelectorController.Reset();
                _BiomeErasorController.Reset();

                _playerController.SetMouseStrategy(_mouseS_BiomeBuilder);
            }
        }

        private void Deactivate(MGUI_ToolsSelectorController.ChosenMode mode)
        {
            if (mode == MGUI_ToolsSelectorController.ChosenMode.BiomeBuilder)
            {
                _view.Hide();
                _map.GhostTileMap1.ClearAllTiles();
            }
        }
        #endregion Личные методы
    }
}
