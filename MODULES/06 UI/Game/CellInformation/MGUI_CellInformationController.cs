using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.PlaybleObjects;
using System.Linq;
using MG_HexGameTBS.Road;
using MG_HexGameTBS.River;
using MG_HexGameTBS.RiverBetweenCells;
using MG_HexGameTBS.PlayerBorder;
using MG_HexGameTBS.Cliffs;
using MG_HexGameTBS.EarthquakeTrench;
using MG_HexGameTBS.Height;
using MG_HexGameTBS.Building;
using DG.Tweening;
using System.Reflection;
using System.Text.RegularExpressions;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class MGUI_CellInformationController : MonoBehaviour
{
    #region Поля: Required
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private GameObject _canvas;

    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Camera _monitorCamera;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private RawImage _rawImageDisplay;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private RenderTexture _renderTexture;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private RectTransform _panelRectTransform;

    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _layer_01_Cell;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _layer_02_CellObjects;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _layer_02_Building;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _layer_03_River;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _layer_04_RiverBetweenCell_Water;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _layer_05_RiverBetweenCell_Toxic;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _layer_06_RiverBetweenCell_Lava;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _layer_07_Cliffs;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _layer_08_EarthquakeTrench;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _layer_09_Height;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _layer_10_Border;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _layer_11_Resource;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _layer_12_Road_DirtyRoad;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _layer_13_Road_Highway;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _layer_14_Road_Rail;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _layer_15_Division;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _factionIcon;

    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _label_biome;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _label_feature;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _label_terrain;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _label_factionName;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _label_road;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _label_river;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _label_riverBetweenCells;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _label_BuildingTypeName;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _label_BuildingCityName;
    #endregion Поля: Required

    #region Поля
    [BoxGroup("SETTINGS"), SerializeField] private float _followSpeed = 10f;
    [BoxGroup("SETTINGS"), SerializeField] private Vector3 _offset = new Vector3(150, -150, 0);
    [BoxGroup("SETTINGS"), SerializeField] private float _cameraZoom = 4.0f;
    [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_HexCellData _currentCell;
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isVisible = false;
    #endregion Поля

    #region Методы UNITY
    private void Awake()
    {
        if (_canvas == null) DebugUtils.LogMissingReference(this, nameof(_canvas));
        if (_monitorCamera == null) DebugUtils.LogMissingReference(this, nameof(_monitorCamera));
        if (_rawImageDisplay == null) DebugUtils.LogMissingReference(this, nameof(_rawImageDisplay));
        if (_renderTexture == null) DebugUtils.LogMissingReference(this, nameof(_renderTexture));
        if (_panelRectTransform == null) DebugUtils.LogMissingReference(this, nameof(_panelRectTransform));
       
        _monitorCamera.targetTexture = _renderTexture;
        _rawImageDisplay.texture = _renderTexture;

        HideInfo();
    }

    private void LateUpdate()
    {
        MG_HexCellData cellUnderMouse = MG_GameManager.GlobalHexMap.TryGetCell(Camera.main.ScreenToWorldPoint(Input.mousePosition));

        if (cellUnderMouse.IsValid())// && MG_GameManager.TurnManager.CurrentPlayer.IsCellBlackFog(cellUnderMouse.pos) == false
        {
            if (!_isVisible)
            {
                ShowInfo();
            }
           
            if (!_currentCell.EqualsUID(cellUnderMouse))
            {
                _currentCell = cellUnderMouse;
                UpdateMousePos();
                ///UpdateLayerImages();
                UpdateLabels();
                UpdateMonitorCamera();
                ColoredDebug.CLog(gameObject, "<color=cyan>MGUI_CellMonitorController:</color> Обновление информации для новой клетки <color=yellow>{0}</color>.", _ColoredDebug, _currentCell.pos);

                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRectTransform);
                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRectTransform);
            }
            UpdatePanelPosition();
        }
        /**
        else
        {
            if (_isVisible)
            {
                ///HideInfo();
            }
        }
        **/
   
    }
    #endregion Методы UNITY

    #region Личные методы
    private void ShowInfo()
    {
        _isVisible = true;
        _canvas.transform.DOScale(1f, 0.2f).From(0.9f).SetEase(Ease.OutBack);
        _canvas.SetActive(true);
        _monitorCamera.gameObject.SetActive(true);
        ColoredDebug.CLog(gameObject, "<color=lime>MGUI_CellInformationController:</color> Панель информации <color=green>открыта</color>.", _ColoredDebug);
    }

    private void HideInfo()
    {
        _isVisible = false;
        _canvas.SetActive(false);
        _monitorCamera.gameObject.SetActive(false);
        ColoredDebug.CLog(gameObject, "<color=lime>MGUI_CellInformationController:</color> Панель информации <color=orange>закрыта</color>.", _ColoredDebug);
    }

    private void UpdateMousePos()
    {
        Vector3 targetPosition = Input.mousePosition + _offset;
        _canvas.transform.position = Vector3.Lerp(_canvas.transform.position, targetPosition, _followSpeed * Time.deltaTime);
    }

    private void ClearAllLayers()
    {
        // Сбрасываем все изображения и текстовые поля
        _layer_01_Cell.sprite = null; _layer_01_Cell.enabled = false;
        _layer_02_CellObjects.sprite = null; _layer_02_CellObjects.enabled = false;
        _layer_02_Building.sprite = null; _layer_02_Building.enabled = false;
        _layer_03_River.sprite = null; _layer_03_River.enabled = false;
        _layer_04_RiverBetweenCell_Water.sprite = null; _layer_04_RiverBetweenCell_Water.enabled = false;
        _layer_05_RiverBetweenCell_Toxic.sprite = null; _layer_05_RiverBetweenCell_Toxic.enabled = false;
        _layer_06_RiverBetweenCell_Lava.sprite = null; _layer_06_RiverBetweenCell_Lava.enabled = false;
        _layer_07_Cliffs.sprite = null; _layer_07_Cliffs.enabled = false;
        _layer_08_EarthquakeTrench.sprite = null; _layer_08_EarthquakeTrench.enabled = false;
        _layer_09_Height.sprite = null; _layer_09_Height.enabled = false;
        _layer_10_Border.sprite = null; _layer_10_Border.enabled = false;
        _layer_11_Resource.sprite = null; _layer_11_Resource.enabled = false;
        _layer_12_Road_DirtyRoad.sprite = null; _layer_12_Road_DirtyRoad.enabled = false;
        _layer_13_Road_Highway.sprite = null; _layer_13_Road_Highway.enabled = false;
        _layer_14_Road_Rail.sprite = null; _layer_14_Road_Rail.enabled = false;
        _layer_15_Division.sprite = null; _layer_15_Division.enabled = false;
        _factionIcon.sprite = null; _factionIcon.enabled = false;
    }

    private void UpdateLayerImages()
    {
        ClearAllLayers();
        var map = MG_GameManager.GlobalHexMap;
        Vector2Int pos = _currentCell.pos;

        // Ground & Objects
        _layer_01_Cell.sprite = _currentCell.tileGround?.sprite; _layer_01_Cell.enabled = _layer_01_Cell.sprite != null;
        _layer_02_CellObjects.sprite = _currentCell.tileObject?.sprite; _layer_02_CellObjects.enabled = _layer_02_CellObjects.sprite != null;

        // Building
        if (map.HasBuildingOnCell(pos))
        {
            MG_Building building = map.GetBuildingOnCell(pos);
            _layer_02_Building.sprite = building.Type.BuildingSprite;
            _layer_02_Building.enabled = true;
        }

        // Rivers
        if (map.HasRiver(pos))
        {
            _layer_03_River.sprite = map.Rivers_UNSAFE[pos].GetRiverType().Tile.sprite;
            _layer_03_River.enabled = true;
        }

        if (map.HasAnyRiverBetweenCells(pos, LiquidType.Water)) { _layer_04_RiverBetweenCell_Water.sprite = map.GetRiversBetweenCellsData(pos, LiquidType.Water).GetRiverBetweenCellsType().Tile.sprite; _layer_04_RiverBetweenCell_Water.enabled = true; }
        if (map.HasAnyRiverBetweenCells(pos, LiquidType.Toxic)) { _layer_05_RiverBetweenCell_Toxic.sprite = map.GetRiversBetweenCellsData(pos, LiquidType.Toxic).GetRiverBetweenCellsType().Tile.sprite; _layer_05_RiverBetweenCell_Toxic.enabled = true; }
        if (map.HasAnyRiverBetweenCells(pos, LiquidType.Lava)) { _layer_06_RiverBetweenCell_Lava.sprite = map.GetRiversBetweenCellsData(pos, LiquidType.Lava).GetRiverBetweenCellsType().Tile.sprite; _layer_06_RiverBetweenCell_Lava.enabled = true; }

        // Cliffs & Trenches
        if (map.HasAnyCliffs(pos)) { _layer_07_Cliffs.sprite = map.GetCliffsData(pos).GetCliffsType().Tile.sprite; _layer_07_Cliffs.enabled = true; }
        if (map.HasAnyEarthquakeTrench(pos)) { _layer_08_EarthquakeTrench.sprite = map.GetEarthquakeTrenchData(pos).GetEarthquakeTrenchType().Tile.sprite; _layer_08_EarthquakeTrench.enabled = true; }

        // Height
        if (map.HasAnyHeight(pos) && map.GetHeightData(pos).height != 0) { _layer_09_Height.sprite = map.GetHeightData(pos).type.Tile.sprite; _layer_09_Height.enabled = true; }

        // Borders
        if (map.HasAnyBorder(pos))
        {
            MG_HexBorderData borderData = map.GetBorderData(pos);
            _layer_10_Border.sprite = borderData.Type.Tile.sprite;
            _layer_10_Border.color = borderData.Faction.Color;
            _layer_10_Border.enabled = true;
            _factionIcon.sprite = borderData.Faction.Emblem;
            _factionIcon.enabled = true;
        }

        // Resource
        if (map.HasAnyResources(pos)) { _layer_11_Resource.sprite = map.GetResourceData(pos).ResourceType.ObjectVariant.sprite; _layer_11_Resource.enabled = true; }

        // Roads
        if (map.HasRoad(pos, RoadCategory.DirtRoad)) { _layer_12_Road_DirtyRoad.sprite = map.GetRoad(pos, RoadCategory.DirtRoad).GetRoadType().Tile.sprite; _layer_12_Road_DirtyRoad.enabled = true; }
        if (map.HasRoad(pos, RoadCategory.Highway)) { _layer_13_Road_Highway.sprite = map.GetRoad(pos, RoadCategory.Highway).GetRoadType().Tile.sprite; _layer_13_Road_Highway.enabled = true; }
        if (map.HasRoad(pos, RoadCategory.RailRoad)) { _layer_14_Road_Rail.sprite = map.GetRoad(pos, RoadCategory.RailRoad).GetRoadType().Tile.sprite; _layer_14_Road_Rail.enabled = true; }

        // Division
        if (map.IsCellOccupied(pos))
        {
            var division = map.GetOccupyingUnits(pos).First();
            _layer_15_Division.sprite = division.Icon.sprite;
            _layer_15_Division.color = division.Side.Color;
            _layer_15_Division.enabled = true;
        }

        ColoredDebug.CLog(gameObject, "<color=cyan>MGUI_CellInformationController:</color> Обновлены изображения для клетки <color=yellow>{0}</color>.", _ColoredDebug, pos);
    }


    private void UpdateLabels()
    {
        var map = MG_GameManager.GlobalHexMap;
        Vector2Int pos = _currentCell.pos;
        MG_HexCellType cellType = _currentCell.cellType;

        _label_biome.text = $"Biome: {cellType.BiomeType}";
        _label_feature.text = $"Feature: {cellType.Feature}";
        _label_terrain.text = $"Terrain: {cellType.Terrain}";

        _label_factionName.text = map.HasAnyBorder(pos) ? $"Owner: {map.GetBorderOwner(pos).FactionName}" : "Owner: None";

        string roadInfo = "Road: ";
        if (map.HasRoad(pos, RoadCategory.RailRoad)) roadInfo += "Railroad ";
        if (map.HasRoad(pos, RoadCategory.Highway)) roadInfo += "Highway ";
        if (map.HasRoad(pos, RoadCategory.DirtRoad)) roadInfo += "Dirt Rd.";
        if (roadInfo == "Road: ") roadInfo += "None";
        _label_road.text = roadInfo;

        _label_river.text = map.HasRiver(pos) ? $"River: {map.Rivers_UNSAFE[pos].GetRiverType().LiquidType}" : "River: None";
        _label_riverBetweenCells.text = map.HasAnyRiverBetweenCells(pos, LiquidType.None) ? "River (side): Yes" : "River (side): No";

        if (map.HasBuildingOnCell(pos))
        {
            var building = map.GetBuildingOnCell(pos);
            _label_BuildingTypeName.text = $"Building: {building.Type.BuildingName}";
            _label_BuildingCityName.text = $"Name: {building.GetCityName()}";
        }
        else
        {
            _label_BuildingTypeName.text = "Building: None";
            _label_BuildingCityName.text = "Name: -";
        }
        ColoredDebug.CLog(gameObject, "<color=cyan>MGUI_CellInformationController:</color> Обновлены надписи для клетки <color=yellow>{0}</color>.", _ColoredDebug, pos);
    }

    private void UpdatePanelPosition()
    {
        Vector3 targetPosition = Input.mousePosition + _offset;
        _canvas.transform.position = Vector3.Lerp(_canvas.transform.position, targetPosition, _followSpeed * Time.deltaTime);
    }

    private void UpdateMonitorCamera()
    {
        Vector3 cellWorldPos = _currentCell.worldPos;
        _monitorCamera.transform.position = new Vector3(cellWorldPos.x, cellWorldPos.y, _monitorCamera.transform.position.z);
        _monitorCamera.orthographicSize = _cameraZoom;
    }
    #endregion Личные методы

    #region Методы UNITY EDITOR
