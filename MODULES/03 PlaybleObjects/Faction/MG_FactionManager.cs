/////////////////////////////////////////////////////////////////////////////////
//
//	MG_FactionManager.cs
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
    public enum FactionCategory { NotSet, EnergyCredits, Coal, Gas, Oil, NuclearSource, Food, PureWater, Alloys, Influence, Unity };//тип биома

    public class MG_FactionManager : MonoBehaviour
    {
        private static MG_FactionManager _instance;
        public static MG_FactionManager Instance { get => _instance; }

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
                Debug.Log("<color=orange>MG_FactionManager Awake(): найдет лишний _instance класса MG_FactionManager.</color>");
        }
        #endregion Методы UNITY

        #region Публичные методы
        /**
        public void CreateOrReplace(Vector2Int pos, MG_FactionType type, int amount)
        {
            if (_finalMap.IsValidCell(pos) == false)
                return;

            if (type != null)
            {
                new MG_FactionData(pos, type, amount);
            }
            else
            {
                Remove(pos);
            }                
        }

        public void CreateOrReplace(Vector2Int pos, MG_FactionType type)
        {
            if (_finalMap.IsValidCell(pos) == false)
                return;

            if (type != null)
            {
                CreateOrReplace(pos, type, type.Amount);
            }
            else
            {
                Remove(pos);
            }
        }

        public void Remove(Vector2Int pos)
        {
            if (_finalMap.IsValidCell(pos) == false)
                return;

            if (MG_GameManager.GlobalHexMap.HasAnyFactions(pos))
            {
                MG_GameManager.GlobalHexMap.Factions_UNSAFE[pos].SetType(null);
            }
        }

        public void Clear()
        {
            Debug.Log("<color=orange>Deleting Factions... Total deleted Factions: </color>" + MG_GameManager.GlobalHexMap.Factions_UNSAFE.Count);
            if (MG_GameManager.GlobalHexMap.Factions_UNSAFE.Any())
            {
                foreach (var Faction in MG_GameManager.GlobalHexMap.Factions_UNSAFE.Values.ToArray())
                {
                    Faction.SetType(null);
                }
            }
        }

        public bool HasAnyFaction(Vector2Int pos)
        {
            return MG_GameManager.GlobalHexMap.HasAnyFactions(pos);
        }
        **/
        #endregion Публичные методы
    }
}