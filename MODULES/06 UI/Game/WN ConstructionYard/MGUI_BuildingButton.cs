
using MG_HexGameTBS.Building;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Control.Strategy;

namespace MG_HexGameTBS.UI.ConstructionYard
{
    public class MGUI_BuildingButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _iconImage;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _background;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Button _button;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MGUI_BuildingPanel _buildingPanel;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("Settings"), SerializeField] private Color _canAffordColor = Color.white;
        [BoxGroup("Settings"), SerializeField] private Color _cannotAffordColor = new Color(0.35f, 0.35f, 0.35f, 1f);
        [BoxGroup("Settings"), SerializeField] private Color _selectedColor = Color.yellow;
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isSelected;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _canAfford;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MGUI_BuildingTooltip _tooltip;
        #endregion Поля

        #region Свойства
        public MG_BuildingTypeSO BuildingData { get; private set; }
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (_iconImage == null) DebugUtils.LogMissingReference(this, nameof(_iconImage));
            if (_button == null) DebugUtils.LogMissingReference(this, nameof(_button));
            if (_background == null) DebugUtils.LogMissingReference(this, nameof(_background));
            if (_buildingPanel == null) DebugUtils.LogMissingReference(this, nameof(_buildingPanel));

            _button.onClick.AddListener(OnBuildButtonClick);
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void Initialize(MG_BuildingTypeSO data, MGUI_BuildingTooltip tooltip, MGUI_BuildingPanel panel)
        {
            BuildingData = data;
            _tooltip = tooltip;
            _buildingPanel = panel;
            _iconImage.sprite = data.BuildingSprite;
            ColoredDebug.CLog(gameObject, "<color=lime>MGUI_BuildingButton:</color> Инициализация иконки для здания <color=yellow>{0}</color>.", _ColoredDebug, BuildingData.name);
        }

        public void UpdateAvailability(bool canAfford)
        {
            _canAfford = canAfford;
            _button.interactable = canAfford;
            if (!_isSelected)
            {
                _background.color = canAfford ? _canAffordColor : _cannotAffordColor;
            }
        }

        public void SetSelected(bool selected)
        {
            _isSelected = selected;
            ColoredDebug.CLog(gameObject, "<color=lime>MGUI_BuildingButton:</color> Здание <color=yellow>{0}</color> выбрано: <color=cyan>{1}</color>.", _ColoredDebug, BuildingData.name, selected);
            if (selected)
            {
                _background.color = _selectedColor;
            }
            else
            {
                UpdateAvailability(_canAfford);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _tooltip.ShowTooltip(BuildingData);
            ColoredDebug.CLog(gameObject, "<color=lime>MGUI_BuildingButton:</color> Указатель вошел в область <color=yellow>{0}</color>.", _ColoredDebug, BuildingData.name);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _tooltip.HideTooltip();
            ColoredDebug.CLog(gameObject, "<color=lime>MGUI_BuildingButton:</color> Указатель покинул область <color=yellow>{0}</color>.", _ColoredDebug, BuildingData.name);
        }
        #endregion Публичные методы

        #region Личные методы
        private void OnBuildButtonClick()
        {
            ColoredDebug.CLog(gameObject, "<color=lime>MGUI_BuildingButton:</color> Нажата кнопка <color=yellow>{0}</color>. Уведомление панели.", _ColoredDebug, BuildingData.name);
            _buildingPanel.BuildingButtonClicked(this);
        }
        #endregion Личные методы
    }
}
