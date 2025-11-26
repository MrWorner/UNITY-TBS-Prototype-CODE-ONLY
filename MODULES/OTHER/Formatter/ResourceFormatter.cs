using UnityEngine;

namespace MG_HexGameTBS.Utils
{
    /// <summary>
    /// Утилита для форматирования чисел ресурсов в удобный для игрока вид.
    /// </summary>
    public static class ResourceFormatter
    {
        /// <summary>
        /// Форматирует "сырое" число (например, 100 = 1) в читаемый вид.
        /// - Значения выше 1 000 -> в "k"
        /// - Значения выше 1 000 000 -> в "M"
        /// - Может показывать малые значения с двумя знаками после запятой, если allowFractions = true
        /// </summary>
        /// <param name="number">Сырое значение ресурса (100 = 1)</param>
        /// <param name="allowFractions">Показывать дробные значения (например, 0.01 вместо 0)</param>
        /// <returns>Строка для UI (например, "1.5k", "2M", "12", "0.01")</returns>
        public static string FormatNumber(int number, bool allowFractions = false)
        {
            float displayAmount = number / 100f;

            // Если дробные числа разрешены и число меньше 1, показываем с двумя знаками
            if (allowFractions && Mathf.Abs(displayAmount) < 1f)
                return displayAmount.ToString("0.##");

            if (Mathf.Abs(displayAmount) >= 1_000_000f)
                return (displayAmount / 1_000_000f).ToString("0.#") + "M";

            if (Mathf.Abs(displayAmount) >= 1_000f)
                return (displayAmount / 1_000f).ToString("0.#") + "k";

            // Для обычных чисел оставляем минимальное количество знаков
            return displayAmount % 1 == 0
                ? ((int)displayAmount).ToString()
                : displayAmount.ToString("0.#");
        }

        /// <summary>
        /// То же самое, что FormatNumber, но всегда добавляет знак "+" или "-".
        /// Удобно для отображения прироста/убыли ресурсов.
        /// </summary>
        public static string FormatWithSign(int number, bool allowFractions = false)
        {
            string formatted = FormatNumber(number, allowFractions);
            return number > 0 ? "+" + formatted : formatted; // отрицательные сами покажут "-"
        }
    }
}