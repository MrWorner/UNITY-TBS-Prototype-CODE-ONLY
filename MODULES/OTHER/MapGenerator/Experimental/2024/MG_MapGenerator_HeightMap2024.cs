using MG_HexGameTBS.Cleaner;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.Minimap;
using MG_HexGameTBS.RestrictionCameraArea;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// SOURCE: https://www.shadertoy.com/view/ld2fRt
/// </summary>

namespace MG_HexGameTBS.MapGeneratorEXPERIMENTAL
{
    public class MG_MapGenerator_HeightMap2024 : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты 
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GameCleaner _gameCleaner;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_MiniMap _miniMap;
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_RestrictionCameraArea _restrictionCameraArea;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private SpriteRenderer _spriteRenderer;
        #endregion Поля: Необходимые модули/компоненты 

        private MG_HexCellType _cellType_Field;
        private MG_HexCellType _cellType_Field_Woods;
        private MG_HexCellType _cellType_Hills_Woods;
        private MG_HexCellType _cellType_Mountains;
        private MG_HexCellType _cellType_Lake;
        private MG_HexCellType _cellType_Hills;
        private MG_HexCellType _cellType_Ocean;
        private MG_HexCellType _cellType_Wasteland;

        private Dictionary<string, (Color, MG_HexCellType)> _dataBase = new Dictionary<string, (Color, MG_HexCellType)>();
        private Dictionary<Vector2Int, string> _currentMapData = new Dictionary<Vector2Int, string>();

        private float _detailiation;

        public int _width = 100;
        public int _height = 100;
        public float _detailiation_Mountains = 2.0f;
        public float _detailiation_Hills = 2.0f;
        public float _xOffset = 0;
        public float _yOffset = 0;
        public float _seed = 0f;
        public Color _color_Ocean = new Color(0f, 0.35f, 1f, 1.0f);
        public Color _color_Lake = new Color(0.25f, 0.75f, 1f, 1.0f);
        public Color _color_Land = new Color(0.43f, 1f, 0f, 1.0f);
        public Color _color_Hills = new Color(1f, 0.44f, 0f, 1.0f);
        public Color _color_Mountains = new Color(0.28f, 0f, 0.04f, 1.0f);
        public Color _color_Wasteland = new Color(1f, 1f, 1f, 1.0f);

        private void Start()
        {
            Init();
        }

        private void Init()
        {
            _cellType_Field = MG_HexCellTypeLibrary.FindAndGetElement("forest_field");
            _cellType_Field_Woods = MG_HexCellTypeLibrary.FindAndGetElement("forest_field_woods");
            _cellType_Hills = MG_HexCellTypeLibrary.FindAndGetElement("forest_hills");
            _cellType_Hills_Woods = MG_HexCellTypeLibrary.FindAndGetElement("forest_hills_woods");
            _cellType_Lake = MG_HexCellTypeLibrary.FindAndGetElement("forest_lake");
            _cellType_Ocean = MG_HexCellTypeLibrary.FindAndGetElement("forest_ocean");
            _cellType_Mountains = MG_HexCellTypeLibrary.FindAndGetElement("forest_mountains");

            _cellType_Wasteland = MG_HexCellTypeLibrary.FindAndGetElement("wasteland_field");

            _dataBase.Add("forest_field", (_color_Land, _cellType_Field));
            _dataBase.Add("forest_field_woods", (_color_Land, _cellType_Field_Woods));
            _dataBase.Add("forest_hills", (_color_Hills, _cellType_Hills));
            _dataBase.Add("forest_hills_woods", (_color_Hills, _cellType_Hills_Woods));
            _dataBase.Add("forest_lake", (_color_Lake, _cellType_Lake));
            _dataBase.Add("forest_ocean", (_color_Ocean, _cellType_Ocean));
            _dataBase.Add("forest_mountains", (_color_Mountains, _cellType_Mountains));
            _dataBase.Add("wasteland_field", (_color_Wasteland, _cellType_Wasteland));
        }

        [BoxGroup("Generation"), SerializeField] bool _showSprite = true;
        ///[BoxGroup("Generation"), SerializeField] bool _randomSeed = true;

