using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityRandom = UnityEngine.Random;

namespace NW_GlobalMap.MG_HexGameTBS.MapGenerator
{
	public class MGUI_AdvancedMapGeneratorController : MonoBehaviour
    {
		#region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_AdvancedMapGeneratorView _view;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля

        #endregion Поля
    }
}