using MG_Base.Library;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityRandom = UnityEngine.Random;

namespace MG_HexGameTBS.Cliffs
{
    public class MG_HexCliffsLibrary : MG_LibraryCore<MG_HexCliffsType>
    {
        private static MG_HexCliffsLibrary _instance;

        #region Поля: необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_HexCliffsType emptyCliffsType;
        #endregion Поля: необходимые модули/компоненты

        #region Методы UNITY
        private void Awake()
        {
            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_HexCliffsLibrary Awake(): найден лишний MG_HexCliffsLibrary!</color>");

            if (_items.Count == 0)
                Debug.Log("<color=red>MG_HexCliffsLibrary Awake(): '_items' пуст! Должен быть заполнен всеми возможными вариантами</color>");
            else if (_items.Count != 64)
                Debug.Log("<color=red>MG_HexCliffsLibrary Awake(): '_items' заполнен не до конца! (+ должен включать Empty)</color>");

            if (emptyCliffsType == null) Debug.Log("<color=red>MG_HexCliffsLibrary Awake(): 'emptyCliffsType' не задан!</color>");

        }
        #endregion Методы UNITY

        #region Публичные методы
        public static MG_HexCliffsType GetCliffsTypeById(string id)
        {
            var result = _instance.GetElement(id);
            if (result)
            {
                return result;
            }

            Debug.Log("<color=red>static MG_HexCliffsLibrary GetCliffsTypeById(): Library not found! id= </color> " + id);

            return null;
        }

        public MG_HexCliffsType GetElement(string id)
        {
            MG_HexCliffsType result = null;
            if (_items.Any())
            {
                result = _items.FirstOrDefault(s => s.Id == id);
                return result;
            }
            return result;
        }

        public static MG_HexCliffsType GetItem(CliffsDirection dir)
        {
            foreach (var itemType in _instance._items)
            {
                CliffsDirection dirN = itemType.Direction;
                if (dirN.Equals(dir))
                    return itemType;

            }

            Debug.LogError("ERROR MG_HexCliffsLibrary GetItem()");
            return _instance.emptyCliffsType;
        }

        public static MG_HexCliffsType GetEmptyType()
        {
            return _instance.emptyCliffsType;
        }
        #endregion Публичные методы

        [Button]
        private void CheckAllItems()
        {
            CliffsDirection[] allDirections = Enum.GetValues(typeof(CliffsDirection)).Cast<CliffsDirection>().ToArray();

            if (_items.Count == allDirections.Length)
            {
                Debug.Log("<color=green>MG_HexCliffsLibrary</color>" + " = " + _items.Count, this);
            }
            else
            {
                Debug.Log("<color=red>MG_HexCliffsLibrary</color>" + " != " + _items.Count + " <color=red>(ERROR) Должно быть </color>" + allDirections.Length, this);
            }

        }
#if UNITY_EDITOR
        [Button]
        private void FindAndFillItemList()
        {
            _items = new List<MG_HexCliffsType>(); // Инициализируем список

            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:MG_HexCliffsType"); // Находим все ScriptableObject'ы данного типа

            foreach (var guid in guids)
            {
                string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                MG_HexCliffsType item = UnityEditor.AssetDatabase.LoadAssetAtPath<MG_HexCliffsType>(assetPath);
                _items.Add(item); // Добавляем в список
            }
        }
#endif
    }
}
