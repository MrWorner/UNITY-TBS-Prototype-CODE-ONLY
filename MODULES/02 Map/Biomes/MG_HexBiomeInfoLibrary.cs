////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexCellTypeLibrary.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:   Библиотека хексогоновых типов клеток 				
//
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.Library;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MG_HexGameTBS.Map
{
    public class MG_HexBiomeInfoLibrary : MG_LibraryCore<MG_HexBiomeInfo>
    {
        private static MG_HexBiomeInfoLibrary _instance;

        public static MG_HexBiomeInfoLibrary Instance { get => _instance;  }

        #region Методы UNITY
        private void Awake()
        {
            if (_instance != null)
                Debug.Log("<color=red>MG_HexBiomeInfoLibrary Awake(): найден лишний MG_HexBiomeInfoLibrary!</color>");

            _instance = this;

            if (_items.Count == 0)
                Debug.Log("<color=red>MG_HexBiomeInfoLibrary Awake(): '_items' пуст!</color>");
        }
        #endregion Методы UNITY

        #region Публичные STATIC методы

        #endregion Публичные STATIC методы


#if UNITY_EDITOR
        [Button]
        private void FindAndFillItemList()
        {
            _items = new List<MG_HexBiomeInfo>(); // Инициализируем список

            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:MG_HexBiomeInfo"); // Находим все ScriptableObject'ы данного типа

            foreach (var guid in guids)
            {
                string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                MG_HexBiomeInfo cellType = UnityEditor.AssetDatabase.LoadAssetAtPath<MG_HexBiomeInfo>(assetPath);

                _items.Add(cellType); // Добавляем в список
            }
        }

#endif
    }
}
