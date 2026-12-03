namespace ObjectOrientedPractics.View.Tabs
{
    partial class PriorityOrdersTab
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
            SelectedOrderLabel = new Label();
            StatusComboBox = new ComboBox();
            CreatedTextBox = new TextBox();
            IdTextBox = new TextBox();
            StatusLabel = new Label();
            CreatedLabel = new Label();
            IdLabel = new Label();
            addressControl1 = new ObjectOrientedPractics.View.Controls.AddressControl();
            AmountLabel = new Label();
            OrderItemsLabel = new Label();
            AmountTitleLabel = new Label();
            OrderItemsListBox = new ListBox();
            ClearOrderButton = new Button();
            RemoveItemButton = new Button();
            AddItemButton = new Button();
            PriorityOptionsLabel = new Label();
            DeliveryTimeLabel = new Label();
            DeliveryTimeComboBox = new ComboBox();
            SuspendLayout();
            // 
            // SelectedOrderLabel
            // 
            SelectedOrderLabel.AutoSize = true;
            SelectedOrderLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            SelectedOrderLabel.Location = new Point(3, 0);
            SelectedOrderLabel.Name = "SelectedOrderLabel";
            SelectedOrderLabel.Size = new Size(92, 15);
            SelectedOrderLabel.TabIndex = 0;
            SelectedOrderLabel.Text = "Selected Order";
            // 
            // StatusComboBox
            // 
            StatusComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            StatusComboBox.FormattingEnabled = true;
            StatusComboBox.Location = new Point(72, 76);
            StatusComboBox.Name = "StatusComboBox";
            StatusComboBox.Size = new Size(131, 23);
            StatusComboBox.TabIndex = 14;
            StatusComboBox.SelectedIndexChanged += StatusComboBox_SelectedIndexChanged;
            // 
            // CreatedTextBox
            // 
            CreatedTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            CreatedTextBox.Location = new Point(72, 47);
            CreatedTextBox.Name = "CreatedTextBox";
            CreatedTextBox.Size = new Size(131, 23);
            CreatedTextBox.TabIndex = 13;
            // 
            // IdTextBox
            // 
            IdTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            IdTextBox.Location = new Point(72, 18);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.Size = new Size(131, 23);
            IdTextBox.TabIndex = 12;
            // 
            // StatusLabel
            // 
            StatusLabel.AutoSize = true;
            StatusLabel.Location = new Point(3, 79);
            StatusLabel.Name = "StatusLabel";
            StatusLabel.Size = new Size(42, 15);
            StatusLabel.TabIndex = 11;
            StatusLabel.Text = "Status:";
            // 
            // CreatedLabel
            // 
            CreatedLabel.AutoSize = true;
            CreatedLabel.Location = new Point(3, 50);
            CreatedLabel.Name = "CreatedLabel";
            CreatedLabel.Size = new Size(51, 15);
            CreatedLabel.TabIndex = 10;
            CreatedLabel.Text = "Created:";
            // 
            // IdLabel
            // 
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(3, 21);
            IdLabel.Name = "IdLabel";
            IdLabel.Size = new Size(21, 15);
            IdLabel.TabIndex = 9;
            IdLabel.Text = "ID:";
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
            addressControl1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            addressControl1.Location = new Point(3, 105);
            addressControl1.Name = "addressControl1";
            addressControl1.Size = new Size(481, 160);
            addressControl1.TabIndex = 15;
            // 
            // AmountLabel
            // 
            AmountLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AmountLabel.Location = new Point(393, 426);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(55, 30);
            AmountLabel.TabIndex = 20;
            AmountLabel.Text = "0,00";
            // 
            // OrderItemsLabel
            // 
            OrderItemsLabel.AutoSize = true;
            OrderItemsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            OrderItemsLabel.Location = new Point(3, 250);
            OrderItemsLabel.Name = "OrderItemsLabel";
            OrderItemsLabel.Size = new Size(75, 15);
            OrderItemsLabel.TabIndex = 19;
            OrderItemsLabel.Text = "Order Items";
            // 
            // AmountTitleLabel
            // 
            AmountTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AmountTitleLabel.AutoSize = true;
            AmountTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AmountTitleLabel.Location = new Point(429, 411);
            AmountTitleLabel.Name = "AmountTitleLabel";
            AmountTitleLabel.Size = new Size(55, 15);
            AmountTitleLabel.TabIndex = 17;
            AmountTitleLabel.Text = "Amount:";
            // 
            // OrderItemsListBox
            // 
            OrderItemsListBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            OrderItemsListBox.BorderStyle = BorderStyle.FixedSingle;
            OrderItemsListBox.FormattingEnabled = true;
            OrderItemsListBox.Location = new Point(6, 268);
            OrderItemsListBox.Name = "OrderItemsListBox";
            OrderItemsListBox.Size = new Size(481, 137);
            OrderItemsListBox.TabIndex = 16;
            // 
            // ClearOrderButton
            // 
            ClearOrderButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            ClearOrderButton.Location = new Point(374, 458);
            ClearOrderButton.Name = "ClearOrderButton";
            ClearOrderButton.Size = new Size(110, 40);
            ClearOrderButton.TabIndex = 23;
            ClearOrderButton.Text = "Clear Order";
            ClearOrderButton.UseVisualStyleBackColor = true;
            ClearOrderButton.Click += ClearOrderButton_Click;
            // 
            // RemoveItemButton
            // 
            RemoveItemButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            RemoveItemButton.Location = new Point(119, 458);
            RemoveItemButton.Name = "RemoveItemButton";
            RemoveItemButton.Size = new Size(110, 40);
            RemoveItemButton.TabIndex = 22;
            RemoveItemButton.Text = "Remove Item";
            RemoveItemButton.UseVisualStyleBackColor = true;
            RemoveItemButton.Click += RemoveItemButton_Click;
            // 
            // AddItemButton
            // 
            AddItemButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            AddItemButton.Location = new Point(3, 458);
            AddItemButton.Name = "AddItemButton";
            AddItemButton.Size = new Size(110, 40);
            AddItemButton.TabIndex = 21;
            AddItemButton.Text = "Add Item";
            AddItemButton.UseVisualStyleBackColor = true;
            AddItemButton.Click += AddItemButton_Click;
            // 
            // PriorityOptionsLabel
            // 
            PriorityOptionsLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            PriorityOptionsLabel.AutoSize = true;
            PriorityOptionsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            PriorityOptionsLabel.Location = new Point(235, 0);
            PriorityOptionsLabel.Name = "PriorityOptionsLabel";
            PriorityOptionsLabel.Size = new Size(94, 15);
            PriorityOptionsLabel.TabIndex = 24;
            PriorityOptionsLabel.Text = "Priority Options";
            // 
            // DeliveryTimeLabel
            // 
            DeliveryTimeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            DeliveryTimeLabel.AutoSize = true;
            DeliveryTimeLabel.Location = new Point(235, 21);
            DeliveryTimeLabel.Name = "DeliveryTimeLabel";
            DeliveryTimeLabel.Size = new Size(78, 15);
            DeliveryTimeLabel.TabIndex = 25;
            DeliveryTimeLabel.Text = "Delivery Time";
            // 
            // DeliveryTimeComboBox
            // 
            DeliveryTimeComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            DeliveryTimeComboBox.Location = new Point(319, 18);
            DeliveryTimeComboBox.Name = "DeliveryTimeComboBox";
            DeliveryTimeComboBox.Size = new Size(129, 23);
            DeliveryTimeComboBox.TabIndex = 26;
            DeliveryTimeComboBox.SelectedIndexChanged += DesiredTimeComboBox_SelectedIndexChanged;
            // 
            // PriorityOrdersTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(DeliveryTimeComboBox);
            Controls.Add(DeliveryTimeLabel);
            Controls.Add(PriorityOptionsLabel);
            Controls.Add(ClearOrderButton);
            Controls.Add(RemoveItemButton);
            Controls.Add(AddItemButton);
            Controls.Add(AmountLabel);
            Controls.Add(OrderItemsLabel);
            Controls.Add(AmountTitleLabel);
            Controls.Add(OrderItemsListBox);
            Controls.Add(addressControl1);
            Controls.Add(StatusComboBox);
            Controls.Add(CreatedTextBox);
            Controls.Add(IdTextBox);
            Controls.Add(StatusLabel);
            Controls.Add(CreatedLabel);
            Controls.Add(IdLabel);
            Controls.Add(SelectedOrderLabel);
            Name = "PriorityOrdersTab";
            Size = new Size(487, 501);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label SelectedOrderLabel;
        private ComboBox StatusComboBox;
        private TextBox CreatedTextBox;
        private TextBox IdTextBox;
        private Label StatusLabel;
        private Label CreatedLabel;
        private Label IdLabel;
        private Controls.AddressControl addressControl1;
        private Label AmountLabel;
        private Label OrderItemsLabel;
        private Label AmountTitleLabel;
        private ListBox OrderItemsListBox;
        private Button ClearOrderButton;
        private Button RemoveItemButton;
        private Button AddItemButton;
        private Label PriorityOptionsLabel;
        private Label DeliveryTimeLabel;
        private ComboBox DeliveryTimeComboBox;
    }
}
