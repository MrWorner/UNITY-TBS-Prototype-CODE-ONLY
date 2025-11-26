using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using MG_HexGameTBS.PlaybleObjects;
using Sirenix.OdinInspector;

[RequireComponent(typeof(HorizontalLayoutGroup))]
public class MG_DivisionStackIndicatorController : MonoBehaviour
{
    #region Поля: Required
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), Tooltip("Префаб иконки-индикатора для отображения дивизии в стеке.")]
    [SerializeField] private GameObject _indicatorIconPrefab;
    #endregion

    #region Поля: Settings
    [BoxGroup("Settings"), Tooltip("Цвет для индикатора, соответствующего активной/видимой дивизии.")]
    [SerializeField] private Color _highlightedColor = new Color(0.5f, 1f, 0.5f, 1f); // Ярко-зеленый

    [BoxGroup("Settings"), Tooltip("Цвет для неактивных индикаторов в стеке.")]
    [SerializeField] private Color _defaultColor = Color.gray;
    #endregion

    private readonly List<Image> _indicatorPool = new List<Image>();

    /// <summary>
    /// Обновляет состояние и внешний вид всех иконок-индикаторов в панели.
    /// </summary>
    /// <param name="sortedUnitsOnCell">Отсортированный список всех дивизий на клетке.</param>
    /// <param name="visibleUnit">Дивизия, которая в данный момент отображается на карте.</param>
    public void UpdateIndicators(IReadOnlyList<MG_HexDivision> sortedUnitsOnCell, MG_HexDivision visibleUnit)
    {
        // Панель индикаторов активна, только если в стеке больше одной дивизии
        bool shouldBeActive = sortedUnitsOnCell.Count > 1;
        if (gameObject.activeSelf != shouldBeActive)
        {
            gameObject.SetActive(shouldBeActive);
        }

        if (!shouldBeActive) return;

        // "Возвращаем" все активные иконки в пул, делая их неактивными
        foreach (var icon in _indicatorPool)
        {
            icon.gameObject.SetActive(false);
        }

        // Обновляем иконки, используя заранее отсортированный список
        for (int i = 0; i < sortedUnitsOnCell.Count; i++)
        {
            Image indicatorIcon = GetIndicatorFromPool(i);
            indicatorIcon.gameObject.SetActive(true);

            // Устанавливаем цвет: подсвечиваем, если иконка соответствует видимой дивизии
            indicatorIcon.color = sortedUnitsOnCell[i].EqualsUID(visibleUnit) ? _highlightedColor : _defaultColor;
        }
    }

    /// <summary>
    /// Получает иконку из пула объектов или создает новую, если в пуле нет свободных.
    /// </summary>
    private Image GetIndicatorFromPool(int index)
    {
        // Если в пуле не хватает иконок для отображения всего стека, создаем новые
        while (index >= _indicatorPool.Count)
        {
            GameObject newIconObj = Instantiate(_indicatorIconPrefab, transform);
            newIconObj.name = $"Indicator Division {_indicatorPool.Count + 1}";
            _indicatorPool.Add(newIconObj.GetComponent<Image>());
        }
        return _indicatorPool[index];
    }
}