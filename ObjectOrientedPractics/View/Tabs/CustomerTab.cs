using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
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
        /// Создаёт экземпляр класса <see cref="CustomerTab"/>.
        /// </summary>
        public CustomerTab()
        {
            InitializeComponent();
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
            AddressTextBox.Clear();

            FullNameTextBox.BackColor = Color.White;
            AddressTextBox.BackColor = Color.White;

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
            AddressTextBox.Text = customer.Address;

            FullNameTextBox.BackColor = Color.White;
            AddressTextBox.BackColor = Color.White;

            _isUpdating = false;
        }

        private void CustomersListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CustomersListBox.SelectedIndex == -1)
            {
                _currentCustomer = null;
                ClearCustomerInfo();
                return;
            }

            _currentCustomer = _customers[CustomersListBox.SelectedIndex];
            FillCustomerInfo(_currentCustomer);
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            _currentCustomer = new Customer("ФИО", "Адрес");
            _customers.Add(_currentCustomer);
            CustomersListBox.Items.Add(_currentCustomer.FullName);
            CustomersListBox.SelectedIndex = CustomersListBox.Items.Count - 1;
        }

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

            if (CustomersListBox.Items.Count > 0)
            {
                CustomersListBox.SelectedIndex = Math.Min(index, CustomersListBox.Items.Count - 1);
            }
            else
            {
                ClearCustomerInfo();
            }
        }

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

        private void FullNameTextBox_Leave(object sender, EventArgs e)
        {
            UpdateCustomerInfo();
        }

        private void AddressTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdating || _currentCustomer == null)
            {
                return;
            }

            try
            {
                _currentCustomer.Address = AddressTextBox.Text;
                AddressTextBox.BackColor = Color.White;
            }
            catch
            {
                AddressTextBox.BackColor = Color.LightCoral;
            }
        }
    }
}
