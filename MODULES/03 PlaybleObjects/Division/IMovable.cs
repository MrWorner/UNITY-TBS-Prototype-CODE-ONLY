using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS
{
    public interface IMovable<cell>
    {
        IEnumerable<cell> GenerateAvailableDestinations();
        bool IsCellInAvailableDestinations(cell cell);
        List<(cell, float)> FindPath(cell destination);
        void Move(cell cell);
    }
}
