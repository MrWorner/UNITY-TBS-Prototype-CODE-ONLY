using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static MG_HexGameTBS.Control.Strategy.MG_MouseS_RiverBetweenCellsBuilder;

public class MGUI_RiverBetweenCellsSelectorView : MonoBehaviour
{
    #region Поля: Необходимые модули/компоненты
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_WaterType;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_ToxicType;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_LavaType;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Erasor_Side;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Erasor_x1;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Erasor_x2;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Erasor_x3;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Erasor_Dynamic;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _background_WaterType;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _background_LavaType;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _background_ToxicType;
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
    public Button Button_WaterType { get => _button_WaterType; }
    public Button Button_ToxicType { get => _button_ToxicType; }
    public Button Button_LavaType { get => _button_LavaType; }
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
        if (_button_WaterType == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorView Awake(): '_button_HigwayType' не задан!</color>", this);
        if (_button_ToxicType == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorView Awake(): '_button_DirtRoadType' не задан!</color>", this);
        if (_button_LavaType == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorView Awake(): '_button_RailRoadType' не задан!</color>", this);
        if (_button_Erasor_x1 == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorView Awake(): '_button_Erasor_x1' не задан!</color>", this);
        if (_button_Erasor_x2 == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorView Awake(): '_button_Erasor_x2' не задан!</color>", this);
        if (_button_Erasor_x3 == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorView Awake(): '_button_Erasor_x3' не задан!</color>", this);
        if (_button_Erasor_Dynamic == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorView Awake(): '_button_Erasor_Dynamic' не задан!</color>", this);
        if (_background_WaterType == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorView Awake(): '_defaultRightItem' не задан!</color>", this);
        if (_background_LavaType == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorView Awake(): '_background_DirtRoadType' не задан!</color>", this);
        if (_background_ToxicType == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorView Awake(): '_background_RailRoadType' не задан!</color>", this);
        if (_background_Erasor_x1 == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorView Awake(): '_background_Erasor_x1' не задан!</color>", this);
        if (_background_Erasor_x2 == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorView Awake(): '_background_Erasor_x2' не задан!</color>", this);
        if (_background_Erasor_x3 == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorView Awake(): '_background_Erasor_x3' не задан!</color>", this);
        if (_background_Erasor_Dynamic == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorView Awake(): '_background_Erasor_Dynamic' не задан!</color>", this);
        if (_panel == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorView Awake(): '_canvas' не задан!</color>", this);
    }
    #endregion Методы UNITY

    #region Публичные методы
    public void SetActiveLiquidType(ActiveLiquidTool chosenType)
    {
        switch (chosenType)
        {
            case ActiveLiquidTool.None:
                break;
            case ActiveLiquidTool.Water:
                _background_WaterType.color = Color.yellow;
                _background_LavaType.color = Color.white;
                _background_ToxicType.color = Color.white;
                _background_Erasor_Side.color = Color.white;
                _background_Erasor_x1.color = Color.white;
                _background_Erasor_x2.color = Color.white;
                _background_Erasor_x3.color = Color.white;
                _background_Erasor_Dynamic.color = Color.white;
                break;
            case ActiveLiquidTool.Toxic:
                _background_WaterType.color = Color.white;
                _background_LavaType.color = Color.white;
                _background_ToxicType.color = Color.yellow;
                _background_Erasor_Side.color = Color.white;
                _background_Erasor_x1.color = Color.white;
                _background_Erasor_x2.color = Color.white;
                _background_Erasor_x3.color = Color.white;
                _background_Erasor_Dynamic.color = Color.white;
                break;
            case ActiveLiquidTool.Lava:
                _background_WaterType.color = Color.white;
                _background_LavaType.color = Color.yellow;
                _background_ToxicType.color = Color.white;
                _background_Erasor_Side.color = Color.white;
                _background_Erasor_x1.color = Color.white;
                _background_Erasor_x2.color = Color.white;
                _background_Erasor_x3.color = Color.white;
                _background_Erasor_Dynamic.color = Color.white;
                break;
            case ActiveLiquidTool.Erasor_OneSide:
                _background_WaterType.color = Color.white;
                _background_LavaType.color = Color.white;
                _background_ToxicType.color = Color.white;
                _background_Erasor_Side.color = Color.yellow;
                _background_Erasor_x1.color = Color.white;
                _background_Erasor_x2.color = Color.white;
                _background_Erasor_x3.color = Color.white;
                _background_Erasor_Dynamic.color = Color.white;
                break;
            case ActiveLiquidTool.Erasor_x1:
                _background_WaterType.color = Color.white;
                _background_LavaType.color = Color.white;
                _background_ToxicType.color = Color.white;
                _background_Erasor_Side.color = Color.white;
                _background_Erasor_x1.color = Color.yellow;
                _background_Erasor_x2.color = Color.white;
                _background_Erasor_x3.color = Color.white;
                _background_Erasor_Dynamic.color = Color.white;
                break;
            case ActiveLiquidTool.Erasor_x2:
                _background_WaterType.color = Color.white;
                _background_LavaType.color = Color.white;
                _background_ToxicType.color = Color.white;
                _background_Erasor_Side.color = Color.white;
                _background_Erasor_x1.color = Color.white;
                _background_Erasor_x2.color = Color.yellow;
                _background_Erasor_x3.color = Color.white;
                _background_Erasor_Dynamic.color = Color.white;
                break;
            case ActiveLiquidTool.Erasor_x3:
                _background_WaterType.color = Color.white;
                _background_LavaType.color = Color.white;
                _background_ToxicType.color = Color.white;
                _background_Erasor_Side.color = Color.white;
                _background_Erasor_x1.color = Color.white;
                _background_Erasor_x2.color = Color.white;
                _background_Erasor_x3.color = Color.yellow;
                _background_Erasor_Dynamic.color = Color.white;
                break;
            case ActiveLiquidTool.Erasor_Dynamic:
                _background_WaterType.color = Color.white;
                _background_LavaType.color = Color.white;
                _background_ToxicType.color = Color.white;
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
