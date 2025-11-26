// НАЗНАЧЕНИЕ: Центральный класс-контейнер для юнита "Дивизия". Объединяет все компоненты (движение, визуал, приказы) и хранит основное состояние (ID, фракция, тип). Выступает как основная точка входа для взаимодействия с юнитом.
// ОСНОВНЫЕ ЗАВИСИМОСТИ: MG_HexDivisionMovement, MG_HexDivisionVisuals, MG_HexDivisionOrders, MG_Faction, MG_HexDivisionTypeSO.
// ПРИМЕЧАНИЕ: Этот класс больше не наследуется от MG_BasicUnit. Вся логика распределена по компонентам.
using MG_Base.Common;
using MG_Base.LineOfSight;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.LineOfSight;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.Unit;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace MG_HexGameTBS.PlaybleObjects
{
    public enum DivisionOrderType
    {
        NotSet,
        SkipTurn,
        Guard,
        Heal,
        Disband,
        ExchangeUnits,
        KeepMoving,
        DeployMCV,
        AutoExplore
    }

    [RequireComponent(typeof(MG_HexDivisionMovement), typeof(MG_HexDivisionVisuals), typeof(MG_HexDivisionOrders))]
    public class MG_HexDivision : MonoBehaviour, ICellObserver, IEquatableUID<MG_HexDivision>
    {
        public static event UnityAction OnOrderGiven;
        public event UnityAction<MG_HexDivision, Vector2Int> OnMoved;
        public event UnityAction<MG_HexDivision> OnDeleted;
        public event UnityAction<MG_HexDivision> OnSelected;
        public event UnityAction<MG_HexDivision> OnDeselected;
        public event UnityAction<MG_HexDivision, MG_Faction> OnSideSwitched;
        public event UnityAction<MG_HexDivision, MG_HexDivision> OnAttack;
        public event UnityAction OnEndMove;
        public event UnityAction OnDeclineMove;

        private static HashSet<MG_HexDivision> _allUnits = new HashSet<MG_HexDivision>();
        private static uint _uidCounter = 0;
        //public const int MAX_UNITS_PER_DIVISION = 3;

        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_HexDivisionMovement _movement;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_HexDivisionVisuals _visuals;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_HexDivisionOrders _orders;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private SpriteRenderer _icon;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private SpriteRenderer _background;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_UnitFormation _unitFormation;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField, ReadOnly] private MG_BattlefieldSettings _defaultBattlefieldSettings;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("DEBUG"), SerializeField] private bool _ColoredDebug;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private uint _uid;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private Vector2Int _pos;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_Faction _side;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_HexDivisionTypeSO _type;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private int _vision;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isSelected = false;
        #endregion Поля

        #region Свойства
        public static IReadOnlyCollection<MG_HexDivision> AllUnits { get => _allUnits; }
        public MG_HexDivisionMovement Movement { get => _movement; }
        public MG_HexDivisionVisuals Visuals { get => _visuals; }
        public MG_HexDivisionOrders Orders { get => _orders; }
        public Vector2Int Pos { get => _pos; }
        public MG_Faction Side { get => _side; }
        public MG_HexDivisionTypeSO Type { get => _type; }
        public SpriteRenderer Icon { get => _icon; }
        public SpriteRenderer Background { get => _background; }
        public bool IsSelected { get => _isSelected; }
        public MG_UnitFormation UnitFormation { get => _unitFormation; }
        public bool IsMoving { get => _movement.IsMoving; }
        public int AvailableActionPoints { get => _movement.AvailableActionPoints; }
        public DivisionOrderType CurrentOrder { get => _orders.CurrentOrder; }
        public bool HasBeenOrdered { get; private set; } = false;
        public bool IsFull => _unitFormation.GetAvailableSlotsCount() <= 0;
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (_movement == null) DebugUtils.LogMissingReference(this, nameof(_movement));
            if (_visuals == null) DebugUtils.LogMissingReference(this, nameof(_visuals));
            if (_orders == null) DebugUtils.LogMissingReference(this, nameof(_orders));
            if (_icon == null) DebugUtils.LogMissingReference(this, nameof(_icon));
            if (_background == null) DebugUtils.LogMissingReference(this, nameof(_background));
            if (_unitFormation == null) DebugUtils.LogMissingReference(this, nameof(_unitFormation));

            _defaultBattlefieldSettings = MG_BattlefieldSettings.Instance;
            if (_defaultBattlefieldSettings == null) DebugUtils.LogMissingReference(this, nameof(_defaultBattlefieldSettings));
        }

        private void OnDestroy()
        {
            if (_allUnits.Contains(this))
            {
                _allUnits.Remove(this);
            }
        }
        #endregion Методы UNITY

        #region Публичные методы
        /// <summary>
        /// Инициализирует дивизию, ее компоненты и регистрирует в глобальных системах.
        /// </summary>
        public void Init(MG_HexCellData cell, MG_HexDivisionTypeSO type, MG_Faction side)
        {
            _allUnits.Add(this);
            GenerateUID();

            _pos = cell.pos;
            _type = type;
            _side = side;
            name = "Division " + _uid + " (" + side.name + ")";
            _vision = type.Vision;
            _icon.sprite = type.GetRandomVariant();

            _movement.Init(this);
            _visuals.Init(this);
            _orders.Init(this);
            _unitFormation.Initialize(_defaultBattlefieldSettings);

            _side.AddDivision(this);

            var Player = MG_GameManager.TurnManager.CurrentPlayer;
            MG_GameManager.LineOfSight.UpdateFOV(this);
            _visuals.SetVisibility(Player.GetCellVisibility(cell.pos));

            MG_Faction.OnHasVision += CheckIfNeedToRevealOnMap;
            MG_Faction.OnLostVision += ForceHideOnMap;
            MG_Faction.OnForceReleveal += RevealOnMap;
            MG_LineOfSight.OnVisibilitySideSwitched += OnSwitchedSide;
            MG_LineOfSight.OnRedrawVisibleCell += ForceRevealOnMap;

            _background.color = side.Color;
            RefreshMovementPoints();

            ColoredDebug.CLog(gameObject, "<color=green>MG_HexDivision:</color> Инициализирован юнит <color=yellow>{0}</color> фракции <color=lime>{1}</color>.", _ColoredDebug, name, side.name);
            MG_GameManager.GlobalHexMap.SetCellOccupied(cell.pos, this);
            MG_HexDivisionVisuals.UpdateStackVisibility(cell.pos);
        }

        /// <summary>
        /// Выбирает юнит, активируя визуальные эффекты и обновляя состояние.
        /// </summary>
        public void Select()
        {
            _isSelected = true;
            _movement.GenerateAvailableDestinations();
            _visuals.Select();
            OnSelected?.Invoke(this);
            MG_HexDivisionVisuals.UpdateStackVisibility(_pos);
            ColoredDebug.CLog(gameObject, "<color=cyan>MG_HexDivision:</color> Юнит <color=yellow>{0}</color> выбран.", _ColoredDebug, name);
        }

        /// <summary>
        /// Снимает выделение с юнита.
        /// </summary>
        public void Deselect()
        {
            _isSelected = false;
            _visuals.Deselect();
            OnDeselected?.Invoke(this);
            MG_HexDivisionVisuals.UpdateStackVisibility(_pos);
            ColoredDebug.CLog(gameObject, "<color=cyan>MG_HexDivision:</color> Снято выделение с юнита <color=yellow>{0}</color>.", _ColoredDebug, name);
        }

        /// <summary>
        /// Уничтожает юнит и удаляет его со всех систем.
        /// </summary>
        public void Kill()
        {
            MG_HexDivisionVisuals.UpdateStackVisibility(_pos);
            OnDeleted?.Invoke(this);
            MG_GameManager.GlobalHexMap.RemoveOccupiedCellFromUnit(_pos, this);
            MG_GameManager.LineOfSight.RemoveFromFOV(this);

            MG_Faction.OnHasVision -= CheckIfNeedToRevealOnMap;
            MG_Faction.OnLostVision -= ForceHideOnMap;
            MG_Faction.OnForceReleveal -= RevealOnMap;
            MG_LineOfSight.OnVisibilitySideSwitched -= OnSwitchedSide;
            MG_LineOfSight.OnRedrawVisibleCell -= ForceRevealOnMap;
            ColoredDebug.CLog(gameObject, "<color=red>MG_HexDivision:</color> Юнит <color=yellow>{0}</color> уничтожен.", _ColoredDebug, name);
            Destroy(gameObject);
        }

        /// <summary>
        /// Восстанавливает очки передвижения юнита.
        /// </summary>
        public void RefreshMovementPoints()
        {
            HasBeenOrdered = false;
            _movement.RefreshMovementPoints();
            _movement.GenerateAvailableDestinations();
            _visuals.UpdateActionPointIndicator();
        }

        /// <summary>
        /// Помечает юнит как получивший приказ в этом ходу.
        /// </summary>
        public void SetOrderReceived()
        {
            if (!HasBeenOrdered)
            {
                HasBeenOrdered = true;
                OnOrderGiven?.Invoke();
            }
        }

        /// <summary>
        /// Добавляет боевую единицу (юнита) в формацию дивизии.
        /// </summary>
        [Button(ButtonSizes.Medium), BoxGroup("DEBUG")]
        public void AddUnitToDvision(MG_UnitTypeSO unitType)
        {
            if (unitType == null)
            {
                ColoredDebug.CLog(gameObject, "<color=red>MG_HexDivision:</color> Попытка добавить null UnitTypeSO в дивизию.", _ColoredDebug);
                return;
            }

            if (!_unitFormation.HasAvailableSlot())
            {
                ColoredDebug.CLog(gameObject, "<color=red>ERROR:</color> Не удалось добавить юнита <color=yellow>{0}</color>. В формации нет свободного места!", _ColoredDebug, unitType.UnitName);
                return;
            }

            ColoredDebug.CLog(gameObject, "<color=cyan>MG_HexDivision:</color> Добавление юнита <color=yellow>{0}</color> в дивизию <color=yellow>{1}</color>.", _ColoredDebug, unitType.UnitName, name);
            GameObject unitGO = new GameObject(unitType.UnitName);
            unitGO.transform.SetParent(transform);

            MG_Unit newUnit = unitGO.AddComponent<MG_Unit>();
            newUnit.Initialize(unitType);
            if (!_unitFormation.TryPlaceUnitInFirstAvailableSlot(newUnit))
            {
                ColoredDebug.CLog(gameObject, "<color=red>ERROR! COULD NOT PLACE UNIT!</color> Юнит: <color=yellow>{0}</color>.", _ColoredDebug, unitType.UnitName);
                DestroyImmediate(unitGO);
            }
            else
            {
                ColoredDebug.CLog(gameObject, "<color=green>MG_HexDivision:</color> Юнит <color=yellow>{0}</color> успешно добавлен.", _ColoredDebug, unitType.UnitName);
            }
        }

        /// <summary>
        /// Внутренний метод для обновления позиции юнита. Вызывается компонентом движения.
        /// </summary>
        public void InternalSetPosition(Vector2Int newPos)
        {
            _pos = newPos;
            OnMoved?.Invoke(this, _pos);
        }

        /// <summary>
        /// Внутренний метод, который вызывается компонентами для сигнализации о завершении действия.
        /// </summary>
        public void Internal_OnActionFinished(bool success)
        {
            if (success)
            {
                OnEndMove?.Invoke();
            }
            else
            {
                OnDeclineMove?.Invoke();
            }
        }

        /// <summary>
        /// Внутренний метод для вызова события атаки.
        /// </summary>
        public void Internal_OnAttackAction(MG_HexDivision attacker, MG_HexDivision defender)
        {
            OnAttack?.Invoke(attacker, defender);
        }
        #endregion

        #region Личные методы
        private void CheckIfNeedToRevealOnMap((Vector2Int cellPos, ICellObserver Observer) data)
        {
            if (_pos != data.cellPos) return;
            if (data.Observer.GetSide().IsPlayer())
            {
                RevealOnMap();
            }
        }

        private void ForceRevealOnMap(Vector2Int cellPos)
        {
            if (_pos != cellPos) return;
            RevealOnMap();
        }

        private void ForceHideOnMap((Vector2Int cellPos, ICellObserver Observer) data)
        {
            if (_pos != data.cellPos) return;
            if (MG_GameManager.TurnManager.CurrentFactionTurn.IsPlayer() && _side == MG_GameManager.TurnManager.CurrentFactionTurn)
            {
                return;
            }
            HideOnMap();
        }

        private void OnSwitchedSide(MG_Faction side)
        {
            if (side == _side)
            {
                RevealOnMap();
            }
            else
            {
                HideOnMap();
            }
        }
        #endregion

        #region Интерфейс ICellObserver
        public MG_Faction GetSide() => _side;
        public IReadOnlyCollection<Vector2Int> GetVisibleCells() => _movement.VisibleCells;
        public void SetVisibleCells(IEnumerable<Vector2Int> NewList) => _movement.VisibleCells = NewList.ToHashSet();
        public Vector2Int GetCurrentPos() => _pos;
        public int GetVisibilityRadius() => _vision;
        public bool IsLandUnit() => _type.IsLandUnit;
        public string GetObserverName() => "HexDivision (" + _side.FactionName + ")";
        public void RevealOnMap() => _visuals.SetVisibility(Visibility.Visible);
        public void HideOnMap() => _visuals.SetVisibility(Visibility.GreyFog);
        #endregion

        #region Интерфейс IEquatableUID
        public bool EqualsUID(MG_HexDivision other)
        {
            if (other == null) return false;
            return _uid == other._uid;
        }

        public void GenerateUID()
        {
            _uidCounter++;
            _uid = _uidCounter;
        }
        #endregion
    }
}