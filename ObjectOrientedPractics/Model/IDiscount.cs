namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Базовый интерфейс для всех скидок.
    /// </summary>
    public interface IDiscount
    {
        /// <summary>
        /// Возвращает описание скидки.
        /// </summary>
        string Info { get; }

        /// <summary>
        /// Рассчитывает возможный размер скидки для списка товаров.
        /// </summary>
        double Calculate(List<Item> items);

        /// <summary>
        /// Применяет скидку (списывает баллы или проценты).
        /// </summary>
        double Apply(List<Item> items);

        /// <summary>
        /// Начисляет баллы или увеличивает процент после покупки.
        /// </summary>
        void Update(List<Item> items);
    }
}
