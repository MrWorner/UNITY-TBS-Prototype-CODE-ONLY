using MG_Base.Library;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityRandom = UnityEngine.Random;

namespace MG_HexGameTBS.EarthquakeTrench
{
    public class MG_HexEarthquakeTrenchLibrary : MG_LibraryCore<MG_HexEarthquakeTrenchType>
    {
        private static MG_HexEarthquakeTrenchLibrary _instance;

        #region Поля: необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_HexEarthquakeTrenchType emptyEarthquakeTrenchType;
        #endregion Поля: необходимые модули/компоненты

        #region Методы UNITY
        private void Awake()
        {
            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_HexEarthquakeTrenchLibrary Awake(): найден лишний MG_HexEarthquakeTrenchLibrary!</color>");

            if (_items.Count == 0)
                Debug.Log("<color=red>MG_HexEarthquakeTrenchLibrary Awake(): '_items' пуст! Должен быть заполнен всеми возможными вариантами</color>");
            else if (_items.Count != 64)
                Debug.Log("<color=red>MG_HexEarthquakeTrenchLibrary Awake(): '_items' заполнен не до конца! (+ должен включать Empty)</color>");

            if (emptyEarthquakeTrenchType == null) Debug.Log("<color=red>MG_HexEarthquakeTrenchLibrary Awake(): 'emptyEarthquakeTrenchType' не задан!</color>");

        }
        #endregion Методы UNITY

        #region Публичные методы
        public static MG_HexEarthquakeTrenchType GetxEarthquakeTrenchTypeById(string id)
        {
            var result = _instance.GetElement(id);
            if (result)
            {
                return result;
            }

            Debug.Log("<color=red>static MG_HexEarthquakeTrenchLibrary GetxEarthquakeTrenchTypeById(): Library not found! id= </color> " + id);

            return null;
        }

        public MG_HexEarthquakeTrenchType GetElement(string id)
        {
            MG_HexEarthquakeTrenchType result = null;
            if (_items.Any())
            {
                result = _items.FirstOrDefault(s => s.Id == id);
                return result;
            }
            return result;
        }


        public static MG_HexEarthquakeTrenchType GetItem(EarthquakeTrenchDirection dir)
        {
            foreach (var itemType in _instance._items)
            {
                EarthquakeTrenchDirection dirN = itemType.Direction;
                if (dirN.Equals(dir))
                    return itemType;

            }

            Debug.LogError("ERROR MG_HexEarthquakeTrenchLibrary GetItem()");
            return _instance.emptyEarthquakeTrenchType;
        }

        public static MG_HexEarthquakeTrenchType GetEmptyType()
        {
            return _instance.emptyEarthquakeTrenchType;
        }
        #endregion Публичные методы

        [Button]
        private void CheckAllItems()
        {
            EarthquakeTrenchDirection[] allDirections = Enum.GetValues(typeof(EarthquakeTrenchDirection)).Cast<EarthquakeTrenchDirection>().ToArray();

            if (_items.Count == allDirections.Length)
            {
                Debug.Log("<color=green>MG_HexEarthquakeTrenchLibrary</color>" + " = " + _items.Count, this);
            }
            else
            {
                Debug.Log("<color=red>MG_HexEarthquakeTrenchLibrary</color>" + " != " + _items.Count + " <color=red>(ERROR) Должно быть </color>" + allDirections.Length, this);
            }

        }
#if UNITY_EDITOR
        [Button]
        private void FindAndFillItemList()
        {
            _items = new List<MG_HexEarthquakeTrenchType>(); // Инициализируем список

            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:MG_HexEarthquakeTrenchType"); // Находим все ScriptableObject'ы данного типа

            foreach (var guid in guids)
            {
                string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                MG_HexEarthquakeTrenchType item = UnityEditor.AssetDatabase.LoadAssetAtPath<MG_HexEarthquakeTrenchType>(assetPath);
                _items.Add(item); // Добавляем в список
            }
        }
#endif
    }
}
