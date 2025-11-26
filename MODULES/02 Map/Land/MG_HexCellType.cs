////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexCellType.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:   Тип хексагоновой клетки 				
//
/////////////////////////////////////////////////////////////////////////////////


using MG_HexGameTBS.GameManager;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

//СОЗДАН ПО ИСТОЧНИКУ: https://habr.com/ru/post/421523/#:~:text=Согласно%20документации%20Unity%2C%20ScriptableObject%20—%20это,не%20зависящих%20от%20экземпляров%20скриптов.&text=Если%20вам%20нужно%20повысить%20свои,изучите%20другие%20туториалы%20по%20Unity.

namespace MG_HexGameTBS.Map
{
    [CreateAssetMenu(fileName = "HCT_Biome_", menuName = "--->MG_Hex/MG_HexCellType", order = 51)]
    public class MG_HexCellType : ScriptableObject
    {
        #region Поля
        [BoxGroup("ID объекта должен быть уникальным"), Required(InfoMessageType.Error), SerializeField] private string _id;//айди
        [BoxGroup("Наименование"), SerializeField] private string _name = "noname";//наименование клетки
        [BoxGroup("Описание"), SerializeField] private string _description;//описание
        [BoxGroup("СЛОЙ 1: Варианты грунта"), Required(InfoMessageType.Error), SerializeField] private List<Tile> _groundVariants;//варианты земли
        [BoxGroup("СЛОЙ 2: Варианты объектов на грунте"), Required(InfoMessageType.Error), SerializeField] private List<Tile> _objectVariants;//варианты объектов на земле
        [BoxGroup("Очки требуемые на передвижение по этой клетке"), Required(InfoMessageType.Error), SerializeField] private int _movementCost = 10;//штраф при передвижении
        [BoxGroup("Тип клетки"), Required(InfoMessageType.Error), SerializeField] Terrain _groundType = Terrain.NotSet;//тип грунта
        [BoxGroup("Особености"), Required(InfoMessageType.Error), SerializeField] Feature _feature = Feature.NotSet;
        [BoxGroup("Тип биома"), Required(InfoMessageType.Error), SerializeField] Biome _biomeType = Biome.NotSet;//тип биома
        [BoxGroup("Цвет на миникарте"), Required(InfoMessageType.Error), SerializeField] Color _colorOnMinimap = Color.white;
        #endregion Поля

        #region Свойства
        public string Id { get => _id; }//айди
        public string Name { get => _name; }
        public string Description { get => _description; }//описание
        public int MovementCost { get => _movementCost; }//штраф при передвижении
        public IReadOnlyList<Tile> GroundVariants { get => _groundVariants; }//варианты
        public IReadOnlyList<Tile> ObjectVariants { get => _objectVariants; }//варианты объектов на земле
        public Terrain Terrain { get => _groundType; }//тип грунта
        public Biome BiomeType { get => _biomeType; }
        public Color ColorOnMinimap { get => _colorOnMinimap; }
        public Feature Feature { get => _feature;  }
        #endregion Свойства

        public bool IsWater()
        {
            return Terrain.Equals(Terrain.Ocean);
        }

        public Tile GetRandomGroundVariant()
        {
            return _groundVariants.OrderBy(x => Guid.NewGuid()).FirstOrDefault();
        }

        public Tile GetRandomObjectVariant()
        {
            return _objectVariants.OrderBy(x => Guid.NewGuid()).FirstOrDefault();
        }

        public static MG_HexCellType GetDefault()
        {
            return MG_HexCellTypeLibrary.FindAndGetElement("forest_field");
        }

        /*
        public static MG_HexCellType GetDefault()
        {
            return MG_GameManager.HexCellTypeLibrary.GetDefault();
        }

        public static MG_HexCellType GetMissing()
        {
            return MG_GameManager.HexCellTypeLibrary.GetMissing();
        }

        public static MG_HexCellType GetEraser()
        {
            return MG_GameManager.HexCellTypeLibrary.GetEraser();
        }
        */
    }
}
