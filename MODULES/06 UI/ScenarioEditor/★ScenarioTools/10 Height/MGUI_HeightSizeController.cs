using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.Map;
using Obvious.Soap;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MG_HexGameTBS.UI.ScenarioEditor
{
    public class MGUI_HeightSizeController : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_HeightBuilder _mouseS_Height;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_HeightSizeView _view;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private IntVariable _maxHeight;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private IntVariable _minHeight;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private int _curretHeight = 1;
        #endregion Поля

        #region Свойства
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (_mouseS_Height == null) Debug.Log("<color=red>MGUI_HeightSizeController Awake(): '_mouseStrategy' не задан!</color>", this);
            if (_view == null) Debug.Log("<color=red>MGUI_HeightSizeController Awake(): '_view' не задан!</color>", this);

            _view.LeftButton.onClick.AddListener(() => Decrease());
            _view.RightButton.onClick.AddListener(() => Increase());

#if UNITY_PC || UNITY_EDITOR
            //_view.Panel.SetActive(false);
            //_view.LeftButton.gameObject.SetActive(false);
            //_view.RightButton.gameObject.SetActive(false);
#elif UNITY_ANDROID || UNITY_IPHONE
            //_view.RightButton.gameObject.SetActive(false);
#endif
        }

        private void Start()
        {
            _view.Label.SetText("" + _curretHeight);
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void Reset()
        {
            _curretHeight = 1;
            _mouseS_Height.ChosenHeight = _curretHeight;
            _view.Label.SetText("" + _curretHeight);
        }
        #endregion Публичные методы

        #region Личные методы
        private void Increase()
        {
            _curretHeight++;
            _curretHeight = Mathf.Clamp(_curretHeight, _minHeight, _maxHeight);
            _view.Label.SetText("" + _curretHeight);
            _mouseS_Height.ChosenHeight = _curretHeight;
        }

        private void Decrease()
        {
            _curretHeight--;
            _curretHeight = Mathf.Clamp(_curretHeight, _minHeight, _maxHeight);
            _view.Label.SetText("" + _curretHeight);
            _mouseS_Height.ChosenHeight = _curretHeight;
        }
        #endregion Личные методы
    }
}
