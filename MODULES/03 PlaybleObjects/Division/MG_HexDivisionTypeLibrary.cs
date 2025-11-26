// НАЗНАЧЕНИЕ: Хранилище и менеджер для всех типов дивизий (MG_HexDivisionTypeSO), обеспечивающее централизованный доступ к ним по ID или индексу.
// ОСНОВНЫЕ ЗАВИСИМОСТИ: MG_LibraryCore (базовый класс), MG_HexDivisionTypeSO (управляемый тип данных).
// ПРИМЕЧАНИЕ: Является синглтоном для глобального доступа к типам дивизий.
using MG_Base.Library;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MG_HexGameTBS.PlaybleObjects
{
    public class MG_HexDivisionTypeLibrary : MG_LibraryCore<MG_HexDivisionTypeSO>
    {
        private static MG_HexDivisionTypeLibrary _instance;
        public static MG_HexDivisionTypeLibrary Instance { get => _instance; }

        #region Методы UNITY
        private void Awake()
        {
            if (!_instance)
            {
                _instance = this;
                ColoredDebug.CLog(gameObject, "<color=green>MG_HexDivisionTypeLibrary:</color> Экземпляр инициализирован.", _ColoredDebug);
            }
            else
            {
                DebugUtils.LogInstanceAlreadyExists(this, _instance);
            }
        }
        #endregion Методы UNITY

        #region Публичные методы
        public MG_HexDivisionTypeSO GetElement(string id)
        {
            MG_HexDivisionTypeSO result = null;
            if (_items.Any())
            {
                result = _items.FirstOrDefault(s => s.Id == id);
                if (result == null)
                {
                    ColoredDebug.CLog(gameObject, "<color=orange>MG_HexDivisionTypeLibrary:</color> Элемент с ID <color=yellow>'{0}'</color> не найден.", _ColoredDebug, id);
                }
                return result;
            }
            return result;
        }

        public MG_HexDivisionTypeSO GetElementByIndex(int index)
        {
            if (Size() > index)
            {
                return _items[index];
            }

            return null;
        }
        #endregion Публичные методы
    }
}