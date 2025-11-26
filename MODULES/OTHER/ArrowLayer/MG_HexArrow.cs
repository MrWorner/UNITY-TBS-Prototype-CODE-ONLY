/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexArrow.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Хекс стрелка
//			    
/////////////////////////////////////////////////////////////////////////////////

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace MG_HexGameTBS.HexArrow
{
    [CreateAssetMenu(fileName = "hexArrow_", menuName = "--->MG_Hex/MG_HexArrow", order = 51)]
    public class MG_HexArrow : ScriptableObject
    {
        [SerializeField] private ArrowDirection _id = ArrowDirection.None;
        [SerializeField] private Tile _tile;

        public ArrowDirection Id { get => _id; }
        public Tile Tile { get => _tile; }
    }
}
