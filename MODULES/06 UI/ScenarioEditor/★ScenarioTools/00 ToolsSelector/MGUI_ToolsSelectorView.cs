using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static MG_HexGameTBS.UI.ScenarioEditor.MGUI_ToolsSelectorController;

namespace MG_HexGameTBS.UI.ScenarioEditor
{
    public class MGUI_ToolsSelectorView : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _btn_Cursor;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _btn_BrushLand;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _btn_River;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _btn_RiverBetweenCells;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _btn_Cliffs;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _btn_EarthquakeTrench;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _btn_Road;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _btn_Resource;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _btn_Border;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _btn_Biomes;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _btn_Height;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля        
        [BoxGroup("Color Settings"), SerializeField] private Color _background_chosen = Color.yellow;
        [BoxGroup("Color Settings"), SerializeField] private Color _background_default = Color.white;
        [BoxGroup("Color Settings"), SerializeField] private Color _outline_chosen = Color.blue;
        [BoxGroup("Color Settings"), SerializeField] private Color _outline_default = Color.black;
        #endregion Поля

        #region Свойства   
        public Button Btn_Cursor { get => _btn_Cursor; }
        public Button Btn_BrushLand { get => _btn_BrushLand; }
        public Button Btn_River { get => _btn_River; }
        public Button Btn_RiverBetweenCells { get => _btn_RiverBetweenCells; }
        public Button Btn_Cliffs { get => _btn_Cliffs; }
        public Button Btn_EarthquakeTrench { get => _btn_EarthquakeTrench; }
        public Button Btn_Road { get => _btn_Road; }
        public Button Btn_Resource { get => _btn_Resource; }
        public Button Btn_Border { get => _btn_Border; }
        public Button Btn_Biomes { get => _btn_Biomes; }
        public Button Btn_Height { get => _btn_Height; }
        public Color Background_chosen { get => _background_chosen; set => _background_chosen = value; }
        public Color Background_default { get => _background_default; set => _background_default = value; }
        public Color Outline_chosen { get => _outline_chosen; set => _outline_chosen = value; }
        public Color Outline_default { get => _outline_default; set => _outline_default = value; }
        #endregion Свойства

        private void Awake()
        {
            if (_btn_Cursor == null) Debug.Log("<color=red>MGUI_ToolsSelectorView Awake(): '_btn_Cursor' не задан!</color>", this);
            if (_btn_BrushLand == null) Debug.Log("<color=red>MGUI_ToolsSelectorView Awake(): '_btn_BrushLand' не задан!</color>", this);
            if (_btn_River == null) Debug.Log("<color=red>MGUI_ToolsSelectorView Awake(): '_btn_River' не задан!</color>", this);
            if (_btn_RiverBetweenCells == null) Debug.Log("<color=red>MGUI_ToolsSelectorView Awake(): '_btn_RiverBetweenCells' не задан!</color>", this);
            if (_btn_Cliffs == null) Debug.Log("<color=red>MGUI_ToolsSelectorView Awake(): '_btn_Cliffs' не задан!</color>", this);
            if (_btn_EarthquakeTrench == null) Debug.Log("<color=red>MGUI_ToolsSelectorView Awake(): '_btn_EarthquakeTrench' не задан!</color>", this);
            if (_btn_Road == null) Debug.Log("<color=red>MGUI_ToolsSelectorView Awake(): '_btn_Road' не задан!</color>", this);
            if (_btn_Resource == null) Debug.Log("<color=red>MGUI_ToolsSelectorView Awake(): '_btn_Resource' не задан!</color>", this);
            if (_btn_Border == null) Debug.Log("<color=red>MGUI_ToolsSelectorView Awake(): '_btn_Border' не задан!</color>", this);
            if (_btn_Biomes == null) Debug.Log("<color=red>MGUI_ToolsSelectorView Awake(): '_btn_Biomes' не задан!</color>", this);
            if (_btn_Height == null) Debug.Log("<color=red>MGUI_ToolsSelectorView Awake(): '_btn_Height' не задан!</color>", this);
        }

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
    }
}
