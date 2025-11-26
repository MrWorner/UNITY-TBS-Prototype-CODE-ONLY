/////////////////////////////////////////////////////////////////////////////////
//
//	MG_FactionType.cs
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
    [CreateAssetMenu(fileName = "Faction_", menuName = "--->MG_Hex/MG_FactionType", order = 51)]
    public class MG_FactionType : ScriptableObject
    {
        #region Поля
        [BoxGroup("ID объекта должен быть уникальным"), Required(InfoMessageType.Error), SerializeField] private string id;
        [BoxGroup("Наименование"), SerializeField] private string factionName = "noname";
        [BoxGroup("Описание"), SerializeField] private string description;
        [BoxGroup("Количество ресурсов"), SerializeField] private int amount;
        
        [BoxGroup("Запрещенный тип биома"), SerializeField] private List<Biome> _preferedBiomeTypes = new List<Biome> { Biome.Forest, Biome.Savanna, Biome.Jungle, Biome.Grassland };

        [BoxGroup("Тип клетки"), SerializeField] private MG_HexCellType cellType;
        [BoxGroup("СЛОЙ 1: Варианты грунта"), Required(InfoMessageType.Error), SerializeField] private List<Tile> _groundVariants;
        [BoxGroup("СЛОЙ 2: Варианты объектов на грунте"), Required(InfoMessageType.Error), SerializeField] private List<Tile> _objectVariants;
        #endregion Поля

        #region Свойства
        public string Id { get => id; }
        public string FactionName { get => factionName; set => factionName = value; }
        public string Description { get => description; set => description = value; }
        public MG_HexCellType CellType { get => cellType; set => cellType = value; }
        public IReadOnlyList<Tile> GroundVariants { get => _groundVariants; }
        public IReadOnlyList<Tile> ObjectVariants { get => _objectVariants; }
        public List<Biome> PreferedBiomeTypes { get => _preferedBiomeTypes; }
        public int Amount { get => amount;}
        #endregion Свойства
    }
}
