/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexArrowLibrary.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Библиотека стрелок
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.Library;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.HexArrow
{
    public class MG_HexArrowLibrary : MG_LibraryCore<MG_HexArrow>
    {
        private static MG_HexArrowLibrary _instance;

        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_HexArrow emptyArrowType;
        [PropertyOrder(-2), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_HexArrow targetArrowType;
        #endregion Поля: Необходимые модули/компоненты

        #region Свойства
        public MG_HexArrow TargetArrowType { get => targetArrowType; }
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_HexArrowLibrary Awake(): найден лишний MG_HexArrowLibrary!</color>");

            if (_items.Count == 0)
                Debug.Log("<color=red>MG_HexArrowLibrary Awake(): '_items' пуст! Должен быть заполнен всеми возможными вариантами</color>");
            else if (_items.Count != 32)
                Debug.Log("<color=red>MG_HexArrowLibrary Awake(): '_items' заполнен не до конца! (+ должен включать Empty arrow, Target arrow)</color>");

            if (emptyArrowType == null) Debug.Log("<color=red>MG_HexArrowLibrary Awake(): 'emptyArrowType' не задан!</color>");
            if (targetArrowType == null) Debug.Log("<color=red>MG_HexArrowLibrary Awake(): 'targetArrowType' не задан!</color>");

        }
        #endregion Методы UNITY

        #region Публичные методы
        public MG_HexArrow GetItem(ArrowDirection arrowDirection)
        {
            foreach (var arrowType in _items)
            {
                ArrowDirection arrowDirN = arrowType.Id;
                if (arrowDirN.Equals(arrowDirection))
                    return arrowType;
            }
            Debug.Log("<color=red>MG_HexArrowLibrary arrowDirection(): ВНИМАНИЕ ОШИБКА, в библиотеке не найдена стрелка! Разработчик не настроил все scriptableObject для</color> arrowDirection=" + arrowDirection);
            return emptyArrowType;
        }
        #endregion Публичные методы
    }
}
