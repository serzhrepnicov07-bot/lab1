using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Orders;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Элемент управления для работы с корзинами покупателей.
    /// </summary>
    public partial class CartsTab : UserControl
    {
        /// <summary>
        /// Список доступных товаров.
        /// </summary>
        private List<Item> _items;

        /// <summary>
        /// Список покупателей.
        /// </summary>
        private List<Customer> _customers;

        /// <summary>
        /// Текущий выбранный покупатель.
        /// </summary>
        private Customer _currentCustomer;

        /// <summary>
        /// Возвращает и задаёт список доступных товаров.
        /// </summary>
        public List<Item> Items
        {
            get { return _items; }
            set
            {
                _items = value;
                RefreshData();
            }
        }

        /// <summary>
        /// Возвращает и задаёт список покупателей.
        /// </summary>
        public List<Customer> Customers
        {
            get { return _customers; }
            set
            {
                _customers = value;
                RefreshData();
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="CartsTab"/>.
        /// </summary>
        public CartsTab()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обновляет данные на вкладке (списки товаров и покупателей, а также корзину).
        /// </summary>
        public void RefreshData()
        {
            CustomerComboBox.Items.Clear();
            ItemsListBox.Items.Clear();

            if (_items != null)
                foreach (var item in _items) ItemsListBox.Items.Add(item.Name);

            if (_customers != null)
                foreach (var customer in _customers) CustomerComboBox.Items.Add(customer.FullName);

            UpdateCartInfo();
        }

        /// <summary>
        /// Обновляет отображение корзины и итоговой суммы.
        /// </summary>
        private void UpdateCartInfo()
        {
            CartListBox.Items.Clear();

            if (_currentCustomer == null || _currentCustomer.Cart.Items == null)
            {
                AmountLabel.Text = "0,00";
                DiscountAmountLabel.Text = "0,00";
                TotalLabel.Text = "0,00";
                return;
            }

            foreach (var item in _currentCustomer.Cart.Items)
                CartListBox.Items.Add(item.Name);

            double totalAmount = _currentCustomer.Cart.Items.Sum(i => i.Cost);
            double discountAmount = 0;

            // Считаем скидку по всем выбранным галочкам
            if (DiscountsCheckedListBox.Items.Count > 0)
            {
                for (int i = 0; i < DiscountsCheckedListBox.Items.Count; i++)
                {
                    if (DiscountsCheckedListBox.GetItemChecked(i))
                    {
                        discountAmount += _currentCustomer.Discounts[i].Calculate(_currentCustomer.Cart.Items);
                    }
                }
            }

            AmountLabel.Text = totalAmount.ToString("N2");
            DiscountAmountLabel.Text = discountAmount.ToString("N2");
            TotalLabel.Text = (totalAmount - discountAmount).ToString("N2");
        }

        /// <summary>
        /// Обрабатывает изменение выбранного покупателя.
        /// </summary>
        private void CustomerComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            DiscountsCheckedListBox.Items.Clear();

            if (CustomerComboBox.SelectedIndex == -1)
            {
                _currentCustomer = null;
                UpdateCartInfo();
                return;
            }

            _currentCustomer = _customers[CustomerComboBox.SelectedIndex];

            // Заполняем чек-лист скидок
            if (_currentCustomer.Discounts != null)
            {
                foreach (var discount in _currentCustomer.Discounts)
                {
                    // По умолчанию все галочки включены
                    DiscountsCheckedListBox.Items.Add(discount.Info, true);
                }
            }

            UpdateCartInfo();
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки добавления товара в корзину.
        /// </summary>
        private void AddToCartButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null || ItemsListBox.SelectedIndex == -1) return;

            Item selectedItem = _items[ItemsListBox.SelectedIndex];
            _currentCustomer.Cart.Items.Add(selectedItem);
            UpdateCartInfo();
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки удаления выбранного товара из корзины.
        /// </summary>
        private void RemoveItemButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null || CartListBox.SelectedIndex == -1) return;

            _currentCustomer.Cart.Items.RemoveAt(CartListBox.SelectedIndex);
            UpdateCartInfo();
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки полной очистки корзины.
        /// </summary>
        private void ClearCartButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null) return;
            _currentCustomer.Cart.Items.Clear();
            UpdateCartInfo();
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки создания заказа.
        /// Переносит товары из корзины в новый заказ и очищает корзину.
        /// </summary>
        private void CreateOrderButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null || _currentCustomer.Cart.Items.Count == 0) return;

            Address addr = _currentCustomer.Address;

            
            if (string.IsNullOrWhiteSpace(addr.Country) ||
                string.IsNullOrWhiteSpace(addr.City) ||
                string.IsNullOrWhiteSpace(addr.Street) ||
                string.IsNullOrWhiteSpace(addr.Building))
            {
                MessageBox.Show("Заполните адрес доставки покупателя.",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

            Order newOrder;

            if (_currentCustomer.IsPriority == true)
            {
                newOrder = new PriorityOrder(
                    _currentCustomer.Address,
                    new List<Item>(_currentCustomer.Cart.Items),
                    DateTime.Now.AddDays(1),
                    "9:00 – 11:00"
                );
            }
            else
            {
                newOrder = new Order(_currentCustomer.Address, new List<Item>(_currentCustomer.Cart.Items));
            }

            double totalDiscount = 0;
            for (int i = 0; i < DiscountsCheckedListBox.Items.Count; i++)
            {
                if (DiscountsCheckedListBox.GetItemChecked(i))
                {
                    totalDiscount += _currentCustomer.Discounts[i].Apply(_currentCustomer.Cart.Items);
                }
            }

            newOrder.DiscountAmount = totalDiscount;

            foreach (var discount in _currentCustomer.Discounts)
            {
                discount.Update(_currentCustomer.Cart.Items);
            }

            _currentCustomer.Orders.Add(newOrder);
            _currentCustomer.Cart.Items.Clear();

            CustomerComboBox_SelectedIndexChanged(null, null);
            UpdateCartInfo();

            MessageBox.Show("Заказ успешно создан!", "Успех");
        }

        /// <summary>
        /// Обрабатывает изменение галочек в списке скидок.
        /// </summary>
        private void DiscountsCheckedListBox_ItemCheck_1(object sender, ItemCheckEventArgs e)
        {
            BeginInvoke((MethodInvoker)delegate { UpdateCartInfo(); });
        }
    }
}