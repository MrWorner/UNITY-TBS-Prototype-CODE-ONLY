using MG_HexGameTBS.Building;
using MG_HexGameTBS.Combat;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace MG_HexGameTBS.Unit
{
    [CreateAssetMenu(fileName = "UnitTypeSO_", menuName = "--->MG_Hex/MG_UnitTypeSO ", order = 51)]
    public class MG_UnitTypeSO : ScriptableObject
    {
        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField, OnValueChanged("UpdateUnitInfo")] protected UnitType _unitType;
        [BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] protected string _id;
        [BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] protected string _unitName;
        [BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] protected Sprite _icon;
        [BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] protected Sprite _unitSprite;
        [BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] protected List<ResourceCostTurns> _buildCost;
        [BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] protected List<ResourceCostTurns> _maintenanceCost;
        [BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] protected string _description = "A standard unit serving your faction.";
        [BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] protected List<WeaponSO> _weapons;
        [BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private int _morale;
        [BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] protected int _health;
        [BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private int _recon;
        [BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private int _stealth;
        [BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] protected int _healthRecoverTime;
        [BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] protected int _moraleRecoverTime;
        [BoxGroup("Required"), SerializeField, Min(1), Tooltip("Количество бойцов в отряде (для техники = 1).")] protected int _squadSize = 1;
        [BoxGroup("Required"), SerializeField, Min(0), Tooltip("Базовое потребление Supplies за ход вне боя.")] protected int _suppliesPerTurn = 1;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("Settings"), Title("Информация о юните")]
        [DisplayAsString, HideLabel, ShowInInspector, ReadOnly]
        protected string _unitInfoText = "Выберите тип юнита, чтобы увидеть информацию";

        [BoxGroup("Settings"), ShowInInspector, ReadOnly]
        protected UnitCategory _category;

        [BoxGroup("Settings"), ShowInInspector, ReadOnly]
        protected UnitRole _role;

        [BoxGroup("Debug"), SerializeField]
        protected bool _coloredDebug;
        #endregion Поля

        #region Свойства
        public UnitType UnitType => _unitType;
        public string Id => _id;
        public string UnitName => _unitName;
        public Sprite Icon => _icon;
        public Sprite UnitSprite => _unitSprite;
        public List<ResourceCostTurns> BuildCost => _buildCost;
        public List<ResourceCostTurns> MaintenanceCost => _maintenanceCost;
        public string Description => _description;
        public UnitCategory Category => _category;
        public UnitRole Role => _role;
        public int SquadSize => _squadSize;
        public int SuppliesPerTurn => _suppliesPerTurn;
        public List<WeaponSO> Weapons { get => _weapons; }
        public int Health { get => _health; }
        public int Morale { get => _morale; }
        public int Recon { get => _recon; }
        public int Stealth { get => _stealth; }
        #endregion Свойства

        #region Методы UNITY
        protected void OnValidate()
        {
            UpdateUnitInfo();
        }
        #endregion Методы UNITY

        public int GetTimeCost()
        {
            foreach (var cost in _buildCost)
            {
                if (cost.IsTime())
                {
                    return cost.Amount;
                }
            }
            Debug.Log("<color=red>IT WORKS!</color>", this);
            return 1; // Значение по умолчанию
        }

        public bool IsInfantry()
        {
            return _unitType == UnitType.RegularInfantry; // Предполагается что есть enum UnitType
        }

        public bool IsArmor()
        {
            return _unitType == UnitType.Tank || _unitType == UnitType.APC;
        }

        #region Личные методы
        protected void UpdateUnitInfo()
        {
            var fieldInfo = typeof(UnitType).GetField(_unitType.ToString());
            if (fieldInfo != null)
            {
                var attribute = fieldInfo.GetCustomAttribute<UnitInfoAttribute>();
                if (attribute != null)
                {
                    _category = attribute.Category;
                    _role = attribute.Role;
                    _unitInfoText = $"Юнит относится к категории '{_category}' и выполняет роль '{_role}'.";
                }
                else
                {
                    _unitInfoText = "Для этого типа юнита не задан атрибут UnitInfo.";
                }
            }
        }
        #endregion Личные методы

#if UNITY_EDITOR
        [Button]
        private void CopyUnitInfoToClipboard()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"=== UNIT INFO ===");
            sb.AppendLine($"ID: {_id}");
            sb.AppendLine($"Name: {_unitName}");
            sb.AppendLine($"Category: {_category}");
            sb.AppendLine($"Role: {_role}");
            sb.AppendLine($"Description: {_description}");
            sb.AppendLine();
            sb.AppendLine($"--- STATS ---");
            sb.AppendLine($"Squad Size: {_squadSize}");
            sb.AppendLine($"Health: {_health}");
            sb.AppendLine($"Morale: {_morale}");
            sb.AppendLine($"Recon: {_recon}");
            sb.AppendLine($"Stealth: {_stealth}");
            sb.AppendLine($"Health Recovery: {_healthRecoverTime}");
            sb.AppendLine($"Morale Recovery: {_moraleRecoverTime}");
            sb.AppendLine($"Base Supplies Per Turn: {_suppliesPerTurn}");
            sb.AppendLine();
            sb.AppendLine($"--- COSTS ---");
            if (_buildCost != null && _buildCost.Count > 0)
            {
                foreach (var cost in _buildCost)
                    sb.AppendLine($"Build Cost: {cost.ResourceType} = {cost.Amount}");
            }
            if (_maintenanceCost != null && _maintenanceCost.Count > 0)
            {
                foreach (var cost in _maintenanceCost)
                    sb.AppendLine($"Maintenance: {cost.ResourceType} = {cost.Amount}");
            }
            sb.AppendLine();
            sb.AppendLine($"--- FORMATION ---");
            //sb.AppendLine($"Size: {_widthInFormation}x{_heightInFormation}");
            sb.AppendLine();
            sb.AppendLine($"--- WEAPONS ---");
            if (_weapons != null && _weapons.Count > 0)
            {
                foreach (var w in _weapons)
                    sb.AppendLine($"Weapon: {w.WeaponName} (Damage: {w.antiInfantryDamage}/{w.antiVehicleDamage})");
            }

            EditorGUIUtility.systemCopyBuffer = sb.ToString();
            Debug.Log($"[MG_UnitTypeSO] Скопировано в буфер обмена:\n{sb}");
        }
#endif
    }
}

