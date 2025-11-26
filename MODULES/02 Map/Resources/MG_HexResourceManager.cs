/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexResourceManager.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Менеджер ресурсов
//			    
/////////////////////////////////////////////////////////////////////////////////

using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.GameManager;

namespace MG_HexGameTBS
{
    public enum ResourceCategory { NotSet, EnergyCredits, Coal, Gas, Oil, NuclearSource, Food, PureWater, Alloys, Influence, Unity };//тип биома

    public class MG_HexResourceManager : MonoBehaviour
    {
        private static MG_HexResourceManager _instance;
        public static MG_HexResourceManager Instance { get => _instance; }

        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_GlobalHexMap _map;
        #endregion Поля: Необходимые модули/компоненты

        #region Методы UNITY
        void Awake()
        {
            _map = _map ?? MG_GameManager.GlobalHexMap;

            if (!_instance)
                _instance = this;
            else
                Debug.Log("<color=orange>MG_HexResourceManager Awake(): найдет лишний _instance класса MG_HexResourceManager.</color>");
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void CreateOrReplace(Vector2Int pos, MG_HexResourceSO type, int amount)
        {
            if (_map.IsValidCell(pos) == false)
                return;

            if (type != null)
            {
                new MG_HexResourceData(pos, type, amount);
                ///_map.RedrawResource(pos); //<---- Здесь не работает по нормальному, нужно внутри структуры это делать...
            }
            else
            {
                Remove(pos);
            }                
        }

        public void CreateOrReplace(Vector2Int pos, MG_HexResourceSO type)
        {
            if (_map.IsValidCell(pos) == false)
                return;

            if (type != null)
            {
                CreateOrReplace(pos, type, type.DefaultInitialAmount);
            }
            else
            {
                Remove(pos);
            }
        }

        public void Remove(Vector2Int pos)
        {
            if (_map.IsValidCell(pos) == false)
                return;

            if (MG_GameManager.GlobalHexMap.HasAnyResources(pos))
            {
                MG_GameManager.GlobalHexMap.Resources_UNSAFE[pos].SetType(null);
            }
        }

        public void Clear()
        {
            MG_GameManager.GlobalHexMap.ClearAllResources();
        }

        public bool HasAnyResource(Vector2Int pos)
        {
            return MG_GameManager.GlobalHexMap.HasAnyResources(pos);
        }
        #endregion Публичные методы
    }
}