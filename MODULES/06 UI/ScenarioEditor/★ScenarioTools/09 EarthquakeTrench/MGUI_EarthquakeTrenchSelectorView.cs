using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static MG_HexGameTBS.Control.Strategy.MG_MouseS_EarthquakeTrench;

public class MGUI_EarthquakeTrenchSelectorView : MonoBehaviour
{
    #region Поля: Необходимые модули/компоненты
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Placer;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Erasor_Side;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Erasor_x1;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Erasor_x2;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Erasor_x3;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Erasor_Dynamic;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _background_Placer;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _background_Erasor_Side;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _background_Erasor_x1;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _background_Erasor_x2;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _background_Erasor_x3;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _background_Erasor_Dynamic;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GameObject _panel;
    #endregion Поля: Необходимые модули/компоненты

    #region Поля
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isLeftButonDisabled = false;
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isRightButonDisabled = false;
    #endregion Поля

    #region Свойства
    public Button Button_Placer { get => _button_Placer; }
    public Button Button_Erasor_Side { get => _button_Erasor_Side; }
    public Button Button_Erasor_x1 { get => _button_Erasor_x1; }
    public Button Button_Erasor_x2 { get => _button_Erasor_x2; }
    public Button Button_Erasor_x3 { get => _button_Erasor_x3; }
    public Button Button_Erasor_Dynamic { get => _button_Erasor_Dynamic; }
    public GameObject Panel { get => _panel; }

    #endregion Свойства

    #region Методы UNITY
    private void Awake()
    {
        if (_button_Placer == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchSelectorView Awake(): '_button_HigwayType' не задан!</color>", this);
        if (_button_Erasor_x1 == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchSelectorView Awake(): '_button_Erasor_x1' не задан!</color>", this);
        if (_button_Erasor_x2 == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchSelectorView Awake(): '_button_Erasor_x2' не задан!</color>", this);
        if (_button_Erasor_x3 == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchSelectorView Awake(): '_button_Erasor_x3' не задан!</color>", this);
        if (_button_Erasor_Dynamic == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchSelectorView Awake(): '_button_Erasor_Dynamic' не задан!</color>", this);
        if (_background_Placer == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchSelectorView Awake(): '_defaultRightItem' не задан!</color>", this);
        if (_background_Erasor_x1 == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchSelectorView Awake(): '_background_Erasor_x1' не задан!</color>", this);
        if (_background_Erasor_x2 == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchSelectorView Awake(): '_background_Erasor_x2' не задан!</color>", this);
        if (_background_Erasor_x3 == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchSelectorView Awake(): '_background_Erasor_x3' не задан!</color>", this);
        if (_background_Erasor_Dynamic == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchSelectorView Awake(): '_background_Erasor_Dynamic' не задан!</color>", this);
        if (_panel == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchSelectorView Awake(): '_canvas' не задан!</color>", this);
    }
    #endregion Методы UNITY

    #region Публичные методы
    public void SetActiveLiquidType(ActiveTool chosenType)
    {
        switch (chosenType)
        {
            case ActiveTool.None:
                break;
            case ActiveTool.Place:
                _background_Placer.color = Color.yellow;
                _background_Erasor_Side.color = Color.white;
                _background_Erasor_x1.color = Color.white;
                _background_Erasor_x2.color = Color.white;
                _background_Erasor_x3.color = Color.white;
                _background_Erasor_Dynamic.color = Color.white;
                break;
            case ActiveTool.Erasor_OneSide:
                _background_Placer.color = Color.white;
                _background_Erasor_Side.color = Color.yellow;
                _background_Erasor_x1.color = Color.white;
                _background_Erasor_x2.color = Color.white;
                _background_Erasor_x3.color = Color.white;
                _background_Erasor_Dynamic.color = Color.white;
                break;
            case ActiveTool.Erasor_x1:
                _background_Placer.color = Color.white;
                _background_Erasor_Side.color = Color.white;
                _background_Erasor_x1.color = Color.yellow;
                _background_Erasor_x2.color = Color.white;
                _background_Erasor_x3.color = Color.white;
                _background_Erasor_Dynamic.color = Color.white;
                break;
            case ActiveTool.Erasor_x2:
                _background_Placer.color = Color.white;
                _background_Erasor_Side.color = Color.white;
                _background_Erasor_x1.color = Color.white;
                _background_Erasor_x2.color = Color.yellow;
                _background_Erasor_x3.color = Color.white;
                _background_Erasor_Dynamic.color = Color.white;
                break;
            case ActiveTool.Erasor_x3:
                _background_Placer.color = Color.white;
                _background_Erasor_Side.color = Color.white;
                _background_Erasor_x1.color = Color.white;
                _background_Erasor_x2.color = Color.white;
                _background_Erasor_x3.color = Color.yellow;
                _background_Erasor_Dynamic.color = Color.white;
                break;
            case ActiveTool.Erasor_Dynamic:
                _background_Placer.color = Color.white;
                _background_Erasor_Side.color = Color.white;
                _background_Erasor_x1.color = Color.white;
                _background_Erasor_x2.color = Color.white;
                _background_Erasor_x3.color = Color.white;
                _background_Erasor_Dynamic.color = Color.yellow;
                break;
            default:
                break;
        }
    }
    #endregion Публичные методы
}
