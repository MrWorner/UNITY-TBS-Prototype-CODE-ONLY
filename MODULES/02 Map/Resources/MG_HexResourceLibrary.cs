/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexResourceLibrary.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Библиотека ресурсов 
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.Library;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MG_HexGameTBS
{
    public class MG_HexResourceLibrary : MG_LibraryCore<MG_HexResourceSO>
    {
        private static MG_HexResourceLibrary _instance;

        #region Методы UNITY
        private void Awake()
        {
            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_HexResourceLibrary Awake(): найден лишний MG_HexResourceLibrary!</color>");

            if (_items.Count < 0) Debug.Log("<color=red>MG_HexResourceLibrary Awake(): '_items' пуст! не заполнен полностью  (должен включать: Empty RiverBuilder, Cirlce river)</color>");
        }
        #endregion Методы UNITY

        public static MG_HexResourceSO GetElementById(string id)
        {          
            return _instance.GetElement(id);
        }

        #region Публичные методы
        public MG_HexResourceSO Get(int index)
        {
            if (index > _items.Count)
            {
                Debug.Log("<color=red>MG_HexResourceLibrary Get(): index > _items.Count </color>");
                return null;
            }
            return _items[index];
        }

        public MG_HexResourceSO GetElement(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;

            return _items.FirstOrDefault(s => s.Id == id);
        }

        public MG_HexResourceSO GetElementByIndex(int index)
        {
            if (Size() > index)
            {
                return _items[index];
            }

            return null;
        }
        #endregion Публичные методы

#if UNITY_EDITOR
        [Button]
        private void FindAndFillItemList()
        {
            _items = new List<MG_HexResourceSO>(); // Инициализируем список

            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:MG_HexResourceSO"); // Находим все ScriptableObject'ы данного типа

            foreach (var guid in guids)
            {
                string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                MG_HexResourceSO scriptableObject = UnityEditor.AssetDatabase.LoadAssetAtPath<MG_HexResourceSO>(assetPath);
                _items.Add(scriptableObject); // Добавляем в список
            }
        }
#endif
    }
}
