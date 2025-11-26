using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "HexFactionColor_", menuName = "--->MG_Hex/MG_HexFactionColorSO", order = 51)]
public class MG_HexFactionColorSO : ScriptableObject
{
    public int factionColorId;
    [ColorPalette("Faction")]
    public Color mainColor = Color.white;
    [ColorPalette("Faction")]
    public Color borderColor = Color.black;
}

/**
public class MG_HexFactionColorSO : ScriptableObject
{
    [BoxGroup("General Info")]
    [HorizontalGroup("General Info/Split", Width = 80)]
    [PreviewField(80, ObjectFieldAlignment.Center)]
    public Sprite factionIcon;

    [VerticalGroup("General Info/Split/Right")]
    [LabelWidth(100)]
    public string factionName;

    [VerticalGroup("General Info/Split/Right")]
    [ReadOnly, PropertySpace(5)]
    [InfoBox("ID назначается вручную или генератором при создании.")]
    public int factionId;

    [TabGroup("Colors", "Core")]
    [LabelText("Main Color")]
    [ColorPalette("Faction")]
    public Color mainColor = Color.white;

    [TabGroup("Colors", "Core")]
    [LabelText("Secondary")]
    [ColorPalette("Faction")]
    public Color secondaryColor = Color.gray;

    [TabGroup("Colors", "Core")]
    [LabelText("Border")]
    [ColorPalette("Faction")]
    public Color borderColor = Color.black;

    [TabGroup("Colors", "Core")]
    [LabelText("Text")]
    [ColorPalette("UI")]
    public Color textColor = Color.white;


    [TabGroup("Colors", "UI")]
    [LabelText("Background")]
    [ColorPalette("UI")]
    public Color uiBackgroundColor = new Color(0.1f, 0.1f, 0.1f);

    [TabGroup("Colors", "UI")]
    [LabelText("Highlight")]
    [ColorPalette("UI")]
    public Color uiHighlightColor = new Color(0.9f, 0.9f, 0.9f);


    [TabGroup("Colors", "Map")]
    [LabelText("Tile Color")]
    [ColorPalette("Map")]
    public Color hexOwnedTileColor = new Color(0.3f, 0.3f, 0.3f, 0.4f);

    [TabGroup("Colors", "Map")]
    [LabelText("Army")]
    [ColorPalette("Map")]
    public Color hexArmyColor = new Color(0.8f, 0.2f, 0.2f);


    [Button(ButtonSizes.Large)]
    [GUIColor(0.3f, 0.9f, 0.3f)]
    private void RandomizeColors()
    {
        mainColor = Random.ColorHSV();
        secondaryColor = Random.ColorHSV();
        borderColor = Random.ColorHSV();
        textColor = Color.white;
        uiBackgroundColor = Random.ColorHSV(0f, 1f, 0.2f, 0.5f, 0.1f, 0.3f);
        uiHighlightColor = Random.ColorHSV();
        hexOwnedTileColor = Random.ColorHSV(0f, 1f, 0.4f, 0.7f, 0.4f, 0.7f, 0.5f, 0.8f);
        hexArmyColor = Random.ColorHSV();
    }
}
**/