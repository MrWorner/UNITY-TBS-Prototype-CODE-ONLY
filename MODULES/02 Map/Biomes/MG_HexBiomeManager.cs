using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Terrain = MG_HexGameTBS.Map.Terrain;
using UnityRandom = UnityEngine.Random;

namespace NW_GlobalMap
{
	public class MG_HexBiomeManager : MonoBehaviour
	{
		private static MG_HexBiomeManager _instance;
		public static MG_HexBiomeManager Instance { get => _instance; }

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
				Debug.Log("<color=orange>MG_HexBiomeManager Awake(): найдет лишний _instance класса MG_HexBiomeManager.</color>");


		}
		#endregion Методы UNITY

		#region Публичные методы
		public void SwitchBiome(Vector2Int pos, Biome newBiome)
        {
			if (_map.IsValidCell(pos))
			{
				MG_HexCellType OldCellType = _map.GetCellType(pos);
				Biome oldBiome = OldCellType.BiomeType;

                if (newBiome == oldBiome)
                {
					return;
                }

				Terrain terrain = OldCellType.Terrain;
				Feature feature = OldCellType.Feature;
				

				MG_HexCellType NewCellType = MG_HexCellTypeLibrary.GetCellTypeByParameters(terrain, feature, newBiome);

				_map.SetCellType(pos, NewCellType);
			}
		}

		#endregion Публичные методы
	}
}