using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.Minimap;
using MG_HexGameTBS.Cleaner;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.RestrictionCameraArea;

namespace MG_HexGameTBS.MapGenerator
{
    public class MG_MapGenerator : MonoBehaviour
    {
        private static MG_MapGenerator _instance;

        ///Civilization 6
        //Duel	    44×26
        //Tiny	    60×38
        //Small	    74×46
        //Standard	84×54
        //Large	    96×60
        //Huge	    106×66

        ///Civilization 5
        //Duel	    40×24
        //Tiny	    56×36
        //Small	    66×42
        //Standard	80×52
        //Large	    104×6
        //Huge	    128×80

        //Warhammer 40000 Gladius Relics of War
        //Tiny  25x25
        //Huge  51x51

        //Strategic Command WWII - World at War
        //296x136

        ///Shadow Planet
        ///Large 213x88
        ///Huge 341x139 (Collosus DLC)

        //Алгоритмы, которые необходимо опробовать:
        //              Wave Function Collapse  https://github.com/mxgmn/WaveFunctionCollapse
        //              Cellular Automata algorithm
        //              

        #region Поля
        [SerializeField] private Vector2Int _size = new Vector2Int(30, 30);//Размер карты X/Y
        [SerializeField] private bool _useMaxMapSize;//Размер карты X/Y
        [SerializeField] private Vector2Int _maxSize = new Vector2Int(90, 90);//МАКСИМАЛЬНЫЙ Размер карты X/Y. 128x80 Civilization 5, 200x160 WinSPMBT, Xenonauts 90x90
        #endregion Поля

        #region Поля: Необходимые модули/компоненты 
        //[PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_HexCellTypeLibrary _hexCellTypeLibrary;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GameCleaner _gameCleaner;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MiniMap _miniMap;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_RestrictionCameraArea _restrictionCameraArea;
        #endregion Поля: Необходимые модули/компоненты 

        #region Методы UNITY
        void Awake()
        {
            _map = _map ?? MG_GameManager.GlobalHexMap;
            //_hexCellTypeLibrary = _hexCellTypeLibrary ?? MG_GameManager.HexCellTypeLibrary;
            _gameCleaner = _gameCleaner ?? MG_GameManager.GameCleaner;
            _miniMap = _miniMap ?? MG_GameManager.MiniMap;

            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_MapGenerator Awake(): найден лишний MG_MapGenerator!</color>");

            //if (_hexCellTypeLibrary == null) Debug.Log("<color=red>MG_MapGenerator Awake(): 'cellDataLibrary' не прикреплен!</color>");
            if (_gameCleaner == null) Debug.Log("<color=red>MG_MapGenerator Awake(): '_gameCleaner' не прикреплен!</color>");
            if (_miniMap == null) Debug.Log("<color=red>MG_MapGenerator Awake(): '_miniMap' не задан!</color>");
            if (_restrictionCameraArea == null) Debug.Log("<color=red>MG_MapGenerator Awake(): '_restrictionCameraArea' не задан!</color>");
        }
        #endregion Методы UNITY

        #region Публичные методы
        [Button("Generate Empty Map")]
        public void GenerateEmptyMap()
        {
            _gameCleaner.Execute(true);

            _map.DestroyAllCells();

            if (_useMaxMapSize)
                _size = _maxSize;

            _map.SetMapSize(_size.x, _size.y);

            //---Подправить видимость мини-карты
            _miniMap.Init();

            //---Подправить ограничение карты
            _restrictionCameraArea.Init();
        }

        [Button("Generate Map")]
        public void GenerateMap()
        {

            _gameCleaner.Execute(true);

            _map.DestroyAllCells();

            if (_useMaxMapSize)
                _size = _maxSize;

            _map.SetMapSize(_size.x, _size.y);

            GenerateMap_PerlinNoise();
            GeneratForest();
            GenerateWater();
            GenerateDesert();

            ///---Подправить видимость мини-карты
            _miniMap.Init();

            ///---Подправить ограничение карты
            _restrictionCameraArea.Init();
        }

        [Button("Clear map")]
        public void ClearMap()
        {
            _gameCleaner.Execute(false);
        }

        [Button("Destroy map")]
        public void DestroyMap()
        {
            _gameCleaner.Execute(true);
        }

        public void GenerateEmptyMap(Vector2Int size)
        {
            _useMaxMapSize = false;
            _size = size;
            GenerateEmptyMap();
        }
        #endregion Публичные методы


        #region EXPERIMENTAL CHATGPT

