/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexRiverBetweenCellsLibrary.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Библиотека продвинутых рек
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.Library;
using MG_HexGameTBS.River;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MG_HexGameTBS.RiverBetweenCells
{
    public class MG_HexRiverBetweenCellsLibrary : MG_LibraryCore<MG_HexRiverBetweenCellsType>
    {
        private static List<MG_HexRiverBetweenCellsLibrary> _instances = new List<MG_HexRiverBetweenCellsLibrary>();

        [PropertyOrder(-1), BoxGroup("Тип жидкости"), Required(InfoMessageType.Error), SerializeField] private LiquidType _liquidType = LiquidType.None;
        public LiquidType LiquidType { get => _liquidType; }

        #region Поля: необходимые для заполнения
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_HexRiverBetweenCellsType _emptyRiverType;
        //[PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_HexRiverBetweenCellsType _circleRiverType;
        #endregion Поля: необходимые для заполнения

        #region Методы UNITY
        private void Awake()
        {
            if (_liquidType == LiquidType.None)
            {
                Debug.Log("<color=red>MG_HexRiverBetweenCellsLibrary Awake(): MG_HexRiverBetweenCellsLibrary _liquidType=</color> " + _liquidType, this);
            }
            else
            {
                foreach (var instance in _instances)
                {
                    if (instance._liquidType == _liquidType)
                    {
                        Debug.Log("<color=red>MG_HexRiverBetweenCellsLibrary Awake(): найден лишний MG_HexRiverBetweenCellsLibrary c одинаковым _liquidType=</color> " + _liquidType, this);
                    }
                }
            }

            _instances.Add(this);

            if (_items.Count == 0)
                Debug.Log("<color=red>MG_HexRiverBetweenCellsLibrary Awake(): '_items' пуст! Должен быть заполнен всеми возможными вариантами</color>", this);
            else if (_items.Count != 64)
                Debug.Log("<color=red>MG_HexRiverBetweenCellsLibrary Awake(): '_items' заполнен не до конца! (Должен включать: Empty RiverBuilder)</color>", this);

            foreach (var item in _items)
            {
                if (item.LiquidType != _liquidType)
                {
                    Debug.Log("<color=red>MG_HexRiverBetweenCellsLibrary Awake(): 'item.LiquidType != _liquidType'</color> '" + item.Id + "' " + item.LiquidType + " VS " + _liquidType + " (Library)", this);
                }
            }

            if (_emptyRiverType == null) Debug.Log("<color=red>MG_HexRiverBetweenCellsLibrary Awake(): '_emptyRiverType' не задан!</color>", this);

        }
        #endregion Методы UNITY

        #region Публичные STATIC методы
        public static MG_HexRiverBetweenCellsType GetRiverTypeById(string id)
        {
            foreach (var library in _instances)
            {
                var result = library.GetElement(id);
                if (result)
                {
                    return result;
                }
            }

            Debug.Log("<color=red>static MG_HexRiverBetweenCellsLibrary GetRiverTypeById(): Library not found! id= </color> " + id);

            return null;
        }

        public static MG_HexRiverBetweenCellsType GetRiverType(RiverBetweenCellsDirection riverDirection, LiquidType liquidType)
        {
            foreach (var library in _instances)
            {
                if (library._liquidType == liquidType)
                {
                    return library.GetRiver(riverDirection);
                }
            }

            Debug.Log("<color=red>static MG_HexRiverBetweenCellsLibrary GetRiverType(): Library not found! </color> " + liquidType + " | " + riverDirection);

            return null;
        }

        public static MG_HexRiverBetweenCellsType GetElement(string id, LiquidType liquidType)
        {
            foreach (var library in _instances)
            {
                if (library._liquidType == liquidType)
                {
                    return library.GetElement(id);
                }
            }

            Debug.Log("<color=red>static MG_HexRiverBetweenCellsLibrary GetElement(): Library not found! </color> " + liquidType + " | " + id);

            return null;
        }

        public static MG_HexRiverBetweenCellsLibrary GetLibraryByType(LiquidType liquidType)
        {
            foreach (var library in _instances)
            {
                if (library._liquidType == liquidType)
                {
                    return library;
                }
            }

            Debug.Log("<color=red>static MG_HexRiverBetweenCellsLibrary GetLibraryByType(): Library not found! </color> " + liquidType);

            return null;
        }
        #endregion Публичные STATIC методы

        #region Публичные методы
        public MG_HexRiverBetweenCellsType GetRiver(RiverBetweenCellsDirection riverDirection)
        {
            foreach (var riverType in _items)
            {
                RiverBetweenCellsDirection arrowDirN = riverType.Direction;
                if (arrowDirN.Equals(riverDirection))
                    return riverType;
            }
            Debug.Log("<color=red>MG_HexRiverBetweenCellsLibrary arrowDirection(): ВНИМАНИЕ ОШИБКА, в библиотеке не найден scriptableObject реки! Разработчик не настроил все scriptableObject для</color> riverDirection=" + riverDirection, this);
            return _emptyRiverType;
        }

        public MG_HexRiverBetweenCellsType GetElement(string id)
        {
            MG_HexRiverBetweenCellsType result = null;
            if (_items.Any())
            {
                result = _items.FirstOrDefault(s => s.Id == id);
                return result;
            }
            return result;
        }

        public MG_HexRiverBetweenCellsType GetElementByIndex(int index)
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
            Dictionary<LiquidType, HashSet<RiverBetweenCellsDirection>> itemsDictionary = new Dictionary<LiquidType, HashSet<RiverBetweenCellsDirection>>();
            RiverBetweenCellsDirection[] allDirections = Enum.GetValues(typeof(RiverBetweenCellsDirection)).Cast<RiverBetweenCellsDirection>().ToArray();

            foreach (var item in _items)
            {
                LiquidType liquidType = item.LiquidType;
                RiverBetweenCellsDirection riverDirection = item.Direction;

                if (itemsDictionary.ContainsKey(liquidType) == false)
                {
                    itemsDictionary.Add(liquidType, new HashSet<RiverBetweenCellsDirection>());
                }

                itemsDictionary[liquidType].Add(riverDirection);
            }

            foreach (var item in itemsDictionary)
            {
                if (item.Value.Count == allDirections.Length)
                {
                    Debug.Log("<color=green>MG_HexRiverBetweenCellsLibrary</color>" + item.Key + " = " + item.Value.Count, this);
                }
                else
                {
                    Debug.Log("<color=red>MG_HexRiverBetweenCellsLibrary</color>" + item.Key + " != " + item.Value.Count + " <color=red>(ERROR) Должно быть </color>" + allDirections.Length, this);
                }
            }
            itemsDictionary.Clear();
        }
        #endregion Личные методы

#if UNITY_EDITOR
        [Button]
        private void FindAndFillItemList()
        {
            _items = new List<MG_HexRiverBetweenCellsType>(); // Инициализируем список

            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:MG_HexRiverBetweenCellsType"); // Находим все ScriptableObject'ы данного типа

            foreach (var guid in guids)
            {
                string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                MG_HexRiverBetweenCellsType riverBetweenCellsType = UnityEditor.AssetDatabase.LoadAssetAtPath<MG_HexRiverBetweenCellsType>(assetPath);

                if (riverBetweenCellsType && riverBetweenCellsType.LiquidType == _liquidType) // Проверяем соответствие LiquidType
                {
                    _items.Add(riverBetweenCellsType); // Добавляем в список
                }
            }
        }
#endif
    }
}
