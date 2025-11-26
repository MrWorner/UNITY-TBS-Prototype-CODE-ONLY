/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexRiverLibrary.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Библиотека рек
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.Library;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MG_HexGameTBS.River
{
    public class MG_HexRiverLibrary : MG_LibraryCore<MG_HexRiverType>
    {
        private static List<MG_HexRiverLibrary> _instances = new List<MG_HexRiverLibrary>();

        [PropertyOrder(-1), BoxGroup("Тип жидкости"), Required(InfoMessageType.Error), SerializeField] private LiquidType _liquidType = LiquidType.None;
        public LiquidType LiquidType { get => _liquidType; }

        #region Поля: необходимые для заполнения
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_HexRiverType _emptyRiverType;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_HexRiverType _circleRiverType;
        #endregion Поля: необходимые для заполнения

        #region Методы UNITY
        private void Awake()
        {
            if (_liquidType == LiquidType.None)
            {
                Debug.Log("<color=red>MG_HexRiverLibrary Awake(): MG_HexRiverLibrary _liquidType=</color> " + _liquidType, this);
            }
            else
            {
                foreach (var instance in _instances)
                {
                    if (instance._liquidType == _liquidType)
                    {
                        Debug.Log("<color=red>MG_HexRiverLibrary Awake(): найден лишний MG_HexRiverLibrary c одинаковым _liquidType=</color> " + _liquidType, this);
                    }
                }
            }

            _instances.Add(this);

            if (_items.Count == 0)
                Debug.Log("<color=red>MG_HexRiverLibrary Awake(): '_items' пуст! Должен быть заполнен всеми возможными вариантами</color>", this);
            else if (_items.Count != 65)
                Debug.Log("<color=red>MG_HexRiverLibrary Awake(): '_items' заполнен не до конца! (Должен включать: Empty RiverBuilder, Cirlce river)</color>", this);

            foreach (var item in _items)
            {
                if (item.LiquidType != _liquidType)
                {
                    Debug.Log("<color=red>MG_HexRiverLibrary Awake(): 'item.LiquidType != _liquidType'</color> '" + item.Id + "' " + item.LiquidType + " VS " + _liquidType + " (Library)", this);
                }
            }

            if (_emptyRiverType == null) Debug.Log("<color=red>MG_HexRiverLibrary Awake(): '_emptyRiverType' не задан!</color>", this);

        }
        #endregion Методы UNITY

        /**
        public static MG_HexRiverType GetEmptyRiver()
        {
            return _instance._emptyRiverType;
        }

        public static MG_HexRiverType GetCircleRiver()
        {
            return _instance._circleRiverType;
        }
        **/

        #region Публичные STATIC методы
        public static MG_HexRiverType GetRiverTypeById(string id)
        {
            foreach (var library in _instances)
            {
                var result = library.GetElement( id);
                if (result)
                {
                    return result;
                }
            }

            Debug.Log("<color=red>static MG_HexRiverLibrary GetRiverTypeById(): Library not found! id= </color> " + id);

            return null;
        }

        public static MG_HexRiverType GetRiverType(RiverDirection riverDirection, LiquidType liquidType)
        {
            foreach (var library in _instances)
            {
                if (library._liquidType == liquidType)
                {
                    return library.GetRiver(riverDirection);
                }
            }

            Debug.Log("<color=red>static MG_HexRiverLibrary GetRiverType(): Library not found! </color> " + liquidType + " | " + riverDirection);

            return null;
        }

        public static MG_HexRiverType GetElement(string id, LiquidType liquidType)
        {
            foreach (var library in _instances)
            {
                if (library._liquidType == liquidType)
                {
                    return library.GetElement(id);
                }
            }

            Debug.Log("<color=red>static MG_HexRiverLibrary GetElement(): Library not found! </color> " + liquidType + " | " + id);

            return null;
        }


        #endregion Публичные STATIC методы

        #region Публичные методы
        public MG_HexRiverType GetRiver(RiverDirection riverDirection)
        {
            foreach (var riverType in _items)
            {
                RiverDirection arrowDirN = riverType.Direction;
                if (arrowDirN.Equals(riverDirection))
                    return riverType;
            }
            Debug.Log("<color=red>MG_HexRiverLibrary arrowDirection(): ВНИМАНИЕ ОШИБКА, в библиотеке не найден scriptableObject реки! Разработчик не настроил все scriptableObject для</color> riverDirection=" + riverDirection, this);
            return _emptyRiverType;
        }

        public MG_HexRiverType GetElement(string id)
        {
            MG_HexRiverType result = null;
            if (_items.Any())
            {
                result = _items.FirstOrDefault(s => s.Id == id);
                return result;
            }
            return result;
        }

        public MG_HexRiverType GetElementByIndex(int index)
        {
            if (Size() > index)
            {
                return _items[index];
            }

            return null;
        }
        #endregion Публичные методы   

        #region Личные методы
        [Button]
        private void CheckAllItems()
        {
            Dictionary<LiquidType, HashSet<RiverDirection>> itemsDictionary = new Dictionary<LiquidType, HashSet<RiverDirection>>();
            RiverDirection[] allDirections = Enum.GetValues(typeof(RiverDirection)).Cast<RiverDirection>().ToArray();

            foreach (var item in _items)
            {
                LiquidType liquidType = item.LiquidType;
                RiverDirection riverDirection = item.Direction;

                if (itemsDictionary.ContainsKey(liquidType) == false)
                {
                    itemsDictionary.Add(liquidType, new HashSet<RiverDirection>());
                }

                itemsDictionary[liquidType].Add(riverDirection);
            }

            foreach (var item in itemsDictionary)
            {
                if (item.Value.Count == allDirections.Length)
                {
                    Debug.Log("<color=green>MG_HexRiverLibrary</color>" + item.Key + " = " + item.Value.Count, this);
                }
                else
                {
                    Debug.Log("<color=red>MG_HexRiverLibrary</color>" + item.Key + " != " + item.Value.Count + " <color=red>(ERROR) Должно быть </color>" + allDirections.Length, this);
                }
            }
            itemsDictionary.Clear();
        }
        #endregion Личные методы

#if UNITY_EDITOR
        [Button]
        private void FindAndFillItemList()
        {
            _items = new List<MG_HexRiverType>(); // Инициализируем список

            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:MG_HexRiverType"); // Находим все ScriptableObject'ы данного типа

            foreach (var guid in guids)
            {
                string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                MG_HexRiverType riverType = UnityEditor.AssetDatabase.LoadAssetAtPath<MG_HexRiverType>(assetPath);

                if (riverType && riverType.LiquidType == _liquidType) // Проверяем соответствие LiquidType
                {
                    _items.Add(riverType); // Добавляем в список
                }
            }
        }
#endif
    }
}
