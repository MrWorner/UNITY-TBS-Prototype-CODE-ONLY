using UnityEngine;
using UnityEngine.UI;
using MG_HexGameTBS.PlaybleObjects;
using Sirenix.OdinInspector;
using MG_HexGameTBS.Unit;
using DG.Tweening;

namespace MG_HexGameTBS.UI
{
    public class MGUI_UnitFormation : MonoBehaviour
    {
        private static MGUI_UnitFormation _instance;

        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private GameObject _canvas;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private GameObject _gridCellPrefab;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private GridLayoutGroup _gridLayoutGroup;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Canvas _dragCanvas;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Button _button_Close;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private RectTransform _panelRectTransform;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("SETTINGS"), SerializeField] private float _dragIconScale = 0.8f;
        [BoxGroup("SETTINGS"), SerializeField] private float _animationDuration = 0.1f;
        // НОВОЕ ПОЛЕ: Буфер размера для Grid и Panel
        [BoxGroup("SETTINGS"), SerializeField] private Vector2 _sizeBuffer = new Vector2(20f, 20f);
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_HexDivision _currentDivision;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isDragging;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isAnimating;
        #endregion Поля

        private MGUI_Formation_GridCell _draggedCell;
        private GameObject _dragIcon;
        private RectTransform _dragIconTransform;
        private MGUI_Formation_GridCell[,] _gridCells;

