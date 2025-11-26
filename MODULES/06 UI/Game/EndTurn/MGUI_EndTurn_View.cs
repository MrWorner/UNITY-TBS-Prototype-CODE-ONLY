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
	public class MGUI_EndTurn_View : MonoBehaviour
	{
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GameObject _canvas;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GameObject _antiClicks;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_EndTurn;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_ForceEndTurn;

        // --- NEW ---
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required, SerializeField] private TextMeshProUGUI _button_EndTurn_Text;
        // --- END NEW ---

        public Button Button_EndTurn { get => _button_EndTurn; }
        public Button Button_ForceEndTurn { get => _button_ForceEndTurn; }

        // --- NEW ---
        public TextMeshProUGUI Button_EndTurn_Text { get => _button_EndTurn_Text; }
        public GameObject AntiClicks { get => _antiClicks;  }

        // --- END NEW ---
        #endregion Поля: Необходимые модули/компоненты

        #region Методы UNITY
        private void Awake()
        {
            if (_canvas == null) Debug.Log("<color=red>MGUI_EndTurn_View Awake(): '_canvas' не задан!</color>", this);
            if (_button_EndTurn == null) Debug.Log("<color=red>MGUI_EndTurn_View Awake(): '_button_EndTurn' не задан!</color>", this);
            if (_button_ForceEndTurn == null) Debug.Log("<color=red>MGUI_EndTurn_View Awake(): '_button_ForceEndTurn' не задан!</color>", this);
            if (_antiClicks == null) Debug.Log("<color=red>MGUI_EndTurn_View Awake(): '_antiClicks' не задан!</color>", this);
            // --- NEW ---
            if (_button_EndTurn_Text == null) Debug.Log("<color=red>MGUI_EndTurn_View Awake(): '_button_EndTurn_Text' не задан!</color>", this);
            // --- END NEW ---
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