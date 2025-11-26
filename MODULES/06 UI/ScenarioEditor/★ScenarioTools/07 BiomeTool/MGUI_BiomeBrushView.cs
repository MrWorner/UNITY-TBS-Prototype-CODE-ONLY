using MG_HexGameTBS.Control.Strategy;
using MG_HexGameTBS.Map;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MG_HexGameTBS.UI
{
    public class MGUI_BiomeBuilderView : MonoBehaviour
    {

        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _btn_BrushSize_x1;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _btn_BrushSize_x2;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _btn_BrushSize_x3;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _btn_BrushSize_Fill;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _btn_BrushSize_Replace;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _btn_BrushSize_GridSize;

        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Erasor_x1;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Erasor_x2;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Erasor_x3;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Erasor_Dynamic;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [BoxGroup("Color Settings"), SerializeField] private Color _background_chosen = Color.yellow;
        [BoxGroup("Color Settings"), SerializeField] private Color _background_default = Color.white;
        [BoxGroup("Color Settings"), SerializeField] private Color _outline_chosen = Color.blue;
        [BoxGroup("Color Settings"), SerializeField] private Color _outline_default = Color.black;
        #endregion Поля

        #region Свойства
        public Button Btn_BrushSize_x1 { get => _btn_BrushSize_x1; }
        public Button Btn_BrushSize_x2 { get => _btn_BrushSize_x2; }
        public Button Btn_BrushSize_x3 { get => _btn_BrushSize_x3; }
        public Button Btn_BrushSize_Fill { get => _btn_BrushSize_Fill; }
        public Button Btn_BrushSize_Replace { get => _btn_BrushSize_Replace; }
        public Button Btn_BrushSize_GridSize { get => _btn_BrushSize_GridSize; }
        public Button Button_Erasor_x1 { get => _button_Erasor_x1; }
        public Button Button_Erasor_x2 { get => _button_Erasor_x2; }
        public Button Button_Erasor_x3 { get => _button_Erasor_x3; }
        public Button Button_Erasor_Dynamic { get => _button_Erasor_Dynamic; }
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (_btn_BrushSize_x1 == null) Debug.Log("<color=red>MGUI_BiomeBuilderView Awake(): '_btn_BrushSize_x1' не задан!</color>", this);
            if (_btn_BrushSize_x2 == null) Debug.Log("<color=red>MGUI_BiomeBuilderView Awake(): '_btn_BrushSize_x2' не задан!</color>", this);
            if (_btn_BrushSize_x3 == null) Debug.Log("<color=red>MGUI_BiomeBuilderView Awake(): '_btn_BrushSize_x3' не задан!</color>", this);
            if (_btn_BrushSize_Fill == null) Debug.Log("<color=red>MGUI_BiomeBuilderView Awake(): '_btn_BrushSize_Fill' не задан!</color>", this);
            if (_btn_BrushSize_Replace == null) Debug.Log("<color=red>MGUI_BiomeBuilderView Awake(): '_btn_BrushSize_Replace' не задан!</color>", this);
            if (_btn_BrushSize_GridSize == null) Debug.Log("<color=red>MGUI_BiomeBuilderView Awake(): '_btn_BrushSize_GridSize' не задан!</color>", this);
            if (_button_Erasor_x1 == null) Debug.Log("<color=red>MGUI_BiomeBuilderView Awake(): '_button_Erasor_x1' не задан!</color>", this);
            if (_button_Erasor_x2 == null) Debug.Log("<color=red>MGUI_BiomeBuilderView Awake(): '_button_Erasor_x2' не задан!</color>", this);
            if (_button_Erasor_x3 == null) Debug.Log("<color=red>MGUI_BiomeBuilderView Awake(): '_button_Erasor_x3' не задан!</color>", this);
            if (_button_Erasor_Dynamic == null) Debug.Log("<color=red>MGUI_BiomeBuilderView Awake(): '_button_Erasor_Dynamic' не задан!</color>", this);
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void MarkButton(Button button)
        {
            button.GetComponent<Image>().color = _background_chosen;
            button.GetComponent<Outline>().effectColor = _outline_chosen;
        }

        public void UnmarkButton(Button button)
        {
            button.GetComponent<Image>().color = _background_default;
            button.GetComponent<Outline>().effectColor = _outline_default;
        }
        #endregion Публичные методы

    }
}
