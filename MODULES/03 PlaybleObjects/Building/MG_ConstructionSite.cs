using MG_HexGameTBS.Building;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.PlaybleObjects;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MG_HexGameTBS.Building
{
    public class MG_ConstructionSite : MonoBehaviour
    {
        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private SpriteRenderer _mainSprite;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _timeRemainingLabel;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _queuePositionLabel;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_Building _completedBuilding;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private GameObject _UI_Panel;
        #endregion

        #region Поля
        [BoxGroup("SETTINGS"), SerializeField] private Sprite _constructionSiteSprite;
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private Vector2Int _pos;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_BuildingTypeSO _buildingType;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_Faction _side;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_Building _constructionYard;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private int _queuePosition = -1;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private int _turnsRemaining;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _skipTurn;
        #endregion

        #region Свойства
        public MG_BuildingTypeSO BuildingType => _buildingType;
        public MG_Faction Side => _side;
        public MG_Building ConstructionYard => _constructionYard;
        public int QueuePosition => _queuePosition;
        public int TurnsRemaining => _turnsRemaining;
        public bool SkipTurn { get => _skipTurn; set => _skipTurn = value; }
        public Vector2Int Pos { get => _pos; }
        #endregion

        #region Методы UNITY
        private void Awake()
        {
            if (_mainSprite == null) DebugUtils.LogMissingReference(this, nameof(_mainSprite));
            if (_timeRemainingLabel == null) DebugUtils.LogMissingReference(this, nameof(_timeRemainingLabel));
            if (_queuePositionLabel == null) DebugUtils.LogMissingReference(this, nameof(_queuePositionLabel));
            if (_completedBuilding == null) DebugUtils.LogMissingReference(this, nameof(_completedBuilding));
            if (_UI_Panel == null) DebugUtils.LogMissingReference(this, nameof(_UI_Panel));
        }
        #endregion

        #region Публичные методы
        public void Init(Vector2Int pos, MG_BuildingTypeSO buildingType, MG_Faction side, MG_Building constructionYard, bool ignoreTime = false)
        {
            _pos = pos;
            _buildingType = buildingType;
            _side = side;
            _constructionYard = constructionYard;
            _completedBuilding.SetType(buildingType);
            var timeCost = GetTimeCost();
            side.AddBuildingUnderConstruction(_completedBuilding);
            if (timeCost <= 0 || ignoreTime || _constructionYard == null)
            {
                CompleteConstruction();
                return;
            }
            _turnsRemaining = timeCost;
            _mainSprite.sprite = _constructionSiteSprite != null ? _constructionSiteSprite : buildingType.BuildingSprite;
            UpdateLabels();
            var map = MG_GameManager.GlobalHexMap;
            Vector3 worldPos = map.CellPosToWorld(pos);
            transform.position = worldPos;
            transform.SetParent(side.BuildingContainer.transform);
            name = "Building WIP" + " (" + side.name + ") " + buildingType.Id;
            _constructionYard.ConstructionQueue.AddToQueue(_completedBuilding);
            ColoredDebug.CLog(gameObject, "<color=orange>ConstructionSite:</color> Создана строительная площадка для <color=yellow>{0}</color> на позиции <color=cyan>{1}</color>. Время строительства: <color=lime>{2}</color> ходов.", _ColoredDebug, buildingType.BuildingName, pos, _turnsRemaining);
        }

        public void UpdateQueuePosition(int newPosition)
        {
            _queuePosition = newPosition;
            UpdateLabels();
            ColoredDebug.CLog(gameObject, "<color=orange>ConstructionSite:</color> Обновлена позиция в очереди для <color=yellow>{0}</color>: <color=cyan>{1}</color>.", _ColoredDebug, _buildingType.BuildingName, newPosition);
        }

        public void ProcessTurn()
        {
            if (_skipTurn)
            {
                _skipTurn = false;
                return;
            }
            if (_queuePosition > 1)
            {
                ColoredDebug.CLog(gameObject, "<color=orange>ConstructionSite:</color> Здание <color=yellow>{0}</color> ожидает в очереди. Позиция: <color=cyan>{1}</color>.", _ColoredDebug, _buildingType.BuildingName, _queuePosition);
                return;
            }
            _turnsRemaining--;
            UpdateLabels();
            ColoredDebug.CLog(gameObject, "<color=orange>ConstructionSite:</color> Обработка хода для <color=yellow>{0}</color>. Осталось ходов: <color=lime>{1}</color>.", _ColoredDebug, _buildingType.BuildingName, _turnsRemaining);
            if (_turnsRemaining <= 0)
            {
                CompleteConstruction();
            }
        }

        public void CompleteConstruction()
        {
            ColoredDebug.CLog(gameObject, "<color=green>ConstructionSite:</color> Строительство завершено! Создано здание <color=yellow>{0}</color> на позиции <color=cyan>{1}</color>.", _ColoredDebug, _buildingType.BuildingName, _pos);
            _UI_Panel.SetActive(false);
            _side.CompleteBuildingConstruction(_completedBuilding);
            _completedBuilding.Init(_pos, _side, _buildingType);

            MG_EventManager.Instance.TriggerEvent(new MG_BuildingConstructedMessage(_buildingType.BuildingName, _pos, _buildingType.Icon));

            if (_constructionYard != null)
            {
                _constructionYard.ConstructionQueue.RemoveFromQueue(0, true, false);
            }
            Destroy(this);
        }
        #endregion

        #region Личные методы
        private int GetTimeCost()
        {
            foreach (var cost in _buildingType.BuildCost)
            {
                if (cost.IsTime())
                {
                    return cost.Amount;
                }
            }
            return 0;
        }

        private void UpdateLabels()
        {
            if (_timeRemainingLabel != null)
                _timeRemainingLabel.text = $"{_turnsRemaining}";
            if (_queuePositionLabel != null)
                _queuePositionLabel.text = $"{_queuePosition}";
            LayoutRebuilder.ForceRebuildLayoutImmediate(_UI_Panel.GetComponent<RectTransform>());
            LayoutRebuilder.ForceRebuildLayoutImmediate(_UI_Panel.GetComponent<RectTransform>());
        }
        #endregion
    }
}