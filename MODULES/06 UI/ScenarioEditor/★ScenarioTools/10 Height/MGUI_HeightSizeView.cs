using MG_HexGameTBS.Control.Strategy;
using Obvious.Soap;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MG_HexGameTBS.UI.ScenarioEditor
{
    public class MGUI_HeightSizeView : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GameObject _panel;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _leftButton;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _rightButton;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _label;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        //[BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isEnabledLeftEraser = false;
        #endregion Поля

        #region Свойства
        public Button LeftButton { get => _leftButton; }
        public Button RightButton { get => _rightButton; }
        public GameObject Panel { get => _panel; }
        public TextMeshProUGUI Label { get => _label; }
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (_panel == null) Debug.Log("<color=red>MGUI_HeightSizeView Awake(): '_canvas' не задан!</color>", this);
            if (_leftButton == null) Debug.Log("<color=red>MGUI_HeightSizeView Awake(): '_leftButton' не задан!</color>", this);
            if (_rightButton == null) Debug.Log("<color=red>MGUI_HeightSizeView Awake(): '_rightButton' не задан!</color>", this);
            if (_label == null) Debug.Log("<color=red>MGUI_HeightSizeView Awake(): '_label' не задан!</color>", this);

#if UNITY_PC || UNITY_EDITOR

#elif UNITY_ANDROID || UNITY_IPHONE
            _rightButton.gameObject.SetActive(false);
#endif
        }
        #endregion Методы UNITY
    }
}
