using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.Map;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MG_HexGameTBS.UI.ScenarioEditor
{
    public class MGUI_ResourceSelectorView : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        //[PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_GroundBrush _mouseStrategy; 
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _leftIcon;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _rightIcon;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _leftIcon_SecondLayer;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _rightIcon_SecondLayer;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _leftButton;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _rightButton;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _backgroundLeft;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _backgroundRight;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GameObject _panel;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isLeftButonDisabled = false;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isRightButonDisabled = false;
        #endregion Поля

        #region Свойства
        public Button LeftButton { get => _leftButton; }
        public Button RightButton { get => _rightButton; }
        public bool IsLeftButonDisabled { get => _isLeftButonDisabled; }
        public bool IsRightButonDisabled { get => _isRightButonDisabled; }
        public Image BackgroundLeft { get => _backgroundLeft; }
        public Image BackgroundRight { get => _backgroundRight; }
        public GameObject Panel { get => _panel; }
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (_leftIcon == null) Debug.Log("<color=red>MGUI_ResourceSelectorView Awake(): '_leftIcon' не задан!</color>", this);
            if (_rightIcon == null) Debug.Log("<color=red>MGUI_ResourceSelectorView Awake(): '_rightIcon' не задан!</color>", this);
            if (_leftIcon_SecondLayer == null) Debug.Log("<color=red>MGUI_ResourceSelectorView Awake(): '_leftIcon_SecondLayer' не задан!</color>", this);
            if (_rightIcon_SecondLayer == null) Debug.Log("<color=red>MGUI_ResourceSelectorView Awake(): '_rightIcon_SecondLayer' не задан!</color>", this);
            if (_leftButton == null) Debug.Log("<color=red>MGUI_ResourceSelectorView Awake(): '_leftButton' не задан!</color>", this);
            if (_rightButton == null) Debug.Log("<color=red>MGUI_ResourceSelectorView Awake(): '_button_DirtRoadType' не задан!</color>", this);
            if (_backgroundLeft == null) Debug.Log("<color=red>MGUI_ResourceSelectorView Awake(): '_defaultRightItem' не задан!</color>", this);
            if (_backgroundRight == null) Debug.Log("<color=red>MGUI_ResourceSelectorView Awake(): '_defaultRightItem' не задан!</color>", this);
            if (_panel == null) Debug.Log("<color=red>MGUI_ResourceSelectorView Awake(): '_canvas' не задан!</color>", this);
        }
        #endregion Методы UNITY

        #region Публичные методы

        public void SetDisabledLeftButton(bool val)
        {
            _isLeftButonDisabled = val;

            if (val)
            {
                _backgroundLeft.color = Color.red;
            }
            else
            {
                _backgroundLeft.color = Color.white;
            }
        }

        public void SetDisabledRightButton(bool val)
        {
            _isRightButonDisabled = val;

            if (val)
            {
                _backgroundRight.color = Color.red;
            }
            else
            {
                _backgroundRight.color = Color.white;
            }
        }

        public void SetLeftIconSprite(Sprite newSprite, Sprite newSprite_secondLayer)
        {
            _leftIcon.sprite = newSprite;
            _leftIcon_SecondLayer.sprite = newSprite_secondLayer;
        }

        public void SetRightIconSprite(Sprite newSprite, Sprite newSprite_secondLayer)
        {
            _rightIcon.sprite = newSprite;
            _rightIcon_SecondLayer.sprite = newSprite_secondLayer;
        }
        #endregion Публичные методы
    }
}
