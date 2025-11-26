using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityRandom = UnityEngine.Random;

namespace MG_HexGameTBS.UI
{
    public class MGUI_DivisionPanelView : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GameObject _canvas;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_SkipTurn;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Guard;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Heal;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Disband;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Exchange;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Auto;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Deploy;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_KeepMoving;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_OpenUnitFormation;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _label_MovementPoints;

        public Button Button_SkipTurn { get => _button_SkipTurn; }
        public Button Button_Guard { get => _button_Guard; }
        public Button Button_Heal { get => _button_Heal; }
        public Button Button_Disband { get => _button_Disband; }
        public Button Button_Exchange { get => _button_Exchange; }
        public Button Button_Auto { get => _button_Auto; }
        public TextMeshProUGUI Label_MovementPoints { get => _label_MovementPoints; }
        public Button Button_Deploy { get => _button_Deploy; }
        public Button Button_OpenUnitFormation { get => _button_OpenUnitFormation; }
        #endregion Поля: Необходимые модули/компоненты

        #region Методы UNITY
        private void Awake()
        {
            if (_canvas == null) Debug.Log("<color=red>MGUI_EndTurn_View Awake(): '_canvas' не задан!</color>", this);
            if (_button_SkipTurn == null) Debug.Log("<color=red>MGUI_EndTurn_View Awake(): '_button_SkipTurn' не задан!</color>", this);
            if (_button_Guard == null) Debug.Log("<color=red>MGUI_EndTurn_View Awake(): '_button_Guard' не задан!</color>", this);
            if (_button_Heal == null) Debug.Log("<color=red>MGUI_EndTurn_View Awake(): '_button_Heal' не задан!</color>", this);
            if (_button_Disband == null) Debug.Log("<color=red>MGUI_EndTurn_View Awake(): '_button_Disband' не задан!</color>", this);
            if (_button_Exchange == null) Debug.Log("<color=red>MGUI_EndTurn_View Awake(): '_button_Exchange' не задан!</color>", this);
            if (_button_Auto == null) Debug.Log("<color=red>MGUI_EndTurn_View Awake(): '_button_Auto' не задан!</color>", this);
            if (_button_Deploy == null) Debug.Log("<color=red>MGUI_EndTurn_View Awake(): '_button_Deploy' не задан!</color>", this);
            if (_button_KeepMoving == null) Debug.Log("<color=red>MGUI_EndTurn_View Awake(): '_button_KeepMoving' не задан!</color>", this);
            if (_button_OpenUnitFormation == null) Debug.Log("<color=red>MGUI_EndTurn_View Awake(): '_button_OpenUnitFormation' не задан!</color>", this);
            if (_label_MovementPoints == null) Debug.Log("<color=red>MGUI_EndTurn_View Awake(): '_label_MovementPoints' не задан!</color>", this);
        }
        #endregion Методы UNITY

        public void Show()
        {
            _canvas.SetActive(true);
        }


        public void Hide()
        {
            _canvas.SetActive(false);
        }
    }
}