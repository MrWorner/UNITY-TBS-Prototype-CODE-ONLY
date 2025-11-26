using MG_HexGameTBS.Control.Strategy;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MG_HexGameTBS.UI.ScenarioEditor
{
    public class MGUI_ResourceErasorView : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GameObject _panel;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _leftButton;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _rightButton;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _backgroundLeft;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _backgroundRight;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isEnabledLeftEraser = false;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isEnabledRightEraser = true;
        #endregion Поля

        #region Свойства
        public Button LeftButton { get => _leftButton; }
        public Button RightButton { get => _rightButton; }
        public Image BackgroundLeft { get => _backgroundLeft; }
        public Image BackgroundRight { get => _backgroundRight; }
        public GameObject Panel { get => _panel; }
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (_panel == null) Debug.Log("<color=red>MGUI_ResourceErasorView Awake(): '_canvas' не задан!</color>", this);
            if (_rightButton == null) Debug.Log("<color=red>MGUI_ResourceErasorView Awake(): '_button_DirtRoadType' не задан!</color>", this);
            if (_rightButton == null) Debug.Log("<color=red>MGUI_ResourceErasorView Awake(): '_button_DirtRoadType' не задан!</color>", this);
            if (_backgroundLeft == null) Debug.Log("<color=red>MGUI_ResourceErasorView Awake(): '_defaultRightItem' не задан!</color>", this);
            if (_backgroundRight == null) Debug.Log("<color=red>MGUI_ResourceErasorView Awake(): '_defaultRightItem' не задан!</color>", this);

#if UNITY_PC || UNITY_EDITOR

#elif UNITY_ANDROID || UNITY_IPHONE
            _rightButton.gameObject.SetActive(false);
#endif
        }
        #endregion Методы UNITY
    }
}
