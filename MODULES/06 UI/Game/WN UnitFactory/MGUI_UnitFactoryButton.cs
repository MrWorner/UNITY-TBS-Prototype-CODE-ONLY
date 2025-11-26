using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using MG_HexGameTBS.Unit;
using DG.Tweening;

public class MGUI_UnitFactoryButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    #region Поля: Required
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Button _button;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _iconImage;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _background;
    #endregion Поля: Required

    #region Поля
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_UnitTypeSO _unitType;
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MGUI_UnitFactoryPanel _panel;
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MGUI_UnitFactoryTooltip _tooltip;

    [BoxGroup("Settings"), SerializeField] private Color _canAffordColor = Color.white;
    [BoxGroup("Settings"), SerializeField] private Color _cannotAffordColor = new Color(0.35f, 0.35f, 0.35f, 1f);
    [BoxGroup("Settings"), SerializeField] private Color _selectedColor = Color.yellow;
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isSelected;
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _canAfford;

    [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
    #endregion Поля

    #region Свойства
    public MG_UnitTypeSO UnitType { get => _unitType; }
    #endregion Свойства

    #region Методы UNITY
    private void Awake()
    {
        if (_button == null) DebugUtils.LogMissingReference(this, nameof(_button));
        if (_iconImage == null) DebugUtils.LogMissingReference(this, nameof(_iconImage));

        _button.onClick.AddListener(OnBuildButtonClick);
    }
    #endregion Методы UNITY

    #region Публичные методы
    public void Initialize(MG_UnitTypeSO unitType, MGUI_UnitFactoryPanel panel, MGUI_UnitFactoryTooltip tooltip)
    {
        _unitType = unitType;
        _panel = panel;
        _tooltip = tooltip;

        _iconImage.sprite = _unitType.Icon;
        ColoredDebug.CLog(gameObject, "<color=green>MGUI_UnitFactoryButton:</color> Кнопка для <color=yellow>{0}</color> инициализирована.", _ColoredDebug, _unitType.UnitName);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _tooltip.ShowTooltip(_unitType);
        ColoredDebug.CLog(gameObject, "<color=green>MGUI_UnitFactoryButton:</color> Наведение на <color=yellow>{0}</color>. Показываю подсказку.", _ColoredDebug, _unitType.UnitName);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _tooltip.HideTooltip();
        ColoredDebug.CLog(gameObject, "<color=lime>MGUI_UnitFactoryButton:</color> Указатель покинул область <color=yellow>{0}</color>.", _ColoredDebug, _unitType.UnitName);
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
    #endregion Публичные методы

    #region Личные методы
    private void OnBuildButtonClick()
    {
        ColoredDebug.CLog(gameObject, "<color=green>MGUI_UnitFactoryButton:</color> Клик по кнопке <color=yellow>{0}</color>.", _ColoredDebug, _unitType.UnitName);
        _panel.TryToTrainUnit(_unitType);
    }
    #endregion Личные методы
}
