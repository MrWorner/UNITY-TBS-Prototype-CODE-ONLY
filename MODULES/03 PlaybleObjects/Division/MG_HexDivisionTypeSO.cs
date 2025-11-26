using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace MG_HexGameTBS.PlaybleObjects
{
    public enum HexDivisionType { NotSet, LandArmy, MCV, Navy, Air }

    [CreateAssetMenu(fileName = "MG_MG_HexDivisionTypeSO_", menuName = "--->MG_Hex/MG_HexDivisionTypeSO", order = 51)]
    public class MG_HexDivisionTypeSO : ScriptableObject
    {
        #region Поля
        [BoxGroup("ID объекта должен быть уникальным"), Required(InfoMessageType.Error), SerializeField] private string _id;
        [BoxGroup("Наименование"), SerializeField] private string _name = "noname";
        [BoxGroup("Описание"), SerializeField] private string _description;
        [BoxGroup("Варианты юнита"), Required(InfoMessageType.Error), SerializeField] private List<Sprite> _variants;
        [BoxGroup("Очки передвижения"), Required(InfoMessageType.Error), SerializeField] private int _movementPoints = 5;
        [BoxGroup("Видимость"), Required(InfoMessageType.Error), SerializeField] private int _vision = 4;
        [BoxGroup("Дальность атаки"), Required(InfoMessageType.Error), SerializeField] private int _attackRange = 1;
        [BoxGroup("Вид местности по которой нельзя передвигаться"), Required(InfoMessageType.Error), SerializeField] List<Map.Terrain> _unwalkableGroundTypes;
        [BoxGroup("Settings"), Required(InfoMessageType.Error), SerializeField] HexDivisionType _hexDivisionType;
        #endregion Поля

        #region Свойства
        public string Id { get => _id; }//айди
        public string Name { get => _name; }
        public string Description { get => _description; }
        public int MovementPoints { get => _movementPoints; }
        public int Vision { get => _vision; }
        public IReadOnlyList<Sprite> Variants { get => _variants; }
        public IReadOnlyList<Map.Terrain> UnwalkableGroundTypes { get => _unwalkableGroundTypes; }
        public int AttackRange { get => _attackRange; }
        public bool IsLandUnit { get => _hexDivisionType == HexDivisionType.LandArmy; }
        public bool IsMCV { get => _hexDivisionType == HexDivisionType.MCV; }
        public HexDivisionType HexDivisionType { get => _hexDivisionType; }
        #endregion Свойства

        public Sprite GetRandomVariant()
        {
            return _variants.OrderBy(x => Guid.NewGuid()).FirstOrDefault();
        }

        public bool isSameDivisionType(MG_HexDivisionTypeSO otherType)
        {
            return (_hexDivisionType == otherType._hexDivisionType);
        }

        //public static MG_HexDivisionTypeSO GetDefault()
        //{
        //    return MG_GameManager.HexCellTypeLibrary.GetDefault();
        //}

        //public static MG_HexDivisionTypeSO GetMissing()
        //{
        //    return MG_GameManager.HexCellTypeLibrary.GetMissing();
        //}
    }
}
