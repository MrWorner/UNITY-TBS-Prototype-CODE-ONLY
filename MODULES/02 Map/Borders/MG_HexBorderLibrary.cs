/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexBorderLibrary.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Библиотека границ
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.Library;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MG_HexGameTBS.PlayerBorder
{
    public class MG_HexBorderLibrary : MG_LibraryCore<MG_HexBorder>
    {
        private static MG_HexBorderLibrary _instance;

        #region Поля: необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_HexBorder emptyBorderType;
        #endregion Поля: необходимые модули/компоненты

        #region Методы UNITY
        private void Awake()
        {
            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_HexBorderLibrary Awake(): найден лишний MG_HexBorderLibrary!</color>");

            if (_items.Count == 0)
                Debug.Log("<color=red>MG_HexBorderLibrary Awake(): '_items' пуст! Должен быть заполнен всеми возможными вариантами</color>");
            else if (_items.Count != 64)
                Debug.Log("<color=red>MG_HexBorderLibrary Awake(): '_items' заполнен не до конца! (+ должен включать Empty border)</color>");

            if (emptyBorderType == null) Debug.Log("<color=red>MG_HexBorderLibrary Awake(): 'EmptyBorderType' не задан!</color>");

        }
        #endregion Методы UNITY

        #region Публичные методы
        public static MG_HexBorder GetBorder(BorderDirection border)
        {
            foreach (var borderType in _instance._items)
            {
                BorderDirection borderN = borderType.Id;
                if (borderN.Equals(border))
                    return borderType;

            }

            Debug.LogError("ERROR MG_HexBorderLibrary GetBorder()");
            return _instance.emptyBorderType;
        }

        public static MG_HexBorder GetEmptyBorder()
        {
            return _instance.emptyBorderType;
        }
        #endregion Публичные методы

        [Button]
        private void CheckAllItems()
        {
            BorderDirection[] allDirections = Enum.GetValues(typeof(BorderDirection)).Cast<BorderDirection>().ToArray();

            if (_items.Count == allDirections.Length)
            {
                Debug.Log("<color=green>MG_HexBorderLibrary</color>" + " = " + _items.Count, this);
            }
            else
            {
                Debug.Log("<color=red>MG_HexBorderLibrary</color>" + " != " + _items.Count + " <color=red>(ERROR) Должно быть </color>" + allDirections.Length, this);
            }

        }
#if UNITY_EDITOR
        [Button]
        private void FindAndFillItemList()
        {
            _items = new List<MG_HexBorder>(); // Инициализируем список

            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:MG_HexBorder"); // Находим все ScriptableObject'ы данного типа

            foreach (var guid in guids)
            {
                string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                MG_HexBorder border = UnityEditor.AssetDatabase.LoadAssetAtPath<MG_HexBorder>(assetPath);
                _items.Add(border); // Добавляем в список
            }
        }
#endif
    }
}
