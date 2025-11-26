using MG_Base.Map;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.River;
using NW_GlobalMap;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;


namespace MG_HexGameTBS.Map
{
    public partial class MG_GlobalHexMap
    {
        public void ChangeBiome(Vector2Int pos, Biome biome)
        {
            if (IsValidCell(pos))
            {
                MG_HexBiomeManager.Instance.SwitchBiome(pos, biome);
            }
        }

    }
}
