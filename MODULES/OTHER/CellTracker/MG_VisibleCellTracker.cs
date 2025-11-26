using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Sirenix.OdinInspector;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.GameManager;
using UnityEngine.Events;

namespace MG_HexGameTBS.CellTracker
{
    public class MG_VisibleCellTracker : MonoBehaviour
    {
        public event UnityAction<Vector2Int> OnNewVisibleCell;
        public event UnityAction<Vector2Int> OnNoLongerVisibleCell;

        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Tilemap _tilemap;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _enableTracking = false;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private HashSet<Vector3Int> _currentVisibleCells = new HashSet<Vector3Int>();
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private int _totalVisibleCells;
        private Camera _mainCamera;
        #endregion Поля

        #region Свойства
        public Tilemap Tilemap { get => _tilemap; }
        public bool EnableTracking { get => _enableTracking; }
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            _map = _map ?? MG_GameManager.GlobalHexMap;
            _mainCamera = Camera.main;
            if (_tilemap == null) DebugUtils.LogMissingReference(this, nameof(_tilemap));
        }

        private void Update()
        {
            if (_enableTracking)
            {
                UpdateVisibleCells();
            }
        }

        private void LateUpdate()
        {
            if (_enableTracking)
            {
                _totalVisibleCells = _currentVisibleCells.Count;
            }
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void Activate()
        {
            _enableTracking = true;
        }

        public void Deactivate()
        {
            if (!_enableTracking)
            {
                return;
            }

            // Вызываем событие для всех текущих ячеек перед очисткой
            foreach (var cell in _currentVisibleCells)
            {
                OnNoLongerVisibleCell?.Invoke((Vector2Int)cell);
            }

            // Очищаем список видимых ячеек
            _currentVisibleCells.Clear();

            // Отключаем трекинг
            _enableTracking = false;
        }
        #endregion Публичные методы

        #region Приватные методы
        private void UpdateVisibleCells()
        {
            if (_tilemap == null || _mainCamera == null) return;

            Vector3 bottomLeft = _mainCamera.ScreenToWorldPoint(new Vector3(0, 0, _mainCamera.nearClipPlane));
            Vector3 topRight = _mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, _mainCamera.nearClipPlane));

            Vector3Int bottomLeftTile = _tilemap.WorldToCell(bottomLeft);
            Vector3Int topRightTile = _tilemap.WorldToCell(topRight);

            HashSet<Vector3Int> newVisibleCells = new HashSet<Vector3Int>();

            for (int x = bottomLeftTile.x; x <= topRightTile.x; x++)
            {
                for (int y = bottomLeftTile.y; y <= topRightTile.y; y++)
                {
                    Vector3Int cellPosition = new Vector3Int(x, y, 0);
                    if (_tilemap.HasTile(cellPosition))
                    {
                        newVisibleCells.Add(cellPosition);
                        //_map.RevealCell((Vector2Int) cellPosition);
                    }
                }
            }

            // Этот цикл должен вызываться только когда трекинг включен
            foreach (var cell in _currentVisibleCells)
            {
                if (!newVisibleCells.Contains(cell))
                {
                    OnNoLongerVisibleCell?.Invoke((Vector2Int)cell);
                }
            }

            // Этот цикл должен вызываться только когда трекинг включен
            foreach (var cell in newVisibleCells)
            {
                if (!_currentVisibleCells.Contains(cell))
                {
                    OnNewVisibleCell?.Invoke((Vector2Int)cell);
                }
            }

            _currentVisibleCells = newVisibleCells;
        }
        #endregion Приватные методы
    }
}