using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;

namespace ObjectOrientedPractics.View
{
    /// <summary>
    /// Форма для добавления новой скидки покупателю.
    /// </summary>
    public partial class AddDiscountForm : Form
    {
        /// <summary>
        /// Возвращает созданную скидку.
        /// </summary>
        public IDiscount ResultDiscount { get; private set; } 

        /// <summary>
        /// Создаёт экземпляр класса <see cref="AddDiscountForm"/>.
        /// </summary>
        public AddDiscountForm()
        {
            InitializeComponent();

            // Заполняем выпадающий список категориями товаров
            foreach (Category category in Enum.GetValues(typeof(Category)))
            {
                CategoryComboBox.Items.Add(category);
            }

            if (CategoryComboBox.Items.Count > 0)
            {
                CategoryComboBox.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки Ok. Создает скидку.
        /// </summary>
        private void OkButton_Click(object sender, EventArgs e)
        {
            if (CategoryComboBox.SelectedItem != null)
            {
                // Берем выбранную категорию
                Category selectedCategory = (Category)CategoryComboBox.SelectedItem;

                // Создаем процентную скидку
                ResultDiscount = new PercentDiscount(selectedCategory);

                // Закрываем окно с результатом ОК
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки Cancel. Закрывает форму.
        /// </summary>
        private void CancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}