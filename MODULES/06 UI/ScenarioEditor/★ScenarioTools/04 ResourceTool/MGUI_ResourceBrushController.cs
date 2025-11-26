using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.Map;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MG_HexGameTBS.UI.ScenarioEditor
{
    public class MGUI_ResourceBrushController : MonoBehaviour
    {
        public enum Mode { None, Size_x1, Size_x2, Size_x3, Fill, Replace, Dynamic, Erasor_x1, Erasor_x2, Erasor_x3, Erasor_Dynamic };

        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_Resource _mouseS_Resource;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_Cursor _cursor;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MGUI_ResourceBrushView _view;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        private Dictionary<Mode, Button> _chosenModeDictionary = new Dictionary<Mode, Button>();
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private Mode _chosenMode = Mode.None;
        #endregion Поля

        //#region Свойства
        //#endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (_mouseS_Resource == null) Debug.Log("<color=red>MGUI_ResourceBrushController Awake(): '_mouseStrategy' не задан!</color>", this);
            if (_cursor == null) Debug.Log("<color=red>MGUI_ResourceBrushController Awake(): '_cursor' не задан!</color>", this);
            if (_view == null) Debug.Log("<color=red>MGUI_ResourceBrushController Awake(): '_view' не задан!</color>", this);

            _chosenModeDictionary.Add(Mode.Size_x1, _view.Btn_BrushSize_x1);
            _chosenModeDictionary.Add(Mode.Size_x2, _view.Btn_BrushSize_x2);
            _chosenModeDictionary.Add(Mode.Size_x3, _view.Btn_BrushSize_x3);
            _chosenModeDictionary.Add(Mode.Fill, _view.Btn_BrushSize_Fill);
            _chosenModeDictionary.Add(Mode.Replace, _view.Btn_BrushSize_Replace);
            _chosenModeDictionary.Add(Mode.Dynamic, _view.Btn_BrushSize_GridSize);
            _chosenModeDictionary.Add(Mode.Erasor_x1, _view.Button_Erasor_x1);
            _chosenModeDictionary.Add(Mode.Erasor_x2, _view.Button_Erasor_x2);
            _chosenModeDictionary.Add(Mode.Erasor_x3, _view.Button_Erasor_x3);
            _chosenModeDictionary.Add(Mode.Erasor_Dynamic, _view.Button_Erasor_Dynamic);

            foreach (var item in _chosenModeDictionary)
            {
                item.Value.onClick.AddListener(() => OnChooseCategory(item.Key));
            }
        }
        #endregion Методы UNITY

        #region Конструктор
        #endregion Конструктор

        #region Публичные методы
        public void Reset()
        {
            OnChooseCategory(Mode.Size_x1);
        }
        #endregion Публичные методы

        #region Личные методы
        private void OnChooseCategory(Mode mode)
        {

            _mouseS_Resource.SetMode(mode);
            SetCursorIcon(mode);

            if (mode == _chosenMode)
                return;

            _view.MarkButton(_chosenModeDictionary[mode]);


            if (_chosenMode != Mode.None)
                _view.UnmarkButton(_chosenModeDictionary[_chosenMode]);

            _chosenMode = mode;
        }

        private void SetCursorIcon(Mode mode)
        {

            switch (mode)
            {
                case Mode.None:
                    _cursor.SetCursorIcon(MG_Cursor.SpriteType.None);
                    break;
                case Mode.Size_x1:
                    _cursor.SetCursorIcon(MG_Cursor.SpriteType.ResourceBrush_Gridx1);
                    break;
                case Mode.Size_x2:
                    _cursor.SetCursorIcon(MG_Cursor.SpriteType.ResourceBrush_Gridx2);
                    break;
                case Mode.Size_x3:
                    _cursor.SetCursorIcon(MG_Cursor.SpriteType.ResourceBrush_Gridx3);
                    break;
                case Mode.Fill:
                    _cursor.SetCursorIcon(MG_Cursor.SpriteType.ResourceBrush_GridFill);
                    break;
                case Mode.Replace:
                    _cursor.SetCursorIcon(MG_Cursor.SpriteType.ResourceBrush_GridReplace);
                    break;
                case Mode.Dynamic:
                    _cursor.SetCursorIcon(MG_Cursor.SpriteType.None);
                    break;
                case Mode.Erasor_x1:
                    _cursor.SetCursorIcon(MG_Cursor.SpriteType.ResourceBrush_Erasor_x1);
                    break;
                case Mode.Erasor_x2:
                    _cursor.SetCursorIcon(MG_Cursor.SpriteType.ResourceBrush_Erasor_x2);
                    break;
                case Mode.Erasor_x3:
                    _cursor.SetCursorIcon(MG_Cursor.SpriteType.ResourceBrush_Erasor_x3);
                    break;
                case Mode.Erasor_Dynamic:
                    _cursor.SetCursorIcon(MG_Cursor.SpriteType.None);
                    break;
                default:
                    Debug.Log("<color=red>MGUI_ResourceBrushController ShowTooltip(): DEFAULT!</color> mode= " + mode);
                    _cursor.SetCursorIcon(MG_Cursor.SpriteType.None);
                    break;
            }
        }

        #endregion Личные методы
    }
}
