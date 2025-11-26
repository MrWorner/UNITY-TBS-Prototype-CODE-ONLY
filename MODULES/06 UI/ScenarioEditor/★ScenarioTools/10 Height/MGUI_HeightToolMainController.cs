using MG_Base.Control;
using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.Map;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.UI.ScenarioEditor
{
    public class MGUI_HeightToolMainController : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_HeightBuilder _mouseS_HeightBrush;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_PlayerController _playerController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_ToolsSelectorController _toolsSelectorController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_HeightBrushController _HeightBrushController;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_HeightSizeController _HeightSizeController;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_HeightToolMainView _view;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        #endregion Поля: Необходимые модули/компоненты

        #region Методы UNITY
        private void Awake()
        {
            if (_view == null) Debug.Log("<color=red>MGUI_HeightToolMainController Awake(): '_view' не задан!</color>", this);
            if (_map == null) Debug.Log("<color=red>MGUI_HeightToolMainController Awake(): '_finalMap' не задан!</color>", this);
            if (_mouseS_HeightBrush == null) Debug.Log("<color=red>MGUI_HeightToolMainController Awake(): '_mouseStrategy' не задан!</color>", this);
            if (_playerController == null) Debug.Log("<color=red>MGUI_HeightToolMainController Awake(): '_playerController' не задан!</color>", this);
            if (_playerController == null) Debug.Log("<color=red>MGUI_HeightToolMainController Awake(): '_playerController' не задан!</color>", this);

            if (_toolsSelectorController == null) Debug.Log("<color=red>MGUI_HeightToolMainController Awake(): '_toolsSelectorController' не задан!</color>", this);

            if (_HeightBrushController == null) Debug.Log("<color=red>MGUI_HeightToolMainController Awake(): '_HeightBrushController' не задан!</color>", this);
            if (_HeightSizeController == null) Debug.Log("<color=red>MGUI_HeightToolMainController Awake(): '_HeightSizeController' не задан!</color>", this);

            _toolsSelectorController.OnCategoryChosen += Activate;
            _toolsSelectorController.OnCategoryUnchosen += Deactivate;
        }
        #endregion Методы UNITY


        #region Личные методы
        private void Activate(MGUI_ToolsSelectorController.ChosenMode mode)
        {
            if (mode == MGUI_ToolsSelectorController.ChosenMode.HeightBuilder)
            {
                _view.Show();

                _HeightBrushController.Reset();
                _HeightSizeController.Reset();

                _playerController.SetMouseStrategy(_mouseS_HeightBrush);
            }
        }

        private void Deactivate(MGUI_ToolsSelectorController.ChosenMode mode)
        {
            if (mode == MGUI_ToolsSelectorController.ChosenMode.HeightBuilder)
            {
                _view.Hide();
                _map.GhostTileMap1.ClearAllTiles();
            }
        }
        #endregion Личные методы
    }
}
