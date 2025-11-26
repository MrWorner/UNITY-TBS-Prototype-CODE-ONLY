// НАЗНАЧЕНИЕ: Основной класс для всех строений в игре. Управляет состоянием здания, таким как принадлежность фракции, тип, позиция, статус питания и очереди производства.
// ОСНОВНЫЕ ЗАВИСИМОСТИ: MG_BuildingTypeSO (данные о типе), MG_Faction (владелец), MG_ConstructionQueue, MG_UnitQueue.
// ПРИМЕЧАНИЕ: Содержит логику подписки на события очереди для отображения UI-предупреждений о блокировке.
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.PlaybleObjects;
using UnityEngine.Events;
using TMPro;
using UnityEngine.UI;

namespace MG_HexGameTBS.Building
{
    public class MG_Building : MonoBehaviour
    {
        public UnityAction<MG_Faction> OnSwitchSide;
        public UnityAction<MG_Building, bool> OnPowerStatusChanged;

        private static uint _uidCounter = 0;

        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), SerializeField, ReadOnly] private MG_Faction _side;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_BuildingTypeSO _type;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private SpriteRenderer _mainSprite;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private SpriteRenderer _noPowerSprite;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _label;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_ConstructionSite _constructionSite;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private GameObject _UI_Panel;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField, Tooltip("Панель, которая показывается, когда производство заблокировано.")] private GameObject _productionBlockedWarningPanel;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_ConstructionQueue _constructionQueue;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_UnitQueue _unitQueue;
        [PropertyOrder(-1), BoxGroup("Required"), SerializeField, ReadOnly] private MG_HexCellType _previousCellType;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private Vector2Int _pos;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private uint _uid;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private GeneratedNameData _nameData;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isPowered = true;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private float _powerEfficiency = 1.0f;
        [BoxGroup("DEBUG"), SerializeField] private bool _ColoredDebug;
        #endregion Поля

        #region Свойства
        public MG_Faction Side { get => _side; }
        public Vector2Int Pos { get => _pos; }
        public MG_BuildingTypeSO Type { get => _type; }
        public GeneratedNameData NameData { get => _nameData; }
        public MG_ConstructionQueue ConstructionQueue { get => _constructionQueue; }
        public MG_UnitQueue UnitQueue => _unitQueue;
        public MG_ConstructionSite ConstructionSite { get => _constructionSite; }
        public MG_HexCellType PreviousCellType { get => _previousCellType; set => _previousCellType = value; }
        public SpriteRenderer NoPowerSprite { get => _noPowerSprite; }
        public bool IsPowered { get => _isPowered; }
        public float PowerEfficiency { get => _powerEfficiency; }
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (_label == null) DebugUtils.LogMissingReference(this, nameof(_label));
            if (_constructionSite == null) DebugUtils.LogMissingReference(this, nameof(_constructionSite));
            if (_mainSprite == null) DebugUtils.LogMissingReference(this, nameof(_mainSprite));
            if (_type == null) DebugUtils.LogMissingReference(this, nameof(_type));
            if (_UI_Panel == null) DebugUtils.LogMissingReference(this, nameof(_UI_Panel));
            if (_productionBlockedWarningPanel == null) DebugUtils.LogMissingReference(this, nameof(_productionBlockedWarningPanel));
            if (_constructionQueue == null) DebugUtils.LogMissingReference(this, nameof(_constructionQueue));
            if (_unitQueue == null) DebugUtils.LogMissingReference(this, nameof(_unitQueue));
            if (_noPowerSprite == null) DebugUtils.LogMissingReference(this, nameof(_noPowerSprite));
        }

        private void OnDestroy()
        {
            if (_unitQueue != null)
            {
                _unitQueue.OnPauseStateChanged -= SetProductionBlockedWarning;
            }
        }
        #endregion Методы UNITY

        #region Метод INIT с параметрами
        public void Init(Vector2Int pos, MG_Faction side, MG_BuildingTypeSO type, GeneratedNameData nameData = null)
        {
            if (type == null)
            {
                ColoredDebug.CLog(gameObject, "<color=red>MG_Building: Error Init type is null</color>", _ColoredDebug);
                return;
            }

            if (side == null)
            {
                ColoredDebug.CLog(gameObject, "<color=red>MG_Building: Error Init side is null</color>", _ColoredDebug);
                return;
            }

            _pos = pos;
            _type = type;
            _side = side;

            _mainSprite.sprite = type.BuildingSprite;
            _mainSprite.color = new Color(1f, 1f, 1f, 1f);
            if (nameData != null)
            {
                _nameData = nameData;
                _label.text = MG_CityNameGenerator.Instance.ReconstructName(_nameData);
            }
            else
            {
                var generated = MG_CityNameGenerator.Instance.GenerateNameAndData();
                _label.text = generated.name;
                _nameData = generated.data;
            }

            var map = MG_GameManager.GlobalHexMap;
            Vector3 worldPos = map.CellPosToWorld(pos);
            gameObject.transform.position = worldPos;
            gameObject.transform.SetParent(side.BuildingContainer.transform);
            name = "Building " + _uidCounter + " (" + side.name + ") " + type.Id;
            if (IsConstructionYard() || IsMilitaryFactory())
            {
                _UI_Panel.SetActive(true);
            }

            if (IsMilitaryFactory() && _unitQueue != null)
            {
                _unitQueue.OnPauseStateChanged += SetProductionBlockedWarning;
                _productionBlockedWarningPanel.SetActive(false);
            }

            SetPowerStatus(true);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_UI_Panel.GetComponent<RectTransform>());
            LayoutRebuilder.ForceRebuildLayoutImmediate(_UI_Panel.GetComponent<RectTransform>());
        }

        public void SetType(MG_BuildingTypeSO type)
        {
            _type = type;
        }
        #endregion Метод INIT

        #region Публичные методы
        public string GetCityName()
        {
            return _label.text;
        }

        public bool IsConstructionYard()
        {
            return _type.Category == BuildingCategory.ConstructionYard;
        }

        public bool IsMilitaryFactory()
        {
            return _type.Category == BuildingCategory.MilitaryFactory;
        }

        public void GenerateUID()
        {
            _uidCounter++;
            _uid = _uidCounter;
        }

        public void Remove()
        {
            MG_GameManager.GlobalHexMap.RemoveBuildingFromCell(this);
        }

        public void SetPowerStatus(bool isPowered)
        {
            bool wasChanged = _isPowered != isPowered;
            if (!wasChanged) return;

            _isPowered = isPowered;
            _powerEfficiency = isPowered ? 1.0f : 0.2f;

            UpdatePowerVisuals();

            OnPowerStatusChanged?.Invoke(this, _isPowered);
        }

        public List<ResourceCostTurns> GetCurrentMaintenanceCost()
        {
            return new List<ResourceCostTurns>(_type.MaintenanceCost);
        }

        public List<ResourceCostTurns> GetCurrentIncome()
        {
            var modifiedIncome = new List<ResourceCostTurns>();
            foreach (var income in _type.Income)
            {
                var modifiedAmount = Mathf.RoundToInt(income.Amount * _powerEfficiency);
                modifiedIncome.Add(new ResourceCostTurns(income.ResourceType, modifiedAmount));
            }

            return modifiedIncome;
        }
        #endregion Публичные методы

        #region Личные методы
        private void SetProductionBlockedWarning(bool isBlocked)
        {
            if (_productionBlockedWarningPanel != null)
            {
                _productionBlockedWarningPanel.SetActive(isBlocked);
                ColoredDebug.CLog(gameObject, "<color=cyan>MG_Building:</color> Панель предупреждения о блокировке производства: <color=yellow>{0}</color>.", _ColoredDebug, isBlocked ? "ПОКАЗАНА" : "СКРЫТА");
            }
        }

        private void UpdatePowerVisuals()
        {
            if (_noPowerSprite != null)
            {
                _noPowerSprite.gameObject.SetActive(!_isPowered);
            }
        }
        #endregion Личные методы        
    }
}