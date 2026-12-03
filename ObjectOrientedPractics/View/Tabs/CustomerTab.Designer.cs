using ObjectOrientedPractics.View.Controls;

namespace ObjectOrientedPractics.View.Tabs
{
    partial class CustomerTab
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Model.Address address1 = new Model.Address();
            CustomeTabPanel = new Panel();
            panel4 = new Panel();
            RemoveDiscountsButton = new Button();
            AddDiscountsButton = new Button();
            DiscountsListBox = new ListBox();
            DiscountsLabel = new Label();
            SelectedCustomerPanel = new Panel();
            IsPriorityCheckBox = new CheckBox();
            FullNameTextBox = new TextBox();
            IdTextBox = new TextBox();
            FullNameLabel = new Label();
            IdLabel = new Label();
            SelectedCustomerLabel = new Label();
            CustomersPanel = new Panel();
            ButtonTableLayoutPanel = new TableLayoutPanel();
            AddButton = new Button();
            RemoveButton = new Button();
            CustomersListBox = new ListBox();
            CustomeresLabel = new Label();
            addressControl2 = new AddressControl();
            CustomeTabPanel.SuspendLayout();
            panel4.SuspendLayout();
            SelectedCustomerPanel.SuspendLayout();
            CustomersPanel.SuspendLayout();
            ButtonTableLayoutPanel.SuspendLayout();
            SuspendLayout();
            // 
            // CustomeTabPanel
            // 
            CustomeTabPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CustomeTabPanel.Controls.Add(panel4);
            CustomeTabPanel.Controls.Add(SelectedCustomerPanel);
            CustomeTabPanel.Controls.Add(CustomersPanel);
            CustomeTabPanel.Location = new Point(0, 0);
            CustomeTabPanel.Name = "CustomeTabPanel";
            CustomeTabPanel.Size = new Size(800, 600);
            CustomeTabPanel.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel4.Controls.Add(RemoveDiscountsButton);
            panel4.Controls.Add(AddDiscountsButton);
            panel4.Controls.Add(DiscountsListBox);
            panel4.Controls.Add(DiscountsLabel);
            panel4.Location = new Point(329, 275);
            panel4.Name = "panel4";
            panel4.Size = new Size(468, 322);
            panel4.TabIndex = 2;
            // 
            // RemoveDiscountsButton
            // 
            RemoveDiscountsButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            RemoveDiscountsButton.Location = new Point(348, 54);
            RemoveDiscountsButton.Name = "RemoveDiscountsButton";
            RemoveDiscountsButton.Size = new Size(90, 30);
            RemoveDiscountsButton.TabIndex = 3;
            RemoveDiscountsButton.Text = "Remove";
            RemoveDiscountsButton.UseVisualStyleBackColor = true;
            RemoveDiscountsButton.Click += RemoveDiscountButton_Click;
            // 
            // AddDiscountsButton
            // 
            AddDiscountsButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AddDiscountsButton.Location = new Point(348, 18);
            AddDiscountsButton.Name = "AddDiscountsButton";
            AddDiscountsButton.Size = new Size(90, 30);
            AddDiscountsButton.TabIndex = 2;
            AddDiscountsButton.Text = "Add";
            AddDiscountsButton.UseVisualStyleBackColor = true;
            AddDiscountsButton.Click += AddDiscountButton_Click;
            // 
            // DiscountsListBox
            // 
            DiscountsListBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            DiscountsListBox.FormattingEnabled = true;
            DiscountsListBox.Location = new Point(3, 18);
            DiscountsListBox.Name = "DiscountsListBox";
            DiscountsListBox.Size = new Size(339, 94);
            DiscountsListBox.TabIndex = 1;
            // 
            // DiscountsLabel
            // 
            DiscountsLabel.AutoSize = true;
            DiscountsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            DiscountsLabel.Location = new Point(3, 0);
            DiscountsLabel.Name = "DiscountsLabel";
            DiscountsLabel.Size = new Size(61, 15);
            DiscountsLabel.TabIndex = 0;
            DiscountsLabel.Text = "Discounts";
            // 
            // SelectedCustomerPanel
            // 
            SelectedCustomerPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            SelectedCustomerPanel.Controls.Add(addressControl2);
            SelectedCustomerPanel.Controls.Add(IsPriorityCheckBox);
            SelectedCustomerPanel.Controls.Add(FullNameTextBox);
            SelectedCustomerPanel.Controls.Add(IdTextBox);
            SelectedCustomerPanel.Controls.Add(FullNameLabel);
            SelectedCustomerPanel.Controls.Add(IdLabel);
            SelectedCustomerPanel.Controls.Add(SelectedCustomerLabel);
            SelectedCustomerPanel.Location = new Point(329, 3);
            SelectedCustomerPanel.Name = "SelectedCustomerPanel";
            SelectedCustomerPanel.Size = new Size(468, 266);
            SelectedCustomerPanel.TabIndex = 1;
            // 
            // IsPriorityCheckBox
            // 
            IsPriorityCheckBox.AutoSize = true;
            IsPriorityCheckBox.Location = new Point(73, 85);
            IsPriorityCheckBox.Name = "IsPriorityCheckBox";
            IsPriorityCheckBox.Size = new Size(75, 19);
            IsPriorityCheckBox.TabIndex = 7;
            IsPriorityCheckBox.Text = "Is Priority";
            IsPriorityCheckBox.UseVisualStyleBackColor = true;
            IsPriorityCheckBox.CheckedChanged += IsPriorityCheckBox_CheckedChanged;
            // 
            // FullNameTextBox
            // 
            FullNameTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            FullNameTextBox.Location = new Point(73, 56);
            FullNameTextBox.MaximumSize = new Size(800, 23);
            FullNameTextBox.Name = "FullNameTextBox";
            FullNameTextBox.Size = new Size(392, 23);
            FullNameTextBox.TabIndex = 5;
            FullNameTextBox.TextChanged += FullNameTextBox_TextChanged;
            FullNameTextBox.Leave += FullNameTextBox_Leave;
            // 
            // IdTextBox
            // 
            IdTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            IdTextBox.Location = new Point(73, 27);
            IdTextBox.MaximumSize = new Size(600, 23);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.Size = new Size(200, 23);
            IdTextBox.TabIndex = 4;
            // 
            // FullNameLabel
            // 
            FullNameLabel.AutoSize = true;
            FullNameLabel.Location = new Point(3, 59);
            FullNameLabel.Name = "FullNameLabel";
            FullNameLabel.Size = new Size(64, 15);
            FullNameLabel.TabIndex = 2;
            FullNameLabel.Text = "Full Name:";
            // 
            // IdLabel
            // 
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(3, 30);
            IdLabel.Name = "IdLabel";
            IdLabel.Size = new Size(21, 15);
            IdLabel.TabIndex = 1;
            IdLabel.Text = "ID:";
            // 
            // SelectedCustomerLabel
            // 
            SelectedCustomerLabel.AutoSize = true;
            SelectedCustomerLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            SelectedCustomerLabel.Location = new Point(3, 7);
            SelectedCustomerLabel.Name = "SelectedCustomerLabel";
            SelectedCustomerLabel.Size = new Size(113, 15);
            SelectedCustomerLabel.TabIndex = 0;
            SelectedCustomerLabel.Text = "Selected Customer";
            // 
            // CustomersPanel
            // 
            CustomersPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            CustomersPanel.Controls.Add(ButtonTableLayoutPanel);
            CustomersPanel.Controls.Add(CustomersListBox);
            CustomersPanel.Controls.Add(CustomeresLabel);
            CustomersPanel.Location = new Point(3, 3);
            CustomersPanel.Name = "CustomersPanel";
            CustomersPanel.Size = new Size(320, 594);
            CustomersPanel.TabIndex = 0;
            // 
            // ButtonTableLayoutPanel
            // 
            ButtonTableLayoutPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            ButtonTableLayoutPanel.ColumnCount = 3;
            ButtonTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ButtonTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ButtonTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ButtonTableLayoutPanel.Controls.Add(AddButton, 0, 0);
            ButtonTableLayoutPanel.Controls.Add(RemoveButton, 1, 0);
            ButtonTableLayoutPanel.Location = new Point(3, 541);
            ButtonTableLayoutPanel.Name = "ButtonTableLayoutPanel";
            ButtonTableLayoutPanel.RowCount = 1;
            ButtonTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            ButtonTableLayoutPanel.Size = new Size(314, 50);
            ButtonTableLayoutPanel.TabIndex = 2;
            // 
            // AddButton
            // 
            AddButton.Dock = DockStyle.Fill;
            AddButton.Location = new Point(3, 3);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(98, 44);
            AddButton.TabIndex = 0;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // RemoveButton
            // 
            RemoveButton.Dock = DockStyle.Fill;
            RemoveButton.Location = new Point(107, 3);
            RemoveButton.Name = "RemoveButton";
            RemoveButton.Size = new Size(98, 44);
            RemoveButton.TabIndex = 1;
            RemoveButton.Text = "Remove";
            RemoveButton.UseVisualStyleBackColor = true;
            RemoveButton.Click += RemoveButton_Click;
            // 
            // CustomersListBox
            // 
            CustomersListBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CustomersListBox.FormattingEnabled = true;
            CustomersListBox.IntegralHeight = false;
            CustomersListBox.Location = new Point(3, 27);
            CustomersListBox.Name = "CustomersListBox";
            CustomersListBox.Size = new Size(314, 508);
            CustomersListBox.TabIndex = 1;
            CustomersListBox.SelectedIndexChanged += CustomersListBox_SelectedIndexChanged;
            // 
            // CustomeresLabel
            // 
            CustomeresLabel.AutoSize = true;
            CustomeresLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CustomeresLabel.Location = new Point(3, 7);
            CustomeresLabel.Name = "CustomeresLabel";
            CustomeresLabel.Size = new Size(66, 15);
            CustomeresLabel.TabIndex = 0;
            CustomeresLabel.Text = "Customers";
            // 
            // addressControl2
            // 
            address1.Apartment = "";
            address1.Building = "";
            address1.City = "";
            address1.Country = "";
            address1.Index = 100000;
            address1.Street = "";
            addressControl2.Address = address1;
            addressControl2.Location = new Point(3, 117);
            addressControl2.Name = "addressControl2";
            addressControl2.Size = new Size(462, 146);
            addressControl2.TabIndex = 8;
            // 
            // CustomerTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(CustomeTabPanel);
            Name = "CustomerTab";
            Size = new Size(800, 600);
            CustomeTabPanel.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            SelectedCustomerPanel.ResumeLayout(false);
            SelectedCustomerPanel.PerformLayout();
            CustomersPanel.ResumeLayout(false);
            CustomersPanel.PerformLayout();
            ButtonTableLayoutPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel CustomeTabPanel;
        private Panel panel4;
        private Panel SelectedCustomerPanel;
        private Panel CustomersPanel;
        private Label CustomeresLabel;
        private TableLayoutPanel ButtonTableLayoutPanel;
        private Button AddButton;
        private Button RemoveButton;
        private ListBox CustomersListBox;
        private TextBox FullNameTextBox;
        private TextBox IdTextBox;
        private Label FullNameLabel;
        private Label IdLabel;
        private Label SelectedCustomerLabel;
        private AddressControl addressControl1;
        private CheckBox IsPriorityCheckBox;
        private Label DiscountsLabel;
        private Button RemoveDiscountsButton;
        private Button AddDiscountsButton;
        private ListBox DiscountsListBox;
        private AddressControl addressControl2;
    }
}
