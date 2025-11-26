using MG_HexGameTBS.Control.Strategy;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MG_HexGameTBS.UI.ScenarioEditor
{
    public class MGUI_BiomeErasorController : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_BiomeBuilder _mouseS_BiomeBuilder;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_BiomeSelectorView _BiomeSelectorView;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_BiomeErasorView _view;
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
            if (_mouseS_BiomeBuilder == null) Debug.Log("<color=red>MGUI_BiomeErasorController Awake(): '_mouseStrategy' не задан!</color>", this);
            if (_BiomeSelectorView == null) Debug.Log("<color=red>MGUI_BiomeErasorController Awake(): '_resourceSelectorController' не задан!</color>", this);
            if (_view == null) Debug.Log("<color=red>MGUI_BiomeErasorController Awake(): '_view' не задан!</color>", this);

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
            _mouseS_BiomeBuilder.SetRightEraserMode(_isEnabledRightEraser);
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void Reset()
        {
            ChangeRightEraserStatus();
            _mouseS_BiomeBuilder.SetRightEraserMode(_isEnabledRightEraser);
        }
        #endregion Публичные методы

        #region Личные методы
        private void ChangeLeftEraserStatus()
        {
            _isEnabledLeftEraser = !_isEnabledLeftEraser;

            MG_MouseS_BiomeBuilder.Instance.SetLeftEraserMode(_isEnabledLeftEraser);

            if (_isEnabledLeftEraser)
            {
                _view.BackgroundLeft.color = Color.green;
                _BiomeSelectorView.SetDisabledLeftButton(true);
            }
            else
            {
                _view.BackgroundLeft.color = Color.white;
                _BiomeSelectorView.SetDisabledLeftButton(false);
            }
        }

        private void ChangeRightEraserStatus()
        {
            _isEnabledRightEraser = !_isEnabledRightEraser;

            MG_MouseS_BiomeBuilder.Instance.SetRightEraserMode(_isEnabledRightEraser);

            if (_isEnabledRightEraser)
            {
                _view.BackgroundRight.color = Color.green;
                _BiomeSelectorView.SetDisabledRightButton(true);

            }
            else
            {
                _view.BackgroundRight.color = Color.white;
                _BiomeSelectorView.SetDisabledRightButton(false);
            }
        }
        #endregion Личные методы
    }
}
