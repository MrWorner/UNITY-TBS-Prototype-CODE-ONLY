/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexResourceSO.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Тип ресурса	    				
//			    
/////////////////////////////////////////////////////////////////////////////////


using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using MG_HexGameTBS.Map;

namespace MG_HexGameTBS
{
    [CreateAssetMenu(fileName = "hexResourceSO_", menuName = "--->MG_Hex/MG_HexResourceSO", order = 51)]
    public class MG_HexResourceSO : ScriptableObject
    {
        #region Поля
        [BoxGroup("Settings"), Required(InfoMessageType.Error), SerializeField] private string id;
        [BoxGroup("Settings"), Required(InfoMessageType.Error), SerializeField] private MG_ResourceTypeSO resourceTypeSO;
        [BoxGroup("Settings"), SerializeField] private int defaultInitialAmount = 100;
        [BoxGroup("Settings"), SerializeField] private List<Map.Terrain> _preferedGroundTypes = new List<Map.Terrain> { Map.Terrain.Field, Map.Terrain.Hills };
        [BoxGroup("Settings"), SerializeField] private List<Biome> _preferedBiomeTypes = new List<Biome> { Biome.Forest, Biome.Savanna, Biome.Jungle, Biome.Grassland };
        [BoxGroup("Settings"), Required(InfoMessageType.Error), SerializeField] private Tile _groundVariant;
        [BoxGroup("Settings"), Required(InfoMessageType.Error), SerializeField] private Tile _objectVariant;
        #endregion Поля

        #region Свойства
        public string Id { get => id; }
        public List<Map.Terrain> PreferedGroundTypes { get => _preferedGroundTypes; }
        public List<Biome> PreferedBiomeTypes { get => _preferedBiomeTypes; }
        public int DefaultInitialAmount { get => defaultInitialAmount; }
        public Tile GroundVariant { get => _groundVariant; }
        public Tile ObjectVariant { get => _objectVariant; }
        public MG_ResourceTypeSO ResourceTypeSO { get => resourceTypeSO; }
        #endregion Свойстваs
    }
}
