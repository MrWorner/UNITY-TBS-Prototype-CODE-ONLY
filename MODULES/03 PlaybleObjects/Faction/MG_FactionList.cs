/////////////////////////////////////////////////////////////////////////////////
//
//	MG_FactionList.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Лист игроков	    				
//
/////////////////////////////////////////////////////////////////////////////////

using MG_HexGameTBS.PlaybleObjects;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MG_HexGameTBS.PlaybleObjects
{
    public class MG_FactionList : MonoBehaviour
    {
        ///private static MG_FactionList _instance;

        //#region Поля: необходимые модули
        //#endregion Поля: необходимые модули

        #region Поля
        [InfoBox("Должно быть заполнено перед стартом игры!", InfoMessageType.Warning), SerializeField] private List<MG_Faction> _players;
        #endregion Поля

        #region Свойства
        ///public static IReadOnlyList<MG_Faction> Players { get => _instance._players; }
        public IReadOnlyList<MG_Faction> Players { get => _players; }
        #endregion 

        #region Методы UNITY
        private void Awake()
        {
            /*
            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_FactionList Awake(): найден лишний MG_FactionList!</color>");
            */
            if (!_players.Any()) Debug.Log("<color=red>MG_FactionList Awake(): _players пуст!</color>");
        }
        #endregion Методы UNITY
    }
}
