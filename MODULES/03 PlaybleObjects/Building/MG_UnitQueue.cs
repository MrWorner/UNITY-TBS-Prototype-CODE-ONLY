// НАЗНАЧЕНИЕ: Управляет очередью производства юнитов для конкретного здания. Обрабатывает добавление, удаление и пошаговое создание юнитов.
// ОСНОВНЫЕ ЗАВИСИМОСТИ: MG_Building (владелец), MG_UnitTypeSO (данные юнита), MG_UnitQueueManager (для регистрации), MG_HexDivision (для размещения).
// ПРИМЕЧАНИЕ: Этот класс теперь содержит логику паузы производства при отсутствии места для размещения готового юнита.
using System.Collections.Generic;
using System.Linq;
using MG_HexGameTBS.GameManager;
using Sirenix.OdinInspector;
using UnityEngine;
using MG_HexGameTBS.Unit;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.Building;

public class QueuedUnitInfo
{
    public MG_UnitTypeSO UnitType;
    public int TurnsRemaining;
    public MGUI_QueuedUnitFactoryButton QueuedButtonInstance;
}

public class MG_UnitQueue : MonoBehaviour
{
    public event System.Action<bool> OnPauseStateChanged;

    #region Поля: Required
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_Building _ownerBuilding;
    #endregion

