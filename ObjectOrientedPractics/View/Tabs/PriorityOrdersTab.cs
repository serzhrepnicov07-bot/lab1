using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Model.Orders;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Элемент управления для работы с одним приоритетным заказом.
    /// </summary>
    public partial class PriorityOrdersTab : UserControl
    {
        /// <summary>
        /// Текущий приоритетный заказ.
        /// </summary>
        private PriorityOrder _priorityOrder;

        /// <summary>
        /// Хранилище данных магазина.
        /// </summary>
        private Store _store;

        /// <summary>
        /// Возвращает и задаёт магазин (для получения списка товаров).
        /// </summary>
        public Store Store
        {
            get { return _store; }
            set
            {
                _store = value;
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="PriorityOrdersTab"/>.
        /// </summary>
        public PriorityOrdersTab()
        {
            InitializeComponent();

            addressControl1.Enabled = false;

            // Заполняем ComboBox статусами
            foreach (OrderStatus status in Enum.GetValues(typeof(OrderStatus)))
            {
                StatusComboBox.Items.Add(status);
            }

            // Заполняем ComboBox временем доставки
            DeliveryTimeComboBox.Items.AddRange(new object[] {
                "9:00 – 11:00", "11:00 – 13:00", "13:00 – 15:00",
                "15:00 – 17:00", "17:00 – 19:00", "19:00 – 21:00"
            });

            // Создаем пустой заказ по умолчанию
            RecreateOrder();
        }

        /// <summary>
        /// Пересоздает объект приоритетного заказа и обновляет интерфейс.
        /// </summary>
        private void RecreateOrder()
        {
            _priorityOrder = new PriorityOrder(new Address(), new List<Item>(), DateTime.Now.AddDays(1), "9:00 – 11:00");
            RefreshOrderInfo();
        }

        /// <summary>
        /// Обновляет отображение данных заказа на форме.
        /// </summary>
        private void RefreshOrderInfo()
        {
            if (_priorityOrder == null) return;

            IdTextBox.Text = _priorityOrder.Id.ToString();
            CreatedTextBox.Text = _priorityOrder.Date.ToString("g");
            StatusComboBox.SelectedItem = _priorityOrder.Status;
            DeliveryTimeComboBox.SelectedItem = _priorityOrder.DesiredTime;
            addressControl1.Address = _priorityOrder.Address;

            OrderItemsListBox.Items.Clear();
            if (_priorityOrder.Items != null)
            {
                foreach (var item in _priorityOrder.Items)
                    OrderItemsListBox.Items.Add(item.Name);
            }

            AmountLabel.Text = _priorityOrder.Amount.ToString("N2");
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки Clear Order. Создает новый заказ.
        /// </summary>
        private void ClearOrderButton_Click(object sender, EventArgs e)
        {
            RecreateOrder();
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки Add Item. Добавляет случайный товар.
        /// </summary>
        private void AddItemButton_Click(object sender, EventArgs e)
        {
            if (_store != null && _store.Items.Count > 0)
            {
                Random rnd = new Random();
                Item newItem = _store.Items[rnd.Next(_store.Items.Count)];
                _priorityOrder.Items.Add(newItem);
                RefreshOrderInfo();
            }
            else
            {
                MessageBox.Show("В магазине нет товаров, чтобы добавить их в заказ!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки Remove Item. Удаляет выбранный товар.
        /// </summary>
        private void RemoveItemButton_Click(object sender, EventArgs e)
        {
            if (OrderItemsListBox.SelectedIndex != -1)
            {
                int index = OrderItemsListBox.SelectedIndex;
                _priorityOrder.Items.RemoveAt(index);
                RefreshOrderInfo();

                if (OrderItemsListBox.Items.Count > 0)
                {
                    OrderItemsListBox.SelectedIndex = Math.Min(index, OrderItemsListBox.Items.Count - 1);
                }
            }
        }

        /// <summary>
        /// Обрабатывает изменение статуса заказа в ComboBox.
        /// </summary>
        private void StatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_priorityOrder != null && StatusComboBox.SelectedItem != null)
                _priorityOrder.Status = (OrderStatus)StatusComboBox.SelectedItem;
        }

        /// <summary>
        /// Обрабатывает изменение времени доставки в ComboBox.
        /// </summary>
        private void DesiredTimeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_priorityOrder != null && DeliveryTimeComboBox.SelectedItem != null)
            {
                _priorityOrder.DesiredTime = DeliveryTimeComboBox.SelectedItem.ToString();
            }
        }
    }
}