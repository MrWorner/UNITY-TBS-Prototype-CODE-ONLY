/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexRoadLibrary.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Библиотека дорог
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.Library;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MG_HexGameTBS.Road
{
    public class MG_HexRoadLibrary : MG_LibraryCore<MG_HexRoad>
    {
        private static List<MG_HexRoadLibrary> _instances = new List<MG_HexRoadLibrary>();

        [PropertyOrder(-1), BoxGroup("Тип жидкости"), Required(InfoMessageType.Error), SerializeField] private RoadCategory _roadType = RoadCategory.None;
        public RoadCategory RoadType { get => _roadType; }

        #region Поля: необходимые для заполнения
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_HexRoad _emptyRoadType;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_HexRoad _circleRoadType;
        #endregion Поля: необходимые для заполнения

        #region Методы UNITY
        private void Awake()
        {
            if (_roadType == RoadCategory.None)
            {
                Debug.Log("<color=red>MG_HexRoadLibrary Awake(): MG_HexRoadLibrary _roadCategory=</color> " + _roadType, this);
            }
            else
            {
                foreach (var instance in _instances)
                {
                    if (instance._roadType == _roadType)
                    {
                        Debug.Log("<color=red>MG_HexRoadLibrary Awake(): найден лишний MG_HexRoadLibrary c одинаковым _roadCategory=</color> " + _roadType, this);
                    }
                }
            }

            _instances.Add(this);

            if (_items.Count == 0)
                Debug.Log("<color=red>MG_HexRoadLibrary Awake(): '_items' пуст! Должен быть заполнен всеми возможными вариантами</color>", this);
            else if (_items.Count != 65)
                Debug.Log("<color=red>MG_HexRoadLibrary Awake(): '_items' заполнен не до конца! (Должен включать: Empty RoadBuilder, Cirlce road)</color>", this);

            foreach (var item in _items)
            {
                if (item.RoadCategory != _roadType)
                {
                    Debug.Log("<color=red>MG_HexRoadLibrary Awake(): 'item.RoadCategory != _roadCategory'</color> '" + item.Id + "' " + item.RoadCategory + " VS " + _roadType + " (Library)", this);
                }
            }

            if (_emptyRoadType == null) Debug.Log("<color=red>MG_HexRoadLibrary Awake(): '_emptyRoadType' не задан!</color>", this);

        }
        #endregion Методы UNITY

        /**
        public static MG_HexRoad GetEmptyRoad()
        {
            return _instance._emptyRoadType;
        }

        public static MG_HexRoad GetCircleRoad()
        {
            return _instance._circleRoadType;
        }
        **/

        #region Публичные STATIC методы
        public static MG_HexRoad GetRoadType(RoadDirection roadDirection, RoadCategory roadType)
        {
            foreach (var library in _instances)
            {
                if (library._roadType == roadType)
                {
                    return library.GetRoad(roadDirection);
                }
            }

            Debug.Log("<color=red>static MG_HexRoadLibrary GetRoadType(): Library not found! </color> " + roadType + " | " + roadDirection);

            return null;
        }

        public static MG_HexRoad GetElement(string id, RoadCategory roadType)
        {
            foreach (var library in _instances)
            {
                if (library._roadType == roadType)
                {
                    return library.GetElement(id);
                }
            }

            Debug.Log("<color=red>static MG_HexRoadLibrary GetElement(): Library not found! </color> " + roadType + " | " + id);

            return null;
        }

        public static MG_HexRoad GetRoadTypeById(string id)
        {
            foreach (var library in _instances)
            {
                var result = library.GetElement(id);
                if (result)
                {
                    return result;
                }
            }

            Debug.Log("<color=red>static MG_HexRoadLibrary GetRoadTypeById(): Library not found! id= </color> " + id);

            return null;
        }
        #endregion Публичные STATIC методы

        #region Публичные методы
        public MG_HexRoad GetRoad(RoadDirection roadDirection)
        {
            foreach (var roadType in _items)
            {
                RoadDirection arrowDirN = roadType.Direction;
                if (arrowDirN.Equals(roadDirection))
                    return roadType;
            }
            Debug.Log("<color=red>MG_HexRoadLibrary arrowDirection(): ВНИМАНИЕ ОШИБКА, в библиотеке не найден scriptableObject реки! Разработчик не настроил все scriptableObject для</color> roadDirection=" + roadDirection, this);
            return _emptyRoadType;
        }

        public MG_HexRoad GetElement(string id)
        {
            MG_HexRoad result = null;
            if (_items.Any())
            {
                result = _items.FirstOrDefault(s => s.Id == id);
                return result;
            }
            return result;
        }

        public MG_HexRoad GetElementByIndex(int index)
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
            Dictionary<RoadCategory, HashSet<RoadDirection>> itemsDictionary = new Dictionary<RoadCategory, HashSet<RoadDirection>>();
            RoadDirection[] allDirections = Enum.GetValues(typeof(RoadDirection)).Cast<RoadDirection>().ToArray();

            foreach (var item in _items)
            {
                RoadCategory roadType = item.RoadCategory;
                RoadDirection roadDirection = item.Direction;

                if (itemsDictionary.ContainsKey(roadType) == false)
                {
                    itemsDictionary.Add(roadType, new HashSet<RoadDirection>());
                }

                itemsDictionary[roadType].Add(roadDirection);
            }

            foreach (var item in itemsDictionary)
            {
                if (item.Value.Count == allDirections.Length)
                {
                    Debug.Log("<color=green>MG_HexRoadLibrary</color>" + item.Key + " = " + item.Value.Count, this);
                }
                else
                {
                    Debug.Log("<color=red>MG_HexRoadLibrary</color>" + item.Key + " != " + item.Value.Count + " <color=red>(ERROR) Должно быть </color>" + allDirections.Length, this);
                }
            }
            itemsDictionary.Clear();
        }
        #endregion Личные методы

#if UNITY_EDITOR

        [Button]
        private void FindAndFillItemList()
        {
            _items = new List<MG_HexRoad>(); // Инициализируем список

            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:MG_HexRoad"); // Находим все ScriptableObject'ы данного типа

            foreach (var guid in guids)
            {
                string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                MG_HexRoad roadType = UnityEditor.AssetDatabase.LoadAssetAtPath<MG_HexRoad>(assetPath);

                if (roadType && roadType.RoadCategory == _roadType) // Проверяем соответствие RoadCategory
                {
                    _items.Add(roadType); // Добавляем в список
                }
            }
        }
#endif
    }
}
