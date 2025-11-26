using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MG_HexGameTBS.UI
{
    public class MGUI_ResourceBarItemView : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        ///[PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GameObject _canvas;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _labelHasIncome;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _icon;
        #endregion Поля: Необходимые модули/компоненты

        #region Методы UNITY
        private void Awake()
        {
            ///if (_canvas == null) Debug.Log("<color=red>ResourceBarController Awake(): '_canvas' не задан!</color>", this);
            if (_labelHasIncome == null) Debug.Log("<color=red>ResourceBarController Awake(): '_labelHasIncome' не задан!</color>", this);
            if (_icon == null) Debug.Log("<color=red>ResourceBarController Awake(): '_icon' не задан!</color>", this);
        }
        #endregion Методы UNITY

        /**
        public void ShowTooltip()
        {
            _canvas.SetActive(true);
        }

        public void Hide()
        {
            _canvas.SetActive(false);
        }
        **/

        public void UpdateIcon(MG_ResourceTypeSO resource)
        {
            _icon.sprite = resource.Icon;
        }

        public void UpdateText(string text, Color textColor)
        {
            _labelHasIncome.text = text;
            _labelHasIncome.color = textColor;
        }

    }
}