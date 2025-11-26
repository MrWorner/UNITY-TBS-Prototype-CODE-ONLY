using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MG_HexGameTBS.UI
{
    public class MGUI_EventMessageController : MonoBehaviour
    {
        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private GameObject _messageButtonPrefab;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Transform _scrollContent;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_EventManager _EventManager;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private RectTransform _panelRectTransform;
        #endregion

        #region Поля
        [BoxGroup("SETTINGS"), SerializeField] private int _maxMessages = 90;
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private List<MGUI_EventMessageButton> _activeMessages = new List<MGUI_EventMessageButton>();
        #endregion

        public static MGUI_EventMessageController Instance { get; private set; }
        private UnityAction<MG_EventMessage> _eventListener;

        #region Методы UNITY
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }

            if (_messageButtonPrefab == null) DebugUtils.LogMissingReference(this, nameof(_messageButtonPrefab));
            if (_scrollContent == null) DebugUtils.LogMissingReference(this, nameof(_scrollContent));
            if (_EventManager == null) DebugUtils.LogMissingReference(this, nameof(_EventManager));
           
        }

        private void Start()
        {
            _eventListener = new UnityAction<MG_EventMessage>(HandleEvent);

            _EventManager.Subscribe(typeof(MG_BuildingConstructedMessage), _eventListener);
            _EventManager.Subscribe(typeof(MG_BuildingDeactivatedMessage), _eventListener);
            _EventManager.Subscribe(typeof(MG_UnitCreatedMessage), _eventListener);
            _EventManager.Subscribe(typeof(MG_UnitCreationOnPauseMessage), _eventListener);
        }
        #endregion

        #region Публичные методы
        public void RemoveMessage(MGUI_EventMessageButton button)
        {
            if (_activeMessages.Contains(button))
            {
                _activeMessages.Remove(button);
                ColoredDebug.CLog(gameObject, "<color=orange>EventMessageUIController:</color> Сообщение '{0}' удалено из списка.", _ColoredDebug, button.MessageText);
            }
        }

        public void ClearAllMessages()
        {
            ColoredDebug.CLog(gameObject, "<color=red>EventMessageUIController:</color> Очистка всех сообщений.", _ColoredDebug);
            foreach (var message in _activeMessages.ToList())
            {
                message.Dismiss(true);
            }
            _activeMessages.Clear();

            ///LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRectTransform);
            ///LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRectTransform);
            ///LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRectTransform);
            StartCoroutine(RebuildLayoutNextFrame());
        }
        #endregion

        #region Личные методы
        private void HandleEvent(MG_EventMessage message)
        {
            if (_activeMessages.Count >= _maxMessages)
            {
                MGUI_EventMessageButton oldestMessage = _activeMessages[0];
                _activeMessages.RemoveAt(0);
                oldestMessage.Dismiss(true);
                ColoredDebug.CLog(gameObject, "<color=orange>MGUI_EventMessageController:</color> Достигнут лимит сообщений. Старое сообщение '{0}' удаляется.", _ColoredDebug, oldestMessage.MessageText);
            }

            GameObject newButtonGO = Instantiate(_messageButtonPrefab, _scrollContent);
            MGUI_EventMessageButton newButton = newButtonGO.GetComponent<MGUI_EventMessageButton>();

            if (newButton != null)
            {
                newButton.Initialize(message, this);
                _activeMessages.Add(newButton);
                newButtonGO.transform.SetAsFirstSibling();

                ColoredDebug.CLog(gameObject, "<color=lime>MGUI_EventMessageController:</color> Создан новый UI элемент для сообщения: '{0}'.", _ColoredDebug, message.MessageText);
            }

            StartCoroutine(RebuildLayoutNextFrame());
        }

        private IEnumerator RebuildLayoutNextFrame()
        {
            // Ждем один кадр, чтобы все элементы UI (текст, картинки) успели получить свои размеры
            yield return new WaitForEndOfFrame();

            // Теперь перестраиваем макет. Обычно одного раза достаточно.
            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRectTransform);
        }
        #endregion
    }
}