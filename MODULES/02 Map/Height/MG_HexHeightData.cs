using MG_HexGameTBS.Map;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityRandom = UnityEngine.Random;

namespace MG_HexGameTBS.Height
{
    public struct MG_HexHeightData
    {
        public MG_HexHeight type;
        public int height;
      
        public MG_HexHeightData(MG_HexHeight type, int height)
        {          
            this.type = type;
            this.height = height;
        }
    }
}