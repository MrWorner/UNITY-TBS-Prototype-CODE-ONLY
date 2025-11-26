using MG_HexGameTBS.GameManager;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace MG_HexGameTBS.Map
{
    public class MG_Cursor : MonoBehaviour
    {
        public enum SpriteType
        {
            None,
            LandBrush_Gridx1,
            LandBrush_Gridx2,
            LandBrush_Gridx3,
            LandBrush_GridFill,
            LandBrush_GridReplace,
            //LandBrush_GridDynamic
            LandBrush_Erasor_x1,
            LandBrush_Erasor_x2,
            LandBrush_Erasor_x3,

            RiverBrush_Water,
            RiverBrush_Toxic,
            RiverBrush_Lava,
            RiverBrush_Erasor_x1,
            RiverBrush_Erasor_x2,
            RiverBrush_Erasor_x3,
            RiverBrush_Erasor_dynamic,

            RiverBetweenCells_Water,
            RiverBetweenCells_Toxic,
            RiverBetweenCells_Lava,
            RiverBetweenCells_Erasor_OneSide,
            RiverBetweenCells_Erasor_x1,
            RiverBetweenCells_Erasor_x2,
            RiverBetweenCells_Erasor_x3,
            RiverBetweenCells_Erasor_dynamic,

            Cliffs_Place,
            Cliffs_Erasor_OneSide,
            Cliffs_Erasor_x1,
            Cliffs_Erasor_x2,
            Cliffs_Erasor_x3,
            Cliffs_Erasor_dynamic,

            EarthquakeTrench_Place,
            EarthquakeTrench_Erasor_OneSide,
            EarthquakeTrench_Erasor_x1,
            EarthquakeTrench_Erasor_x2,
            EarthquakeTrench_Erasor_x3,
            EarthquakeTrench_Erasor_dynamic,

            ResourceBrush_Gridx1,
            ResourceBrush_Gridx2,
            ResourceBrush_Gridx3,
            ResourceBrush_GridFill,
            ResourceBrush_GridReplace,
            ResourceBrush_Erasor_x1,
            ResourceBrush_Erasor_x2,
            ResourceBrush_Erasor_x3,

            RoadBrush_DirtRoad,
            RoadBrush_Highway,
            RoadBrush_RailRoad,
            RoadBrush_Erasor_x1,
            RoadBrush_Erasor_x2,
            RoadBrush_Erasor_x3,
            RoadBrush_Erasor_dynamic,

            BorderBrush_Gridx1,
            BorderBrush_Gridx2,
            BorderBrush_Gridx3,
            BorderBrush_GridFill,
            BorderBrush_GridReplace,
            //BorderBrush_GridDynamic
            BorderBrush_Erasor_x1,
            BorderBrush_Erasor_x2,
            BorderBrush_Erasor_x3,

            HeightBrush_Gridx1,
            HeightBrush_Gridx2,
            HeightBrush_Gridx3,
            HeightBrush_GridFill,
            HeightBrush_GridReplace,
            //HeightBrush_GridDynamic
            HeightBrush_Erasor_x1,
            HeightBrush_Erasor_x2,
            HeightBrush_Erasor_x3,

            BiomeBuilder_Gridx1,
            BiomeBuilder_Gridx2,
            BiomeBuilder_Gridx3,
            BiomeBuilder_GridFill,
            BiomeBuilder_GridReplace,
            //BiomeBuilder_GridDynamic
            BiomeBuilder_Erasor_x1,
            BiomeBuilder_Erasor_x2,
            BiomeBuilder_Erasor_x3,
            DeployMCV
        }
        private static MG_Cursor instance;

        [PropertyOrder(-1), BoxGroup("Спрайты курсоров"), Required(InfoMessageType.Error), SerializeField] private Sprite _editorCursor_Grid_x1;
        [PropertyOrder(-1), BoxGroup("Спрайты курсоров"), Required(InfoMessageType.Error), SerializeField] private Sprite _editorCursor_Grid_Fill;

        [PropertyOrder(-1), BoxGroup("Спрайты курсоров"), Required(InfoMessageType.Error), SerializeField] private Sprite _editorCursor_Grid_Repalce;

        [PropertyOrder(-1), BoxGroup("Спрайты курсоров"), Required(InfoMessageType.Error), SerializeField] private Sprite _editorCursor_RiverBrush_Water;
        [PropertyOrder(-1), BoxGroup("Спрайты курсоров"), Required(InfoMessageType.Error), SerializeField] private Sprite _editorCursor_RiverBrush_Toxic;
        [PropertyOrder(-1), BoxGroup("Спрайты курсоров"), Required(InfoMessageType.Error), SerializeField] private Sprite _editorCursor_RiverBrush_Lava;

        [PropertyOrder(-1), BoxGroup("Спрайты курсоров"), Required(InfoMessageType.Error), SerializeField] private Sprite _editorCursor_RoadBrush_DirtRoad;
        [PropertyOrder(-1), BoxGroup("Спрайты курсоров"), Required(InfoMessageType.Error), SerializeField] private Sprite _editorCursor_RoadBrush_Highway;
        [PropertyOrder(-1), BoxGroup("Спрайты курсоров"), Required(InfoMessageType.Error), SerializeField] private Sprite _editorCursor_RoadBrush_Railroad;

        [PropertyOrder(-1), BoxGroup("Спрайты курсоров"), Required(InfoMessageType.Error), SerializeField] private Tile _editorCursor_GridTile;
        [PropertyOrder(-1), BoxGroup("Спрайты курсоров"), Required(InfoMessageType.Error), SerializeField] private Tile _editorCursor_GridErasorTile;
         [PropertyOrder(-1), BoxGroup("Спрайты курсоров"), Required(InfoMessageType.Error), SerializeField] private Sprite _cursor_DeployMCV;
        //[PropertyOrder(-1), BoxGroup("Спрайты курсоров"), Required(InfoMessageType.Error), SerializeField] private Sprite _editorCursor_Grid_Eraser;

        [BoxGroup("DEBUG"), SerializeField] private SpriteType _spriteType = SpriteType.None;
        [BoxGroup("DEBUG"), SerializeField] private bool _isBrushCreationActive = false;


        public SpriteType SpriteT { get => _spriteType; }
        public Tile EditorCursor_GridErasorTile { get => _editorCursor_GridErasorTile; }

        private void Awake()
        {
            if (!instance)
                instance = this;
            else
                Debug.Log("<color=red>MG_Cursor Awake(): MG_Cursor может быть только один компонент на Сцене, другие не нужны.</color>", this);

            if (_editorCursor_Grid_x1 == null) Debug.Log("<color=red>MG_Cursor Awake(): '_editorCursor_Grid_x1' не задан!</color>", this);
            if (_editorCursor_Grid_Fill == null) Debug.Log("<color=red>MG_Cursor Awake(): '_editorCursor_Grid_Fill' не задан!</color>", this);
            if (_editorCursor_Grid_Repalce == null) Debug.Log("<color=red>MG_Cursor Awake(): '_editorCursor_Grid_Repalce' не задан!</color>", this);
            if (_editorCursor_GridTile == null) Debug.Log("<color=red>MG_Cursor Awake(): '_editorCursor_GridTile' не задан!</color>", this);
            if (_editorCursor_GridErasorTile == null) Debug.Log("<color=red>MG_Cursor Awake(): '_editorCursor_GridErasorTile' не задан!</color>", this);

            if (_editorCursor_RiverBrush_Water == null) Debug.Log("<color=red>MG_Cursor Awake(): '_editorCursor_RiverBrush_Water' не задан!</color>", this);
            if (_editorCursor_RiverBrush_Toxic == null) Debug.Log("<color=red>MG_Cursor Awake(): '_editorCursor_RiverBrush_Toxic' не задан!</color>", this);
            if (_editorCursor_RiverBrush_Lava == null) Debug.Log("<color=red>MG_Cursor Awake(): '_editorCursor_RiverBrush_Lava' не задан!</color>", this);

            if (_editorCursor_RoadBrush_DirtRoad == null) Debug.Log("<color=red>MG_Cursor Awake(): '_editorCursor_RoadBrush_DirtRoad' не задан!</color>", this);
            if (_editorCursor_RoadBrush_Highway == null) Debug.Log("<color=red>MG_Cursor Awake(): '_editorCursor_RoadBrush_Highway' не задан!</color>", this);
            if (_editorCursor_RoadBrush_Railroad == null) Debug.Log("<color=red>MG_Cursor Awake(): '_editorCursor_RoadBrush_Railroad' не задан!</color>", this);
            if (_cursor_DeployMCV == null) Debug.Log("<color=red>MG_Cursor Awake(): '_cursor_DeployMCV' не задан!</color>", this);

            //if (_editorCursor_Grid_Eraser == null) Debug.Log("<color=red>MG_Cursor Awake(): '_editorCursor_Grid_Eraser' не задан!</color>", this);
        }

        public void SetCursorIcon(SpriteType spriteType)
        {
            _spriteType = spriteType;

            if (_isBrushCreationActive)
            {
                Tilemap ghostTilemap = MG_GameManager.GlobalHexMap.GhostTileMap1;
                ghostTilemap.ClearAllTiles();
                _isBrushCreationActive = false;
            }

            switch (spriteType)
            {
                case SpriteType.None:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;

                case SpriteType.LandBrush_Gridx1:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.LandBrush_Gridx2:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.LandBrush_Gridx3:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.LandBrush_GridFill:
                    GetComponent<SpriteRenderer>().sprite = _editorCursor_Grid_Fill;
                    break;
                case SpriteType.LandBrush_GridReplace:
                    GetComponent<SpriteRenderer>().sprite = _editorCursor_Grid_Repalce;
                    break;
                case SpriteType.LandBrush_Erasor_x1:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.LandBrush_Erasor_x2:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.LandBrush_Erasor_x3:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;

                case SpriteType.RiverBrush_Water:
                    GetComponent<SpriteRenderer>().sprite = _editorCursor_RiverBrush_Water;
                    break;
                case SpriteType.RiverBrush_Toxic:
                    GetComponent<SpriteRenderer>().sprite = _editorCursor_RiverBrush_Toxic;
                    break;
                case SpriteType.RiverBrush_Lava:
                    GetComponent<SpriteRenderer>().sprite = _editorCursor_RiverBrush_Lava;
                    break;
                case SpriteType.RiverBrush_Erasor_x1:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.RiverBrush_Erasor_x2:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.RiverBrush_Erasor_x3:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.RiverBrush_Erasor_dynamic:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;

                case SpriteType.RiverBetweenCells_Water:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.RiverBetweenCells_Toxic:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.RiverBetweenCells_Lava:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.RiverBetweenCells_Erasor_OneSide:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.RiverBetweenCells_Erasor_x1:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.RiverBetweenCells_Erasor_x2:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.RiverBetweenCells_Erasor_x3:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.RiverBetweenCells_Erasor_dynamic:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;

                case SpriteType.Cliffs_Place:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.Cliffs_Erasor_OneSide:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.Cliffs_Erasor_x1:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.Cliffs_Erasor_x2:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.Cliffs_Erasor_x3:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.Cliffs_Erasor_dynamic:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                    break;

                case SpriteType.EarthquakeTrench_Place:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.EarthquakeTrench_Erasor_OneSide:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.EarthquakeTrench_Erasor_x1:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.EarthquakeTrench_Erasor_x2:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.EarthquakeTrench_Erasor_x3:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.EarthquakeTrench_Erasor_dynamic:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;

                case SpriteType.RoadBrush_DirtRoad:
                    GetComponent<SpriteRenderer>().sprite = _editorCursor_RoadBrush_DirtRoad;
                    break;
                case SpriteType.RoadBrush_Highway:
                    GetComponent<SpriteRenderer>().sprite = _editorCursor_RoadBrush_Highway;
                    break;
                case SpriteType.RoadBrush_RailRoad:
                    GetComponent<SpriteRenderer>().sprite = _editorCursor_RoadBrush_Railroad;
                    break;
                case SpriteType.RoadBrush_Erasor_x1:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.RoadBrush_Erasor_x2:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.RoadBrush_Erasor_x3:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.RoadBrush_Erasor_dynamic:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;

                case SpriteType.ResourceBrush_Gridx1:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.ResourceBrush_Gridx2:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.ResourceBrush_Gridx3:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.ResourceBrush_GridFill:
                    GetComponent<SpriteRenderer>().sprite = _editorCursor_Grid_Fill;
                    break;
                case SpriteType.ResourceBrush_GridReplace:
                    GetComponent<SpriteRenderer>().sprite = _editorCursor_Grid_Repalce;
                    break;
                case SpriteType.ResourceBrush_Erasor_x1:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.ResourceBrush_Erasor_x2:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.ResourceBrush_Erasor_x3:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;

                case SpriteType.BorderBrush_Gridx1:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.BorderBrush_Gridx2:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.BorderBrush_Gridx3:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.BorderBrush_GridFill:
                    GetComponent<SpriteRenderer>().sprite = _editorCursor_Grid_Fill;
                    break;
                case SpriteType.BorderBrush_GridReplace:
                    GetComponent<SpriteRenderer>().sprite = _editorCursor_Grid_Repalce;
                    break;
                case SpriteType.BorderBrush_Erasor_x1:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.BorderBrush_Erasor_x2:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.BorderBrush_Erasor_x3:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;



                case SpriteType.BiomeBuilder_Gridx1:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.BiomeBuilder_Gridx2:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.BiomeBuilder_Gridx3:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.BiomeBuilder_GridFill:
                    GetComponent<SpriteRenderer>().sprite = _editorCursor_Grid_Fill;
                    break;
                case SpriteType.BiomeBuilder_GridReplace:
                    GetComponent<SpriteRenderer>().sprite = _editorCursor_Grid_Repalce;
                    break;
                case SpriteType.BiomeBuilder_Erasor_x1:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.BiomeBuilder_Erasor_x2:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.BiomeBuilder_Erasor_x3:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.HeightBrush_Gridx1:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.HeightBrush_Gridx2:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.HeightBrush_Gridx3:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.HeightBrush_GridFill:
                    GetComponent<SpriteRenderer>().sprite = _editorCursor_Grid_Fill;
                    break;
                case SpriteType.HeightBrush_GridReplace:
                    GetComponent<SpriteRenderer>().sprite = _editorCursor_Grid_Repalce;
                    break;
                case SpriteType.HeightBrush_Erasor_x1:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.HeightBrush_Erasor_x2:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;
                case SpriteType.HeightBrush_Erasor_x3:
                    GetComponent<SpriteRenderer>().sprite = null;
                    break;                    
                case SpriteType.DeployMCV:
                    GetComponent<SpriteRenderer>().sprite = _cursor_DeployMCV;
                    break;
                default:
                    GetComponent<SpriteRenderer>().sprite = _editorCursor_Grid_x1;
                    break;


            }
        }

        public void MoveCursorMultiTileIconsIfSet(Vector3 pos)
        {
            transform.position = new Vector3(pos.x, pos.y, 0);

            switch (_spriteType)
            {
                case SpriteType.None:
                    break;

                case SpriteType.LandBrush_Gridx1:
                    GenerateBrushSizeOnGhostMap(pos, 1, _editorCursor_GridTile);
                    break;
                case SpriteType.LandBrush_Gridx2:
                    GenerateBrushSizeOnGhostMap(pos, 3, _editorCursor_GridTile);
                    break;
                case SpriteType.LandBrush_Gridx3:
                    GenerateBrushSizeOnGhostMap(pos, 6, _editorCursor_GridTile);
                    break;
                case SpriteType.LandBrush_GridFill:
                    break;
                case SpriteType.LandBrush_GridReplace:
                    break;
                case SpriteType.LandBrush_Erasor_x1:
                    GenerateBrushSizeOnGhostMap(pos, 1, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.LandBrush_Erasor_x2:
                    GenerateBrushSizeOnGhostMap(pos, 3, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.LandBrush_Erasor_x3:
                    GenerateBrushSizeOnGhostMap(pos, 6, _editorCursor_GridErasorTile);
                    break;

                case SpriteType.RiverBrush_Water:
                    break;
                case SpriteType.RiverBrush_Toxic:
                    break;
                case SpriteType.RiverBrush_Lava:
                    break;
                case SpriteType.RiverBrush_Erasor_x1:
                    GenerateBrushSizeOnGhostMap(pos, 1, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.RiverBrush_Erasor_x2:
                    GenerateBrushSizeOnGhostMap(pos, 3, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.RiverBrush_Erasor_x3:
                    GenerateBrushSizeOnGhostMap(pos, 6, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.RiverBrush_Erasor_dynamic:
                    break;

                case SpriteType.RiverBetweenCells_Water:
                    break;
                case SpriteType.RiverBetweenCells_Toxic:
                    break;
                case SpriteType.RiverBetweenCells_Lava:
                    break;
                case SpriteType.RiverBetweenCells_Erasor_OneSide:
                    break;
                case SpriteType.RiverBetweenCells_Erasor_x1:
                    GenerateBrushSizeOnGhostMap(pos, 1, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.RiverBetweenCells_Erasor_x2:
                    GenerateBrushSizeOnGhostMap(pos, 3, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.RiverBetweenCells_Erasor_x3:
                    GenerateBrushSizeOnGhostMap(pos, 6, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.RiverBetweenCells_Erasor_dynamic:
                    break;

                case SpriteType.Cliffs_Place:
                    break;
                case SpriteType.Cliffs_Erasor_OneSide:
                    break;
                case SpriteType.Cliffs_Erasor_x1:
                    GenerateBrushSizeOnGhostMap(pos, 1, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.Cliffs_Erasor_x2:
                    GenerateBrushSizeOnGhostMap(pos, 3, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.Cliffs_Erasor_x3:
                    GenerateBrushSizeOnGhostMap(pos, 6, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.Cliffs_Erasor_dynamic:
                    break;

                case SpriteType.EarthquakeTrench_Place:
                    break;
                case SpriteType.EarthquakeTrench_Erasor_OneSide:
                    break;
                case SpriteType.EarthquakeTrench_Erasor_x1:
                    GenerateBrushSizeOnGhostMap(pos, 1, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.EarthquakeTrench_Erasor_x2:
                    GenerateBrushSizeOnGhostMap(pos, 3, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.EarthquakeTrench_Erasor_x3:
                    GenerateBrushSizeOnGhostMap(pos, 6, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.EarthquakeTrench_Erasor_dynamic:
                    break;

                case SpriteType.RoadBrush_DirtRoad:
                    break;
                case SpriteType.RoadBrush_Highway:
                    break;
                case SpriteType.RoadBrush_RailRoad:
                    break;
                case SpriteType.RoadBrush_Erasor_x1:
                    GenerateBrushSizeOnGhostMap(pos, 1, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.RoadBrush_Erasor_x2:
                    GenerateBrushSizeOnGhostMap(pos, 3, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.RoadBrush_Erasor_x3:
                    GenerateBrushSizeOnGhostMap(pos, 6, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.RoadBrush_Erasor_dynamic:
                    break;

                case SpriteType.ResourceBrush_Gridx1:
                    GenerateBrushSizeOnGhostMap(pos, 1, _editorCursor_GridTile);
                    break;
                case SpriteType.ResourceBrush_Gridx2:
                    GenerateBrushSizeOnGhostMap(pos, 3, _editorCursor_GridTile);
                    break;
                case SpriteType.ResourceBrush_Gridx3:
                    GenerateBrushSizeOnGhostMap(pos, 6, _editorCursor_GridTile);
                    break;
                case SpriteType.ResourceBrush_GridFill:
                    break;
                case SpriteType.ResourceBrush_GridReplace:
                    break;
                case SpriteType.ResourceBrush_Erasor_x1:
                    GenerateBrushSizeOnGhostMap(pos, 1, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.ResourceBrush_Erasor_x2:
                    GenerateBrushSizeOnGhostMap(pos, 3, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.ResourceBrush_Erasor_x3:
                    GenerateBrushSizeOnGhostMap(pos, 6, _editorCursor_GridErasorTile);
                    break;

                case SpriteType.BorderBrush_Gridx1:
                    GenerateBrushSizeOnGhostMap(pos, 1, _editorCursor_GridTile);
                    break;
                case SpriteType.BorderBrush_Gridx2:
                    GenerateBrushSizeOnGhostMap(pos, 3, _editorCursor_GridTile);
                    break;
                case SpriteType.BorderBrush_Gridx3:
                    GenerateBrushSizeOnGhostMap(pos, 6, _editorCursor_GridTile);
                    break;
                case SpriteType.BorderBrush_GridFill:
                    break;
                case SpriteType.BorderBrush_GridReplace:
                    break;
                case SpriteType.BorderBrush_Erasor_x1:
                    GenerateBrushSizeOnGhostMap(pos, 1, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.BorderBrush_Erasor_x2:
                    GenerateBrushSizeOnGhostMap(pos, 3, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.BorderBrush_Erasor_x3:
                    GenerateBrushSizeOnGhostMap(pos, 6, _editorCursor_GridErasorTile);
                    break;

                case SpriteType.BiomeBuilder_Gridx1:
                    GenerateBrushSizeOnGhostMap(pos, 1, _editorCursor_GridTile);
                    break;
                case SpriteType.BiomeBuilder_Gridx2:
                    GenerateBrushSizeOnGhostMap(pos, 3, _editorCursor_GridTile);
                    break;
                case SpriteType.BiomeBuilder_Gridx3:
                    GenerateBrushSizeOnGhostMap(pos, 6, _editorCursor_GridTile);
                    break;
                case SpriteType.BiomeBuilder_GridFill:
                    break;
                case SpriteType.BiomeBuilder_GridReplace:
                    break;
                case SpriteType.BiomeBuilder_Erasor_x1:
                    GenerateBrushSizeOnGhostMap(pos, 1, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.BiomeBuilder_Erasor_x2:
                    GenerateBrushSizeOnGhostMap(pos, 3, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.BiomeBuilder_Erasor_x3:
                    GenerateBrushSizeOnGhostMap(pos, 6, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.HeightBrush_Gridx1:
                    GenerateBrushSizeOnGhostMap(pos, 1, _editorCursor_GridTile);
                    break;
                case SpriteType.HeightBrush_Gridx2:
                    GenerateBrushSizeOnGhostMap(pos, 3, _editorCursor_GridTile);
                    break;
                case SpriteType.HeightBrush_Gridx3:
                    GenerateBrushSizeOnGhostMap(pos, 6, _editorCursor_GridTile);
                    break;
                case SpriteType.HeightBrush_GridFill:
                    break;
                case SpriteType.HeightBrush_GridReplace:
                    break;
                case SpriteType.HeightBrush_Erasor_x1:
                    GenerateBrushSizeOnGhostMap(pos, 1, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.HeightBrush_Erasor_x2:
                    GenerateBrushSizeOnGhostMap(pos, 3, _editorCursor_GridErasorTile);
                    break;
                case SpriteType.HeightBrush_Erasor_x3:
                    GenerateBrushSizeOnGhostMap(pos, 6, _editorCursor_GridErasorTile);
                    break;
                default:
                    break;
            }
        }

        public void SetColor(Color color)
        {
            GetComponent<SpriteRenderer>().color = color;
        }

        public void ResetColor()
        {
            GetComponent<SpriteRenderer>().color = Color.white;
        }

        private void GenerateBrushSizeOnGhostMap(Vector3 worldPos, int depth, Tile chosenTile)
        {

            if (!_isBrushCreationActive)
            {
                _isBrushCreationActive = true;
            }

            MG_GameManager.GlobalHexMap.GhostTileMap1.ClearAllTiles();
            Vector3Int pos = (Vector3Int)MG_GameManager.GlobalHexMap.WorldToCellPos(worldPos);

            MG_GameManager.GlobalHexMap.GhostTileMap1.SetTile(pos, chosenTile);

            for (int i = 0; i < depth; i++)
            {
                HashSet<Vector3Int> ringCells = MG_GeometryHexFunctions.Cube_ring(MG_GeometryHexFunctions.Oddr_to_cube(pos), i);

                foreach (var hexCellPos in ringCells)
                {
                    var col = hexCellPos.x + (hexCellPos.z - (hexCellPos.z & 1)) / 2;
                    var row = hexCellPos.z;
                    var correctedPos = new Vector3Int(col, -row, 0);
                    MG_GameManager.GlobalHexMap.GhostTileMap1.SetTile(correctedPos, chosenTile);
                }
            }
        }
    }
}