using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.Road;
using MG_HexGameTBS.UI.ScenarioEditor;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static MG_HexGameTBS.Control.Strategy.MG_MouseS_RoadBuilder;

public class MGUI_RoadSelectorController : MonoBehaviour
{
    private static MGUI_RoadSelectorController _instance;
    public static MGUI_RoadSelectorController Instance { get => _instance; }


    #region Поля: Необходимые модули/компоненты
    [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_Cursor _cursor;
    [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_RoadBuilder _mouseStrategy;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_RoadSelectorView _view;
    #endregion Поля: Необходимые модули/компоненты

    #region Поля
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private ActiveRoadTool _activedRoadType = ActiveRoadTool.None;
    #endregion Поля
    public ActiveRoadTool ActivedLiquidType { get => _activedRoadType; }


    #region Методы UNITY
    private void Awake()
    {
        if (_instance)
            Debug.Log("<color=red>MGUI_RoadSelectorController Awake(): '_instance' уже задан!</color>", this);
        else
            _instance = this;

        if (_cursor == null) Debug.Log("<color=red>MGUI_RoadSelectorController Awake(): '_cursor' не задан!</color>", this);
        if (_mouseStrategy == null) Debug.Log("<color=red>MGUI_RoadSelectorController Awake(): '_mouseStrategy' не задан!</color>", this);
        if (_view == null) Debug.Log("<color=red>MGUI_RoadSelectorController Awake(): '_view' не задан!</color>", this);

        _view.Button_HigwayType.onClick.AddListener(() => SetActiveLiquidType(ActiveRoadTool.Highway));
        _view.Button_DirtRoadType.onClick.AddListener(() => SetActiveLiquidType(ActiveRoadTool.DirtRoad));
        _view.Button_RailRoadType.onClick.AddListener(() => SetActiveLiquidType(ActiveRoadTool.RailRoad));

        _view.Button_Erasor_x1.onClick.AddListener(() => SetActiveLiquidType(ActiveRoadTool.Erasor_x1));
        _view.Button_Erasor_x2.onClick.AddListener(() => SetActiveLiquidType(ActiveRoadTool.Erasor_x2));
        _view.Button_Erasor_x3.onClick.AddListener(() => SetActiveLiquidType(ActiveRoadTool.Erasor_x3));
        _view.Button_Erasor_Dynamic.onClick.AddListener(() => SetActiveLiquidType(ActiveRoadTool.Erasor_Dynamic));
    }

    private void Start()
    {
        //Reset();
    }
    #endregion Методы UNITY

    #region Публичные методы
    public void Reset()
    {
        SetActiveLiquidType(ActiveRoadTool.DirtRoad);
    }

    #endregion Публичные методы

    #region Личные методы
    private void SetActiveLiquidType(ActiveRoadTool chosenType)
    {
        _activedRoadType = chosenType;

        _view.SetActiveLiquidType(chosenType);

        _mouseStrategy.SetChosenRoadType(chosenType);

        SetCursorIcon(chosenType);

    }

    private void SetCursorIcon(ActiveRoadTool chosenType)
    {
        switch (chosenType)
        {
            case ActiveRoadTool.None:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.None);
                break;
            case ActiveRoadTool.DirtRoad:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.RoadBrush_DirtRoad);
                break;
            case ActiveRoadTool.Highway:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.RoadBrush_Highway);
                break;
            case ActiveRoadTool.RailRoad:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.RoadBrush_RailRoad);
                break;
            case ActiveRoadTool.Erasor_x1:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.RoadBrush_Erasor_x1);
                break;
            case ActiveRoadTool.Erasor_x2:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.RoadBrush_Erasor_x2);
                break;
            case ActiveRoadTool.Erasor_x3:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.RoadBrush_Erasor_x3);
                break;
            case ActiveRoadTool.Erasor_Dynamic:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.None);
                break;
            default:
                Debug.Log("<color=red>MGUI_RoadSelectorController SetCursorIcon(): DEFAULT!</color> chosenType= " + chosenType);
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.None);
                break;
        }
    }
    #endregion Личные методы
}
