using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.River;
using MG_HexGameTBS.UI.ScenarioEditor;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static MG_HexGameTBS.Control.Strategy.MG_MouseS_EarthquakeTrench;

public class MGUI_EarthquakeTrenchSelectorController : MonoBehaviour
{
    private static MGUI_EarthquakeTrenchSelectorController _instance;
    public static MGUI_EarthquakeTrenchSelectorController Instance { get => _instance; }


    #region Поля: Необходимые модули/компоненты
    [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_Cursor _cursor;
    [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_EarthquakeTrench _mouseStrategy;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_EarthquakeTrenchSelectorView _view;
    #endregion Поля: Необходимые модули/компоненты

    #region Поля
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private ActiveTool _activedLiquidType = ActiveTool.None;
    #endregion Поля
    public ActiveTool ActivedLiquidType { get => _activedLiquidType; }


    #region Методы UNITY
    private void Awake()
    {
        if (_instance)
            Debug.Log("<color=red>MGUI_EarthquakeTrenchSelectorController Awake(): '_instance' уже задан!</color>", this);
        else
            _instance = this;

        if (_cursor == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchSelectorController Awake(): '_cursor' не задан!</color>", this);
        if (_mouseStrategy == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchSelectorController Awake(): '_mouseStrategy' не задан!</color>", this);
        if (_view == null) Debug.Log("<color=red>MGUI_EarthquakeTrenchSelectorController Awake(): '_view' не задан!</color>", this);

        _view.Button_Placer.onClick.AddListener(() => SetActiveLiquidType(ActiveTool.Place));

        _view.Button_Erasor_Side.onClick.AddListener(() => SetActiveLiquidType(ActiveTool.Erasor_OneSide));
        _view.Button_Erasor_x1.onClick.AddListener(() => SetActiveLiquidType(ActiveTool.Erasor_x1));
        _view.Button_Erasor_x2.onClick.AddListener(() => SetActiveLiquidType(ActiveTool.Erasor_x2));
        _view.Button_Erasor_x3.onClick.AddListener(() => SetActiveLiquidType(ActiveTool.Erasor_x3));
        _view.Button_Erasor_Dynamic.onClick.AddListener(() => SetActiveLiquidType(ActiveTool.Erasor_Dynamic));
    }

    private void Start()
    {
        //Reset();
    }
    #endregion Методы UNITY

    #region Публичные методы
    public void Reset()
    {
        SetActiveLiquidType(ActiveTool.Place);
    }

    #endregion Публичные методы

    #region Личные методы
    private void SetActiveLiquidType(ActiveTool chosenType)
    {
        _activedLiquidType = chosenType;

        _view.SetActiveLiquidType(chosenType);

        _mouseStrategy.SetActiveTool(chosenType);

        SetCursorIcon(chosenType);
    }

    private void SetCursorIcon(ActiveTool chosenType)
    {
        switch (chosenType)
        {
            case ActiveTool.None:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.None);
                break;
            case ActiveTool.Place:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.EarthquakeTrench_Place);
                break;
            case ActiveTool.Erasor_OneSide:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.EarthquakeTrench_Erasor_OneSide);
                break;
            case ActiveTool.Erasor_x1:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.EarthquakeTrench_Erasor_x1);
                break;
            case ActiveTool.Erasor_x2:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.EarthquakeTrench_Erasor_x2);
                break;
            case ActiveTool.Erasor_x3:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.EarthquakeTrench_Erasor_x3);
                break;
            case ActiveTool.Erasor_Dynamic:
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.None);
                break;
            default:
                Debug.Log("<color=red>MGUI_EarthquakeTrenchSelectorController SetCursorIcon(): DEFAULT!</color> chosenType= " + chosenType);
                _cursor.SetCursorIcon(MG_Cursor.SpriteType.None);
                break;
        }
    }
    #endregion Личные методы
}
