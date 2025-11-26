using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class MGUI_UnitFactoryFilterButton : MonoBehaviour
{
    public UnityAction<UnitCategory> OnFilterClicked;

    #region Поля: Required
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Button _button;
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TMP_Text _categoryText;
    #endregion Поля: Required

    #region Поля
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private UnitCategory _category;
    [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
    #endregion Поля

    #region Методы UNITY
    private void Awake()
    {
        if (_button == null) DebugUtils.LogMissingReference(this, nameof(_button));
        if (_categoryText == null) DebugUtils.LogMissingReference(this, nameof(_categoryText));
        _button.onClick.AddListener(OnClick);
    }
    #endregion Методы UNITY

    #region Публичные методы
    public void Initialize(UnitCategory category, UnityAction<UnitCategory> callback)
    {
        _category = category;
        _categoryText.text = category.ToString();
        OnFilterClicked = callback;
        ColoredDebug.CLog(gameObject, "<color=#00FFF0>MGUI_UnitFactoryFilterButton:</color> Кнопка фильтра для <color=yellow>{0}</color> инициализирована.", _ColoredDebug, category);
    }
    #endregion Публичные методы

    #region Личные методы
    private void OnClick()
    {
        ColoredDebug.CLog(gameObject, "<color=#00FFF0>MGUI_UnitFactoryFilterButton:</color> Клик по фильтру <color=yellow>{0}</color>.", _ColoredDebug, _category);
        OnFilterClicked?.Invoke(_category);
    }
    #endregion Личные методы
}
