using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MG_HexGameTBS;
using MG_HexGameTBS.Utils;

public class MGUI_UnitFactoryResourceItem : MonoBehaviour
{
    #region Поля: Required
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _iconImage;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _amountText;
    #endregion Поля: Required

    #region Поля
    [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
    #endregion Поля

    #region Методы UNITY
    private void Awake()
    {
        if (_iconImage == null) DebugUtils.LogMissingReference(this, nameof(_iconImage));
        if (_amountText == null) DebugUtils.LogMissingReference(this, nameof(_amountText));
    }
    #endregion Методы UNITY

    #region Публичные методы
    /**
    public void SetData(Sprite icon, int amount)
    {
        _resourceIcon.sprite = icon;
        _resourceAmountText.text = amount.ToString();
        ColoredDebug.CLog(gameObject, "<color=olive>MGUI_UnitFactoryResourceItem:</color> Установлены данные: Ресурс <color=yellow>{0}</color>, Количество <color=lime>{1}</color>.", _ColoredDebug, icon.name, amount);
    }
    **/

    public void SetData(ResourceCostTurns cost, string amountPrefix = "")
    {
        if (_iconImage != null)
        {
            _iconImage.sprite = cost.ResourceType.Icon;
            _iconImage.enabled = true;
        }

        if (_amountText != null)
        {
            int originalAmount = cost.Amount;
            string displayedAmount;

            if (cost.ResourceType.ResourceTypeEnum == ResourceTypeEnum.Time)
            {
                displayedAmount = originalAmount.ToString();
                ColoredDebug.CLog(gameObject, "<color=cyan>MGUI_UnitFactoryResourceItem:</color> Отображение ресурса ВРЕМЯ <color=yellow>{0}</color> как есть: <color=lime>{1}</color>.", _ColoredDebug, cost.ResourceType.name, displayedAmount);
            }
            else
            {
                displayedAmount = ResourceFormatter.FormatNumber(originalAmount, true);
                ColoredDebug.CLog(gameObject, "<color=cyan>MGUI_UnitFactoryResourceItem:</color> Отображение ресурса <color=yellow>{0}</color>. Оригинал: <color=orange>{1}</color>, Показано: <color=lime>{2}</color>.", _ColoredDebug, cost.ResourceType.name, originalAmount, displayedAmount);
            }
            _amountText.text = amountPrefix + displayedAmount;
        }
    }

    public void SetMessage(string message)
    {
        if (_iconImage != null)
        {
            _iconImage.enabled = false;
        }
        if (_amountText != null)
        {
            _amountText.text = message;
        }
        ColoredDebug.CLog(gameObject, "<color=cyan>MGUI_UnitFactoryResourceItem:</color> Установлено сообщение: <color=yellow>{0}</color>.", _ColoredDebug, message);
    }
    #endregion Публичные методы
}
