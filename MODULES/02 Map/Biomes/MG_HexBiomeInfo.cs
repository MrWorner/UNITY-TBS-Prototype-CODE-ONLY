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
    [CreateAssetMenu(fileName = "HexBiomeInfo_", menuName = "--->MG_Hex/MG_HexBiomeInfo", order = 51)]
    public class MG_HexBiomeInfo : ScriptableObject
    {
        #region Поля
        [BoxGroup("ID объекта должен быть уникальным"), Required(InfoMessageType.Error), SerializeField] private string _id;
        [BoxGroup("Наименование"), SerializeField] private string _name = "noname";
        [BoxGroup("Описание"), SerializeField] private string _description;
        [BoxGroup("Иконка"), Required(InfoMessageType.Error), SerializeField] private Sprite _background;
        [BoxGroup("Иконка"), Required(InfoMessageType.Error), SerializeField] private Sprite _emblem;
        [BoxGroup("Тип биома"), Required(InfoMessageType.Error), SerializeField] Biome _biomeType = Biome.NotSet;
        [BoxGroup("Тип биома"), Required(InfoMessageType.Error), SerializeField] Color _color = Color.red;
        #endregion Поля

        #region Свойства
        public string Id { get => _id; }//айди
        public string Name { get => _name; }
        public string Description { get => _description; }//описание
        public Biome BiomeType { get => _biomeType; }
        public Sprite Background { get => _background; }
        public Sprite Emblem { get => _emblem; }
        public Color Color { get => _color;  }
        #endregion Свойства
    }
}
