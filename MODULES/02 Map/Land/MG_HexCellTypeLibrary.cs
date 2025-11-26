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
    public class MG_HexCellTypeLibrary : MG_LibraryCore<MG_HexCellType>
    {
        private static List<MG_HexCellTypeLibrary> _instances = new List<MG_HexCellTypeLibrary>();

        [PropertyOrder(-1), BoxGroup("Тип биома"), Required(InfoMessageType.Error), SerializeField] private Biome _biome = Biome.NotSet;
        public Biome Biome { get => _biome; }

        #region Методы UNITY
        private void Awake()
        {
            if (_biome == Biome.NotSet)
            {
                Debug.Log("<color=red>MG_HexCellTypeLibrary Awake(): MG_HexCellTypeLibrary _biome=</color> " + _biome, this);
            }
            else
            {
                foreach (var instance in _instances)
                {
                    if (instance._biome == _biome)
                    {
                        Debug.Log("<color=red>MG_HexCellTypeLibrary Awake(): найден лишний MG_HexCellTypeLibrary c одинаковым _biome=</color> " + _biome, this);
                    }
                }
            }

            _instances.Add(this);

            if (_items.Count == 0)
                Debug.Log("<color=red>MG_HexCellTypeLibrary Awake(): '_items' пуст! Должен быть заполнен всеми возможными вариантами</color> _biome= " + _biome, this);

            foreach (var item in _items)
            {
                if (item.BiomeType != _biome)
                {
                    Debug.Log("<color=red>MG_HexCellTypeLibrary Awake(): 'item.BiomeType != _biome'</color> '" + item.Id + "' " + item.BiomeType + " VS " + _biome + " (Library)", this);
                }
            }

        }

        public static MG_HexCellType GetCellTypeById(string id)
        {
            foreach (Biome biome in Enum.GetValues(typeof(Biome)))
            {
                if (biome == Biome.NotSet)
                {
                    continue;
                }

                MG_HexCellTypeLibrary library = GetLibrary(biome);

                if (!library)
                {
                    ///Debug.Log("<color=red>MG_HexCellTypeLibrary GetCellTypeById(): Library not found!</color> =" + biome);
                    continue;
                }

                if (library.Items.Any() == false)
                {
                    Debug.Log("<color=red>MG_HexCellTypeLibrary GetCellTypeById(): Library is empty!</color> =" + biome, library);
                    continue;
                }

                foreach (var item in library.Items)
                {
                    if (item.Id == id)
                    {
                        return item;
                    }
                }
            }

            Debug.Log("<color=red>MG_HexCellTypeLibrary GetCellTypeByParameters(): item not found!</color> =" + id);
            return GetCellTypeByParameters(Terrain.Field, Feature.None, Biome.Forest);
        }

        public static MG_HexCellType GetCellTypeByParameters(Terrain terrain, Feature feature, Biome biome)
        {
            MG_HexCellTypeLibrary library = GetLibrary(biome);

            if (!library)
            {
                Debug.Log("<color=red>MG_HexCellTypeLibrary GetCellTypeByParameters(): Library not found!</color> =" + biome);
                return null;
            }

            if (library.Items.Any() == false)
            {
                Debug.Log("<color=red>MG_HexCellTypeLibrary GetCellTypeByParameters(): Library is empty!</color> =" + biome, library);
                return null;
            }

            foreach (var item in library.Items)
            {
                if (item.Terrain == terrain && item.Feature == feature)
                {
                    return item;
                }
            }

            Debug.Log("<color=red>MG_HexCellTypeLibrary GetCellTypeByParameters(): item not found!</color> =" + biome + " | " + terrain + " | " + feature, library);
            return library.Items[0];
        }
        #endregion Методы UNITY

        #region Публичные STATIC методы
        public static MG_HexCellType FindAndGetElement(string id)
        {
            foreach (var library in _instances)
            {
                foreach (var item in library._items)
                {
                    if (item.Id == id)
                    {
                        return item;
                    }
                }

            }

            Debug.Log("<color=red>static MG_HexCellTypeLibrary FindAndGetElement(): not found! </color> " + id);

            return null;
        }
        public static MG_HexCellType GetElement(string id, MG_HexCellType cellType)
        {
            foreach (var library in _instances)
            {
                if (library._biome == cellType.BiomeType)
                {
                    return library.GetElement(id);
                }
            }

            Debug.Log("<color=red>static MG_HexCellTypeLibrary GetElement(): Library not found! </color> " + cellType.BiomeType + " | " + id);

            return null;
        }

        public static MG_HexCellTypeLibrary GetLibrary(Biome biome)
        {
            foreach (var instance in _instances)
            {
                if (instance._biome == biome)
                {
                    return instance;
                }
            }

            return null;
        }


        public static MG_HexCellType[] GetAllItems()
        {
            List<MG_HexCellType> allItems = new List<MG_HexCellType>();

            Biome[] biomes = (Biome[])Enum.GetValues(typeof(Biome));

            foreach (var biome in biomes)
            {
                foreach (var instance in _instances)
                {
                    if (instance._biome == biome)
                    {
                        foreach (var item in instance._items)
                        {
                            allItems.Add(item);
                        }
                    }
                }
            }

            return allItems.ToArray();
        }
        #endregion Публичные STATIC методы

        public MG_HexCellType GetElement(string id)
        {
            MG_HexCellType result = null;
            if (_items.Any())
            {
                result = _items.FirstOrDefault(s => s.Id == id);
                return result;
            }
            return result;
        }

        public MG_HexCellType GetElementByIndex(int index)
        {
            if (Size() > index)
            {
                return _items[index];
            }

            return null;
        }

#if UNITY_EDITOR
        [Button]
        private void FindAndFillItemList()
        {
            _items = new List<MG_HexCellType>(); // Инициализируем список

            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:MG_HexCellType"); // Находим все ScriptableObject'ы данного типа

            foreach (var guid in guids)
            {
                string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                MG_HexCellType cellType = UnityEditor.AssetDatabase.LoadAssetAtPath<MG_HexCellType>(assetPath);

                if (cellType && cellType.BiomeType == _biome) // Проверяем соответствие _biome
                {
                    _items.Add(cellType); // Добавляем в список
                }
            }
        }

#endif
    }
}
