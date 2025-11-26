using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace MG_HexGameTBS.DebugTools
{
    public class MG_DebugFillEveryLandType : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты 
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        #endregion Поля: Необходимые модули/компоненты 

        #region Поля
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Field;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Field_Woods;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Field_HeavyWoods;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Hills;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Hills_Woods;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Hills_HeavyWoods;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Mountains;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Mountains_Woods;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Mountains_HeavyWoods;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Lake;
        [BoxGroup("Debug"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_HexCellType _cellType_Ocean;
        List<MG_HexCellType> cellTypes = new List<MG_HexCellType>();
        #endregion Поля

        private void Awake()
        {
            if (_map == null) Debug.Log("<color=red>MG_MapGenerator_TerrainCreator Awake(): '_map' не задан!</color>", this);

        }

        private void Start()
        {
            _cellType_Field = MG_HexCellTypeLibrary.FindAndGetElement("forest_field");
            _cellType_Field_Woods = MG_HexCellTypeLibrary.FindAndGetElement("forest_field_woods");
            _cellType_Field_HeavyWoods = MG_HexCellTypeLibrary.FindAndGetElement("forest_field_heavywoods");
            _cellType_Hills = MG_HexCellTypeLibrary.FindAndGetElement("forest_hills");
            _cellType_Hills_Woods = MG_HexCellTypeLibrary.FindAndGetElement("forest_hills_woods");
            _cellType_Hills_HeavyWoods = MG_HexCellTypeLibrary.FindAndGetElement("forest_hills_heavywoods");
            _cellType_Mountains = MG_HexCellTypeLibrary.FindAndGetElement("forest_mountains");
            _cellType_Mountains_Woods = MG_HexCellTypeLibrary.FindAndGetElement("forest_mountains_woods");
            _cellType_Mountains_HeavyWoods = MG_HexCellTypeLibrary.FindAndGetElement("forest_mountains_heavywoods");
            _cellType_Lake = MG_HexCellTypeLibrary.FindAndGetElement("forest_lake");
            _cellType_Ocean = MG_HexCellTypeLibrary.FindAndGetElement("forest_ocean");

            cellTypes.Add(_cellType_Field);
            cellTypes.Add(_cellType_Field_Woods);
            cellTypes.Add(_cellType_Field_HeavyWoods);
            cellTypes.Add(_cellType_Hills);
            cellTypes.Add(_cellType_Hills_Woods);
            cellTypes.Add(_cellType_Hills_HeavyWoods);
            cellTypes.Add(_cellType_Mountains);
            cellTypes.Add(_cellType_Mountains_Woods);
            cellTypes.Add(_cellType_Mountains_HeavyWoods);
            cellTypes.Add(_cellType_Lake);
            cellTypes.Add(_cellType_Ocean);
        }

        [Button]
        private void Fill()
        {
            int height = _map.Size.y;
            int width = _map.Size.x;
            int counter = 0;
            int fat = 0;
            int sizeArray = cellTypes.Count;
           
            for (int y = 0; y < height; y++)
            {
               
                for (int x = 0; x < width; x++)
                {
                    fat++;
                    if (fat > 2)
                    {
                        fat = 0;

                        counter++;
                        if (counter >= sizeArray)
                        {
                            counter = 0;
                        }
                    }
                    var chosenType = cellTypes[counter];
                    _map.SetCellType(new Vector2Int(x, y) , chosenType);
                }

                            
            }
        }

    }
}