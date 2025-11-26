// Оригинальный путь: Assets/MG_HexGameTBS/MODULES/06 UI/Game/ResourceBar/MGUI_ResourceBarItemController.cs

using MG_HexGameTBS.UI.ConstructionYard;
using MG_HexGameTBS.Utils;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static MG_HexGameTBS.PlaybleObjects.MG_Faction;

namespace MG_HexGameTBS.UI
{
    public class MGUI_ResourceBarItemController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MGUI_ResourceBarItemView _view;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_ResourceTypeSO _resource;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MGUI_ResourceBarTooltip _tooltip;

        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        #endregion Поля: Необходимые модули/компоненты

        // ----> [ИЗМЕНЕНИЕ 1] ДОБАВЬТЕ ЭТО ПОЛЕ <----
        private int _currentAmount;

        public MG_ResourceTypeSO Resource { get => _resource; }

        #region Методы UNITY
        private void Awake()
        {
            if (_view == null) DebugUtils.LogMissingReference(this, nameof(_view));
            if (_resource == null) DebugUtils.LogMissingReference(this, nameof(_resource));

            _view.UpdateIcon(_resource);
        }
        #endregion Методы UNITY

        public void SetToolTip(MGUI_ResourceBarTooltip tooltip)
        {
            _tooltip = tooltip;
        }

        public void UpdateResourceInfo(ResourceEntry resourceEntry)
        {
            if (resourceEntry.ResourceType != _resource)
            {
                Debug.LogError("<color=red>Неверный ресурс!</color>", this);
                return;
            }

            // ----> [ИЗМЕНЕНИЕ 2] СОХРАНЯЕМ ТЕКУЩЕЕ КОЛИЧЕСТВО <----
            _currentAmount = resourceEntry.Amount;

            string formattedAmount = ResourceFormatter.FormatNumber(resourceEntry.Amount);
            string text = formattedAmount;

            string formattedIncomeValue = ResourceFormatter.FormatNumber(Math.Abs(resourceEntry.Income));

            if (resourceEntry.Income > 0)
            {
                text += $" <color=green>(+{formattedIncomeValue})</color>";
            }
            else if (resourceEntry.Income < 0)
            {
                text += $" <color=red>(-{formattedIncomeValue})</color>";
            }

            Color textColor = Color.white;
            _view.UpdateText(text, textColor);
        }

        public void SetResource(MG_ResourceTypeSO resource)
        {
            _resource = resource;
            _view.UpdateIcon(resource);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_tooltip != null)
            {
                // ----> [ИЗМЕНЕНИЕ 3] ПЕРЕДАЕМ СОХРАНЕННОЕ ЗНАЧЕНИЕ В ТУЛТИП <----
                _tooltip.ShowTooltip(_resource, _currentAmount);
                ColoredDebug.CLog(gameObject, "<color=green>MGUI_ResourceBarItemController:</color> Наведение на <color=yellow>{0}</color>. Показываю подсказку.", _ColoredDebug, _resource.ResourceName);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (_tooltip != null)
            {
                _tooltip.HideTooltip();
                ColoredDebug.CLog(gameObject, "<color=lime>MGUI_ResourceBarItemController:</color> Указатель покинул область <color=yellow>{0}</color>.", _ColoredDebug, _resource.ResourceName);
            }
        }
    }
}