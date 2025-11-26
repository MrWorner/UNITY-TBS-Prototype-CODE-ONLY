using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.PlaybleObjects;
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
    public class MGUI_DivisionPanelController : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_DivisionPanelView _view;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_ToolsSelectorController _toolsSelectorController;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_GlobalMapControl _globalMapControl;
        #endregion Поля: Необходимые модули/компоненты

        [BoxGroup("Debug"), SerializeField, ReadOnly] private bool _isUnitChosen = false;
        [BoxGroup("Debug"), SerializeField, ReadOnly] private MG_HexDivision _chosenDivision;

        #region Методы UNITY
        private void Awake()
        {
            if (_view == null) Debug.Log("<color=red>MGUI_EndTurn_Controller Awake(): '_view' не задан!</color>", this);
            if (_toolsSelectorController == null) Debug.Log("<color=red>MGUI_EndTurn_Controller Awake(): '_toolsSelectorController' не задан!</color>", this);
            if (_globalMapControl == null) Debug.Log("<color=red>MGUI_EndTurn_Controller Awake(): '_globalMapControl' не задан!</color>", this);

            _toolsSelectorController.OnCategoryChosen += Activate;
            _toolsSelectorController.OnCategoryUnchosen += Deactivate;

            _globalMapControl.OnDivisionSelected += DivisionSelected;
            _globalMapControl.OnDivisionDeselected += DivisionUnselected;

            _view.Hide();

            _view.Label_MovementPoints.text = "NOT SET";

            _view.Button_Deploy.onClick.AddListener(() => _globalMapControl.ModeToDeployMCV());
            _view.Button_OpenUnitFormation.onClick.AddListener(() => MGUI_UnitFormation.Instance.ShowWindow(_chosenDivision));
        }
        #endregion Методы UNITY

        #region Личные методы
        private void Activate(MGUI_ToolsSelectorController.ChosenMode mode)
        {
            if (mode == MGUI_ToolsSelectorController.ChosenMode.Cursor)
            {
                if (_isUnitChosen)
                {
                    _view.Show();

                    if (_globalMapControl.ChosenUnit == null)
                    {
                        _view.Button_Deploy.gameObject.SetActive(false);
                        return;
                    }

                    if (_globalMapControl.ChosenUnit.Type.IsMCV)
                    {
                        _view.Button_Deploy.gameObject.SetActive(true);
                    }
                    else
                    {
                        _view.Button_Deploy.gameObject.SetActive(false);
                    }
                }
            }
        }

        private void Deactivate(MGUI_ToolsSelectorController.ChosenMode mode)
        {
            if (mode == MGUI_ToolsSelectorController.ChosenMode.Cursor)
            {
                _view.Hide();
            }
        }

        private void DivisionSelected(MG_HexDivision division)
        {
            _view.Label_MovementPoints.text = division.AvailableActionPoints + "/" + division.Type.MovementPoints;
            _isUnitChosen = true;
            _chosenDivision = division;
            CheckMCV();
            _view.Show();
        }

        private void DivisionUnselected(MG_HexDivision division)
        {
            _view.Label_MovementPoints.text = "NOT SET";
            _isUnitChosen = false;
            _chosenDivision = null;
            _view.Hide();
        }

        private void CheckMCV()
        {
            if (_chosenDivision.Type.IsMCV)
            {
                _view.Button_Deploy.gameObject.SetActive(true);
            }
            else
            {
                _view.Button_Deploy.gameObject.SetActive(false);
            }
            
        }
        #endregion Личные методы
    }
}