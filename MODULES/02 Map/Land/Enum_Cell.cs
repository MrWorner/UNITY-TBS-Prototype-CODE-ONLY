using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityRandom = UnityEngine.Random;

namespace MG_HexGameTBS.Map
{
    public enum DirectionHexPT { NE, E, SE, SW, W, NW, None };//Стороны хексагона (pointy topped)// есть еще flat topped
    public enum Terrain { NotSet, Field, Hills, Mountains, Lake, Ocean, Urban};//тип местности
    public enum Feature { NotSet, None, Woods, HeavyWoods }//, Urban, Special
    public enum Biome
    {
        NotSet, Forest, Desert, Arid, Jungle, Alpine, Arctic,
        Savanna, Tundra,
        Grassland, Steppe, Barren, Taiga,
        Sea, Lagoon,
        Wasteland, Mutated, Burnt, Lava
    }
}