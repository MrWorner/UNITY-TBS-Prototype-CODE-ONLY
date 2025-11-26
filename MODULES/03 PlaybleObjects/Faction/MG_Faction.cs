using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.LineOfSight;
using MG_HexGameTBS.FogOfWar;
using Sirenix.Utilities;
using MG_Base.Common;
using MG_Base.PlaybleObjects;
using MG_Base.LineOfSight;
using UnityEngine.Events;
using Sirenix.Serialization;
using MG_HexGameTBS.Building;

namespace MG_HexGameTBS.PlaybleObjects
{
    public class MG_Faction : MG_BaseFaction, IEquatableUID<MG_Faction>
    {
        [System.Serializable]
        public struct ResourceEntry
        {
            [HorizontalGroup("Split"), LabelWidth(100)]
            public MG_ResourceTypeSO ResourceType;
            [HorizontalGroup("Split"), LabelWidth(60)]
            public int Amount;
            [HorizontalGroup("Split"), LabelWidth(60)]
            public int Income;
        }

        [System.Serializable]
        public class EconomyStatus
        {
            public int TotalBuildings;
            public int DisabledBuildings;
            public float PowerEfficiencyPercentage;
            public List<string> CriticalResources;
        }

        [SerializeField, ReadOnly] private uint _uid;
        private static uint _uidCounter = 0;
        private static MG_Faction _emptySide;
        private static List<MG_Faction> _allSides = new List<MG_Faction>();
        public static event UnityAction<(Vector2Int, ICellObserver)> OnHasVision;
        public static event UnityAction<(Vector2Int, ICellObserver)> OnLostVision;
        public static event UnityAction OnForceReleveal;
        public static event UnityAction<Vector2Int> OnRedrawRevealedCell;
        public event UnityAction<ResourceEntry> OnResourceUpdated;
        public event UnityAction OnResourcesChanged;
        public UnityAction<List<MG_Building>> OnBuildingsPowerStatusChanged;

        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Sprite _emblem;
        [PropertyOrder(-2), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private string _factionName;
        #endregion

        #region Поля
        [BoxGroup("DEBUG"), SerializeField] private int _id;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private List<MG_HexDivision> _divisions;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private List<MG_Building> _buildings;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private List<MG_Building> _buildingsUnderConstruction = new List<MG_Building>();
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private GameObject _unitContainer;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private GameObject _buildingContainer;
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        protected Dictionary<Vector2Int, HashSet<ICellObserver>> _visibleCells = new Dictionary<Vector2Int, HashSet<ICellObserver>>();
        [SerializeField] private List<ResourceEntry> _currentResources = new List<ResourceEntry>();
        protected MG_Sputnik _sputnik;
        protected bool[,] _allVisitedCells = new bool[0, 0];
        #endregion

        #region Свойства
        public string FactionName { get => _factionName; }
        public GameObject UnitContainer { get => _unitContainer; }
        public MG_Sputnik Sputnik { get => _sputnik; }
        public int Id { get => _id; set => _id = value; }
        public IReadOnlyList<MG_HexDivision> Divisions { get => _divisions; }
        public Sprite Emblem { get => _emblem; }
        public bool[,] AllVisitedCells { get => _allVisitedCells; }
        public IReadOnlyDictionary<Vector2Int, HashSet<ICellObserver>> VisibleCells { get => _visibleCells; }
        public IReadOnlyList<ResourceEntry> CurrentResources { get => _currentResources; }
        public IReadOnlyList<MG_Building> Buildings { get => _buildings; }
        public IReadOnlyList<MG_Building> BuildingsUnderConstruction { get => _buildingsUnderConstruction; }
        public GameObject BuildingContainer { get => _buildingContainer; }
        public static IReadOnlyList<MG_Faction> AllSides { get => _allSides; }
        #endregion

        #region Методы UNITY
        private void Awake()
        {
            _sputnik = new MG_Sputnik(this);
            GenerateUID();
            if (_type.Equals(PlayerType.EmptySide)) InitEmptySide(this);
            _allSides.Add(this);
            MG_GameManager.GlobalHexMap.OnSizeSet += InitVisibilityArrays;
            CreateContainers();
        }
        #endregion

        #region Публичные методы
        public static void InitEmptySide(MG_Faction side)
        {
            if (_emptySide != null)
                Debug.Log("<color=red>MG_PlayerSide InitEmptySide(): объект '_emptySide' УЖЕ ЗАДАН!</color>");
            else
                _emptySide = side;
        }
        public void AddDivision(MG_HexDivision division)
        {
            if (!_divisions.Contains(division))
            {
                _divisions.Add(division);
                division.OnDeleted += RemoveDivision;
                division.transform.SetParent(UnitContainer.transform);
            }
            else
            {
                Debug.Log("<color=red>MG_PlayerSide AddDivision(): попытка добавить элемент, который уже в списке.</color>");
            }
        }
        public void RemoveDivision(MG_HexDivision division)
        {
            if (_divisions.Contains(division))
            {
                division.OnDeleted -= RemoveDivision;
                Debug.Log("<color=red>УДАЛЕН division:</color> " + division.name + " (" + this.name + ")");
                _divisions.Remove(division);
            }
            else
            {
                Debug.Log("<color=red>MG_PlayerSide RemoveUnit(): попытка удалить элемент, который отсутствует в списке.</color>");
                Debug.Log("<color=red>this</color> " + this.name);
                Debug.Log("<color=red>division</color> " + division.name);
            }
        }
        public IEnumerable<MG_HexDivision> GetDivisions()
        {
            return _divisions;
        }
        public void DestroyAllDivisions()
        {
            foreach (var divsion in _divisions.ToArray())
            {
                divsion.Kill();
            }
            _divisions.Clear();
        }
        public void AddBuilding(MG_Building building)
        {
            _buildings.Add(building);
            RecalculateResourceIncome();
        }
        public void RemoveBuilding(MG_Building building)
        {
            bool removedFromActive = _buildings.Remove(building);
            bool removedFromConstruction = _buildingsUnderConstruction.Remove(building);
            if (removedFromActive)
            {
                RecalculateResourceIncome();
            }
            else if (!removedFromConstruction)
            {
                Debug.LogWarning($"[MG_Faction] Attempted to remove a building that was not found: {building.name}", this);
            }
        }
        public void AddBuildingUnderConstruction(MG_Building building)
        {
            if (!_buildingsUnderConstruction.Contains(building))
            {
                _buildingsUnderConstruction.Add(building);
            }
            else
            {
                Debug.LogWarning($"[MG_Faction] Building {building.name} is already in the construction list.", this);
            }
        }
        public void CompleteBuildingConstruction(MG_Building building)
        {
            if (_buildingsUnderConstruction.Contains(building))
            {
                _buildingsUnderConstruction.Remove(building);
                AddBuilding(building);
            }
            else
            {
                Debug.LogWarning($"[MG_Faction] Tried to complete construction for a building not in the construction list: {building.name}", this);
            }
        }
        public static MG_Faction GetEmptySide()
        {
            if (_emptySide == null)
                Debug.Log("<color=red>MG_PlayerSide GetEmptySide(): Пустая сторона не найдена!</color>");
            return _emptySide;
        }
        public static MG_Faction GetSideByID(int id)
        {
            foreach (var side in _allSides)
            {
                if (id == side._id)
                {
                    return side;
                }
            }
            Debug.Log("<color=red>MG_PlayerSide GetSideByID(): не найдена сторона с айди= </color>" + id);
            return _emptySide;
        }
        public void RefreshAllPlayableObjects()
        {
            foreach (var division in _divisions)
            {
                division.RefreshMovementPoints();
            }
        }
        public void ApplyTurnResourceChanges()
        {
            UpdateBuildingPowerStatus();
            var turnDeltas = new Dictionary<MG_ResourceTypeSO, int>();
            foreach (var building in _buildings)
            {
                if (building.Type == null) continue;
                foreach (var income in building.GetCurrentIncome())
                {
                    if (!turnDeltas.ContainsKey(income.ResourceType))
                        turnDeltas[income.ResourceType] = 0;
                    turnDeltas[income.ResourceType] += income.Amount;
                }
                if (building.IsPowered)
                {
                    foreach (var maintenance in building.GetCurrentMaintenanceCost())
                    {
                        if (!turnDeltas.ContainsKey(maintenance.ResourceType))
                            turnDeltas[maintenance.ResourceType] = 0;
                        turnDeltas[maintenance.ResourceType] -= maintenance.Amount;
                    }
                }
            }
            var updatedResourceKeys = new HashSet<MG_ResourceTypeSO>();
            for (int i = 0; i < _currentResources.Count; i++)
            {
                var entry = _currentResources[i];
                if (turnDeltas.TryGetValue(entry.ResourceType, out int delta))
                {
                    entry.Income = delta;
                    entry.Amount += delta;
                    if (entry.Amount < 0)
                    {
                        entry.Amount = 0;
                    }
                }
                else
                {
                    entry.Income = 0;
                }
                _currentResources[i] = entry;
                updatedResourceKeys.Add(entry.ResourceType);
                OnResourceUpdated?.Invoke(entry);
            }
            foreach (var deltaKvp in turnDeltas)
            {
                if (!updatedResourceKeys.Contains(deltaKvp.Key))
                {
                    var newEntry = new ResourceEntry
                    {
                        ResourceType = deltaKvp.Key,
                        Income = deltaKvp.Value,
                        Amount = deltaKvp.Value
                    };
                    if (newEntry.Amount < 0)
                    {
                        newEntry.Amount = 0;
                    }
                    _currentResources.Add(newEntry);
                    OnResourceUpdated?.Invoke(newEntry);
                }
            }
            OnResourcesChanged?.Invoke();
        }
        public void RecalculateResourceIncome()
        {
            var turnDeltas = new Dictionary<MG_ResourceTypeSO, int>();
            foreach (var building in _buildings)
            {
                if (building.Type == null) continue;
                foreach (var income in building.GetCurrentIncome())
                {
                    if (!turnDeltas.ContainsKey(income.ResourceType))
                        turnDeltas[income.ResourceType] = 0;
                    turnDeltas[income.ResourceType] += income.Amount;
                }
                foreach (var maintenance in building.GetCurrentMaintenanceCost())
                {
                    if (!turnDeltas.ContainsKey(maintenance.ResourceType))
                        turnDeltas[maintenance.ResourceType] = 0;
                    turnDeltas[maintenance.ResourceType] -= maintenance.Amount;
                }
            }
            var allResourceKeys = new HashSet<MG_ResourceTypeSO>(_currentResources.Select(r => r.ResourceType));
            allResourceKeys.UnionWith(turnDeltas.Keys);
            foreach (var resourceType in allResourceKeys)
            {
                int index = _currentResources.FindIndex(r => r.ResourceType == resourceType);
                int newIncome = turnDeltas.ContainsKey(resourceType) ? turnDeltas[resourceType] : 0;
                if (index != -1)
                {
                    var entry = _currentResources[index];
                    if (entry.Income != newIncome)
                    {
                        entry.Income = newIncome;
                        _currentResources[index] = entry;
                        OnResourceUpdated?.Invoke(entry);
                    }
                }
                else
                {
                    var newEntry = new ResourceEntry
                    {
                        ResourceType = resourceType,
                        Amount = 0,
                        Income = newIncome
                    };
                    _currentResources.Add(newEntry);
                    OnResourceUpdated?.Invoke(newEntry);
                }
            }
            OnResourcesChanged?.Invoke();
        }
        public bool HasEnoughResources(IReadOnlyList<ResourceCostTurns> costs)
        {
            if (costs == null || costs.Count == 0)
            {
                return true;
            }
            var currentResDict = _currentResources.ToDictionary(r => r.ResourceType, r => r.Amount);
            foreach (var cost in costs)
            {
                if (!currentResDict.TryGetValue(cost.ResourceType, out int currentAmount) || currentAmount < cost.Amount)
                {
                    if (cost.IsTime() == false)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        public void SpendResources(IReadOnlyList<ResourceCostTurns> costs)
        {
            if (costs == null) return;
            foreach (var cost in costs)
            {
                if (cost.IsTime()) continue;
                int resourceIndex = _currentResources.FindIndex(r => r.ResourceType == cost.ResourceType);
                if (resourceIndex != -1)
                {
                    var entry = _currentResources[resourceIndex];
                    entry.Amount -= cost.Amount;
                    if (entry.Amount < 0) entry.Amount = 0;
                    _currentResources[resourceIndex] = entry;
                    OnResourceUpdated?.Invoke(entry);
                    ColoredDebug.CLog(gameObject, "<color=yellow>Faction:</color> <color=yellow>{0}</color> потрачено <color=red>{1}</color> {2}. Осталось: <color=lime>{3}</color>.", _ColoredDebug, name, cost.Amount, cost.ResourceType.ResourceName, entry.Amount);
                }
                else
                {
                    var newEntry = new ResourceEntry
                    {
                        ResourceType = cost.ResourceType,
                        Amount = 0,
                        Income = 0
                    };
                    _currentResources.Add(newEntry);
                    OnResourceUpdated?.Invoke(newEntry);
                    ColoredDebug.CLog(gameObject, "<color=red>Faction Warning:</color> Потрачен ресурс <color=yellow>{0}</color>, которого не было в списке. Текущее значение: <color=lime>{1}</color>.", _ColoredDebug, cost.ResourceType.ResourceName, newEntry.Amount);
                }
            }
            OnResourcesChanged?.Invoke();
        }
        public void RefundResources(IReadOnlyList<ResourceCostTurns> costs)
        {
            foreach (var cost in costs)
            {
                if (cost.IsTime()) continue;
                int resourceIndex = _currentResources.FindIndex(r => r.ResourceType == cost.ResourceType);
                if (resourceIndex != -1)
                {
                    var entry = _currentResources[resourceIndex];
                    entry.Amount += cost.Amount;
                    _currentResources[resourceIndex] = entry;
                    OnResourceUpdated?.Invoke(entry);
                }
                else
                {
                    var newEntry = new ResourceEntry
                    {
                        ResourceType = cost.ResourceType,
                        Amount = cost.Amount,
                        Income = 0
                    };
                    _currentResources.Add(newEntry);
                    OnResourceUpdated?.Invoke(newEntry);
                }
                ColoredDebug.CLog(gameObject, "<color=lime>MG_Faction:</color> Возвращен ресурс <color=yellow>{0}</color> в количестве <color=cyan>{1}</color>.", _ColoredDebug, cost.ResourceType.name, cost.Amount);
            }
            OnResourcesChanged?.Invoke();
        }
        public int GetTotalIncomeForResource(MG_ResourceTypeSO resourceType, out int buildingIncome, out int unitIncome)
        {
            buildingIncome = 0;
            unitIncome = 0;
            foreach (var building in _buildings)
            {
                if (building.Type == null) continue;
                foreach (var income in building.GetCurrentIncome())
                {
                    if (income.ResourceType == resourceType)
                    {
                        buildingIncome += income.Amount;
                    }
                }
            }
            ColoredDebug.CLog(gameObject, "<color=cyan>MG_Faction:</color> Расчет дохода для <color=yellow>{0}</color>. От зданий: <color=lime>{1}</color>, от юнитов: <color=lime>{2}</color>.", _ColoredDebug, resourceType.ResourceName, buildingIncome, unitIncome);
            return buildingIncome + unitIncome;
        }
        public int GetTotalUpkeepForResource(MG_ResourceTypeSO resourceType, out int buildingUpkeep, out int unitUpkeep)
        {
            buildingUpkeep = 0;
            unitUpkeep = 0;
            foreach (var building in _buildings)
            {
                if (building.IsPowered && building.Type != null)
                {
                    foreach (var maintenance in building.GetCurrentMaintenanceCost())
                    {
                        if (maintenance.ResourceType == resourceType)
                        {
                            buildingUpkeep += maintenance.Amount;
                        }
                    }
                }
            }
            foreach (var division in _divisions)
            {
                if (division.Type == null) continue;
            }
            ColoredDebug.CLog(gameObject, "<color=cyan>MG_Faction:</color> Расчет затрат для <color=yellow>{0}</color>. От зданий: <color=red>{1}</color>, от юнитов: <color=red>{2}</color>.", _ColoredDebug, resourceType.ResourceName, buildingUpkeep, unitUpkeep);
            return buildingUpkeep + unitUpkeep;
        }
        #endregion

        #region Личные методы
        private void UpdateBuildingPowerStatus()
        {
            var tempResources = _currentResources.ToDictionary(r => r.ResourceType, r => r.Amount);
            var disabledBuildings = new List<MG_Building>();
            foreach (var building in _buildings)
            {
                bool canPay = true;
                foreach (var cost in building.Type.MaintenanceCost)
                {
                    if (!tempResources.TryGetValue(cost.ResourceType, out int availableAmount) || availableAmount < cost.Amount)
                    {
                        canPay = false;
                        break;
                    }
                }
                if (canPay)
                {
                    foreach (var cost in building.Type.MaintenanceCost)
                    {
                        tempResources[cost.ResourceType] -= cost.Amount;
                    }
                    building.SetPowerStatus(true);
                }
                else
                {
                    building.SetPowerStatus(false);
                    disabledBuildings.Add(building);
                    MG_EventManager.Instance.TriggerEvent(new MG_BuildingDeactivatedMessage(building.Type.BuildingName, building.Pos, building.Type.Icon));
                }
            }
            OnBuildingsPowerStatusChanged?.Invoke(disabledBuildings);
        }
        public void AddVisibleCell(Vector2Int cellPos, ICellObserver cellObserver)
        {
            bool isNewVisibleCell = false;
            if (!_visibleCells.ContainsKey(cellPos))
            {
                _visibleCells.Add(cellPos, new HashSet<ICellObserver>());
                isNewVisibleCell = true;
                OnHasVision?.Invoke((cellPos, cellObserver));
            }
            if (isNewVisibleCell)
            {
                _allVisitedCells[cellPos.x, cellPos.y] = true;
            }
            if (_visibleCells[cellPos].Contains(cellObserver))
            {
                return;
            }
            _visibleCells[cellPos].Add(cellObserver);
            if (isNewVisibleCell && IsPlayer() && MG_GameManager.TurnManager.CurrentFactionTurn == this)
            {
                MG_GameManager.GlobalHexMap.RevealCell(cellPos);
            }
        }
        public void RemoveVisibleCell(Vector2Int cellPos, ICellObserver cellObserver)
        {
            bool isNotVisibleAnymore = false;
            if (!_visibleCells.ContainsKey(cellPos))
            {
                return;
            }
            if (_visibleCells[cellPos].Contains(cellObserver) == false)
            {
                return;
            }
            _visibleCells[cellPos].Remove(cellObserver);
            if (_visibleCells[cellPos].Any() == false)
            {
                _visibleCells.Remove(cellPos);
                isNotVisibleAnymore = true;
                OnLostVision?.Invoke((cellPos, cellObserver));
            }
            if (isNotVisibleAnymore && IsPlayer() && MG_GameManager.TurnManager.CurrentFactionTurn == this)
            {
                MG_GameManager.GlobalHexMap.PlaceGreyFog(cellPos);
            }
        }
        #endregion

        #region Для работы с Fog of War
        public static void ForceRelevealEverything_ForEditor()
        {
            OnForceReleveal?.Invoke();
        }
        public void InitVisibilityArrays(Vector2Int size)
        {
            _visibleCells = new Dictionary<Vector2Int, HashSet<ICellObserver>>();
            _allVisitedCells = new bool[size.x, size.y];
        }
        public void SaveDiscoveredCell(Vector2Int cellPos)
        {
            if (!_allVisitedCells[cellPos.x, cellPos.y])
            {
                _allVisitedCells[cellPos.x, cellPos.y] = true;
            }
            else
            {
                Debug.Log("<color=red>MG_Faction SaveDiscoveredCell(): уже в списке.</color>");
            }
        }
        public void ForgetAllDiscoveredCells()
        {
            for (int i = 0; i < _allVisitedCells.GetLength(0); i++)
            {
                for (int ii = 0; ii < _allVisitedCells.GetLength(1); ii++)
                {
                    if (_allVisitedCells[i, ii])
                    {
                        if (_visibleCells.ContainsKey(new Vector2Int(i, ii)) == false)
                        {
                            _allVisitedCells[i, ii] = false;
                        }
                    }
                }
            }
        }
        public bool IsCellDiscovered(Vector2Int cellPos)
        {
            return _allVisitedCells[cellPos.x, cellPos.y];
        }
        public bool IsCellVisible(Vector2Int cellPos)
        {
            return _visibleCells.ContainsKey(cellPos);
        }
        public bool IsCellGreyFog(Vector2Int cellPos)
        {
            return !_visibleCells.ContainsKey(cellPos) && _allVisitedCells[cellPos.x, cellPos.y];
        }
        public bool IsCellBlackFog(Vector2Int cellPos)
        {
            return _allVisitedCells[cellPos.x, cellPos.y] == false;
        }
        public void SetFogDeactivationStatus(bool val)
        {
            if (_isFogDeactivated != val)
                _isFogDeactivated = val;
        }
        public Visibility GetCellVisibility(Vector2Int cellPos)
        {
            if (_visibleCells.TryGetValue(cellPos, out _))
            {
                return Visibility.Visible;
            }
            return _allVisitedCells[cellPos.x, cellPos.y] ? Visibility.GreyFog : Visibility.BlackFog;
        }
        #endregion

        public void CreateContainers()
        {
            _unitContainer = new GameObject("▶ UNITS");
            _unitContainer.transform.SetParent(transform);
            _buildingContainer = new GameObject("▶ BUILDINGS");
            _buildingContainer.transform.SetParent(transform);
        }
        #region МЕТОДЫ ИНТЕРФЕЙСА "IEquatableUID"
        public bool EqualsUID(MG_Faction other)
        {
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