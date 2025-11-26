using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityRandom = UnityEngine.Random;

namespace MG_HexGameTBS.DebugTools
{
	public class MG_DebugTooltipOnVisibleCell : MonoBehaviour
	{
        public Camera mainCamera;
        public GameObject tooltipPrefab;
        public List<Vector3Int> cellPositions;

        private List<GameObject> activeTooltips = new List<GameObject>();
        private List<GameObject> tooltipPool = new List<GameObject>();

        void LateUpdate()
        {
            UpdateTooltips();
        }

        void UpdateTooltips()
        {
            // Очистка неактивных tooltip из списка
            activeTooltips.RemoveAll(item => item == null || !item.activeSelf);

            // Отображение или создание tooltip для каждой позиции
            foreach (Vector3Int cellPosition in cellPositions)
            {
                GameObject tooltip = GetAvailableTooltip();
                if (tooltip == null)
                {
                    tooltip = InstantiateTooltip();
                }

                // Получаем позицию клетки на Tilemap
                Vector3Int position = cellPosition;

                // Проверяем, находится ли клетка в зоне видимости экрана
                Vector3 screenPosition = mainCamera.WorldToScreenPoint(position);
                bool isVisible = screenPosition.x > 0 && screenPosition.x < Screen.width &&
                                 screenPosition.y > 0 && screenPosition.y < Screen.height;

                // Показываем или скрываем tooltip в зависимости от его видимости
                tooltip.SetActive(isVisible);

                // Обновляем позицию tooltip
                tooltip.transform.position = screenPosition;

                // Добавляем tooltip в список активных tooltip
                if (!activeTooltips.Contains(tooltip))
                {
                    activeTooltips.Add(tooltip);
                }
            }
        }

        GameObject GetAvailableTooltip()
        {
            // Ищем первый неактивный tooltip в списке активных tooltip
            foreach (var tooltip in activeTooltips)
            {
                if (!tooltip.activeSelf)
                {
                    return tooltip;
                }
            }
            return null;
        }

        GameObject InstantiateTooltip()
        {
            // Создаем новый tooltip и добавляем его в список активных tooltip
            GameObject tooltip = Instantiate(tooltipPrefab, transform);
            activeTooltips.Add(tooltip);
            return tooltip;
        }
    }
}