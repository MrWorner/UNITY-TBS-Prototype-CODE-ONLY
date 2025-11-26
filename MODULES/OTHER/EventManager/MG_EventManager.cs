using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MG_EventManager : MonoBehaviour
{
    #region Поля
    [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
    #endregion

    private Dictionary<Type, UnityAction<MG_EventMessage>> _eventListeners;
    private static MG_EventManager _instance;

    public static MG_EventManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<MG_EventManager>();
            }
            return _instance;
        }
    }

    #region Методы UNITY
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
            _eventListeners = new Dictionary<Type, UnityAction<MG_EventMessage>>();
            //DontDestroyOnLoad(gameObject);
        }
    }
    #endregion

    #region Публичные методы
    public void Subscribe(Type eventType, UnityAction<MG_EventMessage> listener)
    {
        if (_eventListeners == null)
        {
            _eventListeners = new Dictionary<Type, UnityAction<MG_EventMessage>>();
        }

        if (_eventListeners.TryGetValue(eventType, out UnityAction<MG_EventMessage> thisEvent))
        {
            thisEvent += listener;
            _eventListeners[eventType] = thisEvent;
        }
        else
        {
            thisEvent += listener;
            _eventListeners.Add(eventType, thisEvent);
        }
        ColoredDebug.CLog(gameObject, "<color=cyan>MG_EventManager:</color> Подписка на событие <color=yellow>{0}</color>.", _ColoredDebug, eventType.Name);
    }

    public void Unsubscribe(Type eventType, UnityAction<MG_EventMessage> listener)
    {
        if (_instance == null) return;
        if (_eventListeners.TryGetValue(eventType, out UnityAction<MG_EventMessage> thisEvent))
        {
            thisEvent -= listener;
            _eventListeners[eventType] = thisEvent;
            ColoredDebug.CLog(gameObject, "<color=orange>MG_EventManager:</color> Отписка от события <color=yellow>{0}</color>.", _ColoredDebug, eventType.Name);
        }
    }

    public void TriggerEvent(MG_EventMessage eventMessage)
    {
        Type eventType = eventMessage.GetType();
        if (_eventListeners.TryGetValue(eventType, out UnityAction<MG_EventMessage> thisEvent))
        {
            thisEvent?.Invoke(eventMessage);
            ColoredDebug.CLog(gameObject, "<color=lime>MG_EventManager:</color> Событие <color=yellow>{0}</color> вызвано.", _ColoredDebug, eventType.Name);
        }
        else
        {
            Debug.Log("<color=red>ERROR! MG_EventManager: TriggerEvent</color>", this);
        }
    }
    #endregion
}