    #region Поля
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private List<QueuedUnitInfo> _queue = new List<QueuedUnitInfo>();
    [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isPaused = false;
    #endregion

    #region Свойства
    public IReadOnlyList<QueuedUnitInfo> Queue => _queue.AsReadOnly();
    public int Count => _queue.Count;
    public MG_Building OwnerBuilding => _ownerBuilding;
    public bool IsPaused => _isPaused;
    #endregion

    #region Методы UNITY
    private void Awake()
    {
        if (_ownerBuilding == null) DebugUtils.LogMissingReference(this, nameof(_ownerBuilding));
    }

    private void Start()
    {
        if (MG_UnitQueueManager.Instance != null)
        {
            MG_UnitQueueManager.Instance.AddUnitQueue(this);
        }
        else
        {
            ColoredDebug.CLog(gameObject, "<color=red>MG_UnitQueue Error:</color> MG_UnitQueueManager.Instance is null. Queue will not be processed.", _ColoredDebug);
        }
    }

    private void OnDestroy()
    {
        if (MG_UnitQueueManager.Instance != null)
        {
            MG_UnitQueueManager.Instance.RemoveUnitQueue(this);
        }
    }
    #endregion

    #region Публичные методы
    public void AddToQueue(MG_UnitTypeSO unitType)
    {
        var newUnitInfo = new QueuedUnitInfo
        {
            UnitType = unitType,
            TurnsRemaining = unitType.GetTimeCost()
        };
        _queue.Add(newUnitInfo);
        ColoredDebug.CLog(gameObject, "<color=cyan>MG_UnitQueue:</color> Добавлен в очередь юнит <color=yellow>{0}</color>. Время тренировки: <color=lime>{1}</color> ходов.", _ColoredDebug, unitType.UnitName, newUnitInfo.TurnsRemaining);
    }

    public bool RemoveFromQueue(int queueIndex, bool isRefund)
    {
        if (queueIndex < 0 || queueIndex >= _queue.Count) return false;
        QueuedUnitInfo unitToRemove = _queue[queueIndex];
        _queue.RemoveAt(queueIndex);
        if (isRefund)
        {
            _ownerBuilding.Side.RefundResources(unitToRemove.UnitType.BuildCost);
            ColoredDebug.CLog(gameObject, "<color=magenta>MG_UnitQueue:</color> Удален из очереди юнит <color=yellow>{0}</color>. Возвращены ресурсы.", _ColoredDebug, unitToRemove.UnitType.UnitName);
        }
        else
        {
            ColoredDebug.CLog(gameObject, "<color=magenta>MG_UnitQueue:</color> Удален из очереди юнит <color=yellow>{0}</color>.", _ColoredDebug, unitToRemove.UnitType.UnitName);
        }
        return true;
    }

    public void ProcessTurn()
    {
        if (_queue.Count == 0)
        {
            SetIsPaused(false);
            return;
        }

        if (!CheckSpawnAvailability())
        {
            SetIsPaused(true);
            var pausedUnitType = _queue.First().UnitType;
            ColoredDebug.CLog(gameObject, "<color=orange>MG_UnitQueue:</color> Производство юнита <color=yellow>{0}</color> приостановлено - нет места для размещения.", _ColoredDebug, pausedUnitType.UnitName);

            Debug.Log("<color=red>IT WORKS!</color>", this);

            MG_EventManager.Instance.TriggerEvent(new MG_UnitCreationOnPauseMessage(pausedUnitType.UnitName, _ownerBuilding.Pos, pausedUnitType.Icon));
            return;
        }

        SetIsPaused(false);

        QueuedUnitInfo currentUnit = _queue.First();
        currentUnit.TurnsRemaining--;
        ColoredDebug.CLog(gameObject, "<color=cyan>MG_UnitQueue:</color> Обработка хода для юнита <color=yellow>{0}</color>. Осталось ходов: <color=lime>{1}</color>.", _ColoredDebug, currentUnit.UnitType.UnitName, currentUnit.TurnsRemaining);

        if (currentUnit.TurnsRemaining <= 0)
        {
            SpawnUnit(currentUnit);
            RemoveFromQueue(0, false);
        }
    }
    #endregion

    #region Личные методы
    private void SetIsPaused(bool isPaused)
    {
        if (_isPaused != isPaused)
        {
            _isPaused = isPaused;
            OnPauseStateChanged?.Invoke(_isPaused);
            ColoredDebug.CLog(gameObject, "<color=cyan>MG_UnitQueue:</color> Статус паузы изменен на <color=yellow>{0}</color>.", _ColoredDebug, isPaused);
        }
    }

    private bool TryFindPlacement(out MG_HexDivision existingDivision, out Vector2Int newDivisionSpawnPos)
    {
        existingDivision = null;
        newDivisionSpawnPos = new Vector2Int(-1, -1);

        var map = MG_GameManager.GlobalHexMap;
        var buildingPos = _ownerBuilding.Pos;
        var faction = _ownerBuilding.Side;

        var divisionOnCell = map.GetUnitOfType(buildingPos, HexDivisionType.LandArmy);
        if (divisionOnCell != null && !divisionOnCell.IsFull)
        {
            existingDivision = divisionOnCell;
            return true;
        }

        int searchDistance = MG_UnitQueueManager.Instance.OverflowDivisionDistance;
        var nearbyDivisions = map.FindFriendlyDivisionsInRadius(buildingPos, searchDistance, faction);
        var suitableNearbyDivision = nearbyDivisions.FirstOrDefault(d => d.Type.HexDivisionType == HexDivisionType.LandArmy && !d.IsFull);
        if (suitableNearbyDivision != null)
        {
            existingDivision = suitableNearbyDivision;
            return true;
        }

        if (divisionOnCell == null)
        {
            newDivisionSpawnPos = buildingPos;
            return true;
        }

        if (MG_UnitQueueManager.Instance.CreateOverflowDivision)
        {
            if (map.TryFindEmptyCellForNewDivision(buildingPos, searchDistance, out Vector2Int overflowPos))
            {
                newDivisionSpawnPos = overflowPos;
                return true;
            }
        }

        return false;
    }

    private bool CheckSpawnAvailability()
    {
        if (_queue.Count == 0) return true;
        return TryFindPlacement(out _, out _);
    }

    private void SpawnUnit(QueuedUnitInfo unitInfo)
    {
        if (!TryFindPlacement(out MG_HexDivision targetDivision, out Vector2Int newDivisionPos))
        {
            ColoredDebug.CLog(gameObject, "<color=red>MG_UnitQueue Error:</color> SpawnUnit вызван, но место для размещения не найдено. Производство должно было быть на паузе.", _ColoredDebug);
            return;
        }

        var unitType = unitInfo.UnitType;
        var faction = _ownerBuilding.Side;

        if (targetDivision != null)
        {
            ColoredDebug.CLog(gameObject, "<color=lime>MG_UnitQueue:</color> Юнит <color=yellow>{0}</color> добавляется в существующую дивизию '{1}' на <color=cyan>{2}</color>.", _ColoredDebug, unitType.UnitName, targetDivision.name, targetDivision.Pos);
            targetDivision.AddUnitToDvision(unitType);
        }
        else if (newDivisionPos != new Vector2Int(-1, -1))
        {
            var landArmyTypeSO = MG_HexDivisionTypeLibrary.Instance.Items.FirstOrDefault(t => t.HexDivisionType == HexDivisionType.LandArmy);
            if (landArmyTypeSO != null)
            {
                ColoredDebug.CLog(gameObject, "<color=lime>MG_UnitQueue:</color> Создается новая дивизия на <color=cyan>{0}</color> для юнита <color=yellow>{1}</color>.", _ColoredDebug, newDivisionPos, unitType.UnitName);
                var newDivision = MG_GameManager.GlobalHexMap.CreateDivision(newDivisionPos, landArmyTypeSO, faction);
                if (newDivision != null)
                {
                    newDivision.AddUnitToDvision(unitType);
                }
            }
            else
            {
                ColoredDebug.CLog(gameObject, "<color=red>MG_UnitQueue Error:</color> Не найден MG_HexDivisionTypeSO с типом 'LandArmy' в библиотеке!", _ColoredDebug);
            }
        }

        MG_EventManager.Instance.TriggerEvent(new MG_UnitCreatedMessage(unitType.UnitName, _ownerBuilding.Pos, unitType.Icon));
        ColoredDebug.CLog(gameObject, "<color=lime>MG_UnitQueue:</color> Юнит <color=yellow>{0}</color> завершил тренировку и размещен в дивизии.", _ColoredDebug, unitInfo.UnitType.UnitName);
    }
    #endregion
}