using UnityEngine;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine.Tilemaps;
using MG_HexGameTBS.CellTracker;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Building;
using MG_HexGameTBS.Control.Strategy;

namespace MG_HexGameTBS.MapHighlighter
{
    public class MCVDeploymentHighlighter : MonoBehaviour
    {
        private static MCVDeploymentHighlighter _instance;
        public static MCVDeploymentHighlighter Instance { get => _instance; }

        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_VisibleCellTracker _cellTracker;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_BuildingLibrary _buildingLibrary;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_GlobalMapControl _mouseS_GlobalMapControl;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Sprite _hexHighlightedCell;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("SETTINGS"), SerializeField] private Color _resourceHighlightColor = Color.green;
        [BoxGroup("SETTINGS"), SerializeField] private Color _emptyHighlightColor = Color.red;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isActive;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_BuildingTypeSO _MCV;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private Tile _ghostTile_MCV;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private Tile _ghostTile_Land;
        #endregion Поля

        #region Свойства
        public bool IsActive { get => _isActive; }
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            _map = _map ?? MG_GameManager.GlobalHexMap;
            if (_map == null) DebugUtils.LogMissingReference(this, nameof(_map));
            if (_buildingLibrary == null) DebugUtils.LogMissingReference(this, nameof(_buildingLibrary));
            if (_mouseS_GlobalMapControl == null) DebugUtils.LogMissingReference(this, nameof(_mouseS_GlobalMapControl));
            if (_hexHighlightedCell == null) DebugUtils.LogMissingReference(this, nameof(_hexHighlightedCell));

            if (_instance != null && _instance != this)
            {
                DebugUtils.LogInstanceAlreadyExists(this, _instance);
            }
            else
            {
                _instance = this;
            }
        }

        private void Start()
        {
            _MCV = _buildingLibrary.GetElement("hq");
            if (_MCV == null) DebugUtils.LogMissingReference(this, nameof(_MCV));

            _ghostTile_MCV = ScriptableObject.CreateInstance<Tile>();
            Sprite sprite = _MCV.BuildingSprite;
            _ghostTile_MCV.sprite = sprite;

            _ghostTile_Land = ScriptableObject.CreateInstance<Tile>();
            _ghostTile_Land.sprite = _hexHighlightedCell;
        }
        #endregion Методы UNITY

        #region Публичные методы
        [Button]
        public void Activate()
        {
            if (_isActive) return;

            _cellTracker.OnNewVisibleCell += ProcessVisibleCell;
            _mouseS_GlobalMapControl.OnMouseInsideCell += OnInsideNewCell;
            _cellTracker.Activate();
            _isActive = true;
        }

        [Button]
        public void Deactivate()
        {
            if (!_isActive) return;

            _cellTracker.OnNewVisibleCell -= ProcessVisibleCell;
            _mouseS_GlobalMapControl.OnMouseInsideCell -= OnInsideNewCell;
            _cellTracker.Deactivate();
            _isActive = false;
            ClearAllHighlights();
        }
        #endregion Публичные методы

        #region Приватные методы
        private void ProcessVisibleCell(Vector2Int pos)
        {

        }

        private void ClearAllHighlights()
        {
            _map.GhostTileMap1.ClearAllTiles();
            _map.GhostTileMap3.ClearAllTiles();
        }

        private void OnInsideNewCell(Vector2Int pos)
        {
            ClearAllHighlights();

            if (_mouseS_GlobalMapControl.ChosenUnit == null)
            {
                Deactivate();
                return;
            }

            bool isWalkable = _mouseS_GlobalMapControl.ChosenUnit.Movement.IsWalkableCellPos(pos) || _map.HasRoad(pos);
            bool hasAnyEnemyBorder = _map.HasAnyBorder(pos) && _map.GetBorderOwner(pos) != _mouseS_GlobalMapControl.ChosenUnit.Side;
            bool isVisible = _mouseS_GlobalMapControl.ChosenUnit.Side.IsCellVisible(pos);
            bool canBuild = isWalkable && !hasAnyEnemyBorder && isVisible;
            HighlightNeighbours(2, pos, canBuild);

            _map.GhostTileMap3.SetTile((Vector3Int)pos, _ghostTile_MCV);
            _map.GhostTileMap3.SetTileFlags((Vector3Int)pos, TileFlags.None);

            Color color = Color.green;
            if (!canBuild)
            {
                color = Color.red;
                if (!isVisible)
                {
                    color = Color.yellow;
                }
            }

            _map.GhostTileMap3.SetColor((Vector3Int)pos, color);
        }

        private void HighlightNeighbours(int amount, Vector2Int pos, bool canBuildOnSelectedCell)
        {
            if (_mouseS_GlobalMapControl.ChosenUnit == null)
                return;

            Vector2Int startPos = pos;

            var positionsToCheck = new Queue<Vector2Int>();
            var visitedPositions = new HashSet<Vector2Int>();

            positionsToCheck.Enqueue(startPos);
            visitedPositions.Add(startPos);

            for (int i = 0; i < amount && positionsToCheck.Count > 0; i++)
            {
                int levelSize = positionsToCheck.Count;
                var nextLevelPositions = new HashSet<Vector2Int>();

                for (int j = 0; j < levelSize; j++)
                {
                    Vector2Int currentPos = positionsToCheck.Dequeue();

                    foreach (var neighborPos in _map.GetHexCellNeighborsPositions(currentPos))
                    {
                        if (!_map.IsValidCell(neighborPos) || visitedPositions.Contains(neighborPos))
                            continue;

                        visitedPositions.Add(neighborPos);
                        nextLevelPositions.Add(neighborPos);

                        bool isWalkable = _mouseS_GlobalMapControl.ChosenUnit.Movement.IsWalkableCellPos(neighborPos) || _map.HasRoad(neighborPos) || neighborPos != pos;
                        bool hasAnyBorder = _map.HasAnyBorder(neighborPos);
                        bool isVisible = _mouseS_GlobalMapControl.ChosenUnit.Side.IsCellVisible(neighborPos);
                        bool canBuild = isWalkable && !hasAnyBorder && isVisible;// && canBuildOnSelectedCell;

                        Color color = Color.green;
                        if (!canBuild)
                        {
                            color = Color.red;
                            if (!isVisible)
                            {
                                color = Color.yellow;
                            }
                        }

                        // Подсветка
                        _map.GhostTileMap1.SetTile((Vector3Int)neighborPos, _ghostTile_Land);
                        _map.GhostTileMap1.SetTileFlags((Vector3Int)neighborPos, TileFlags.None);
                        _map.GhostTileMap1.SetColor((Vector3Int)neighborPos, color);
                    }
                }

                foreach (var posN in nextLevelPositions)
                    positionsToCheck.Enqueue(posN);
            }
        }


        #endregion Приватные методы
    }
}