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
    public enum ResourceTypeEnum
    {
        NotSet,

        // Экономика
        Money,              // (Зарезервировано, не используется)
        Energy,             // Энергокредиты — универсальная "валюта"

        // Базовые ресурсы
        Food,
        Water,
        Alloys,

        // Топливо
        SolidFuel,
        GasFuel,
        LiquidFuel,

        // Армейские ресурсы
        Ammo,               // (Зарезервировано, не используется)
        Supplies,           // Снабжение армии

        // Социальные
        Influence,
        Stability,
        Unity,

        // Редкие ресурсы
        Bioagent,
        NuclearMaterials,
        ProtoAlloy,

        // Люди
        Manpower,

        // Наука — разделена на три ветки
        SciencePoint_Engineering,  // технологии восстановления, промышленность, стройка
        SciencePoint_Military,     // оружие, тактика, бронетехника
        SciencePoint_Social,       // управление, медицина, культура

        // Служебные
        Time
    }


    [CreateAssetMenu(fileName = "resourceTypeSO_", menuName = "--->MG_Hex/MG_ResourceTypeSO", order = 51)]
    public class MG_ResourceTypeSO : ScriptableObject
    {
        #region Поля
        [BoxGroup("Settings"), Required(InfoMessageType.Error), SerializeField] private string id;
        [BoxGroup("Settings"), SerializeField] private string resourceName = "noname";
        [BoxGroup("Settings"), SerializeField] private string description;
        [BoxGroup("Settings"), Required(InfoMessageType.Error), SerializeField] private Sprite _icon;
        [BoxGroup("Settings"), Required(InfoMessageType.Error), SerializeField] private ResourceTypeEnum _resourceTypeEnum;
        #endregion Поля

        #region Свойства
        public string Id { get => id; }
        public string ResourceName { get => resourceName; set => resourceName = value; }
        public string Description { get => description; set => description = value; }
        public Sprite Icon { get => _icon; }
        public ResourceTypeEnum ResourceTypeEnum { get => _resourceTypeEnum; }
        #endregion Свойства
    }
}