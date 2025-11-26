// НАЗНАЧЕНИЕ: Управляет всеми очередями производства юнитов в игре. Подписывается на события смены хода и вызывает обработку очередей для активной фракции.
// ОСНОВНЫЕ ЗАВИСИМОСТИ: MG_TurnManager (для отслеживания смены хода), MG_UnitQueue (для управления очередями), MG_Faction.
// ПРИМЕЧАНИЕ: Является синглтоном, агрегирующим все очереди юнитов.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MG_HexGameTBS.Building;
using MG_HexGameTBS.TurnControl;
using Sirenix.OdinInspector;
using MG_HexGameTBS.PlaybleObjects;

public class MG_UnitQueueManager : MonoBehaviour
{
    private static MG_UnitQueueManager _instance;

    #region Поля: Required
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_TurnManager _turnManager;
    #endregion

    #region Поля: SETTINGS
    [BoxGroup("SETTINGS"), Tooltip("Если true, при заполнении основной дивизии будет создаваться новая поблизости."), SerializeField]
    private bool _createOverflowDivision = true;
    [BoxGroup("SETTINGS"), Tooltip("Радиус поиска свободной клетки для новой дивизии."), Range(1, 5), SerializeField]
    private int _overflowDivisionDistance = 1;
    #endregion

    #region Поля
    [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
    #endregion

    private List<MG_UnitQueue> _allUnitQueues = new List<MG_UnitQueue>();

    #region Свойства
    public static MG_UnitQueueManager Instance => _instance;
    public bool CreateOverflowDivision => _createOverflowDivision;
    public int OverflowDivisionDistance => _overflowDivisionDistance;
    #endregion

    #region Методы UNITY
    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else
        {
            DebugUtils.LogInstanceAlreadyExists(this, _instance);
        }

        if (_turnManager == null) DebugUtils.LogMissingReference(this, nameof(_turnManager));
    }

    private void Start()
    {
        _turnManager.OnFactionTurnStart += OnTurnStart;
        ColoredDebug.CLog(gameObject, "<color=cyan>MG_UnitQueueManager:</color> Инициализирован и подписан на смену хода.", _ColoredDebug);
    }

    private void OnDestroy()
    {
        if (_turnManager != null)
        {
            _turnManager.OnFactionTurnStart -= OnTurnStart;
        }
    }
    #endregion

    #region Публичные методы
    public void AddUnitQueue(MG_UnitQueue unitQueue)
    {
        if (!_allUnitQueues.Contains(unitQueue))
        {
            _allUnitQueues.Add(unitQueue);
            ColoredDebug.CLog(gameObject, "<color=cyan>MG_UnitQueueManager:</color> Добавлена новая очередь юнитов от здания <color=yellow>{0}</color>.", _ColoredDebug, unitQueue.OwnerBuilding.name);
        }
    }

    public void RemoveUnitQueue(MG_UnitQueue unitQueue)
    {
        if (_allUnitQueues.Contains(unitQueue))
        {
            _allUnitQueues.Remove(unitQueue);
            ColoredDebug.CLog(gameObject, "<color=cyan>MG_UnitQueueManager:</color> Удалена очередь юнитов от здания <color=yellow>{0}</color>.", _ColoredDebug, unitQueue.OwnerBuilding.name);
        }
    }
    #endregion

    #region Личные методы
    private void OnTurnStart(MG_Faction faction)
    {
        ColoredDebug.CLog(gameObject, "<color=cyan>MG_UnitQueueManager:</color> Получено событие начала хода для фракции <color=yellow>{0}</color>.", _ColoredDebug, faction.FactionName);
        ProcessAllQueuesForFaction(faction);
    }

    private void ProcessAllQueuesForFaction(MG_Faction faction)
    {
        foreach (var unitQueue in _allUnitQueues)
        {
            if (unitQueue.OwnerBuilding.Side == faction)
            {
                unitQueue.ProcessTurn();
            }
        }
    }
    #endregion
}