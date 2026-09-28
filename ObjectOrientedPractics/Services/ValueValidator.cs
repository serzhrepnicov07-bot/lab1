using System;
using System.Collections.Generic;
using System.Text;

namespace ObjectOrientedPractics.Services
{
    /// <summary>
    /// Проверяет корректность значений.
    /// </summary>
    public class ValueValidator
    {
        /// <summary>
        /// Проверяет, что длина строки не превышает заданный максимум.
        /// </summary>
        /// <param name="value">Проверяемая строка.</param>
        /// <param name="maxLength">Максимальная длина.</param>
        /// <param name="propertyName">Имя свойства, в котором вызвана проверка.</param>
        /// <exception cref="ArgumentException">
        /// Выбрасывается, если длина строки больше <paramref name="maxLength"/>.
        /// </exception>
        public static void AssertStringOnLength(string value,
            int maxLength, string propertyName)
        {
            if (value.Length > maxLength)
            {
                throw new ArgumentException
                    ($"{propertyName} must be less than {maxLength} chars");
            }
        }

        /// <summary>
        /// Проверяет, что число находится в заданном диапазоне.
        /// </summary>
        /// <param name="value">Проверяемое число.</param>
        /// <param name="min">Минимальное значение.</param>
        /// <param name="max">Максимальное значение.</param>
        /// <param name="propertyName">Имя свойства, в котором вызвана проверка.</param>
        /// <exception cref="ArgumentException">
        /// Выбрасывается, если значение вне диапазона [<paramref name="min"/>, <paramref name="max"/>].
        /// </exception>
        public static void AssertOnRange(double value,  int minLength,
            int  maxLength, string propertyName)
        {
            if(value < minLength || value > maxLength)
            {
                throw new ArgumentException
                    ($"{propertyName} must be in range [{minLength}, {maxLength}]");
            }
        }
    }
}
