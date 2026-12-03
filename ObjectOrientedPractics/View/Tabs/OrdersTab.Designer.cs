namespace ObjectOrientedPractics.View.Tabs
{
    partial class OrdersTab
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            Model.Address address1 = new Model.Address();
            OrdersLabel = new Label();
            OrdersDataGridView = new DataGridView();
            IdColumn = new DataGridViewTextBoxColumn();
            CreatedColumn = new DataGridViewTextBoxColumn();
            CustomerColumn = new DataGridViewTextBoxColumn();
            AddressColumn = new DataGridViewTextBoxColumn();
            AmountColumn = new DataGridViewTextBoxColumn();
            StatusColumn = new DataGridViewTextBoxColumn();
            TotalColumn = new DataGridViewTextBoxColumn();
            SelectedOrderLabel = new Label();
            IdLabel = new Label();
            CreatedLabel = new Label();
            StatusLabel = new Label();
            IdTextBox = new TextBox();
            CreatedTextBox = new TextBox();
            StatusComboBox = new ComboBox();
            OrderItemsListBox = new ListBox();
            AmountTitleLabel = new Label();
            addressControl1 = new ObjectOrientedPractics.View.Controls.AddressControl();
            OrderItemsLabel = new Label();
            AmountLabel = new Label();
            DeliveryTimeComboBox = new ComboBox();
            DeliveryTimeLabel = new Label();
            PriorityOptionsLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)OrdersDataGridView).BeginInit();
            SuspendLayout();
            // 
            // OrdersLabel
            // 
            OrdersLabel.AutoSize = true;
            OrdersLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            OrdersLabel.Location = new Point(3, 0);
            OrdersLabel.Name = "OrdersLabel";
            OrdersLabel.Size = new Size(45, 15);
            OrdersLabel.TabIndex = 0;
            OrdersLabel.Text = "Orders";
            // 
            // OrdersDataGridView
            // 
            OrdersDataGridView.AllowUserToAddRows = false;
            OrdersDataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            OrdersDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            OrdersDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            OrdersDataGridView.Columns.AddRange(new DataGridViewColumn[] { IdColumn, CreatedColumn, CustomerColumn, AddressColumn, AmountColumn, StatusColumn, TotalColumn });
            OrdersDataGridView.Location = new Point(3, 18);
            OrdersDataGridView.Name = "OrdersDataGridView";
            OrdersDataGridView.Size = new Size(407, 579);
            OrdersDataGridView.TabIndex = 1;
            // 
            // IdColumn
            // 
            IdColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            IdColumn.HeaderText = "Id";
            IdColumn.Name = "IdColumn";
            // 
            // CreatedColumn
            // 
            CreatedColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            CreatedColumn.HeaderText = "Created";
            CreatedColumn.Name = "CreatedColumn";
            // 
            // CustomerColumn
            // 
            CustomerColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            CustomerColumn.HeaderText = "Customer Full Name";
            CustomerColumn.Name = "CustomerColumn";
            // 
            // AddressColumn
            // 
            AddressColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            AddressColumn.HeaderText = "Delivery Address";
            AddressColumn.Name = "AddressColumn";
            // 
            // AmountColumn
            // 
            AmountColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            AmountColumn.HeaderText = "Amount";
            AmountColumn.Name = "AmountColumn";
            // 
            // StatusColumn
            // 
            StatusColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            StatusColumn.HeaderText = "Order Status";
            StatusColumn.Name = "StatusColumn";
            // 
            // TotalColumn
            // 
            TotalColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            TotalColumn.HeaderText = "Total";
            TotalColumn.Name = "TotalColumn";
            // 
            // SelectedOrderLabel
            // 
            SelectedOrderLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            SelectedOrderLabel.AutoSize = true;
            SelectedOrderLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            SelectedOrderLabel.Location = new Point(416, 0);
            SelectedOrderLabel.Name = "SelectedOrderLabel";
            SelectedOrderLabel.Size = new Size(92, 15);
            SelectedOrderLabel.TabIndex = 2;
            SelectedOrderLabel.Text = "Selected Order";
            // 
            // IdLabel
            // 
            IdLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(416, 21);
            IdLabel.Name = "IdLabel";
            IdLabel.Size = new Size(21, 15);
            IdLabel.TabIndex = 3;
            IdLabel.Text = "ID:";
            // 
            // CreatedLabel
            // 
            CreatedLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            CreatedLabel.AutoSize = true;
            CreatedLabel.Location = new Point(416, 50);
            CreatedLabel.Name = "CreatedLabel";
            CreatedLabel.Size = new Size(51, 15);
            CreatedLabel.TabIndex = 4;
            CreatedLabel.Text = "Created:";
            // 
            // StatusLabel
            // 
            StatusLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            StatusLabel.AutoSize = true;
            StatusLabel.Location = new Point(416, 79);
            StatusLabel.Name = "StatusLabel";
            StatusLabel.Size = new Size(42, 15);
            StatusLabel.TabIndex = 5;
            StatusLabel.Text = "Status:";
            // 
            // IdTextBox
            // 
            IdTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            IdTextBox.Location = new Point(479, 18);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.Size = new Size(131, 23);
            IdTextBox.TabIndex = 6;
            // 
            // CreatedTextBox
            // 
            CreatedTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            CreatedTextBox.Location = new Point(479, 47);
            CreatedTextBox.Name = "CreatedTextBox";
            CreatedTextBox.Size = new Size(131, 23);
            CreatedTextBox.TabIndex = 7;
            // 
            // StatusComboBox
            // 
            StatusComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            StatusComboBox.FormattingEnabled = true;
            StatusComboBox.Location = new Point(479, 76);
            StatusComboBox.Name = "StatusComboBox";
            StatusComboBox.Size = new Size(131, 23);
            StatusComboBox.TabIndex = 8;
            // 
            // OrderItemsListBox
            // 
            OrderItemsListBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            OrderItemsListBox.BorderStyle = BorderStyle.FixedSingle;
            OrderItemsListBox.FormattingEnabled = true;
            OrderItemsListBox.Location = new Point(416, 286);
            OrderItemsListBox.Name = "OrderItemsListBox";
            OrderItemsListBox.Size = new Size(450, 137);
            OrderItemsListBox.TabIndex = 9;
            // 
            // AmountTitleLabel
            // 
            AmountTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AmountTitleLabel.AutoSize = true;
            AmountTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AmountTitleLabel.Location = new Point(811, 426);
            AmountTitleLabel.Name = "AmountTitleLabel";
            AmountTitleLabel.Size = new Size(55, 15);
            AmountTitleLabel.TabIndex = 10;
            AmountTitleLabel.Text = "Amount:";
            // 
            // addressControl1
            // 
            address1.Apartment = "";
            address1.Building = "";
            address1.City = "";
            address1.Country = "";
            address1.Index = 100000;
            address1.Street = "";
            addressControl1.Address = address1;
            addressControl1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            addressControl1.Location = new Point(416, 120);
            addressControl1.Name = "addressControl1";
            addressControl1.Size = new Size(450, 160);
            addressControl1.TabIndex = 11;
            // 
            // OrderItemsLabel
            // 
            OrderItemsLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            OrderItemsLabel.AutoSize = true;
            OrderItemsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            OrderItemsLabel.Location = new Point(416, 265);
            OrderItemsLabel.Name = "OrderItemsLabel";
            OrderItemsLabel.Size = new Size(75, 15);
            OrderItemsLabel.TabIndex = 12;
            OrderItemsLabel.Text = "Order Items";
            // 
            // AmountLabel
            // 
            AmountLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AmountLabel.Location = new Point(769, 441);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(55, 30);
            AmountLabel.TabIndex = 13;
            AmountLabel.Text = "0,00";
            // 
            // DeliveryTimeComboBox
            // 
            DeliveryTimeComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            DeliveryTimeComboBox.Location = new Point(723, 18);
            DeliveryTimeComboBox.Name = "DeliveryTimeComboBox";
            DeliveryTimeComboBox.Size = new Size(129, 23);
            DeliveryTimeComboBox.TabIndex = 29;
            DeliveryTimeComboBox.SelectedIndexChanged += DeliveryTimeComboBox_SelectedIndexChanged;
            // 
            // DeliveryTimeLabel
            // 
            DeliveryTimeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            DeliveryTimeLabel.AutoSize = true;
            DeliveryTimeLabel.Location = new Point(636, 21);
            DeliveryTimeLabel.Name = "DeliveryTimeLabel";
            DeliveryTimeLabel.Size = new Size(81, 15);
            DeliveryTimeLabel.TabIndex = 28;
            DeliveryTimeLabel.Text = "Delivery Time:";
            // 
            // PriorityOptionsLabel
            // 
            PriorityOptionsLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            PriorityOptionsLabel.AutoSize = true;
            PriorityOptionsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            PriorityOptionsLabel.Location = new Point(636, 0);
            PriorityOptionsLabel.Name = "PriorityOptionsLabel";
            PriorityOptionsLabel.Size = new Size(94, 15);
            PriorityOptionsLabel.TabIndex = 27;
            PriorityOptionsLabel.Text = "Priority Options";
            // 
            // OrdersTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(DeliveryTimeComboBox);
            Controls.Add(DeliveryTimeLabel);
            Controls.Add(PriorityOptionsLabel);
            Controls.Add(AmountLabel);
            Controls.Add(OrderItemsLabel);
            Controls.Add(AmountTitleLabel);
            Controls.Add(OrderItemsListBox);
            Controls.Add(StatusComboBox);
            Controls.Add(CreatedTextBox);
            Controls.Add(IdTextBox);
            Controls.Add(StatusLabel);
            Controls.Add(CreatedLabel);
            Controls.Add(IdLabel);
            Controls.Add(SelectedOrderLabel);
            Controls.Add(OrdersDataGridView);
            Controls.Add(OrdersLabel);
            Controls.Add(addressControl1);
            Name = "OrdersTab";
            Size = new Size(869, 600);
            ((System.ComponentModel.ISupportInitialize)OrdersDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label OrdersLabel;
        private DataGridView OrdersDataGridView;
        private Label SelectedOrderLabel;
        private Label IdLabel;
        private Label CreatedLabel;
        private Label StatusLabel;
        private TextBox IdTextBox;
        private TextBox CreatedTextBox;
        private ComboBox StatusComboBox;
        private ListBox OrderItemsListBox;
        private Label AmountTitleLabel;
        private ObjectOrientedPractics.View.Controls.AddressControl addressControl1;
        private Label OrderItemsLabel;
        private Label AmountLabel; 
        private ComboBox DeliveryTimeComboBox;
        private Label DeliveryTimeLabel;
        private Label PriorityOptionsLabel;
        private DataGridViewTextBoxColumn IdColumn;
        private DataGridViewTextBoxColumn CreatedColumn;
        private DataGridViewTextBoxColumn CustomerColumn;
        private DataGridViewTextBoxColumn AddressColumn;
        private DataGridViewTextBoxColumn AmountColumn;
        private DataGridViewTextBoxColumn StatusColumn;
        private DataGridViewTextBoxColumn TotalColumn;
    }
}