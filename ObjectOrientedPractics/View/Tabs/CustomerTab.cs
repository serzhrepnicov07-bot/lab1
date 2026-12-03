using ObjectOrientedPractics.Model;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Элемент управления для работы с покупателями.
    /// </summary>
    public partial class CustomerTab : UserControl
    {
        /// <summary>
        /// Список покупателей.
        /// </summary>
        private List<Customer> _customers = new List<Customer>();

        /// <summary>
        /// Текущий выбранный покупатель.
        /// </summary>
        private Customer _currentCustomer;

        /// <summary>
        /// Флаг, предотвращающий рекурсивные вызовы обработчиков.
        /// </summary>
        private bool _isUpdating;

        /// <summary>
        /// Возвращает и задаёт список покупателей.
        /// </summary>
        public List<Customer> Customers
        {
            get { return _customers; }
            set
            {
                _customers = value;
                UpdateCustomersListBox();
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="CustomerTab"/>.
        /// </summary>
        public CustomerTab()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обновляет содержимое ListBox покупателей.
        /// </summary>
        private void UpdateCustomersListBox()
        {
            CustomersListBox.Items.Clear();

            if (_customers == null)
            {
                return;
            }

            foreach (var customer in _customers)
            {
                CustomersListBox.Items.Add(customer.FullName);
            }
        }

        /// <summary>
        /// Обновляет содержимое ListBox скидок.
        /// </summary>
        private void UpdateDiscountsListBox()
        {
            DiscountsListBox.Items.Clear();
            if (_currentCustomer != null)
            {
                foreach (var discount in _currentCustomer.Discounts)
                {
                    DiscountsListBox.Items.Add(discount.Info);
                }
            }
        }

        /// <summary>
        /// Обновляет ФИО текущего покупателя в списке.
        /// </summary>
        private void UpdateCustomerInfo()
        {
            if (_currentCustomer == null || CustomersListBox.SelectedIndex == -1)
            {
                return;
            }

            CustomersListBox.Items[CustomersListBox.SelectedIndex] = _currentCustomer.FullName;
        }

        /// <summary>
        /// Очищает поля ввода.
        /// </summary>
        private void ClearCustomerInfo()
        {
            _isUpdating = true;

            IdTextBox.Clear();
            FullNameTextBox.Clear();
            addressControl2.Address = new Address();
            IsPriorityCheckBox.Checked = false;

            FullNameTextBox.BackColor = Color.White;

            _isUpdating = false;
        }

        /// <summary>
        /// Заполняет поля данными выбранного покупателя.
        /// </summary>
        /// <param name="customer">Покупатель.</param>
        private void FillCustomerInfo(Customer customer)
        {
            _isUpdating = true;

            IdTextBox.Text = customer.Id.ToString();
            FullNameTextBox.Text = customer.FullName;
            addressControl2.Address = customer.Address;
            IsPriorityCheckBox.Checked = customer.IsPriority;

            FullNameTextBox.BackColor = Color.White;

            _isUpdating = false;
            UpdateDiscountsListBox(); // Обновляем список скидок
        }

        /// <summary>
        /// Обрабатывает изменение выбранного покупателя в списке.
        /// </summary>
        private void CustomersListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CustomersListBox.SelectedIndex == -1)
            {
                _currentCustomer = null;
                ClearCustomerInfo();
                UpdateDiscountsListBox();
                return;
            }

            _currentCustomer = _customers[CustomersListBox.SelectedIndex];
            FillCustomerInfo(_currentCustomer);
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки Add. Создаёт нового покупателя.
        /// </summary>
        private void AddButton_Click(object sender, EventArgs e)
        {
            string fullName = FullNameTextBox.Text;
            Address address = addressControl2.Address;

            Customer newCustomer = new Customer(fullName, address);
            newCustomer.IsPriority = IsPriorityCheckBox.Checked;

            _customers.Add(newCustomer);
            CustomersListBox.Items.Add(newCustomer.FullName);

            FullNameTextBox.Clear();
            addressControl2.Address = new Address();
            IsPriorityCheckBox.Checked = false;

            CustomersListBox.SelectedIndex = -1;
            _currentCustomer = null;
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки Remove. Удаляет выбранного покупателя.
        /// </summary>
        private void RemoveButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null)
            {
                return;
            }

            int index = CustomersListBox.SelectedIndex;

            _customers.RemoveAt(index);
            CustomersListBox.Items.RemoveAt(index);

            _currentCustomer = null;
            UpdateDiscountsListBox();

            if (CustomersListBox.Items.Count > 0)
            {
                CustomersListBox.SelectedIndex = Math.Min(index, CustomersListBox.Items.Count - 1);
            }
            else
            {
                ClearCustomerInfo();
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки добавления скидки.
        /// </summary>
        private void AddDiscountButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null) return;

            AddDiscountForm form = new AddDiscountForm();
            if (form.ShowDialog() == DialogResult.OK && form.ResultDiscount != null)
            {
                _currentCustomer.Discounts.Add(form.ResultDiscount);
                UpdateDiscountsListBox();
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки удаления скидки.
        /// </summary>
        private void RemoveDiscountButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null || DiscountsListBox.SelectedIndex <= 0)
            {
                MessageBox.Show("Нельзя удалить накопительную скидку!", "Ошибка");
                return;
            }

            _currentCustomer.Discounts.RemoveAt(DiscountsListBox.SelectedIndex);
            UpdateDiscountsListBox();
        }

        /// <summary>
        /// Обрабатывает изменение ФИО покупателя.
        /// </summary>
        private void FullNameTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdating || _currentCustomer == null)
            {
                return;
            }

            try
            {
                _currentCustomer.FullName = FullNameTextBox.Text;
                FullNameTextBox.BackColor = Color.White;
            }
            catch
            {
                FullNameTextBox.BackColor = Color.LightCoral;
            }
        }

        /// <summary>
        /// Обновляет ФИО покупателя в списке после завершения редактирования.
        /// </summary>
        private void FullNameTextBox_Leave(object sender, EventArgs e)
        {
            UpdateCustomerInfo();
        }

        /// <summary>
        /// Обрабатывает уход фокуса с AddressControl.
        /// </summary>
        private void AddressControl_Leave(object sender, EventArgs e)
        {
            if (_isUpdating || _currentCustomer == null)
            {
                return;
            }

            _currentCustomer.Address = addressControl1.Address;
        }

        /// <summary>
        /// Обрабатывает изменение состояния галочки Is Priority.
        /// </summary>
        private void IsPriorityCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (_isUpdating || _currentCustomer == null)
            {
                return;
            }

            _currentCustomer.IsPriority = IsPriorityCheckBox.Checked;
        }
    }
}