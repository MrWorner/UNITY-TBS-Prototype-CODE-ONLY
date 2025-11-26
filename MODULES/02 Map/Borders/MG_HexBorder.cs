using UnityEngine;
using UnityEngine.Tilemaps;

namespace MG_HexGameTBS.PlayerBorder
{
    [CreateAssetMenu(fileName = "hexBorder_", menuName = "--->MG_Hex/MG_HexBorder", order = 51)]
    public class MG_HexBorder : ScriptableObject
    {
        [SerializeField] private BorderDirection _id = BorderDirection.None;
        [SerializeField] private Tile _tile;

        public BorderDirection Id { get => _id; }
        public Tile Tile { get => _tile; }
    }
}