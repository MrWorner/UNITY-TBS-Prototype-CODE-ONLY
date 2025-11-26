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
    public class MG_MapGeneratorShaderToy : MonoBehaviour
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
        private MG_HexCellType _cellType_Desert;
        private MG_HexCellType _cellType_Jungle;
        private MG_HexCellType _cellType_Lake;
        private MG_HexCellType _cellType_Hills;

        private void Start()
        {
            _cellType_Field = MG_HexCellTypeLibrary.FindAndGetElement("forest_field");
            _cellType_Field_Woods = MG_HexCellTypeLibrary.FindAndGetElement("forest_field_woods");
            _cellType_Hills = MG_HexCellTypeLibrary.FindAndGetElement("forest_hills");
            _cellType_Hills_Woods = MG_HexCellTypeLibrary.FindAndGetElement("forest_hills_woods");
            _cellType_Lake = MG_HexCellTypeLibrary.FindAndGetElement("forest_lake");

            _cellType_Mountains = MG_HexCellTypeLibrary.FindAndGetElement("forest_mountains");
            _cellType_Desert = MG_HexCellTypeLibrary.FindAndGetElement("desert_field");
            _cellType_Jungle = MG_HexCellTypeLibrary.FindAndGetElement("jungle_field_woods");

        }

        

        ///1-3 DirtRoad
        ///4-5 grass, forest, heavy forest
        ///6-8 hills
        ///9-10 Mountains

        public float _width = 100;
        public float _height = 100;
        public float _detailiation = 1.0f;
        public float _xOffset = 0;
        public float _yOffset = 0;
        public float _seed = 0f;
        public Color _color1 = new Color(0.77f, 0.90f, 0.98f, 1.0f);
        public Color _color2 = new Color(0.82f, 0.92f, 0.99f, 1.0f);
        public Color _color3 = new Color(0.91f, 0.97f, 0.99f, 1.0f);
        public Color _color4 = new Color(0.62f, 0.75f, 0.59f, 1.0f);
        public Color _color5 = new Color(0.86f, 0.90f, 0.68f, 1.0f);
        public Color _color6 = new Color(0.99f, 0.99f, 0.63f, 1.0f);
        public Color _color7 = new Color(0.99f, 0.83f, 0.59f, 1.0f);
        public Color _color8 = new Color(0.98f, 0.71f, 0.49f, 1.0f);
        public Color _color9 = new Color(0.98f, 0.57f, 0.47f, 1.0f);
        public Color _color10 = new Color(0.79f, 0.48f, 0.43f, 1.0f);

        [Button]
        void PreviewMapAsSprite()
        {
            _spriteRenderer.gameObject.SetActive(true);

            ///var texture = new Texture2D((int)_width, (int)_height, TextureFormat.ARGB32, false);

            var texture = new Texture2D((int)_width, (int)_height);
            texture.filterMode = FilterMode.Point;
            texture.anisoLevel = 1;
            texture.mipMapBias = -0.5f;

            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {

                    ///Vector2 uv = (2.0f * new Vector2(x, y) - new Vector2(Width, Height)) / Height;
                    Vector2 uv = (2.0f * new Vector2(x, y) - new Vector2(_xOffset, _yOffset)) / 75f;

                    var part1 = new Vector3(uv.x * 5.0f, uv.y * 5.0f, _seed) * 0.02f;
                    var part2 = Heightmap(part1) - new Vector3(1.0f, 1.0f, 1.0f);
                    var part3 = new Vector4(part2.x, part2.y, part2.z, 1.0f);

                    float color = Mathf.Clamp(part3.x, 0.0f, 1.0f);

                    if (color < 0.1f) texture.SetPixel(x, y, _color1);
                    else if (color < 0.2f) texture.SetPixel(x, y, _color2);
                    else if (color < 0.3f) texture.SetPixel(x, y, _color3);
                    else if (color < 0.55f) texture.SetPixel(x, y, _color4);
                    else if (color < 0.65f) texture.SetPixel(x, y, _color5);
                    else if (color < 0.75f) texture.SetPixel(x, y, _color6);
                    else if (color < 0.85f) texture.SetPixel(x, y, _color7);
                    else if (color < 0.95f) texture.SetPixel(x, y, _color8);
                    else if (color < 0.99f) texture.SetPixel(x, y, _color9);
                    else texture.SetPixel(x, y, _color10);
                }
            }
            texture.Apply();

            _spriteRenderer.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
        }

        [Button]
        void RandomSeed()
        {
            _seed = Random.Range(-9999, 9999);
            _detailiation = Random.Range(1.0f, 2.0f);
            _xOffset = Random.Range(-9999, 9999);
            _xOffset = Random.Range(-9999, 9999);
            _yOffset = Random.Range(-9999, 9999);
        }

        [Button]
        void GenerateMap()
        {
            _spriteRenderer.gameObject.SetActive(false);
            _gameCleaner.Execute(true);
            _map.DestroyAllCells();
            _map.SetMapSize((int)_width, (int)_height);

            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    Vector2Int pos = new Vector2Int(x, y);
                    ///Vector2 uv = (2.0f * new Vector2(x, y) - new Vector2(Width, Height)) / Height;
                    Vector2 uv = (2.0f * new Vector2(x, y) - new Vector2(_xOffset, _yOffset)) / 75f;

                    var part1 = new Vector3(uv.x * 5.0f, uv.y * 5.0f, _seed) * 0.02f;
                    var part2 = Heightmap(part1) - new Vector3(1.0f, 1.0f, 1.0f);
                    var part3 = new Vector4(part2.x, part2.y, part2.z, 1.0f);

                    float color = Mathf.Clamp(part3.x, 0.0f, 1.0f);

                    if (color < 0.1f) _map.SetCellType(pos, _cellType_Lake);
                    else if (color < 0.2f) _map.SetCellType(pos, _cellType_Lake);
                    else if (color < 0.3f) _map.SetCellType(pos, _cellType_Lake);
                    else if (color < 0.55f) _map.SetCellType(pos, _cellType_Field);
                    else if (color < 0.65f) _map.SetCellType(pos, _cellType_Field);
                    else if (color < 0.75f) _map.SetCellType(pos, _cellType_Hills);
                    else if (color < 0.85f) _map.SetCellType(pos, _cellType_Hills);
                    else if (color < 0.95f) _map.SetCellType(pos, _cellType_Hills);
                    else if (color < 0.99f) _map.SetCellType(pos, _cellType_Mountains);
                    else _map.SetCellType(pos, _cellType_Mountains);
                }
            }

            ///---Подправить видимость мини-карты
            _miniMap.Init();

            ///---Подправить ограничение карты
            _restrictionCameraArea.Init();
        }

        [Button]
        void GenerateRandomMap_v2()
        {
            _spriteRenderer.gameObject.SetActive(false);
            _gameCleaner.Execute(true);
            _map.DestroyAllCells();
            _map.SetMapSize((int)_width, (int)_height);

            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    Vector2Int pos = new Vector2Int(x, y);
                    ///Vector2 uv = (2.0f * new Vector2(x, y) - new Vector2(Width, Height)) / Height;
                    Vector2 uv = (2.0f * new Vector2(x, y) - new Vector2(_xOffset, _yOffset)) / _height;

                    var part1 = new Vector3(uv.x * 5.0f, uv.y * 5.0f, _seed) * 0.02f;
                    var part2 = Heightmap(part1) - new Vector3(1.0f, 1.0f, 1.0f);
                    var part3 = new Vector4(part2.x, part2.y, part2.z, 1.0f);

                    float color = Mathf.Clamp(part3.x, 0.0f, 1.0f);

                    if (color < 0.1f) _map.SetCellType(pos, _cellType_Lake);
                    else if (color < 0.2f) _map.SetCellType(pos, _cellType_Lake);
                    else if (color < 0.3f) _map.SetCellType(pos, GetRandomWaterOrGrass());
                    else if (color < 0.55f) _map.SetCellType(pos, GetRandomGrassOrForest());
                    else if (color < 0.65f) _map.SetCellType(pos, GetRandomForestOrHeavyForest());
                    else if (color < 0.75f) _map.SetCellType(pos, _cellType_Hills);
                    else if (color < 0.85f) _map.SetCellType(pos, _cellType_Hills);
                    else if (color < 0.95f) _map.SetCellType(pos, _cellType_Hills);
                    else if (color < 0.99f) _map.SetCellType(pos, _cellType_Mountains);
                    else _map.SetCellType(pos, _cellType_Mountains);
                }
            }

            ///---Подправить видимость мини-карты
            _miniMap.Init();

            ///---Подправить ограничение карты
            _restrictionCameraArea.Init();
        }

        [Button]
        void GenerateRandomMap_v2_AndRandomSeed()
        {
            RandomSeed();
            GenerateRandomMap_v2();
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
