using System.Collections.Generic;
using System.Linq;
using MG_HexGameTBS.GameManager;
using Sirenix.OdinInspector;
using UnityEngine;

namespace MG_HexGameTBS.Building
{
    public class MG_ConstructionQueue : MonoBehaviour
    {
        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_Building _ownerBuilding;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private List<MG_Building> _queue = new List<MG_Building>();
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        #endregion Поля

        #region Свойства
        public IReadOnlyList<MG_Building> Queue { get => _queue.AsReadOnly(); }
        public int Count { get => _queue.Count; }
        public MG_Building OwnerBuilding { get => _ownerBuilding; }
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (_ownerBuilding == null) DebugUtils.LogMissingReference(this, nameof(_ownerBuilding));
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void AddToQueue(MG_Building building)
        {
            _queue.Add(building);
            UpdateQueuePositions(false);
            ColoredDebug.CLog(gameObject, "<color=lime>ConstructionQueue:</color> Добавлено в очередь здание <color=yellow>{0}</color>. Позиция в очереди: <color=orange>{1}</color>.", _ColoredDebug, building.Type.BuildingName, _queue.Count);
        }

        public bool RemoveFromQueue(int queueIndex, bool afterBuildingCompleted, bool isRefund)
        {
            if (queueIndex < 0 || queueIndex >= _queue.Count) return false;

            MG_Building buildingToRemove = _queue[queueIndex];
            _queue.RemoveAt(queueIndex);
            UpdateQueuePositions(afterBuildingCompleted);

            if (isRefund)
            {
                var resourceCosts = buildingToRemove.Type.BuildCost.Where(cost => !cost.IsTime()).ToList();
                _ownerBuilding.Side.RefundResources(resourceCosts);
                DestroyBuilding(buildingToRemove);
            }

            ColoredDebug.CLog(gameObject, "<color=magenta>ConstructionQueue:</color> Удалено из очереди здание <color=yellow>{0}</color>. Возвращены ресурсы. Новая длина очереди: <color=cyan>{1}</color>.", _ColoredDebug, buildingToRemove.Type.BuildingName, _queue.Count);
            return true;
        }

        #endregion Публичные методы

        #region Личные методы
        private void UpdateQueuePositions(bool afterBuildingCompleted)
        {
            for (int i = 0; i < _queue.Count; i++)
            {
                var constructionSite = _queue[i].ConstructionSite;
                if (constructionSite != null)
                {
                    constructionSite.UpdateQueuePosition(i + 1);
                    constructionSite.SkipTurn = afterBuildingCompleted;
                }
            }
        }

        private void DestroyBuilding(MG_Building buildingToRemove)
        {
            MG_GameManager.GlobalHexMap.RemoveBuildingFromCell(buildingToRemove);
        }
        #endregion Личные методы
    }
}