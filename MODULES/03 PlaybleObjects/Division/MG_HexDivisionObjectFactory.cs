using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.UI;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.PlaybleObjects
{
    public class MG_HexDivisionObjectFactory : MonoBehaviour
    {
        private static MG_HexDivisionObjectFactory _instance;
        public Action<MG_HexDivision> OnNewUnitCreated;

        #region Личные поля: необходимые модули        
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_GlobalHexMap _map;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] WN_BattleScreenController _WN_BattleScreenController;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] GameObject _divisionPrefab_New;
        #endregion Личные поля: необходимые модули

        #region Методы UNITY
        private void Awake()
        {
            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_HexDivisionObjectFactory Awake(): найден лишний _instance!</color>", this);

            _map = _map ?? MG_GameManager.GlobalHexMap;
            _WN_BattleScreenController = _WN_BattleScreenController ?? MG_GameManager.WN_BattleScreenController;

            if (_divisionPrefab_New == null) Debug.Log("<color=red>MG_HexDivisionObjectFactory Awake(): '_divisionPrefab_New' не задан!</color>", this);
        }
        #endregion Методы UNITY

        #region Публичные методы

        /// <summary>
        /// Создает новую дивизию с обновленной логикой проверки.
        /// </summary>
        public MG_HexDivision Create_New(MG_HexCellData cell, MG_HexDivisionTypeSO type, MG_Faction side)
        {
            // ИЗМЕНЕНО: Обновленная логика проверки

            // Проверка №1: Можно ли разместить дивизию данного ТИПА на клетке.
            // Этот метод проверяет, нет ли уже на клетке дивизии такого же типа.
            if (!_map.CanPlaceUnit(cell.pos, type))
            {
                Debug.Log($"<color=orange>MG_HexDivisionObjectFactory Create_New():</color> объект не был создан! Клетка уже занята дивизией типа '{type.HexDivisionType}'.");
                return null;
            }

            // Проверка №2: Если на клетке уже есть дивизии, проверяем, принадлежат ли они той же фракции.
            // Это не позволяет размещать на одной клетке дивизии враждующих сторон.
            if (_map.IsCellOccupied(cell.pos))
            {
                MG_Faction existingSide = _map.GetOccupyingUnitsSide(cell.pos);
                if (existingSide != null && existingSide != side)
                {
                    Debug.Log($"<color=red>MG_HexDivisionObjectFactory Create_New():</color> объект не был создан! Клетка занята вражеской дивизией.");
                    return null;
                }
            }

            // Все проверки пройдены, создаем дивизию.
            GameObject divisionObj = Instantiate(_divisionPrefab_New, new Vector3(0, 0, 0), Quaternion.identity);
            MG_HexDivision newUnit = divisionObj.GetComponent<MG_HexDivision>();

            if (newUnit == null) Debug.Log("<color=red>MG_HexDivisionObjectFactory Create_New(): 'newUnit' не задан!</color>", this);
            if (type == null) Debug.Log("<color=red>MG_HexDivisionObjectFactory Create_New(): 'type' не задан!</color>", this);
            if (side == null) Debug.Log("<color=red>MG_HexDivisionObjectFactory Create_New(): 'side' не задан!</color>", this);

            newUnit.Init(cell, type, side);

            OnNewUnitCreated?.Invoke(newUnit);
            return newUnit;
        }

        public MG_HexDivision Create_New(Vector2Int cellPos, MG_HexDivisionTypeSO type, MG_Faction side)
        {
            return Create_New(_map.GetCellData(cellPos), type, side);
        }
        #endregion Публичные методы
    }
}