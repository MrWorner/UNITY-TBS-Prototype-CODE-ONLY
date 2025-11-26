using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityRandom = UnityEngine.Random;

namespace MG_HexGameTBS.PlaybleObjects
{
	public interface IHexDivisionOrder
	{
		DivisionOrderType CurrentOrder { get; }
		void ExecuteOrder();
		void SetOrder(DivisionOrderType orderType);
	}
}