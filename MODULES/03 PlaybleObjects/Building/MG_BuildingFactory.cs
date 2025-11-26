using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.LineOfSight;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.PlaybleObjects;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.Building
{
    public class MG_BuildingFactory : MonoBehaviour
    {
        private static MG_BuildingFactory instance;

        #region Поля: Необходимые модули
        [PropertyOrder(-2), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] MG_GlobalHexMap _map;
        [PropertyOrder(-2), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] MG_LineOfSight _lineOfSight;
        [PropertyOrder(-2), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] GameObject _hexBuilding_BASE;
        //[PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] MG_HexCellType _HexCellTypeForReplace;
        #endregion Поля: Необходимые модули

        #region Поля
        [SerializeField] private List<MG_Building> _buildings;
        #endregion Поля

        #region Свойства
        public IReadOnlyList<MG_Building> Buildings { get => _buildings; }
        public static MG_BuildingFactory Instance { get => instance; }
        #endregion Свойства

        #region Методы UNITY
        void Awake()
        {
            _map = _map ?? MG_GameManager.GlobalHexMap;
            _lineOfSight = _lineOfSight ?? MG_GameManager.LineOfSight;

            if (!instance)
                instance = this;
            else
                Debug.Log("<color=orange>MG_SettlementBuilder Awake(): найдет лишний _instance класса MG_SettlementBuilder.</color>");

            //if (_HexCellTypeForReplace == null) Debug.Log("<color=red>MG_BuildingFactory Awake(): объект '_HexCellTypeForReplace' не прикреплен!</color>", this);
        }
        #endregion Методы UNITY


        #region Публичные методы
        public MG_Building Create(Vector2Int cell, MG_Faction side, MG_BuildingTypeSO type, GeneratedNameData nameData = null)
        {
            if (_map.HasBuildingOnCell(cell) == false)
            {
                GameObject obj = Instantiate(_hexBuilding_BASE);
                MG_Building building = obj.GetComponent<MG_Building>();
                ///building.Init(cell, side, type, nameData);
                _buildings.Add(building);
                return building;
            }
            else
            {
                Debug.Log("<color=red>MG_BuildingFactory Create():</color> объект не был создан!", this);
                return null;
            }
        }

        /**
        public void Remove(Vector2Int cell)
        {

            MG_Settlement settlement = cell.Settlement;
            if (settlement != null)
            {
                cell.SetSettlement(null);
                _settlements.Remove(settlement);

                IReadOnlyCollection<MG_HexCell> territoryCells = settlement.CellsUnderControl;
                if (territoryCells.Any())
                {
                    foreach (var cellN in territoryCells.ToArray())
                    {
                        Debug.Log("MG_SettlementBuilder Remove(): Removing under control cell =" + cellN.Pos);
                        cellN.SetOwner(null);
                    }
                }

                _lineOfSight.RemoveStaticFOV(cell, settlement);
                Destroy(settlement.gameObject);
            }
        }
        **/
        #endregion Публичные методы
    }
}