        public void GenerateMap_PerlinNoise()
        {
            ///https://www.redblobgames.com/maps/terrain-from-noise/
            ///https://bronsonzgeb.com/index.php/2022/01/30/procedural-generation-with-cellular-automata/

            IReadOnlyList<MG_HexCellType> typeList = MG_HexCellTypeLibrary.GetLibrary(Biome.Forest).Items;
            MG_HexCellType _cellType_Grassland = typeList[0];
            MG_HexCellType _cellType_Forest = typeList[1];
            MG_HexCellType _cellType_HeavyForest = typeList[2];
            MG_HexCellType _cellType_Mountains = typeList[3];
            MG_HexCellType _cellType_Desert = typeList[4];
            MG_HexCellType _cellType_Swamp = typeList[5];
            MG_HexCellType _cellType_Water = typeList[6];
            MG_HexCellType _cellType_Hills = typeList[7];

            int randomSeed_x = Random.Range(0, 1000);
            int randomSeed_y = Random.Range(0, 1000);

            for (int x = 0; x < _size.x; x++)
            {
                for (int y = 0; y < _size.y; y++)
                {
                    Vector2Int pos = new Vector2Int(x, y);
                    float perlinNoise = Mathf.PerlinNoise((x + randomSeed_x) / 9f, (y + randomSeed_y) / 9f);

                    if (perlinNoise < 0.15f)
                    {
                        _map.SetCellType(pos, _cellType_Mountains);
                    }
                    else if (perlinNoise < 0.25f)
                    {
                        _map.SetCellType(pos, _cellType_Hills);
                    }
                    else if (perlinNoise < 0.5f)
                    {
                        _map.SetCellType(pos, _cellType_Grassland);
                    }
                    else if (perlinNoise < 0.6f)
                    {
                        _map.SetCellType(pos, _cellType_Forest);
                    }
                    //else if (perlinNoise < 0.65f)
                    //{
                    //    _finalMap.SetCellType(pos, _cellType_Desert);
                    //}
                    else if (perlinNoise < 0.8f)
                    {
                        _map.SetCellType(pos, _cellType_HeavyForest);
                    }
                    else if (perlinNoise < 0.9f)
                    {
                        _map.SetCellType(pos, _cellType_Water);
                    }
                    else
                    {
                        _map.SetCellType(pos, _cellType_Swamp);
                    }
                }
            }
        }

        private void GeneratForest()
        {
            ///https://www.redblobgames.com/maps/terrain-from-noise/
            ///https://bronsonzgeb.com/index.php/2022/01/30/procedural-generation-with-cellular-automata/

            IReadOnlyList<MG_HexCellType> typeList = MG_HexCellTypeLibrary.GetLibrary(Biome.Forest).Items;
            MG_HexCellType _cellType_Forest = typeList[1];

            int randomSeed_x = Random.Range(0, 99999);
            int randomSeed_y = Random.Range(0, 99999);


            for (int x = 0; x < _size.x; x++)
            {
                for (int y = 0; y < _size.y; y++)
                {
                    Vector2Int pos = new Vector2Int(x, y);
                    float perlinNoise = Mathf.PerlinNoise((x + randomSeed_x) / 9f, (y + randomSeed_y) / 9f);

                    float randomRangeMax = Random.Range(0.6f, 0.7f);
                    float randomRangeMin = Random.Range(0.45f, 0.5f);
                    if (perlinNoise <= randomRangeMax && perlinNoise >= randomRangeMin)
                    {
                        _map.SetCellType(pos, _cellType_Forest);
                    }
                }
            }
        }

        private void GenerateWater()
        {
            ///https://www.redblobgames.com/maps/terrain-from-noise/
            ///https://bronsonzgeb.com/index.php/2022/01/30/procedural-generation-with-cellular-automata/

            IReadOnlyList<MG_HexCellType> typeList = MG_HexCellTypeLibrary.GetLibrary(Biome.Forest).Items;
            MG_HexCellType _cellType_Water = typeList[6];


            int randomSeed_x = Random.Range(0, 1000);
            int randomSeed_y = Random.Range(0, 1000);

            for (int x = 0; x < _size.x; x++)
            {
                for (int y = 0; y < _size.y; y++)
                {
                    Vector2Int pos = new Vector2Int(x, y);
                    float perlinNoise = Mathf.PerlinNoise((x + randomSeed_x) / 9f, (y + randomSeed_y) / 9f);

                    if (perlinNoise < 0.25f)
                    {
                        _map.SetCellType(pos, _cellType_Water);
                    }
                }
            }
        }

        private void GenerateDesert()
        {
            ///https://www.redblobgames.com/maps/terrain-from-noise/
            ///https://bronsonzgeb.com/index.php/2022/01/30/procedural-generation-with-cellular-automata/

            IReadOnlyList<MG_HexCellType> typeList = MG_HexCellTypeLibrary.GetLibrary(Biome.Forest).Items;
            MG_HexCellType _cellType_Desert = typeList[4];


            int randomSeed_x = Random.Range(0, 1000);
            int randomSeed_y = Random.Range(0, 1000);

            float randomRange = Random.Range(0.05f, 0.25f);

            for (int x = 0; x < _size.x; x++)
            {
                for (int y = 0; y < _size.y; y++)
                {
                    Vector2Int pos = new Vector2Int(x, y);
                    float perlinNoise = Mathf.PerlinNoise((x + randomSeed_x) / 9f, (y + randomSeed_y) / 9f);

                    if (perlinNoise < randomRange)
                    {
                        _map.SetCellType(pos, _cellType_Desert);
                    }
                }
            }
        }


        private float[,] GenerateNoiseMap(int width, int height, float scale)
        {
            float[,] noiseMap = new float[width, height];

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    float xCoord = (float)x / width * scale;
                    float yCoord = (float)y / height * scale;
                    noiseMap[x, y] = Mathf.PerlinNoise(xCoord, yCoord);
                }
            }

            return noiseMap;
        }
        #endregion EXPERIMENTAL CHATGPT
    }
}
