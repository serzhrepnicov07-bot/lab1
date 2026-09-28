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
    /// Пользовательский элемент управления для работы с товарами.
    /// </summary>
    public partial class ItemsTab : UserControl
    {
        /// <summary>
        /// Список товаров.
        /// </summary>
        private List<Item> _items = new List<Item>();

        /// <summary>
        /// Текущий выбранный товар.
        /// </summary>
        private Item _currentItem;

        /// <summary>
        /// Флаг, предотвращающий рекурсивные вызовы обработчиков.
        /// </summary>
        private bool _isUpdating;

        /// <summary>
        /// Создаёт экземпляр класса <see cref="ItemsTab"/>.
        /// </summary>
        public ItemsTab()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обновляет название текущего товара в списке.
        /// </summary>
        private void UpdateItemInfo()
        {
            if (_currentItem == null || ItemsListBox.SelectedIndex == -1)
            {
                return;
            }

            ItemsListBox.Items[ItemsListBox.SelectedIndex] = _currentItem.Name;
        }

        /// <summary>
        /// Очищает поля ввода.
        /// </summary>
        private void ClearItemInfo()
        {
            _isUpdating = true;

            IdTextBox.Clear();
            CostTextBox.Clear();
            NameTextBox.Clear();
            DescriptionTextBox.Clear();

            CostTextBox.BackColor = Color.White;
            NameTextBox.BackColor = Color.White;
            DescriptionTextBox.BackColor = Color.White;

            _isUpdating = false;
        }

        /// <summary>
        /// Заполняет поля данными выбранного товара.
        /// </summary>
        /// <param name="item">Товар.</param>
        private void FillItemInfo(Item item)
        {
            _isUpdating = true;

            IdTextBox.Text = item.Id.ToString();
            CostTextBox.Text = item.Cost.ToString();
            NameTextBox.Text = item.Name;
            DescriptionTextBox.Text = item.Info;


            CostTextBox.BackColor = Color.White;
            NameTextBox.BackColor = Color.White;
            DescriptionTextBox.BackColor = Color.White;

            _isUpdating = false;
        }

        private void ItemsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedIndex == -1)
            {
                _currentItem = null;
                ClearItemInfo();
                return;
            }

            _currentItem = _items[ItemsListBox.SelectedIndex];
            FillItemInfo(_currentItem);
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            _currentItem = new Item("Название", "Описание", 0);
            _items.Add(_currentItem);
            ItemsListBox.Items.Add(_currentItem.Name);
            ItemsListBox.SelectedIndex = ItemsListBox.Items.Count - 1;
        }

        private void RemoveButton_Click(object sender, EventArgs e)
        {
            if (_currentItem == null)
            {
                return;
            }

            int index = ItemsListBox.SelectedIndex;

            _items.RemoveAt(index);
            ItemsListBox.Items.RemoveAt(index);

            _currentItem = null;

            if (ItemsListBox.Items.Count > 0)
            {
                ItemsListBox.SelectedIndex = Math.Min(index, ItemsListBox.Items.Count - 1);
            }
            else
            {
                ClearItemInfo();
            }
        }

        private void CostTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdating || _currentItem == null)
            {
                return;
            }

            try
            {
                double cost = double.Parse(CostTextBox.Text);
                _currentItem.Cost = cost;
                CostTextBox.BackColor = Color.White;
            }
            catch
            {
                CostTextBox.BackColor = Color.LightCoral;
            }
        }

        private void NameTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdating || _currentItem == null)
            {
                return;
            }

            try
            {
                _currentItem.Name = NameTextBox.Text;
                NameTextBox.BackColor = Color.White;
            }
            catch
            {
                NameTextBox.BackColor = Color.LightCoral;
            }
        }

        private void NameTextBox_Leave(object sender, EventArgs e)
        {
            UpdateItemInfo();
        }

        private void DescriptionTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdating || _currentItem == null)
            {
                return;
            }

            try
            {
                _currentItem.Info = DescriptionTextBox.Text;
                DescriptionTextBox.BackColor = Color.White;
            }
            catch
            {
                DescriptionTextBox.BackColor = Color.LightCoral;
            }
        }
    }
}

