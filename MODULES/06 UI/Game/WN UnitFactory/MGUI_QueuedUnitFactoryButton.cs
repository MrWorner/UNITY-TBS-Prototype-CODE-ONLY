using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
using UnityEngine.EventSystems;
using MG_HexGameTBS.Unit;

public class MGUI_QueuedUnitFactoryButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    #region Поля: Required
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Button _cancelButton;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _iconImage;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _background;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _queuePositionLabel;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _timeRemainingLabel;
    #endregion Поля: Required

    #region Поля
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private QueuedUnitInfo _queuedUnitInfo;
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MGUI_UnitFactoryPanel _panel;
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MGUI_UnitFactoryTooltip _tooltip;
    [BoxGroup("Settings"), SerializeField] private Color _normalColor = Color.white;
    [BoxGroup("Settings"), SerializeField] private Color _hoverColor = Color.yellow;
    [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
    #endregion Поля

    #region Методы UNITY
    private void Awake()
    {
        if (_cancelButton == null) DebugUtils.LogMissingReference(this, nameof(_cancelButton));
        if (_iconImage == null) DebugUtils.LogMissingReference(this, nameof(_iconImage));
        if (_queuePositionLabel == null) DebugUtils.LogMissingReference(this, nameof(_queuePositionLabel));
        if (_timeRemainingLabel == null) DebugUtils.LogMissingReference(this, nameof(_timeRemainingLabel));

        _cancelButton.onClick.AddListener(OnButtonClick);
    }
    #endregion Методы UNITY

    #region Публичные методы
    public void Initialize(QueuedUnitInfo queuedUnitInfo, MGUI_UnitFactoryPanel panel, MGUI_UnitFactoryTooltip tooltip)
    {
        _queuedUnitInfo = queuedUnitInfo;
        _panel = panel;
        _tooltip = tooltip;
        _iconImage.sprite = queuedUnitInfo.UnitType.Icon;
        // _timeRemainingLabel.text = "";  // Теперь эти значения будут устанавливаться в UpdateTimeRemaining
        // _queuePositionLabel.text = ""; // и SetQueuePosition

        transform.localScale = Vector3.zero;
        transform.DOScale(1f, 0.1f).SetEase(Ease.OutBack);

        ColoredDebug.CLog(gameObject, "<color=purple>MGUI_QueuedUnitFactoryButton:</color> Кнопка в очереди для <color=yellow>{0}</color> инициализирована.", _ColoredDebug, _queuedUnitInfo.UnitType.UnitName);
    }

    public void SetQueuePosition(int position)
    {
        _queuePositionLabel.text = (position + 1).ToString();
        ColoredDebug.CLog(gameObject, "<color=purple>MGUI_QueuedUnitFactoryButton:</color> Позиция в очереди для <color=yellow>{0}</color> обновлена: <color=lime>{1}</color>.", _ColoredDebug, _queuedUnitInfo.UnitType.UnitName, position + 1);
    }

    public void UpdateTimeRemaining(float time)
    {
        if (time > 0)
        {
            _timeRemainingLabel.text = Mathf.CeilToInt(time).ToString();
        }
        else
        {
            _timeRemainingLabel.text = "";
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _background.color = _hoverColor;
        _tooltip.ShowTooltip(_queuedUnitInfo.UnitType);
        ColoredDebug.CLog(gameObject, "<color=purple>MGUI_QueuedUnitFactoryButton:</color> Наведение на <color=yellow>{0}</color>. Показываю подсказку.", _ColoredDebug, _queuedUnitInfo.UnitType.UnitName);

    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _background.color = _normalColor;
        _tooltip.HideTooltip();
        ColoredDebug.CLog(gameObject, "<color=cyan>MGUI_QueuedUnitFactoryButton:</color> Указатель покинул область <color=yellow>{0}</color>.", _ColoredDebug, _queuedUnitInfo.UnitType.UnitName);
    }
    #endregion Публичные методы

    #region Личные методы
    private void OnButtonClick()
    {
        ColoredDebug.CLog(gameObject, "<color=purple>MGUI_QueuedUnitFactoryButton:</color> Клик по отмене для <color=yellow>{0}</color>.", _ColoredDebug, _queuedUnitInfo.UnitType.UnitName);
        transform.DOScale(0f, 0.1f).SetEase(Ease.InBack).OnComplete(() =>
        {
            _panel.CancelTraining(_queuedUnitInfo);
            Destroy(gameObject); // Уничтожаем кнопку после анимации
        });
    }
    #endregion Личные методы
}
