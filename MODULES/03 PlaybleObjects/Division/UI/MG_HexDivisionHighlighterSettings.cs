//////////////////////////////////////////////////////////////////////////
//
//	MG_HexDivisionHighlighterSettings.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Настройки подсветки юнита
//			    
/////////////////////////////////////////////////////////////////////////////////

using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.PlaybleObjects
{
    public class MG_HexDivisionHighlighterSettings : MonoBehaviour
    {
        static private MG_HexDivisionHighlighterSettings _instance;

        #region Поля
        [BoxGroup("Стандартный цвет"), SerializeField] Color _defaultColor = new Color(0, 1, 0, 0.5f);
        [BoxGroup("Цвет при выделении"), SerializeField] Color _color_SelectedFriendly = Color.green;       
        [BoxGroup("Цвет при выделении противника"), SerializeField] Color _color_Enemy = Color.red;
        #endregion Поля

        #region Свойства
        public Color Color_SelectedFriendly { get => _color_SelectedFriendly; set => _color_SelectedFriendly = value; }
        public Color ColorDefault { get => _defaultColor; set => _defaultColor = value; }
        public Color Color_Enemy { get => _color_Enemy; set => _color_Enemy = value; }
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (_instance != null)
                Debug.Log("<color=orange>MG_HexDivisionHighlighterSettings Awake(): найдет лишний _instance класса MG_HexDivisionHighlighterSettings.</color>");
            else
                _instance = this;
        }
        #endregion Методы UNITY

    }
}