        [BoxGroup("Generation"), Button]
        void StartGeneration()
        {
            _detailiation = _detailiation_Mountains;
            RandomSeed();

            _currentMapData.Clear();

            ///MOUNTAINS
            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    Vector2 uv = (2.0f * new Vector2(x, y) - new Vector2(_xOffset, _yOffset)) / 75;

                    var part1 = new Vector3(uv.x * 5.0f, uv.y * 5.0f, _seed) * 0.02f;
                    var part2 = Heightmap(part1) - new Vector3(1.0f, 1.0f, 1.0f);
                    var part3 = new Vector4(part2.x, part2.y, part2.z, 1.0f);

                    float color = Mathf.Clamp(part3.x, 0.0f, 1.0f);


                    if ((color > 0.2f) && (color < 0.3f))
                    {
                        _currentMapData.Add(new Vector2Int(x, y), "forest_mountains");
                        continue;
                    }

                    _currentMapData.Add(new Vector2Int(x, y), "forest_field");

                }
            }

            MakeBeautiful("forest_mountains", new Vector2Int(_width, _height));


            _detailiation = _detailiation_Hills;
            RandomSeed();

            ///HILLS
            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    Vector2 uv = (2.0f * new Vector2(x, y) - new Vector2(_xOffset, _yOffset)) / 75;

                    var part1 = new Vector3(uv.x * 5.0f, uv.y * 5.0f, _seed) * 0.02f;
                    var part2 = Heightmap(part1) - new Vector3(1.0f, 1.0f, 1.0f);
                    var part3 = new Vector4(part2.x, part2.y, part2.z, 1.0f);

                    float color = Mathf.Clamp(part3.x, 0.0f, 1.0f);

                    if (_currentMapData[new Vector2Int(x, y)] == "forest_mountains")
                    {
                        continue;
                    }

                    if ((color < 0.75f) && (color > 0.45f))
                    {
                        _currentMapData[new Vector2Int(x, y)] = "forest_hills";
                    }
                }
            }
            MakeBeautiful("forest_hills", new Vector2Int(_width, _height));

            if (_showSprite)
            {
                GenerateAndShowSprite();
            }

            GenerateMap();
        }

        void GenerateAndShowSprite()
        {
            _spriteRenderer.gameObject.SetActive(true);
            ///var texture = new Texture2D((int)_width, (int)_height, TextureFormat.ARGB32, false);

            var texture = new Texture2D(_width, _height);
            texture.filterMode = FilterMode.Point;
            texture.anisoLevel = 1;
            texture.mipMapBias = -0.5f;

            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    var code = _currentMapData[new Vector2Int(x, y)];
                    texture.SetPixel(x, y, _dataBase[code].Item1);
                }
            }

            texture.Apply();
            _spriteRenderer.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
        }

        [Button]
        void RandomSeed()
        {
            _seed = Random.Range(-9999, 9999);
            //_detailiation = Random.Range(1.0f, 2.0f);
            _xOffset = Random.Range(-9999, 9999);
            _xOffset = Random.Range(-9999, 9999);
            _yOffset = Random.Range(-9999, 9999);
        }

        void GenerateMap()
        {
            if (Application.isPlaying == false)
            {
                Debug.Log("<color=red>PlayMode is not ON!</color>", this);
                return;
            }

            _gameCleaner.Execute(true);
            _map.DestroyAllCells();
            _map.SetMapSize(_width, _height);

            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    var code = _currentMapData[new Vector2Int(x, y)];
                    _map.SetCellType(new Vector2Int(x, y), _dataBase[code].Item2);
                }
            }

            ///---Подправить видимость мини-карты
            _miniMap.Init();

            ///---Подправить ограничение карты
            _restrictionCameraArea.Init();
        }

        private void MakeBeautiful(string code, Vector2Int mapSize)
        {
            string[,] map = new string[mapSize.x, mapSize.y];
            foreach (var kvp in _currentMapData)
            {
                Vector2Int position = kvp.Key;
                string value = kvp.Value;
                map[position.x, position.y] = value;
            }

            MG_MapGenerator_Beautifier.FindAndModifyPatterns(map, code);

            for (int x = 0; x < mapSize.x; x++)
            {
                for (int y = 0; y < mapSize.y; y++)
                {
                    Vector2Int position = new Vector2Int(x, y);
                    string value = map[x, y];

                    _currentMapData[position] = value;
                }
            }
        }

        MG_HexCellType GetRandomWaterOrGrass()
        {
            if (Random.Range(0, 100) < 45)
            {
                return _cellType_Lake;
            }
            else
            {
                return _cellType_Field;
            }
        }

        MG_HexCellType GetRandomGrassOrForest()
        {
            if (Random.Range(0, 100) < 25)
            {
                return _cellType_Field_Woods;
            }
            else
            {
                return _cellType_Field;
            }
        }

        MG_HexCellType GetRandomForestOrHeavyForest()
        {
            if (Random.Range(0, 100) < 75)
            {
                return _cellType_Hills_Woods;
            }
            else
            {
                return _cellType_Field_Woods;
            }
        }

        float GenerateNoise(Vector3 n)
        {
            return Mathf.Repeat(Mathf.Sin(Vector3.Dot(n, new Vector3(95.43583f, 93.323197f, 94.993431f))) * 65536.32f, 1.0f);
        }

        float Perlin_a(Vector3 n)
        {
            Vector3 baseV = new Vector3(Mathf.Floor(n.x * 64.0f), Mathf.Floor(n.y * 64.0f), Mathf.Floor(n.z * 64.0f)) * 0.015625f;
            float a = GenerateNoise(baseV);
            float b = GenerateNoise(baseV + new Vector3(0.015625f, 0.0f, 0.0f));
            float c = GenerateNoise(baseV + new Vector3(0.0f, 0.015625f, 0.0f));
            float d = GenerateNoise(baseV + new Vector3(0.015625f, 0.015625f, 0.0f));
            Vector3 p = (n - baseV) * 64.0f;
            float t = Mathf.Lerp(a, b, p.x);
            float tt = Mathf.Lerp(c, d, p.x);
            return Mathf.Lerp(t, tt, p.y);
        }

        float Perlin_b(Vector3 n)
        {
            Vector3 baseV = new Vector3(n.x, n.y, Mathf.Floor(n.z * 64.0f) * 0.015625f);
            Vector3 p = (n - baseV) * 64.0f;
            float front = Perlin_a(baseV + new Vector3(0.0f, 0.0f, 0.0f));
            float back = Perlin_a(baseV + new Vector3(0.0f, 0.0f, 0.015625f));
            return Mathf.Lerp(front, back, p.z);
        }

        float FBM(Vector3 n)
        {
            float total = 0.0f;
            float m1 = _detailiation;///<---ДЕТАЛИЗАЦИЯ КАРТЫ 1.0f
            float m2 = 0.1f;
            for (int i = 0; i < 5; i++)
            {
                total += Perlin_b(n * m1) * m2;
                m2 *= 2.0f;
                m1 *= 0.5f;
            }
            return total;
        }

        Vector3 Heightmap(Vector3 n)
        {
            Vector3 x1 = (5.0f * n);
            Vector3 x2 = (5.0f * n * 3.0f);

            return new Vector3(FBM(x1 + new Vector3(FBM(x2), FBM(x2), FBM(x2)) * 0.05f), 0.0f, 0.0f);
        }
    }
}
