//////////////////////////////////////////////////////////////////////////
//
//	WN_BattleScreen.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Окно битвы				
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_HexGameTBS.PlaybleObjects;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MG_HexGameTBS.UI
{
    public class WN_BattleScreenView : MonoBehaviour
    {
        #region Поля и Свойства: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _winButton;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _loseButton;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GameObject _canvas;

        public Button WinButton { get => _winButton; }
        public Button LoseButton { get => _loseButton; }
        #endregion Поля и Свойства: Необходимые модули/компоненты

        #region Поля и Свойства
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isVisible;

        public bool IsVisible { get => _isVisible; }
       
        #endregion Поля и Свойства

        private void Awake()
        {
            if (_canvas == null) Debug.Log("<color=red>WN_BattleScreenView Awake(): объект '_canvas_Window' не прикреплен!</color>", this);
            if (_winButton == null) Debug.Log("<color=red>WN_BattleScreenView Awake(): объект '_winButton' не прикреплен!</color>", this);
            if (_loseButton == null) Debug.Log("<color=red>WN_BattleScreenView Awake(): объект '_loseButton' не прикреплен!</color>", this);
        }

        public void SetVisible(bool val)
        {
            _canvas.SetActive(val);
            _isVisible = val;
        }
    }
}
