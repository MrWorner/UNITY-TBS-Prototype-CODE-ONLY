using MG_HexGameTBS.Building;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

namespace MG_HexGameTBS.UI.ConstructionYard
{
    public class MGUI_QueuedBuildingButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _iconImage;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _background;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Button _button;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _queuePositionLabel;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _timeRemainingLabel;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("Settings"), SerializeField] private Color _normalColor = Color.white;
        [BoxGroup("Settings"), SerializeField] private Color _hoverColor = Color.yellow;
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private int _queueIndex;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_Building _queueItem;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MGUI_BuildingPanel _buildingPanel;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MGUI_BuildingTooltip _tooltip;
        #endregion Поля

        #region Свойства
        public int QueueIndex => _queueIndex;
        public MG_Building QueueItem => _queueItem;
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (_iconImage == null) DebugUtils.LogMissingReference(this, nameof(_iconImage));
            if (_background == null) DebugUtils.LogMissingReference(this, nameof(_background));
            if (_button == null) DebugUtils.LogMissingReference(this, nameof(_button));
            if (_queuePositionLabel == null) DebugUtils.LogMissingReference(this, nameof(_queuePositionLabel));
            if (_timeRemainingLabel == null) DebugUtils.LogMissingReference(this, nameof(_timeRemainingLabel));

            _button.onClick.AddListener(OnButtonClick);
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void Initialize(MG_Building queueItem, int queueIndex, MGUI_BuildingPanel panel, MGUI_BuildingTooltip tooltip)
        {
            _queueItem = queueItem;
            _queueIndex = queueIndex;
            _buildingPanel = panel;
            _tooltip = tooltip;

            _iconImage.sprite = queueItem.Type.BuildingSprite;
            _queuePositionLabel.text = (queueIndex + 1).ToString();

            _timeRemainingLabel.text = queueItem.ConstructionSite.TurnsRemaining.ToString();

            transform.localScale = Vector3.zero;
            transform.DOScale(1f, 0.1f).SetEase(Ease.OutBack);

            ColoredDebug.CLog(gameObject, "<color=cyan>QueuedBuildingButton:</color> Инициализация кнопки для <color=yellow>{0}</color> в позиции очереди <color=lime>{1}</color>.", _ColoredDebug, queueItem.Type.BuildingName, queueIndex + 1);
        }

        public void UpdateDisplay(int newQueueIndex)
        {
            _queueIndex = newQueueIndex;
            _queuePositionLabel.text = (newQueueIndex + 1).ToString();

            if (_queueItem.ConstructionSite != null)
            {
                _timeRemainingLabel.text = _queueItem.ConstructionSite.TurnsRemaining.ToString();
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _background.color = _hoverColor;
            _tooltip.ShowTooltip(_queueItem.Type);
            ColoredDebug.CLog(gameObject, "<color=cyan>QueuedBuildingButton:</color> Указатель вошел в область <color=yellow>{0}</color>.", _ColoredDebug, _queueItem.Type.BuildingName);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _background.color = _normalColor;
            _tooltip.HideTooltip();
            ColoredDebug.CLog(gameObject, "<color=cyan>QueuedBuildingButton:</color> Указатель покинул область <color=yellow>{0}</color>.", _ColoredDebug, _queueItem.Type.BuildingName);
        }
        #endregion Публичные методы

        #region Личные методы
        private void OnButtonClick()
        {
            ColoredDebug.CLog(gameObject, "<color=cyan>QueuedBuildingButton:</color> Нажата кнопка удаления из очереди <color=yellow>{0}</color>. Индекс: <color=orange>{1}</color>.", _ColoredDebug, _queueItem.Type.BuildingName, _queueIndex);

            transform.DOScale(0f, 0.1f).SetEase(Ease.InBack).OnComplete(() =>
            {
                _buildingPanel.CancelConstructionQueue(_queueIndex);
            });

        }
        #endregion Личные методы
    }
}
