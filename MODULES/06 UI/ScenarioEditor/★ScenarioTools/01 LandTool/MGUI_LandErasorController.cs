using MG_HexGameTBS.Control.Strategy;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MG_HexGameTBS.UI.ScenarioEditor
{
    public class MGUI_LandErasorController : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_LandBrush _mouseS_LandBrush;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_LandSelectorView _landSelectorView;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_LandErasorView _view;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isEnabledLeftEraser = false;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isEnabledRightEraser = true;
        #endregion Поля

        #region Свойства
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (_mouseS_LandBrush == null) Debug.Log("<color=red>MGUI_LandErasorController Awake(): '_mouseStrategy' не задан!</color>", this);
            if (_landSelectorView == null) Debug.Log("<color=red>MGUI_LandErasorController Awake(): '_resourceSelectorController' не задан!</color>", this);
            if (_view == null) Debug.Log("<color=red>MGUI_LandErasorController Awake(): '_view' не задан!</color>", this);

            _view.LeftButton.onClick.AddListener(() => ChangeLeftEraserStatus());
            _view.RightButton.onClick.AddListener(() => ChangeRightEraserStatus());

#if UNITY_PC || UNITY_EDITOR
            _view.Panel.SetActive(false);
            //_view.LeftButton.gameObject.SetActive(false);
            //_view.RightButton.gameObject.SetActive(false);
#elif UNITY_ANDROID || UNITY_IPHONE
            _view.RightButton.gameObject.SetActive(false);
#endif
        }

        private void Start()
        {
            ChangeRightEraserStatus();
            _mouseS_LandBrush.SetRightEraserMode(_isEnabledRightEraser);
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void Reset()
        {
            ChangeRightEraserStatus();
            _mouseS_LandBrush.SetRightEraserMode(_isEnabledRightEraser);
        }
        #endregion Публичные методы

        #region Личные методы
        private void ChangeLeftEraserStatus()
        {
            _isEnabledLeftEraser = !_isEnabledLeftEraser;

            MG_MouseS_LandBrush.Instance.SetLeftEraserMode(_isEnabledLeftEraser);

            if (_isEnabledLeftEraser)
            {
                _view.BackgroundLeft.color = Color.green;
                _landSelectorView.SetDisabledLeftButton(true);
            }
            else
            {
                _view.BackgroundLeft.color = Color.white;
                _landSelectorView.SetDisabledLeftButton(false);
            }
        }

        private void ChangeRightEraserStatus()
        {
            _isEnabledRightEraser = !_isEnabledRightEraser;

            MG_MouseS_LandBrush.Instance.SetRightEraserMode(_isEnabledRightEraser);

            if (_isEnabledRightEraser)
            {
                _view.BackgroundRight.color = Color.green;
                _landSelectorView.SetDisabledRightButton(true);

            }
            else
            {
                _view.BackgroundRight.color = Color.white;
                _landSelectorView.SetDisabledRightButton(false);
            }
        }
        #endregion Личные методы
    }
}
