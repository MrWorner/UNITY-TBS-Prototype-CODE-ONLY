using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace MG_HexGameTBS.DebugTools
{
    public class MG_DebugHeightCreation : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты 
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        #endregion Поля: Необходимые модули/компоненты 

        #region Поля

        #endregion Поля

        private void Awake()
        {
            if (_map == null) Debug.Log("<color=red>MG_MapGenerator_TerrainCreator Awake(): '_map' не задан!</color>", this);

        }

        private void Start()
        {
  
        }

        [Button]
        private void CreateHeight(int x = 1, int y = 1)
        {
            _map.CreateHeight(new Vector2Int(x,y), 1);
            _map.CreateHeight(new Vector2Int(x+1,y), 1);
            _map.CreateHeight(new Vector2Int(x+1,y+1), 1);
        }

    }
}