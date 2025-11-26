using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.River;
using MG_HexGameTBS.UI.ScenarioEditor;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static MG_HexGameTBS.Control.Strategy.MG_MouseS_RiverBetweenCellsBuilder;

public class MGUI_RiverBetweenCellsSelectorController : MonoBehaviour
{
    private static MGUI_RiverBetweenCellsSelectorController _instance;
    public static MGUI_RiverBetweenCellsSelectorController Instance { get => _instance; }


    #region Поля: Необходимые модули/компоненты
    [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_Cursor _cursor;
    [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_RiverBetweenCellsBuilder _mouseStrategy;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_RiverBetweenCellsSelectorView _view;
    #endregion Поля: Необходимые модули/компоненты

    #region Поля
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private ActiveLiquidTool _activedLiquidType = ActiveLiquidTool.None;
    #endregion Поля
    public ActiveLiquidTool ActivedLiquidType { get => _activedLiquidType; }


    #region Методы UNITY
    private void Awake()
    {
        if (_instance)
            Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorController Awake(): '_instance' уже задан!</color>", this);
        else
            _instance = this;

        if (_cursor == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorController Awake(): '_cursor' не задан!</color>", this);
        if (_mouseStrategy == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorController Awake(): '_mouseStrategy' не задан!</color>", this);
        if (_view == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorController Awake(): '_view' не задан!</color>", this);

        _view.Button_WaterType.onClick.AddListener(() => SetActiveLiquidType(ActiveLiquidTool.Water));
        _view.Button_ToxicType.onClick.AddListener(() => SetActiveLiquidType(ActiveLiquidTool.Toxic));
        _view.Button_LavaType.onClick.AddListener(() => SetActiveLiquidType(ActiveLiquidTool.Lava));

        _view.Button_Erasor_Side.onClick.AddListener(() => SetActiveLiquidType(ActiveLiquidTool.Erasor_OneSide));
        _view.Button_Erasor_x1.onClick.AddListener(() => SetActiveLiquidType(ActiveLiquidTool.Erasor_x1));
        _view.Button_Erasor_x2.onClick.AddListener(() => SetActiveLiquidType(ActiveLiquidTool.Erasor_x2));
        _view.Button_Erasor_x3.onClick.AddListener(() => SetActiveLiquidType(ActiveLiquidTool.Erasor_x3));
        _view.Button_Erasor_Dynamic.onClick.AddListener(() => SetActiveLiquidType(ActiveLiquidTool.Erasor_Dynamic));
    }

    private void Start()
    {
        //Reset();
    }
    #endregion Методы UNITY

    #region Публичные методы
    public void Reset()
    {
        SetActiveLiquidType(ActiveLiquidTool.Water);
    }

    #endregion Публичные методы

    #region Личные методы
    private void SetActiveLiquidType(ActiveLiquidTool chosenType)
    {
        _activedLiquidType = chosenType;

        _view.SetActiveLiquidType(chosenType);

        _mouseStrategy.SetChosenLiquidType(chosenType);

        SetCursorIcon(chosenType);
    }

    private void SetCursorIcon(ActiveLiquidTool chosenType)
    {
        switch (chosenType)
        {
            case ActiveLiquidTool.None:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.None);
                break;
            case ActiveLiquidTool.Water:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.RiverBetweenCells_Water);
                break;
            case ActiveLiquidTool.Toxic:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.RiverBetweenCells_Toxic);
                break;
            case ActiveLiquidTool.Lava:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.RiverBetweenCells_Lava);
                break;
            case ActiveLiquidTool.Erasor_OneSide:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.RiverBetweenCells_Erasor_OneSide);
                break;
            case ActiveLiquidTool.Erasor_x1:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.RiverBetweenCells_Erasor_x1);
                break;
            case ActiveLiquidTool.Erasor_x2:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.RiverBetweenCells_Erasor_x2);
                break;
            case ActiveLiquidTool.Erasor_x3:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.RiverBetweenCells_Erasor_x3);
                break;
            case ActiveLiquidTool.Erasor_Dynamic:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.None);
                break;
            default:
                Debug.Log("<color=red>MGUI_RiverBetweenCellsSelectorController SetCursorIcon(): DEFAULT!</color> chosenType= " + chosenType);
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.None);
                break;
        }
    }
    #endregion Личные методы
}
