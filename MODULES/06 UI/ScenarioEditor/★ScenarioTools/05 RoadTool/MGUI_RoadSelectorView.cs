using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static MG_HexGameTBS.Control.Strategy.MG_MouseS_RoadBuilder;

public class MGUI_RoadSelectorView : MonoBehaviour
{
    #region Поля: Необходимые модули/компоненты
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_HigwayType;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_DirtRoadType;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_RailRoadType;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Erasor_x1;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Erasor_x2;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Erasor_x3;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Erasor_Dynamic;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _background_HigwayType;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _background_DirtRoadType;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _background_RailRoadType;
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
    public Button Button_HigwayType { get => _button_HigwayType; }
    public Button Button_DirtRoadType { get => _button_DirtRoadType; }
    public Button Button_RailRoadType { get => _button_RailRoadType; }
    public GameObject Panel { get => _panel; }
    public Button Button_Erasor_x1 { get => _button_Erasor_x1; }
    public Button Button_Erasor_x2 { get => _button_Erasor_x2; }
    public Button Button_Erasor_x3 { get => _button_Erasor_x3; }
    public Button Button_Erasor_Dynamic { get => _button_Erasor_Dynamic; }
    #endregion Свойства

    #region Методы UNITY
    private void Awake()
    {
        if (_button_HigwayType == null) Debug.Log("<color=red>MGUI_LandSelectorView Awake(): '_button_HigwayType' не задан!</color>", this);
        if (_button_DirtRoadType == null) Debug.Log("<color=red>MGUI_LandSelectorView Awake(): '_button_DirtRoadType' не задан!</color>", this);
        if (_button_RailRoadType == null) Debug.Log("<color=red>MGUI_LandSelectorView Awake(): '_button_RailRoadType' не задан!</color>", this);
        if (_button_Erasor_x1 == null) Debug.Log("<color=red>MGUI_LandSelectorView Awake(): '_button_Erasor_x1' не задан!</color>", this);
        if (_button_Erasor_x2 == null) Debug.Log("<color=red>MGUI_LandSelectorView Awake(): '_button_Erasor_x2' не задан!</color>", this);
        if (_button_Erasor_x3 == null) Debug.Log("<color=red>MGUI_LandSelectorView Awake(): '_button_Erasor_x3' не задан!</color>", this);
        if (_button_Erasor_Dynamic == null) Debug.Log("<color=red>MGUI_LandSelectorView Awake(): '_button_Erasor_Dynamic' не задан!</color>", this);
        if (_background_HigwayType == null) Debug.Log("<color=red>MGUI_LandSelectorView Awake(): '_defaultRightItem' не задан!</color>", this);
        if (_background_DirtRoadType == null) Debug.Log("<color=red>MGUI_LandSelectorView Awake(): '_background_DirtRoadType' не задан!</color>", this);
        if (_background_RailRoadType == null) Debug.Log("<color=red>MGUI_LandSelectorView Awake(): '_background_RailRoadType' не задан!</color>", this);
        if (_background_Erasor_x1 == null) Debug.Log("<color=red>MGUI_LandSelectorView Awake(): '_background_Erasor_x1' не задан!</color>", this);
        if (_background_Erasor_x2 == null) Debug.Log("<color=red>MGUI_LandSelectorView Awake(): '_background_Erasor_x2' не задан!</color>", this);
        if (_background_Erasor_x3 == null) Debug.Log("<color=red>MGUI_LandSelectorView Awake(): '_background_Erasor_x3' не задан!</color>", this);
        if (_background_Erasor_Dynamic == null) Debug.Log("<color=red>MGUI_LandSelectorView Awake(): '_background_Erasor_Dynamic' не задан!</color>", this);
        if (_panel == null) Debug.Log("<color=red>MGUI_LandSelectorView Awake(): '_canvas' не задан!</color>", this);
    }
    #endregion Методы UNITY

    #region Публичные методы
    public void SetActiveLiquidType(ActiveRoadTool chosenType)
    {

        switch (chosenType)
        {
            case ActiveRoadTool.None:
                break;
            case ActiveRoadTool.DirtRoad:            
                _background_HigwayType.color = Color.white;
                _background_DirtRoadType.color = Color.yellow;
                _background_RailRoadType.color = Color.white;
                _background_Erasor_x1.color = Color.white;
                _background_Erasor_x2.color = Color.white;
                _background_Erasor_x3.color = Color.white;
                _background_Erasor_Dynamic.color = Color.white;
                break;
            case ActiveRoadTool.Highway:
                _background_HigwayType.color = Color.yellow;
                _background_DirtRoadType.color = Color.white;
                _background_RailRoadType.color = Color.white;
                _background_Erasor_x1.color = Color.white;
                _background_Erasor_x2.color = Color.white;
                _background_Erasor_x3.color = Color.white;
                _background_Erasor_Dynamic.color = Color.white;
                break;
            case ActiveRoadTool.RailRoad:               
                _background_HigwayType.color = Color.white;
                _background_DirtRoadType.color = Color.white;
                _background_RailRoadType.color = Color.yellow;
                _background_Erasor_x1.color = Color.white;
                _background_Erasor_x2.color = Color.white;
                _background_Erasor_x3.color = Color.white;
                _background_Erasor_Dynamic.color = Color.white;
                break;
            case ActiveRoadTool.Erasor_x1:
                _background_HigwayType.color = Color.white;
                _background_DirtRoadType.color = Color.white;
                _background_RailRoadType.color = Color.white;
                _background_Erasor_x1.color = Color.yellow;
                _background_Erasor_x2.color = Color.white;
                _background_Erasor_x3.color = Color.white;
                _background_Erasor_Dynamic.color = Color.white;
                break;
            case ActiveRoadTool.Erasor_x2:
                _background_HigwayType.color = Color.white;
                _background_DirtRoadType.color = Color.white;
                _background_RailRoadType.color = Color.white;
                _background_Erasor_x1.color = Color.white;
                _background_Erasor_x2.color = Color.yellow;
                _background_Erasor_x3.color = Color.white;
                _background_Erasor_Dynamic.color = Color.white;
                break;
            case ActiveRoadTool.Erasor_x3:
                _background_HigwayType.color = Color.white;
                _background_DirtRoadType.color = Color.white;
                _background_RailRoadType.color = Color.white;
                _background_Erasor_x1.color = Color.white;
                _background_Erasor_x2.color = Color.white;
                _background_Erasor_x3.color = Color.yellow;
                _background_Erasor_Dynamic.color = Color.white;
                break;
            case ActiveRoadTool.Erasor_Dynamic:
                _background_HigwayType.color = Color.white;
                _background_DirtRoadType.color = Color.white;
                _background_RailRoadType.color = Color.white;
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
