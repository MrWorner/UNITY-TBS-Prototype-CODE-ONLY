/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexHeightLibrary.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Библиотека высот
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.Library;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MG_HexGameTBS.Height
{
    public class MG_HexHeightLibrary : MG_LibraryCore<MG_HexHeight>
    {
        private static MG_HexHeightLibrary _instance;

        #region Поля: необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_HexHeight emptyHeightType;
        #endregion Поля: необходимые модули/компоненты

        #region Методы UNITY
        private void Awake()
        {
            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_HexHeightLibrary Awake(): найден лишний MG_HexHeightLibrary!</color>");

            if (_items.Count == 0)
                Debug.Log("<color=red>MG_HexHeightLibrary Awake(): '_items' пуст! Должен быть заполнен всеми возможными вариантами</color>");
            else if (_items.Count != 64)
                Debug.Log("<color=red>MG_HexHeightLibrary Awake(): '_items' заполнен не до конца! (+ должен включать Empty border)</color>");

            if (emptyHeightType == null) Debug.Log("<color=red>MG_HexHeightLibrary Awake(): 'EmptyHeightType' не задан!</color>");

        }
        #endregion Методы UNITY

        #region Публичные методы
        public static MG_HexHeight GetHeight(HeightDirection border)
        {
            foreach (var borderType in _instance._items)
            {
                HeightDirection borderN = borderType.Direction;
                if (borderN.Equals(border))
                    return borderType;

            }

            Debug.LogError("ERROR MG_HexHeightLibrary GetHeight()");
            return _instance.emptyHeightType;
        }

        public static MG_HexHeight GetEmptyHeight()
        {
            return _instance.emptyHeightType;
        }
        #endregion Публичные методы

        [Button]
        private void CheckAllItems()
        {
            HeightDirection[] allDirections = Enum.GetValues(typeof(HeightDirection)).Cast<HeightDirection>().ToArray();

            if (_items.Count == allDirections.Length)
            {
                Debug.Log("<color=green>MG_HexHeightLibrary</color>" + " = " + _items.Count, this);
            }
            else
            {
                Debug.Log("<color=red>MG_HexHeightLibrary</color>" + " != " + _items.Count + " <color=red>(ERROR) Должно быть </color>" + allDirections.Length, this);
            }

        }
#if UNITY_EDITOR
        [Button]
        private void FindAndFillItemList()
        {
            _items = new List<MG_HexHeight>(); // Инициализируем список

            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:MG_HexHeight"); // Находим все ScriptableObject'ы данного типа

            foreach (var guid in guids)
            {
                string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                MG_HexHeight border = UnityEditor.AssetDatabase.LoadAssetAtPath<MG_HexHeight>(assetPath);
                _items.Add(border); // Добавляем в список
            }
        }
#endif
    }
}
