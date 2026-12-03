using ObjectOrientedPractics.Model;


namespace ObjectOrientedPractics.View.Controls
{
    /// <summary>
    /// Элемент управления для редактирования адреса доставки.
    /// </summary>
    public partial class AddressControl : UserControl
    {
        /// <summary>
        /// Адрес доставки.
        /// </summary>
        private Address _address;

        /// <summary>
        /// Возвращает и задаёт адрес доставки.
        /// При присвоении заполняет поля элемента управления.
        /// При чтении собирает актуальный адрес из полей.
        /// </summary>
        public Address Address
        {
            get
            {
                _address.Index = int.Parse(PostIndexTextBox.Text);
                _address.Country = CountryTextBox.Text;
                _address.City = CityTextBox.Text;
                _address.Street = StreetTextBox.Text;
                _address.Building = BuildingTextBox.Text;
                _address.Apartment = ApartmentTextBox.Text;

                return _address;
            }
            set
            {
                _address = value;
                UpdateFields();
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="AddressControl"/>.
        /// </summary>
        public AddressControl()
        {
            InitializeComponent();

            _address = new Address();
            UpdateFields();
        }

        /// <summary>
        /// Заполняет поля элемента управления данными адреса.
        /// </summary>
        private void UpdateFields()
        {
            PostIndexTextBox.Text = _address.Index.ToString();
            CountryTextBox.Text = _address.Country;
            CityTextBox.Text = _address.City;
            StreetTextBox.Text = _address.Street;
            BuildingTextBox.Text = _address.Building;
            ApartmentTextBox.Text = _address.Apartment;

            ResetBackColors();
        }

        /// <summary>
        /// Сбрасывает подсветку ошибок у всех полей.
        /// </summary>
        private void ResetBackColors()
        {
            PostIndexTextBox.BackColor = Color.White;
            CountryTextBox.BackColor = Color.White;
            CityTextBox.BackColor = Color.White;
            StreetTextBox.BackColor = Color.White;
            BuildingTextBox.BackColor = Color.White;
            ApartmentTextBox.BackColor = Color.White;

            errorToolTip.RemoveAll();
        }

        /// <summary>
        /// Обрабатывает изменение почтового индекса.
        /// </summary>
        private void PostIndexTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int index = int.Parse(PostIndexTextBox.Text);
                _address.Index = index;
                PostIndexTextBox.BackColor = Color.White;
                errorToolTip.SetToolTip(PostIndexTextBox, string.Empty);
            }
            catch (Exception ex)
            {
                PostIndexTextBox.BackColor = Color.LightCoral;
                errorToolTip.SetToolTip(PostIndexTextBox, ex.Message);
            }
        }

        /// <summary>
        /// Обрабатывает изменение страны.
        /// </summary>
        private void CountryTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                _address.Country = CountryTextBox.Text;
                CountryTextBox.BackColor = Color.White;
                errorToolTip.SetToolTip(CountryTextBox, string.Empty);
            }
            catch (Exception ex)
            {
                CountryTextBox.BackColor = Color.LightCoral;
                errorToolTip.SetToolTip(CountryTextBox, ex.Message);
            }
        }

        /// <summary>
        /// Обрабатывает изменение города.
        /// </summary>
        private void CityTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                _address.City = CityTextBox.Text;
                CityTextBox.BackColor = Color.White;
                errorToolTip.SetToolTip(CityTextBox, string.Empty);
            }
            catch (Exception ex)
            {
                CityTextBox.BackColor = Color.LightCoral;
                errorToolTip.SetToolTip(CityTextBox, ex.Message);
            }
        }

        /// <summary>
        /// Обрабатывает изменение улицы.
        /// </summary>
        private void StreetTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                _address.Street = StreetTextBox.Text;
                StreetTextBox.BackColor = Color.White;
                errorToolTip.SetToolTip(StreetTextBox, string.Empty);
            }
            catch (Exception ex)
            {
                StreetTextBox.BackColor = Color.LightCoral;
                errorToolTip.SetToolTip(StreetTextBox, ex.Message);
            }
        }

        /// <summary>
        /// Обрабатывает изменение номера дома.
        /// </summary>
        private void BuildingTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                _address.Building = BuildingTextBox.Text;
                BuildingTextBox.BackColor = Color.White;
                errorToolTip.SetToolTip(BuildingTextBox, string.Empty);
            }
            catch (Exception ex)
            {
                BuildingTextBox.BackColor = Color.LightCoral;
                errorToolTip.SetToolTip(BuildingTextBox, ex.Message);
            }
        }

        /// <summary>
        /// Обрабатывает изменение номера квартиры.
        /// </summary>
        private void ApartmentTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                _address.Apartment = ApartmentTextBox.Text;
                ApartmentTextBox.BackColor = Color.White;
                errorToolTip.SetToolTip(ApartmentTextBox, string.Empty);
            }
            catch (Exception ex)
            {
                ApartmentTextBox.BackColor = Color.LightCoral;
                errorToolTip.SetToolTip(ApartmentTextBox, ex.Message);
            }
        }

        private void errorToolTip_Popup(object sender, PopupEventArgs e)
        {

        }
    }
}
