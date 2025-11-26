using MG_Base.Library;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MG_HexGameTBS.Building
{
    public class MG_BuildingLibrary : MG_LibraryCore<MG_BuildingTypeSO>
    {
        private static MG_BuildingLibrary _instance;

        public static MG_BuildingLibrary Instance { get => _instance; }

        #region Методы UNITY
        private void Awake()
        {
            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_BuildingLibrary Awake(): найден лишний MG_BuildingLibrary!</color>");

            if (_items.Count < 0) Debug.Log("<color=red>MG_BuildingLibrary Awake(): '_items' пуст!</color>");
        }
        #endregion Методы UNITY

        #region Публичные методы
        public MG_BuildingTypeSO Get(int index)
        {
            if (index > _items.Count)
            {
                Debug.Log("<color=red>MG_FactionLibrary Get(): index > _items.Count </color>");
                return null;
            }
            return _items[index];
        }

        public MG_BuildingTypeSO GetElement(string id)
        {
            MG_BuildingTypeSO result = null;
            if (_items.Any())
            {
                result = _items.First(s => s.Id == id);
                return result;
            }
            return result;
        }

        public MG_BuildingTypeSO GetElementByIndex(int index)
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
            _items = new List<MG_BuildingTypeSO>(); // Инициализируем список

            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:MG_BuildingTypeSO"); // Находим все ScriptableObject'ы данного типа

            foreach (var guid in guids)
            {
                string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                MG_BuildingTypeSO scriptableObject = UnityEditor.AssetDatabase.LoadAssetAtPath<MG_BuildingTypeSO>(assetPath);
                _items.Add(scriptableObject); // Добавляем в список
            }
        }
#endif
    }
}
