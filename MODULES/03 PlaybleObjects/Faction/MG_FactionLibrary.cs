/////////////////////////////////////////////////////////////////////////////////
//
//	MG_FactionLibrary.cs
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
    public class MG_FactionLibrary : MG_LibraryCore<MG_FactionType>
    {
        private static MG_FactionLibrary _instance;

        #region Методы UNITY
        private void Awake()
        {
            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_FactionLibrary Awake(): найден лишний MG_FactionLibrary!</color>");

            if (_items.Count < 0) Debug.Log("<color=red>MG_FactionLibrary Awake(): '_items' пуст! не заполнен полностью  (должен включать: Empty RiverBuilder, Cirlce river)</color>");
        }
        #endregion Методы UNITY

        #region Публичные методы
        public MG_FactionType Get(int index)
        {
            if (index > _items.Count)
            {
                Debug.Log("<color=red>MG_FactionLibrary Get(): index > _items.Count </color>");
                return null;
            }
            return _items[index];
        }

        public MG_FactionType GetElement(string id)
        {
            MG_FactionType result = null;
            if (_items.Any())
            {
                result = _items.First(s => s.Id == id);
                return result;
            }
            return result;
        }

        public MG_FactionType GetElementByIndex(int index)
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
            _items = new List<MG_FactionType>(); // Инициализируем список

            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:MG_FactionType"); // Находим все ScriptableObject'ы данного типа

            foreach (var guid in guids)
            {
                string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                MG_FactionType scriptableObject = UnityEditor.AssetDatabase.LoadAssetAtPath<MG_FactionType>(assetPath);
                _items.Add(scriptableObject); // Добавляем в список
            }
        }
#endif
    }
}
