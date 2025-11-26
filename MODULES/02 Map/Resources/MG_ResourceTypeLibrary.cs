using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using MG_Base.Library; // Убедитесь, что это правильное пространство имен для MG_LibraryCore

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace MG_HexGameTBS
{
    /// <summary>
    /// Библиотека для хранения всех ScriptableObject'ов типа MG_ResourceTypeSO.
    /// Является компонентом-синглтоном на сцене.
    /// Позволяет получать доступ к ресурсам по различным критериям.
    /// </summary>
    public class MG_ResourceTypeLibrary : MG_LibraryCore<MG_ResourceTypeSO>
    {
        private static MG_ResourceTypeLibrary _instance;
        public static MG_ResourceTypeLibrary Instance { get => _instance; }

        // Словарь для быстрого доступа по Enum. Инициализируется один раз.
        private Dictionary<ResourceTypeEnum, MG_ResourceTypeSO> _enumDictionary;
        private bool _isInitialized = false;

        #region Методы UNITY
        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Debug.Log("<color=red>MG_ResourceTypeLibrary Awake(): найден лишний экземпляр MG_ResourceTypeLibrary!</color>");
                Destroy(this.gameObject);
                return;
            }
            _instance = this;

            if (_items.Count == 0)
                Debug.LogWarning("<color=orange>MG_ResourceTypeLibrary Awake(): список '_items' пуст! Заполните его в инспекторе или используйте кнопку 'Find and Fill List'.</color>");
        }
        #endregion

        /// <summary>
        /// Инициализирует внутренний словарь для быстрого поиска по Enum.
        /// </summary>
        private void Initialize()
        {
            if (_isInitialized) return;

            // Создаем словарь, где ключ - это Enum, а значение - сам объект SO.
            // Where(rt => rt != null) - защита от пустых элементов в списке.
            _enumDictionary = _items.Where(rt => rt != null).ToDictionary(rt => rt.ResourceTypeEnum, rt => rt);
            _isInitialized = true;
        }

        /// <summary>
        /// Получает MG_ResourceTypeSO по его уникальному строковому ID.
        /// </summary>
        /// <param name="id">Строковый ID ресурса.</param>
        /// <returns>Найденный MG_ResourceTypeSO или null, если не найден.</returns>
        public MG_ResourceTypeSO GetById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            return _items.FirstOrDefault(r => r != null && r.Id == id);
        }

        /// <summary>
        /// Получает MG_ResourceTypeSO по его имени (resourceName).
        /// </summary>
        /// <param name="name">Имя ресурса для поиска (регистр не учитывается).</param>
        /// <returns>Найденный MG_ResourceTypeSO или null, если не найден.</returns>
        public MG_ResourceTypeSO GetByName(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            return _items.FirstOrDefault(r => r != null && r.ResourceName.Equals(name, System.StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Получает MG_ResourceTypeSO по его перечислению (enum). Это самый быстрый способ.
        /// </summary>
        /// <param name="typeEnum">Enum-тип ресурса.</param>
        /// <returns>Найденный MG_ResourceTypeSO или null, если не найден.</returns>
        public MG_ResourceTypeSO GetByEnum(ResourceTypeEnum typeEnum)
        {
            if (!_isInitialized)
            {
                Initialize();
            }

            _enumDictionary.TryGetValue(typeEnum, out MG_ResourceTypeSO resource);
            return resource;
        }

        /// <summary>
        /// Возвращает полный список всех ресурсов только для чтения.
        /// </summary>
        public IReadOnlyList<MG_ResourceTypeSO> GetAllResources()
        {
            return _items.AsReadOnly();
        }

        #region Editor Tools
#if UNITY_EDITOR
        [Button("Find and Fill List", ButtonSizes.Large)]
        [GUIColor(0.2f, 0.8f, 0.2f)]
        private void FindAndFillListInEditor()
        {
            Undo.RecordObject(this, "Find and Fill Resource Types");
            _items.Clear();

            string[] guids = AssetDatabase.FindAssets("t:MG_ResourceTypeSO");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                MG_ResourceTypeSO resource = AssetDatabase.LoadAssetAtPath<MG_ResourceTypeSO>(path);
                if (resource != null && !_items.Contains(resource))
                {
                    _items.Add(resource);
                }
            }

            _items = _items.OrderBy(r => r.name).ToList();

            EditorUtility.SetDirty(this);
            Debug.Log($"Найдено и добавлено {_items.Count} типов ресурсов в библиотеку.");

            _isInitialized = false; // Сбросить, чтобы словарь пересоздался
        }
#endif
        #endregion
    }
}