        #region Свойства
        public static MGUI_UnitFormation Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<MGUI_UnitFormation>();
                }
                return _instance;
            }
        }

        public bool IsDragging { get => _isDragging; }
        public bool IsAnimating { get => _isAnimating; }
        public MGUI_Formation_GridCell DraggedCell { get => _draggedCell; }
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                DebugUtils.LogInstanceAlreadyExists(this, _instance);
                Destroy(gameObject);
                return;
            }
            _instance = this;

            if (_canvas == null) DebugUtils.LogMissingReference(this, nameof(_canvas));
            if (_gridCellPrefab == null) DebugUtils.LogMissingReference(this, nameof(_gridCellPrefab));
            if (_gridLayoutGroup == null) DebugUtils.LogMissingReference(this, nameof(_gridLayoutGroup));
            if (_dragCanvas == null) DebugUtils.LogMissingReference(this, nameof(_dragCanvas));
            // НОВАЯ ПРОВЕРКА: Проверка на наличие ссылки на Panel
            if (_panelRectTransform == null) DebugUtils.LogMissingReference(this, nameof(_panelRectTransform));
            if (_button_Close == null) DebugUtils.LogMissingReference(this, nameof(_button_Close));

            _button_Close.onClick.AddListener(HideWindow);
        }

        private void Start()
        {
            if (_canvas.activeSelf)
            {
                HideWindow();
            }
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void ShowWindow(MG_HexDivision division)
        {
            if (division == null) return;

            _currentDivision = division;
            _canvas.SetActive(true);

            var formation = _currentDivision.UnitFormation;
            if (_gridCells == null || _gridCells.GetLength(0) != formation.Width || _gridCells.GetLength(1) != formation.Height)
            {
                CreateGrid();
            }

            RefreshFormationDisplay();
        }

        public void HideWindow()
        {
            if (!_canvas.activeSelf) return;

            EndDragging();
            _canvas.SetActive(false);
            ClearGrid();
            _currentDivision = null;
        }

        public void ToggleWindow(MG_HexDivision division)
        {
            if (division == null)
            {
                if (_canvas.activeSelf) HideWindow();
                return;
            }

            if (_canvas.activeSelf && _currentDivision == division)
            {
                HideWindow();
            }
            else
            {
                ShowWindow(division);
            }
        }

        public void StartDragging(MGUI_Formation_GridCell cell)
        {
            if (_isAnimating || _isDragging || cell?.CurrentUnit == null) return;

            _draggedCell = cell;
            _isDragging = true;

            CreateDragIcon(cell.CurrentUnit);
            SetDragSourceVisuals(cell, true);
        }

        public void UpdateDragPosition(Vector2 screenPosition)
        {
            if (!_isDragging || _dragIcon == null) return;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _dragCanvas.transform as RectTransform,
                screenPosition,
                _dragCanvas.worldCamera,
                out Vector2 localPosition);

            _dragIconTransform.localPosition = localPosition;
        }

        public void EndDragging()
        {
            if (!_isDragging) return;

            DestroyDragIcon();

            if (_draggedCell != null)
            {
                SetDragSourceVisuals(_draggedCell, false);
            }
            _draggedCell = null;
            _isDragging = false;
        }

        public void DropOnCell(MGUI_Formation_GridCell targetCell)
        {
            if (!_isDragging || _isAnimating || _draggedCell == null || targetCell == null || _draggedCell == targetCell)
            {
                return;
            }

            _isAnimating = true;
            _isDragging = false;
            DestroyDragIcon();

            var sourceCell = _draggedCell;
            var targetUnit = targetCell.CurrentUnit;

            GameObject animatedIcon = CreateAnimatedIcon(sourceCell);
            sourceCell.SetUnitVisible(false);

            Sequence sequence = DOTween.Sequence();

            if (targetUnit == null)
            {
                sequence.Append(animatedIcon.transform.DOMove(targetCell.UnitIcon.transform.position, _animationDuration).SetEase(Ease.OutQuad));
            }
            else
            {
                targetCell.SetUnitVisible(false);
                GameObject animatedIcon2 = CreateAnimatedIcon(targetCell);

                sequence.Append(animatedIcon.transform.DOMove(targetCell.UnitIcon.transform.position, _animationDuration).SetEase(Ease.OutQuad));
                sequence.Join(animatedIcon2.transform.DOMove(sourceCell.UnitIcon.transform.position, _animationDuration).SetEase(Ease.OutQuad));
                sequence.OnComplete(() => Destroy(animatedIcon2));
            }

            sequence.OnComplete(() => {
                Destroy(animatedIcon);

                if (targetUnit == null)
                {
                    _currentDivision.UnitFormation.MoveUnit(sourceCell.GridPosition.x, sourceCell.GridPosition.y, targetCell.GridPosition.x, targetCell.GridPosition.y);
                }
                else
                {
                    _currentDivision.UnitFormation.SwapUnits(sourceCell.GridPosition.x, sourceCell.GridPosition.y, targetCell.GridPosition.x, targetCell.GridPosition.y);
                }

                RefreshFormationDisplay();
                SetDragSourceVisuals(sourceCell, false);
                _draggedCell = null;
                _isAnimating = false;
            });
        }
        #endregion Публичные методы

        #region Личные методы

        private GameObject CreateAnimatedIcon(MGUI_Formation_GridCell cell)
        {
            GameObject icon = Instantiate(cell.UnitIcon.gameObject, _dragCanvas.transform);
            icon.transform.position = cell.UnitIcon.transform.position;
            return icon;
        }

        private void CreateGrid()
        {
            ClearGrid();
            if (_currentDivision == null) return;
            var formation = _currentDivision.UnitFormation;
            _gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            _gridLayoutGroup.constraintCount = formation.Width;

            // >>> НАЧАЛО ИЗМЕНЕНИЙ
            // Вызываем метод для обновления размеров контейнеров
            UpdateContainerSize();
            // <<< КОНЕЦ ИЗМЕНЕНИЙ

            _gridCells = new MGUI_Formation_GridCell[formation.Width, formation.Height];
            for (int y = 0; y < formation.Height; y++)
            {
                for (int x = 0; x < formation.Width; x++)
                {
                    GameObject cellGO = Instantiate(_gridCellPrefab, _gridLayoutGroup.transform);
                    MGUI_Formation_GridCell cellUI = cellGO.GetComponent<MGUI_Formation_GridCell>();
                    cellUI.Setup(this, new Vector2Int(x, y));
                    _gridCells[x, y] = cellUI;
                }
            }
        }

        // >>> НАЧАЛО ИЗМЕНЕНИЙ
        /// <summary>
        /// Рассчитывает и устанавливает размер для Grid и Panel на основе настроек GridLayoutGroup.
        /// </summary>
        private void UpdateContainerSize()
        {
            if (_currentDivision == null) return;

            var formation = _currentDivision.UnitFormation;
            int columns = formation.Width;
            int rows = formation.Height;

            if (columns <= 0 || rows <= 0)
            {
                Debug.LogWarning("Ширина или высота формации равна нулю или меньше. Невозможно рассчитать размер.");
                return;
            }

            // Рассчитываем общую ширину контента
            float contentWidth = (_gridLayoutGroup.cellSize.x * columns) +
                                 (_gridLayoutGroup.spacing.x * (columns - 1)) +
                                 _gridLayoutGroup.padding.left +
                                 _gridLayoutGroup.padding.right;

            // Рассчитываем общую высоту контента
            float contentHeight = (_gridLayoutGroup.cellSize.y * rows) +
                                  (_gridLayoutGroup.spacing.y * (rows - 1)) +
                                  _gridLayoutGroup.padding.top +
                                  _gridLayoutGroup.padding.bottom;

            // Добавляем пользовательский буфер
            Vector2 finalSize = new Vector2(contentWidth + _sizeBuffer.x, contentHeight + _sizeBuffer.y);

            // Получаем RectTransform объекта Grid
            RectTransform gridRectTransform = _gridLayoutGroup.GetComponent<RectTransform>();
            if (gridRectTransform != null)
            {
                gridRectTransform.sizeDelta = finalSize;
            }

            // Устанавливаем тот же размер для Panel
            // ВАЖНО: Это может конфликтовать с компонентом ContentSizeFitter на панели.
            // Если панель должна автоматически подстраиваться под Grid, удалите следующие строки 
            // и убедитесь, что ContentSizeFitter настроен на Horizontal/Vertical: Preferred Size.
            if (_panelRectTransform != null)
            {
                _panelRectTransform.sizeDelta = finalSize;
            }
        }
        // <<< КОНЕЦ ИЗМЕНЕНИЙ

        private void RefreshFormationDisplay()
        {
            if (_currentDivision == null || _gridCells == null) return;
            var formation = _currentDivision.UnitFormation;
            for (int y = 0; y < formation.Height; y++)
            {
                for (int x = 0; x < formation.Width; x++)
                {
                    MG_Unit unit = formation.GetUnitAt(x, y);
                    Vector2Int anchorPos = (unit != null) ? formation.GetUnitAnchorPosition(unit) : new Vector2Int(x, y);
                    _gridCells[x, y].SetUnit(unit, anchorPos);
                }
            }
        }

        private void ClearGrid()
        {
            for (int i = _gridLayoutGroup.transform.childCount - 1; i >= 0; i--)
            {
                Destroy(_gridLayoutGroup.transform.GetChild(i).gameObject);
            }
            _gridCells = null;
        }

        private void CreateDragIcon(MG_Unit unit)
        {
            if (_dragIcon != null) DestroyDragIcon();

            _dragIcon = new GameObject("DragIcon");
            var rt = _dragIcon.AddComponent<RectTransform>();
            rt.sizeDelta = _gridLayoutGroup.cellSize * _dragIconScale;
            _dragIcon.transform.SetParent(_dragCanvas.transform, false);
            _dragIcon.transform.SetAsLastSibling();

            var image = _dragIcon.AddComponent<Image>();
            image.sprite = unit.UnitType.Icon;
            image.raycastTarget = false;

            _dragIconTransform = rt;
        }

        private void DestroyDragIcon()
        {
            if (_dragIcon != null)
            {
                Destroy(_dragIcon);
                _dragIcon = null;
            }
        }

        private void SetDragSourceVisuals(MGUI_Formation_GridCell cell, bool isDragSource)
        {
            if (cell == null) return;
            cell.SetDragSourceVisuals(isDragSource);
        }
        #endregion Личные методы
    }
}
