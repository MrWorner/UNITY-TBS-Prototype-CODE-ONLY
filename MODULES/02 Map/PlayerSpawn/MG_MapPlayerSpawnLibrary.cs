using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityRandom = UnityEngine.Random;

namespace MG_HexGameTBS
{
	public class MG_MapPlayerSpawnLibrary : MonoBehaviour
	{
		private static MG_MapPlayerSpawnLibrary _instance;

        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tile _playerSpawnTile;

        public static MG_MapPlayerSpawnLibrary Instance { get => _instance;  }
        public Tile PlayerSpawnTile { get => _playerSpawnTile; }

        #region Методы UNITY
        private void Awake()
        {
            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_MapPlayerSpawnLibrary Awake(): найден лишний MG_MapPlayerSpawnLibrary!</color>");

        }
        #endregion Методы UNITY
    }
}