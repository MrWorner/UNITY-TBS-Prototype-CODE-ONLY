using UnityEngine;
using UnityEditor;
using UnityEngine.U2D;
using Sirenix.OdinInspector;
#if UNITY_EDITOR
using UnityEditor.U2D;
#endif
public class SpriteAtlasGenerator : MonoBehaviour
{
    public enum MaxSize
    {
        _512 = 512,
        _1024 = 1024,
        _2048 = 2048,
        _4096 = 4096
    }

    #region Поля: Required
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), FolderPath(AbsolutePath = false)]
    [SerializeField] private string _spritesFolder = "Assets/Sprites";
    #endregion Поля: Required

    #region Поля
    [BoxGroup("SETTINGS"), SerializeField] private string _atlasSavePath = "Assets/MyGameAtlas.spriteatlas";
    [BoxGroup("SETTINGS"), SerializeField] private MaxSize _maxTextureSize = MaxSize._2048;
    [BoxGroup("SETTINGS"), SerializeField, Range(2, 16)] private int _padding = 4;
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private int _spritesCount;
    [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
    #endregion Поля

    #region Свойства
    public string SpritesFolder => _spritesFolder;
    public string AtlasSavePath => _atlasSavePath;
    public MaxSize TextureSize => _maxTextureSize;
    public int Padding => _padding;
    public int SpritesCount => _spritesCount;
    #endregion Свойства

    #region Методы UNITY
    private void Awake()
    {
        if (_spritesFolder == null) DebugUtils.LogMissingReference(this, nameof(_spritesFolder));
    }
    #endregion Методы UNITY

    #region Публичные методы
    [Button(ButtonSizes.Large), GUIColor(0.4f, 0.8f, 1f)]
    [Title("Создать атлас")]
    public void GenerateAtlas()
    {
#if UNITY_EDITOR
        if (string.IsNullOrEmpty(_spritesFolder) || !_spritesFolder.StartsWith("Assets"))
        {
            ColoredDebug.CLog(gameObject, "❌ Укажи корректную папку (должна начинаться с Assets/)", _ColoredDebug);
            return;
        }

        SpriteAtlas atlas = new SpriteAtlas();
        SpriteAtlasPackingSettings packing = new SpriteAtlasPackingSettings()
        {
            blockOffset = _padding,
            enableRotation = true,
            enableTightPacking = true
        };
        atlas.SetPackingSettings(packing);

        SpriteAtlasTextureSettings texture = new SpriteAtlasTextureSettings()
        {
            readable = false,
            generateMipMaps = false,
            sRGB = true,
            filterMode = FilterMode.Bilinear
        };
        atlas.SetTextureSettings(texture);

        SpriteAtlasExtensions.SetPlatformSettings(atlas, new TextureImporterPlatformSettings()
        {
            name = "DefaultTexturePlatform",
            maxTextureSize = (int)_maxTextureSize,
            format = TextureImporterFormat.Automatic,
            compressionQuality = 50
        });

        string[] guids = AssetDatabase.FindAssets("t:Sprite", new[] { _spritesFolder });
        Object[] sprites = new Object[guids.Length];
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            sprites[i] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        _spritesCount = sprites.Length;
        atlas.Add(sprites);
        AssetDatabase.CreateAsset(atlas, _atlasSavePath);
        AssetDatabase.SaveAssets();

        ColoredDebug.CLog(gameObject, $"✅ Атлас создан: {_atlasSavePath}, добавлено {_spritesCount} спрайтов.", _ColoredDebug);
#endif
    }
    #endregion Публичные методы
}