#if UNITY_EDITOR
    [Button("Создать и назначить Image компоненты"), BoxGroup("Editor Tools"), GUIColor(0.4f, 0.8f, 1f)]
    private void CreateImageComponents(GameObject parentContainer)
    {
        Transform parentTransform = (parentContainer != null) ? parentContainer.transform : this.transform;

        var fields = this.GetType().GetFields(BindingFlags.NonPublic | BindingFlags.Instance)
            .Where(f => f.FieldType == typeof(Image));

        foreach (var field in fields)
        {
            if (field.GetValue(this) as Image != null) continue;

            string gameObjectName = field.Name;
            Transform child = parentTransform.Find(gameObjectName);
            GameObject newObj;
            if (child == null)
            {
                newObj = new GameObject(gameObjectName);
                newObj.transform.SetParent(parentTransform, false);
                ColoredDebug.CLog(gameObject, $"<color=lime>Editor:</color> Создан GameObject для Image <color=yellow>{gameObjectName}</color>.", _ColoredDebug);
            }
            else
            {
                newObj = child.gameObject;
            }

            Image imageComponent = newObj.GetComponent<Image>();
            if (imageComponent == null)
            {
                imageComponent = newObj.AddComponent<Image>();
            }

            field.SetValue(this, imageComponent);
            EditorUtility.SetDirty(this);
            ColoredDebug.CLog(gameObject, $"<color=cyan>Editor:</color> Назначен Image-компонент для поля <color=yellow>{gameObjectName}</color>.", _ColoredDebug);
        }
    }

    [Button("Создать и назначить Text компоненты"), BoxGroup("Editor Tools"), GUIColor(1f, 0.8f, 0.4f)]
    private void CreateTextComponents(GameObject parentContainer)
    {
        Transform parentTransform = (parentContainer != null) ? parentContainer.transform : this.transform;

        var fields = this.GetType().GetFields(BindingFlags.NonPublic | BindingFlags.Instance)
            .Where(f => f.FieldType == typeof(TextMeshProUGUI));

        foreach (var field in fields)
        {
            if (field.GetValue(this) as TextMeshProUGUI != null) continue;

            string gameObjectName = field.Name;
            Transform child = parentTransform.Find(gameObjectName);
            GameObject newObj;
            if (child == null)
            {
                newObj = new GameObject(gameObjectName);
                newObj.transform.SetParent(parentTransform, false);
                ColoredDebug.CLog(gameObject, $"<color=lime>Editor:</color> Создан GameObject для Text <color=yellow>{gameObjectName}</color>.", _ColoredDebug);
            }
            else
            {
                newObj = child.gameObject;
            }

            TextMeshProUGUI textComponent = newObj.GetComponent<TextMeshProUGUI>();
            if (textComponent == null)
            {
                textComponent = newObj.AddComponent<TextMeshProUGUI>();
                textComponent.text = "Sample Text";
                textComponent.fontSize = 14;
                textComponent.alignment = TextAlignmentOptions.Center;
            }

            field.SetValue(this, textComponent);
            EditorUtility.SetDirty(this);
            ColoredDebug.CLog(gameObject, $"<color=cyan>Editor:</color> Назначен Text-компонент для поля <color=yellow>{gameObjectName}</color>.", _ColoredDebug);
        }
    }

    [Button("Заполнить Labels текстом по-умолчанию"), BoxGroup("Editor Tools"), GUIColor(0.4f, 1f, 0.8f)]
    private void FillLabelsWithDefaultText()
    {
        // Находим все поля типа TextMeshProUGUI в этом классе
        var fields = this.GetType().GetFields(BindingFlags.NonPublic | BindingFlags.Instance)
            .Where(f => f.FieldType == typeof(TextMeshProUGUI));

        foreach (var field in fields)
        {
            // Получаем сам компонент, который назначен на это поле
            TextMeshProUGUI textComponent = field.GetValue(this) as TextMeshProUGUI;

            if (textComponent != null)
            {
                // 1. Убираем префикс '_label_' из имени поля
                string baseName = field.Name.Replace("_label_", "");

                // 2. Превращаем "верблюжий" регистр (camelCase) в обычные слова
                // Например, "BuildingCityName" станет "Building City Name"
                string formattedName = Regex.Replace(baseName, "([A-Z])", " $1").Trim();

                // 3. Делаем первую букву заглавной
                formattedName = char.ToUpper(formattedName[0]) + formattedName.Substring(1);

                // 4. Устанавливаем новый текст
                textComponent.text = $"{formattedName}: -";

                // 5. Помечаем объект как измененный, чтобы Unity сохранил изменения
                EditorUtility.SetDirty(textComponent);
                ColoredDebug.CLog(gameObject, $"<color=cyan>Editor:</color> Установлен текст по-умолчанию для <color=yellow>{field.Name}</color>.", _ColoredDebug);
            }
            else
            {
                ColoredDebug.CLog(gameObject, $"<color=orange>Editor:</color> Text-компонент для поля <color=yellow>{field.Name}</color> не назначен. Пропущено.", _ColoredDebug);
            }
        }
    }
#endif
    #endregion
}

