namespace ObjectOrientedPractics.Model.Orders
{
    /// <summary>
    /// Хранит данные о приоритетном заказе.
    /// </summary>
    public class PriorityOrder : Order
    {
        /// <summary>
        /// Желаемая дата доставки.
        /// </summary>
        private DateTime _desiredDate;

        /// <summary>
        /// Желаемое время доставки.
        /// </summary>
        private string _desiredTime;

        /// <summary>
        /// Возвращает и задаёт желаемую дату доставки.
        /// </summary>
        public DateTime DesiredDate
        {
            get { return _desiredDate; }
            set { _desiredDate = value; }
        }

        /// <summary>
        /// Возвращает и задаёт желаемое время доставки.
        /// </summary>
        public string DesiredTime
        {
            get { return _desiredTime; }
            set { _desiredTime = value; }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="PriorityOrder"/>.
        /// </summary>
        public PriorityOrder(Address address, List<Item> items, DateTime desiredDate, string desiredTime)
            : base(address, items)
        {
            DesiredDate = desiredDate;
            DesiredTime = desiredTime;
        }
    }
}