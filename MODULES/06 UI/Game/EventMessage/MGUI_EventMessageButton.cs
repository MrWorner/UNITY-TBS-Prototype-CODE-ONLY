using DG.Tweening;
using MG_HexGameTBS;
using Sirenix.OdinInspector;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MG_HexGameTBS.UI
{
    public class MGUI_EventMessageButton : MonoBehaviour
    {
        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _messageText;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _iconImage;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Button _focusButton;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Button _closeButton;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private RectTransform _panelRectTransform;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private CanvasGroup _canvasGroup;
        #endregion

        #region Поля
        [BoxGroup("SETTINGS"), SerializeField] private float _fadeDuration = 0.3f;
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private Vector2Int _position;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MGUI_EventMessageController _controller;
        #endregion

        #region Свойства
        public string MessageText => _messageText.text;
        #endregion

        #region Методы UNITY
        private void Awake()
        {
            if (_messageText == null) DebugUtils.LogMissingReference(this, nameof(_messageText));
            if (_iconImage == null) DebugUtils.LogMissingReference(this, nameof(_iconImage));
            if (_focusButton == null) DebugUtils.LogMissingReference(this, nameof(_focusButton));
            if (_closeButton == null) DebugUtils.LogMissingReference(this, nameof(_closeButton));
            if (_canvasGroup == null) DebugUtils.LogMissingReference(this, nameof(_canvasGroup));

            // Инициализация CanvasGroup
            if (_canvasGroup == null)
            {
                _canvasGroup = GetComponent<CanvasGroup>();
                if (_canvasGroup == null)
                {
                    _canvasGroup = gameObject.AddComponent<CanvasGroup>();
                }
            }

            // Правильная настройка CanvasGroup
            _canvasGroup.alpha = 1f;
            _canvasGroup.blocksRaycasts = true;
            _canvasGroup.interactable = true;

            _focusButton.onClick.AddListener(OnFocusButtonClicked);
            _closeButton.onClick.AddListener(() => Dismiss(false));

            ///StartCoroutine(DiagnoseRaycastIssue());
        }
        #endregion

        #region Публичные методы
        public void Initialize(MG_EventMessage message, MGUI_EventMessageController controller)
        {
            _position = message.Position;
            _controller = controller;
            _messageText.text = message.MessageText;
            _iconImage.sprite = message.Icon;

            _canvasGroup.alpha = 0;
            _canvasGroup.blocksRaycasts = true;
            _canvasGroup.interactable = true;

            _canvasGroup.DOFade(1, _fadeDuration).OnComplete(() => {
                // Принудительно обновляем raycast targets после анимации
                StartCoroutine(ForceUpdateRaycastTargets());
            });

            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRectTransform);
        }

        private IEnumerator ForceUpdateRaycastTargets()
        {
            yield return new WaitForEndOfFrame();

            // Принудительно отключаем/включаем Image на кнопке (имитируем ваш workaround)
            Image buttonImage = _focusButton.GetComponent<Image>();
            if (buttonImage != null)
            {
                buttonImage.enabled = false;
                yield return null;
                buttonImage.enabled = true;
            }
        }

        public void Dismiss(bool isAutomatic)
        {
            _controller.RemoveMessage(this);
            _canvasGroup.DOFade(0, _fadeDuration).OnComplete(() => Destroy(gameObject));
            ColoredDebug.CLog(gameObject, "<color=orange>MGUI_EventMessageButton:</color> Сообщение '{0}' закрывается. Автоматически: {1}.", _ColoredDebug, _messageText.text, isAutomatic);
        }
        #endregion

        #region Личные методы
        private void OnFocusButtonClicked()
        {
            MG_CameraController.Instance.FocusOnCell(_position);
            ColoredDebug.CLog(gameObject, "<color=cyan>MGUI_EventMessageButton:</color> Клик по сообщению '{0}'. Фокусировка камеры на {1}.", _ColoredDebug, _messageText.text, _position);
        }

        /**
        private IEnumerator DiagnoseRaycastIssue()
        {
            yield return new WaitForSeconds(1f); // Ждем инициализации

            Debug.Log($"CanvasGroup.blocksRaycasts: {_canvasGroup.blocksRaycasts}");
            Debug.Log($"CanvasGroup.interactable: {_canvasGroup.interactable}");
            Debug.Log($"FocusButton.interactable: {_focusButton.interactable}");
            Debug.Log($"FocusButton.enabled: {_focusButton.enabled}");

            // Проверяем Image компоненты
            Image[] images = GetComponentsInChildren<Image>();
            for (int i = 0; i < images.Length; i++)
            {
                Debug.Log($"Image {i}: raycastTarget = {images[i].raycastTarget}, enabled = {images[i].enabled}");
            }
        }
        **/
        #endregion
    }
}