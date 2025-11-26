using MG_HexGameTBS.UI.ScenarioEditor;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityRandom = UnityEngine.Random;

namespace MG_HexGameTBS.UI
{
    public class MGUI_BuyPanelMainController : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_BuyPanelMainView _view;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private List<MGUI_ResourceBarItemController> _buildings;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_ToolsSelectorController _toolsSelectorController;
        #endregion Поля: Необходимые модули/компоненты

        #region Методы UNITY
        private void Awake()
        {
            if (_view == null) Debug.Log("<color=red>MGUI_BuyPanelMainController Awake(): '_view' не задан!</color>", this);
            if (_buildings.Any() == false) Debug.Log("<color=red>MGUI_BuyPanelMainController Awake(): '_buildings' не задан!</color>", this);
            if (_toolsSelectorController == null) Debug.Log("<color=red>MGUI_BuyPanelMainController Awake(): '_toolsSelectorController' не задан!</color>", this);

            _toolsSelectorController.OnCategoryChosen += Activate;
            _toolsSelectorController.OnCategoryUnchosen += Deactivate;
        }
        #endregion Методы UNITY

        #region Личные методы
        private void Activate(MGUI_ToolsSelectorController.ChosenMode mode)
        {
            if (mode == MGUI_ToolsSelectorController.ChosenMode.Cursor)
            {
                _view.Show();
            }
        }

        private void Deactivate(MGUI_ToolsSelectorController.ChosenMode mode)
        {
            if (mode == MGUI_ToolsSelectorController.ChosenMode.Cursor)
            {
                _view.Hide();
            }
        }
        #endregion Личные методы
    }
}

